"""Asset naming/folder standard validator (bible-gap ticket 4/5).

Standard (new assets only; legacy is grandfathered per-file, never
mass-renamed -- renames break GUIDs/Resources paths/scene refs):

    ENV_   environment set pieces/backgrounds   folder Environment  PPU 48
    TIL_   tiles/ground                        folder Tiles        PPU 48
    PROP_  props (only HD-128-eligible prefix) folder Props        PPU 48|128
    CHAR_  characters/enemies/boss             folder Characters   PPU 48
    VFX_   effects/telegraphs                  folder VFX          PPU 48
    CRY_   crystal shards/forms (white)        folder Crystal      PPU 48
    UI_    HUD/menus/icons/fonts               folder UI           PPU 48
    ANIM_  animation clips/controllers         folder Animation    n/a

Name grammar: PREFIX_Subject[_Token...][_NN].ext -- PascalCase subject,
alphanumeric tokens, direction tokens uppercase (N NE E SE S SW W NW),
frame index exactly two digits, no spaces/double underscores.
Canonical root Assets/Art/<Folder>/; existing integration roots
Assets/Presentation/Production/ and Assets/Resources/Production/ are
allowed while loading still uses them, but the category folder segment
is still required. HD 128 entries must declare declaredWorldHeight
(doc 04 section 6); every other prefix is 48-tier only, so the HD
exception cannot creep to characters/tiles/UI/VFX.

Manifest: asset_naming_manifest.json beside this file. Every in-scope
visual/animation file under Assets/ (png/webp/anim/controller/ttf/otf,
excluding ThirdParty) must be either in legacyGrandfather.paths
(snapshot at adoption) or registered in newAssets with a conforming
name/folder/import meta. Anything else fails: that is the point --
a new asset cannot land unregistered. Audio/scenes/prefabs/code are
out of scope (no prefix was specified for them; audio keeps its
sfx_/amb_/music_ convention).

Usage:
    python3 validate_asset_naming.py              # validate (non-mutating)
    python3 validate_asset_naming.py --self-test  # synthetic good/bad cases
    python3 validate_asset_naming.py --write-grandfather
        # ADOPTION ONLY (integrator): re-snapshot the grandfather list
        # from the current tree. Never run to silence a failure on an
        # asset that should have been registered as new.
"""
from __future__ import annotations

import json
import pathlib
import re
import sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
from validator_common import Reporter

ROOT = pathlib.Path(__file__).resolve().parent.parent
MANIFEST_PATH = pathlib.Path(__file__).resolve().parent / "asset_naming_manifest.json"

PREFIXES = {
    "ENV": {"folder": "Environment", "extensions": [".png", ".webp"], "ppuTiers": [48]},
    "TIL": {"folder": "Tiles", "extensions": [".png", ".webp"], "ppuTiers": [48]},
    "PROP": {"folder": "Props", "extensions": [".png", ".webp"], "ppuTiers": [48, 128]},
    "CHAR": {"folder": "Characters", "extensions": [".png", ".webp"], "ppuTiers": [48]},
    "VFX": {"folder": "VFX", "extensions": [".png", ".webp"], "ppuTiers": [48]},
    "CRY": {"folder": "Crystal", "extensions": [".png", ".webp"], "ppuTiers": [48]},
    "UI": {"folder": "UI", "extensions": [".png", ".webp", ".ttf", ".otf"], "ppuTiers": [48]},
    "ANIM": {"folder": "Animation", "extensions": [".anim", ".controller"], "ppuTiers": []},
}
ALLOWED_ROOTS = ["Assets/Art", "Assets/Presentation/Production",
                 "Assets/Resources/Production"]
SCOPE_EXTENSIONS = {".png", ".webp", ".anim", ".controller", ".ttf", ".otf"}
EXCLUDE_PREFIXES = ("Assets/ThirdParty/",)
DIRECTIONS = {"N", "NE", "E", "SE", "S", "SW", "W", "NW"}
STATUSES = {"candidate", "production", "final"}
NAME_RE = re.compile(r"^(ENV|TIL|PROP|CHAR|VFX|CRY|UI|ANIM)_"
                     r"[A-Z][A-Za-z0-9]*(_[A-Za-z0-9]+)*$")


def scan_scope(root: pathlib.Path = ROOT) -> list[str]:
    """All in-scope asset paths, repo-relative, sorted."""
    out = []
    assets = root / "Assets"
    for path in assets.rglob("*"):
        if not path.is_file() or path.suffix.lower() not in SCOPE_EXTENSIONS:
            continue
        rel = path.relative_to(root).as_posix()
        if rel.startswith(EXCLUDE_PREFIXES):
            continue
        out.append(rel)
    return sorted(out)


