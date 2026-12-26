#!/usr/bin/env python3
"""Chapter 1 first-area BENCHMARK / QA gate (ticket 5/5, 2026-12-26).

Read-only audit gate for the Western Awakening Battlefield / Briarford
first area against the art bible (handoff doc 04) + roadmap acceptance
(doc 06, Gate 1A-Greybox / 1A-Production). Companion checklist:
Docs/CH1-BENCHMARK.md -- keep the two in sync.

What this proves: static/code/data facts only (files, wiring strings,
tile geometry, meta import settings, authored-data reachability,
doc-recorded gate state). It does NOT prove runtime feel, visual
quality at phone size, cast consistency by eye, or POCO FPS/thermal.
Static pass != runtime != visual != device (doc 06 test separation).

Verdicts: PASS = measured here; WARN = candidate/partial/unproven
(skipped is never a pass); FAIL = benchmark-blocking gap measured
here or recorded as FAIL/not-passed in doc 04 s9 / doc 06.
Exit 1 iff any FAIL. A red gate is the honest current state, not a
script bug -- do not weaken a check to make it green; fix the game
or update the bible/docs with evidence, then re-run.

Usage:
  python3 Tools/validate_benchmark.py                 # fast static gate
  python3 Tools/validate_benchmark.py --all-validators
      # also subprocess the other Tools/validate_*.py (slow, ~15 s+;
      # known-stale validators will FAIL -- that is a finding, see doc)
Stdlib only, except optional PIL for hard-alpha (WARN-skip without it,
matching validate_no_placeholders.py).
"""
from __future__ import annotations

import argparse
import json
import pathlib
import re
import struct
import subprocess
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
HANDOFF = ROOT.parent / "eclipsia-handoff-review" / "Eclipsia_Agent_Handoff" / "docs"

results: list[tuple[str, str, str, str]] = []  # category, verdict, name, detail


def report(cat: str, verdict: str, name: str, detail: str = "") -> bool:
    results.append((cat, verdict, name, detail))
    return verdict == "PASS"


def check(cat: str, name: str, ok: bool, detail: str = "") -> bool:
    return report(cat, "PASS" if ok else "FAIL", name, detail)


def warn(cat: str, name: str, detail: str = "") -> bool:
    return report(cat, "WARN", name, detail)


def read(rel: str) -> str:
    p = ROOT / rel
    return p.read_text(errors="ignore") if p.exists() else ""


def png_size(rel: str):
    p = ROOT / rel
    if not p.exists():
        return None
    head = p.read_bytes()[:24]
    if head[:8] != b"\x89PNG\r\n\x1a\n":
        return None
    return struct.unpack(">II", head[16:24])


def hard_alpha(rels: list[str]):
    """(ok, detail); ok=None when PIL unavailable (skip, never pass)."""
    try:
        from PIL import Image
    except ImportError:
        return None, "PIL unavailable, alpha unmeasured"
    bad = []
    for rel in rels:
        p = ROOT / rel
        if not p.exists():
            bad.append(rel + " missing")
            continue
        alpha = Image.open(p).convert("RGBA").getchannel("A")
        if any(0 < v < 255 for v in alpha.getdata()):
            bad.append(rel + " semi-alpha")
    return (not bad), ("; ".join(bad) if bad else f"{len(rels)} files binary alpha")