def name_errors(filename: str) -> list[str]:
    stem = pathlib.PurePosixPath(filename).stem
    errors = []
    if not NAME_RE.match(stem):
        errors.append(f"name '{filename}' does not match PREFIX_Subject[_Token][_NN]")
        return errors
    for token in stem.split("_")[1:]:
        if token.lower() in {d.lower() for d in DIRECTIONS} and token not in DIRECTIONS:
            errors.append(f"direction token '{token}' must be uppercase {sorted(DIRECTIONS)}")
        if token.isdigit() and len(token) != 2:
            errors.append(f"frame/index token '{token}' must be exactly two digits")
    return errors


def meta_errors(meta_text: str, ppu_tier: int) -> list[str]:
    """Import contract for new sprites (doc 04 section 6): Sprite type,
    declared PPU tier, point filter, no compression on any platform."""
    errors = []
    m = re.search(r"spritePixelsToUnits:\s*([\d.]+)", meta_text)
    if not m or float(m.group(1)) != ppu_tier:
        errors.append(f"meta spritePixelsToUnits must be {ppu_tier} "
                      f"(found {m.group(1) if m else 'none'})")
    m = re.search(r"filterMode:\s*(\d+)", meta_text)
    if not m or m.group(1) != "0":
        errors.append("meta filterMode must be 0 (point/nearest)")
    if re.search(r"textureCompression:\s*[1-9]", meta_text):
        errors.append("meta textureCompression must be 0 (none) on every platform")
    m = re.search(r"^\s*textureType:\s*(\d+)", meta_text, re.M)
    if not m or m.group(1) != "8":
        errors.append("meta textureType must be 8 (Sprite 2D/UI)")
    return errors


def entry_errors(entry: dict, root: pathlib.Path = ROOT,
                 check_files: bool = True) -> list[str]:
    errors = []
    path = entry.get("path", "")
    prefix = entry.get("prefix", "")
    if prefix not in PREFIXES:
        return [f"unknown prefix '{prefix}' (expected one of {sorted(PREFIXES)})"]
    spec = PREFIXES[prefix]
    pure = pathlib.PurePosixPath(path)
    if not any(path == r or path.startswith(r + "/") for r in ALLOWED_ROOTS):
        errors.append(f"path '{path}' not under an allowed root {ALLOWED_ROOTS}")
    if spec["folder"] not in pure.parts:
        errors.append(f"path '{path}' must contain category folder '{spec['folder']}/'")
    if pure.suffix.lower() not in spec["extensions"]:
        errors.append(f"extension '{pure.suffix}' not allowed for {prefix}_ "
                      f"(allowed {spec['extensions']})")
    if not pure.name.startswith(prefix + "_"):
        errors.append(f"filename '{pure.name}' must start with '{prefix}_'")
    errors += name_errors(pure.name)
    tier = entry.get("ppuTier")
    if spec["ppuTiers"]:
        if tier not in spec["ppuTiers"]:
            errors.append(f"ppuTier {tier} not allowed for {prefix}_ (allowed {spec['ppuTiers']})")
        if tier == 128 and not (isinstance(entry.get("declaredWorldHeight"), (int, float))
                                and entry["declaredWorldHeight"] > 0):
            errors.append("HD 128 entry must declare declaredWorldHeight > 0 (doc 04 s6)")
    elif tier is not None:
        errors.append(f"{prefix}_ has no PPU tier; ppuTier must be null")
    if entry.get("status") not in STATUSES:
        errors.append(f"status must be one of {sorted(STATUSES)} "
                      "(candidate/production/final; placeholders do not register)")
    if check_files:
        asset = root / path
        if not asset.is_file():
            errors.append(f"registered asset missing on disk: {path}")
        elif pure.suffix.lower() == ".png" and spec["ppuTiers"]:
            meta = pathlib.Path(str(asset) + ".meta")
            if not meta.is_file():
                errors.append(f"missing .meta for {path} (open Unity once to import)")
            else:
                errors += meta_errors(meta.read_text(errors="ignore"), tier)
    return errors


def validate(manifest: dict, root: pathlib.Path = ROOT) -> Reporter:
    r = Reporter("asset naming/folder standard")
    r.check("manifest prefixes match the standard",
            manifest.get("prefixes") == PREFIXES,
            f"manifest={sorted(manifest.get('prefixes', {}))}")
    r.check("manifest allowed roots match the standard",
            manifest.get("allowedRoots") == ALLOWED_ROOTS)

    grandfather = manifest.get("legacyGrandfather", {}).get("paths", [])
    new_assets = manifest.get("newAssets", [])
    new_paths = [e.get("path", "") for e in new_assets]
    r.check("grandfather list has no duplicates",
            len(grandfather) == len(set(grandfather)), f"{len(grandfather)} paths")
    r.check("newAssets has no duplicate paths",
            len(new_paths) == len(set(new_paths)), f"{len(new_paths)} entries")
    basenames = [pathlib.PurePosixPath(p).name for p in new_paths]
    r.check("newAssets has no duplicate basenames (Resources.Load ambiguity)",
            len(basenames) == len(set(basenames)))
    overlap = sorted(set(grandfather) & set(new_paths))
    r.check("no asset is both grandfathered and new", not overlap, f"overlap={overlap[:5]}")

    on_disk = scan_scope(root)
    unregistered = [p for p in on_disk
                    if p not in set(grandfather) and p not in set(new_paths)]
    r.check("every in-scope asset is grandfathered or registered new",
            not unregistered,
            f"onDisk={len(on_disk)} grandfathered={len(grandfather)} "
            f"new={len(new_paths)} unregistered={unregistered[:10]}")
    stale = [p for p in grandfather if p not in set(on_disk)]
    r.check("grandfather list has no stale (deleted/renamed) entries",
            not stale, f"stale={stale[:10]}")

    bad = []
    for entry in new_assets:
        for err in entry_errors(entry, root):
            bad.append(f"{entry.get('path')}: {err}")
    r.check("every new asset conforms (name/folder/ext/PPU/import meta)",
            not bad, "; ".join(bad[:10]) or f"{len(new_assets)} new assets checked")
    return r


def load_manifest() -> dict:
    with MANIFEST_PATH.open(encoding="utf-8") as fh:
        return json.load(fh)


def write_grandfather() -> int:
    manifest = load_manifest()
    new_paths = {e.get("path", "") for e in manifest.get("newAssets", [])}
    paths = [p for p in scan_scope() if p not in new_paths]
    manifest["legacyGrandfather"] = {
        "note": "Per-file snapshot at adoption (2026-12-26). Legacy assets "
                "keep their names/GUIDs; do not mass-rename. New assets "
                "register in newAssets instead of joining this list. "
                "Re-snapshot only as an explicit integrator adoption act.",
        "count": len(paths),
        "paths": paths,
    }
    with MANIFEST_PATH.open("w", encoding="utf-8") as fh:
        json.dump(manifest, fh, indent=1)
        fh.write("\n")
    print(f"grandfather snapshot written: {len(paths)} legacy paths")
    return 0


GOOD_META = ("TextureImporter:\n  textureSettings:\n    filterMode: 0\n"
             "  spritePixelsToUnits: {ppu}\n  textureType: 8\n"
             "  platformSettings:\n  - buildTarget: Android\n"
             "    textureCompression: 0\n")


def self_test() -> int:
    r = Reporter("asset naming self-test (synthetic)")
    good = {"path": "Assets/Art/Characters/CHAR_Elyra_Walk_SE_03.png",
            "prefix": "CHAR", "ppuTier": 48, "status": "candidate"}
    r.check("conforming CHAR frame passes",
            entry_errors(good, check_files=False) == [],
            str(entry_errors(good, check_files=False)))
    good_hd = {"path": "Assets/Art/Props/PROP_SanctuaryShrine.png",
               "prefix": "PROP", "ppuTier": 128, "declaredWorldHeight": 3.2,
               "status": "production"}
    r.check("HD PROP with declared height passes",
            entry_errors(good_hd, check_files=False) == [])
    bad_cases = [
        ("lowercase legacy-style name", {**good, "path": "Assets/Art/Characters/char_elyra_walk_se_03.png"}),
        ("wrong folder", {**good, "path": "Assets/Art/Props/CHAR_Elyra_Walk_SE_03.png"}),
        ("outside allowed roots", {**good, "path": "Assets/Characters/CHAR_Elyra_Walk_SE_03.png"}),
        ("HD creep to CHAR", {**good, "ppuTier": 128, "declaredWorldHeight": 1.5}),
        ("HD PROP without declared height", {k: v for k, v in good_hd.items()
                                             if k != "declaredWorldHeight"}),
        ("one-digit frame index", {**good, "path": "Assets/Art/Characters/CHAR_Elyra_Walk_SE_3.png"}),
        ("placeholder status", {**good, "status": "placeholder"}),
        ("ANIM with PPU tier", {"path": "Assets/Art/Animation/ANIM_Elyra_Walk.anim",
                                "prefix": "ANIM", "ppuTier": 48, "status": "candidate"}),
        ("prefix/filename mismatch", {**good, "prefix": "VFX",
                                      "path": "Assets/Art/VFX/CHAR_Elyra_Walk_SE_03.png"}),
    ]
    for label, entry in bad_cases:
        r.check(f"rejects {label}", entry_errors(entry, check_files=False) != [])
    r.check("good meta passes", meta_errors(GOOD_META.format(ppu=48), 48) == [])
    r.check("rejects PPU 100 default import",
            meta_errors(GOOD_META.format(ppu=100), 48) != [])
    r.check("rejects bilinear filter",
            meta_errors(GOOD_META.format(ppu=48).replace("filterMode: 0", "filterMode: 1"), 48) != [])
    r.check("rejects compression",
            meta_errors(GOOD_META.format(ppu=48).replace(
                "textureCompression: 0", "textureCompression: 1"), 48) != [])
    print(r.render())
    return 0 if r.ok else 1


def main(argv=None) -> int:
    argv = list(sys.argv[1:] if argv is None else argv)
    if "--self-test" in argv:
        return self_test()
    if "--write-grandfather" in argv:
        return write_grandfather()
    report = validate(load_manifest())
    print(report.render())
    return 0 if report.ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