ENV = "Assets/Presentation/Production/Environment"
GRASS = [f"{ENV}/tile_hd_grass_{v}.png" for v in "abcd"]
TRANSITIONS = [f"{ENV}/tile_hd_transition_grass_{v}.png"
               for v in ("dirt", "road", "corruption")]


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--all-validators", action="store_true",
                    help="also run every other Tools/validate_*.py")
    args = ap.parse_args()

    builder = read("Assets/Gameplay/GreyboxLevelBuilder.cs")
    prod_art = read("Assets/Gameplay/ProductionArt.cs")
    vmap = read("Assets/Data/PlaceholderVisualMap.cs")
    west = read("Assets/Data/WestMapLevel.cs")
    doc04 = (HANDOFF / "04_ART_ASSET_BIBLE.md").read_text(errors="ignore") \
        if (HANDOFF / "04_ART_ASSET_BIBLE.md").exists() else ""
    doc06 = (HANDOFF / "06_ROADMAP_AND_ACCEPTANCE.md").read_text(errors="ignore") \
        if (HANDOFF / "06_ROADMAP_AND_ACCEPTANCE.md").exists() else ""

    # ---- 1. Isometric correctness (doc04 s2: 2:1 dimetric) ----
    sizes = [png_size(g) for g in GRASS]
    check("iso", "HD grass tiles are 2:1 diamonds (256x128)",
          all(s == (256, 128) for s in sizes), f"sizes={sizes}")
    check("iso", "IsoMath.GroundToRender + SortingOrder exist (single iso authority)",
          "GroundToRender" in read("Assets/Core/IsoMath.cs")
          and "SortingOrder" in read("Assets/Core/IsoMath.cs"))
    check("iso", "ground built as sheared iso quads, not screen rectangles",
          "IsoMath.GroundToRender" in builder and "2:1" in builder)

    # ---- 2. Grass + ground-not-flat (Neonyne: better grass, not flat) ----
    check("grass/ground", "grass variants a/b/c/d + field wired to HD tiles",
          all(f'"tile_hd_grass_{v}"' in prod_art for v in "abcd")
          and '"tile_hd_grass_field"' in prod_art)
    check("grass/ground", "grass transitions dirt/road/corruption wired",
          all(pathlib.Path(t).stem in prod_art for t in TRANSITIONS))
    check("grass/ground", "grass placed by patch noise, not checker parity",
          "PatchNoise" in vmap and "GrassVariant" in vmap)
    ok, detail = hard_alpha(GRASS + TRANSITIONS)
    if ok is None:
        warn("grass/ground", "grass/transition hard alpha", detail)
    else:
        check("grass/ground", "grass/transition hard alpha (binary, doc04 s7)", ok, detail)
    metas = "".join(read(g + ".meta") for g in GRASS)
    check("grass/ground", "grass meta: PPU 128, point filter, no compression",
          metas.count("spritePixelsToUnits: 128") == len(GRASS)
          and metas.count("filterMode: 0") >= len(GRASS)
          and "textureCompression: 0" in metas)
    check("grass/ground", "grass tuft HD + sway variant present",
          (ROOT / f"{ENV}/Vegetation/grass_tuft_hd.png").exists()
          and (ROOT / f"{ENV}/Vegetation/grass_tuft_hd_sway.png").exists())
    stairs = len(re.findall(r"\bStair\(level,", west))
    terraces = len(re.findall(r"\bTerrace\(level,", west)) \
        + west.lower().count("terrace")
    check("grass/ground", "height bands + authored stairs exist (not one flat plane)",
          stairs >= 1 and "band" in west, f"Stair() calls={stairs}, terrace refs={terraces}")
    check("grass/ground", "cliff strata + terrace cliff faces + base AO in builder",
          "cliff_strata_hd" in prod_art and "CliffFace" in builder
          and "base_ao" in builder)
    check("grass/ground", "contact + cast shadows ground every prop (volume cue)",
          "contact shadow" in builder.lower() and "cast shadow" in builder.lower())
    warn("grass/ground", "ground value hierarchy / not-flat judged by eye at phone size",
         "manual gate: fixed-camera Unity captures, Docs/CH1-BENCHMARK.md B-02; "
         "static checks above cannot pass it")

    # ---- 3. Modular architecture ----
    modules = ["marble_wall_hd", "marble_wall_hd_ne", "wood_fence_hd",
               "wood_fence_hd_ne", "fence_post_hd", "terrace_wall_corner_hd"]
    found = [m for m in modules
             if list((ROOT / "Assets/Resources/Production").glob(m + ".png"))
             or list((ROOT / ENV).rglob(m + ".png"))]
    check("modular", "wall/fence modules + NE variants + junction post present",
          len(found) == len(modules), f"found={found}")
    warn("modular", "join/corner/roof system complete + placed everywhere needed",
         "candidate: validate_modular_walls.py proves presence/alpha only; "
         "rooftops+roots are doc07 open items (doc04 s9/s11)")

    # ---- 4. Sorting + navigation ----
    data = json.loads(read("Tools/greybox.json") or "{}")
    check("sorting/nav", "depth bands in contracted order",
          data.get("depth_bands") == ["floor", "telegraph", "decal", "ysorted",
                                      "vfx", "floating_text", "ui"],
          f"{data.get('depth_bands')}")
    sorts = builder.count("IsoMath.SortingOrder")
    check("sorting/nav", "props/actors sort by foot point via IsoMath",
          sorts >= 3, f"SortingOrder call sites in builder={sorts}")
    warn("sorting/nav", "walk-behind/in-front + occluder-fade proven in engine",
         "manual/playtest gate (doc04 s7, doc06 1A-Greybox); "
         "validate_collision_sorting.py is data-level only")
    # Authored-data reachability, spawn -> every POI (greybox slice data).
    grid = data.get("grid", {})
    rows = grid.get("rows", [])
    def bfs(start):
        seen, stack = {tuple(start)}, [tuple(start)]
        while stack:
            x, y = stack.pop()
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                n = (x + dx, y + dy)
                if n not in seen and 0 <= n[1] < len(rows) \
                        and 0 <= n[0] < len(rows[n[1]]) and rows[n[1]][n[0]] != "#":
                    seen.add(n); stack.append(n)
        return seen
    if rows and data.get("spawn"):
        seen = bfs(data["spawn"])
        unreachable = [p["id"] for p in data.get("pois", [])
                       if tuple(p["at"]) not in seen]
        check("sorting/nav", "greybox data: every POI reachable from spawn (BFS)",
              not unreachable, f"unreachable={unreachable}")
    else:
        warn("sorting/nav", "greybox data reachability", "greybox.json missing/unreadable")
    warn("sorting/nav", "West 128u navigation/soft-lock (BFS, flag states)",
         "delegated: validate_west_map.py + Docs/CH1-LEVEL-QC.md; "
         "QC-01 teach-aggro / QC-02 empty combat zones / QC-03 respawn trap open there")

    # ---- 5. Readable characters ----
    check("characters", "Elyra production v3 sheet integrated (candidate base)",
          (ROOT / "Assets/Resources/Production/elyra_production_sheet.png").exists()
          or (ROOT / "Assets/Presentation/Production/Elyra/elyra_production_sheet.png").exists())
    cast = sorted(p.name for p in (ROOT / "Assets/Presentation/Production/CastHD").glob("*_hd.png")) \
        if (ROOT / "Assets/Presentation/Production/CastHD").exists() else []
    check("characters", "HD cast/enemy/boss candidate sprites present",
          len(cast) >= 8, f"{len(cast)} *_hd.png in CastHD")
    directional = [c for c in cast if re.search(r"_(se|sw|ne|nw|e|w|n|s)\.png$", c)]
    check("characters", "cast/enemies/boss have directional (8-dir) sheets",
          len(directional) >= 8,
          f"directional files={directional}; single south pose + breath/lean "
          "is candidate only (doc04 s9)")
    if "FAIL final" in doc04 or "FAIL final" in doc04.replace("**", ""):
        report("characters", "FAIL", "Elyra/cast final grading (doc04 s9)",
               "doc04 s9 records Elyra FAIL final (48/109 frames, density gap) "
               "and cast candidates FAIL final; update doc04 with QC evidence to clear")
    warn("characters", "cast side-by-side on white/marble/dark/battlefield at phone size",
         "manual consistency gate (doc04 s5/s7); no script pass")

    # ---- 6. HD environment + materials/palette ----
    final10 = sorted(p.name for p in
                     (ROOT / "Assets/Presentation/Production/Final10").glob("[0-9]*.png")) \
        if (ROOT / "Assets/Presentation/Production/Final10").exists() else []
    check("hd-env/materials", "strictly-final HD-10 props present (only final set)",
          len(final10) == 10, f"{final10}")
    families = {"grass": "tile_hd_grass_a", "dirt": "tile_hd_dirt_a",
                "stone road": "tile_hd_stone_road_a",
                "marble plaza": "tile_hd_marble_plaza_a",
                "corruption": "tile_hd_corruption_a",
                "crater": "tile_hd_crater", "graves": "tile_hd_graves"}
    prod_root = ROOT / "Assets/Presentation/Production"
    missing = [k for k, v in families.items()
               if not list(prod_root.rglob(v + ".png"))]
    check("hd-env/materials", "material tile families present (grass/dirt/road/marble/corruption/crater/graves)",
          not missing, f"missing={missing}")
    misplaced = [v for v in ("tile_hd_crater", "tile_hd_graves")
                 if list((prod_root / "CastHD").glob(v + ".png"))]
    if misplaced:
        warn("hd-env/materials", "tile files filed under CastHD/",
             f"{misplaced} live in Production/CastHD, not Environment/; "
             "naming/organisation ticket (parallel naming agent), not a render bug")
    warn("hd-env/materials", "palette semantics measured per asset (doc04 s4 / QC-RUBRIC s3.1)",
         "candidate sets owe independent re-QC; presence here is not a palette pass")
    warn("hd-env/materials", "3D-pixel volume (top/side faces, bevel, contact shadow) by eye",
         "manual gate per prop family at gameplay scale (doc04 s2)")

    # ---- 7. Atmosphere ----
    vfx = list((ROOT / "Assets/Presentation/Production/VFX").rglob("*.png")) \
        if (ROOT / "Assets/Presentation/Production/VFX").exists() else []
    check("atmosphere", "ambient VFX sheets present (dust/leaves/steam/grass-sway...)",
          len(vfx) >= 20, f"{len(vfx)} VFX pngs")
    check("atmosphere", "depth layers (skyline/foreground) present",
          bool(list((ROOT / "Assets/Presentation/Production").rglob("depth_skyline_hd.png")))
          and bool(list((ROOT / "Assets/Presentation/Production").rglob("depth_foreground_hd.png"))))
    warn("atmosphere", "weather/day-night/lighting locked + proven",
         "open (doc04 s9/s11, doc07); night grade is a flat overlay sprite, "
         "mist band quad retained (Docs/CH1-NO-PLACEHOLDERS.md)")

    # ---- 8. Crystal FX / forms ----
    forms = [f for f in ("form_dual_blades_hd", "form_sword_hd", "form_scythe_hd")
             if list((ROOT / "Assets").rglob(f + ".png"))]
    check("crystal-fx", "crystal form candidate sprites present (white shards)",
          len(forms) == 3, f"{forms}")
    check("crystal-fx", "crystal/Dawnbrand/telegraph VFX sheets present",
          bool(list((ROOT / "Assets/Presentation/Production/VFX").rglob("vfx_dawnbrand_arc_sheet.png")))
          and bool(list((ROOT / "Assets/Presentation/Production/VFX").rglob("vfx_enemy_telegraph_sheet.png"))))
    if "VFX" in doc04 and "FAIL final grading" in doc04:
        report("crystal-fx", "FAIL", "VFX final grading (doc04 s9)",
               "all 4 VFX sets FAIL final grading; fix list + independent re-QC + "
               "in-engine telegraph measurement + POCO FPS owed")
    warn("crystal-fx", "shards separate rig layer, never baked/covering face+core, in motion",
         "manual/animation gate (doc04 s3/s6); form art is placeholder-rule "
         "until s5 gate passes")

    # ---- 9. No placeholders (reachable) ----
    check("placeholders", "Resources/Placeholder + PlaceholderArt.cs absent",
          not (ROOT / "Assets/Resources/Placeholder").exists()
          and not (ROOT / "Assets/Gameplay/PlaceholderArt.cs").exists())
    stale = ROOT / "Tools/validate_west_placeholder.py"
    if stale.exists() and "PlaceholderArt.cs" in stale.read_text(errors="ignore"):
        report("placeholders", "FAIL", "validator suite hygiene",
               "Tools/validate_west_placeholder.py still reads deleted "
               "PlaceholderArt.cs and crashes; retire/repair it (owner: tools) "
               "so --all is a trustworthy gate")
    if (ROOT / "Assets/Presentation/Placeholder").exists():
        warn("placeholders", "Assets/Presentation/Placeholder/ still on disk",
             "unreachable per validate_no_placeholders.py, but a replaced set "
             "in-tree invites re-wiring; label/remove by owner ticket")

    # ---- 10. Performance ----
    budgets = read("Docs/PERFORMANCE-BUDGETS.md")
    m = re.search(r"1,11[17].*?2,000|1,151.*?2,000", budgets)
    check("perf", "editor capture active renderers under 2,000 budget (recorded)",
          bool(m), "Docs/PERFORMANCE-BUDGETS.md: 1,117-1,151 vs 2,000 (editor, not POCO)")
    if "not passed" in doc06:
        report("perf", "FAIL", "Gate 1A / POCO proof (doc06)",
               "neither 1A-Greybox nor 1A-Production passed; no 15-20 min thermal "
               "soak, sustained 120 FPS, touch verdict, or device playtest recorded")

    # ---- optional: delegate to the other validators ----
    if args.all_validators:
        for script in sorted((ROOT / "Tools").glob("validate_*.py")):
            if script.name == pathlib.Path(__file__).name:
                continue
            proc = subprocess.run([sys.executable, str(script)],
                                  capture_output=True, text=True, timeout=600)
            tail = (proc.stdout + proc.stderr).strip().splitlines()
            check("delegated", f"{script.name} exit 0", proc.returncode == 0,
                  tail[-1][:160] if tail else "no output")

    # ---- render ----
    cats: list[str] = []
    for cat, *_ in results:
        if cat not in cats:
            cats.append(cat)
    for cat in cats:
        print(f"\n== {cat} ==")
        for c, verdict, name, detail in results:
            if c == cat:
                print(f"[{verdict}] {name}" + (f" -- {detail}" if detail else ""))
    counts = {v: sum(1 for _, x, _, _ in results if x == v)
              for v in ("PASS", "WARN", "FAIL")}
    print(f"\nBENCHMARK GATE: {counts['PASS']} PASS / {counts['WARN']} WARN "
          f"(candidate/unproven) / {counts['FAIL']} FAIL")
    print("Verdict: " + ("BENCHMARK PASS (static only; manual/device gates in "
                          "Docs/CH1-BENCHMARK.md still apply)"
                          if counts["FAIL"] == 0 else
                          "BENCHMARK NOT PASSED -- see FAILs; candidate != final"))
    return 1 if counts["FAIL"] else 0


if __name__ == "__main__":
    sys.exit(main())
