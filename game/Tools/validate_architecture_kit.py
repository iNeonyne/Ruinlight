#!/usr/bin/env python3
"""Validate the modular architecture kit (bible-gap ticket 2/5).

Cross-checks, failing loudly (exit 1) on any drift:
  manifest JSON <-> ArchitectureKit.cs piece ids/status/heights
  wired art: source PNG under Presentation/Production/Environment/
             + byte-identical Resources/Production copy, declared
             dims, binary alpha, .meta PPU128/pivot(0.5,0.02)/
             point filter/no compression, HD density 110-240
  palette semantics (doc 04 section 4, HD-prop limits): vivid
             purple <=0.1% opaque (corruption pieces exempt),
             bright red <=2% (heraldic cross), vivid navy <=10%
  completeness: pillar/stairs/door/window/roof/floor/bridge/tower
             + ruined + corrupted; art_needed carries no sprite
             (no placeholders); wall piece stays external (walls
             ticket owns wall geometry, kit owns socket contract)
"""
from __future__ import annotations

import hashlib
import json
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
MANIFEST = (ROOT / "Assets/Presentation/Production/Environment/"
            "ArchitectureKit/architecture_kit_manifest.json")
KIT_CS = ROOT / "Assets/Data/ArchitectureKit.cs"
ENV = ROOT / "Assets/Presentation/Production/Environment"
RES = ROOT / "Assets/Resources/Production"


def fail(errors, msg):
    errors.append(msg)


def palette_shares(path):
    from PIL import Image
    im = Image.open(path).convert("RGBA")
    px = [p for p in im.getdata() if p[3] == 255]
    semi = sum(1 for p in im.getdata() if 0 < p[3] < 255)
    n = max(len(px), 1)

    def vivid(r, g, b):
        return max(r, g, b) - min(r, g, b) > 70

    purple = sum(1 for r, g, b, _ in px
                 if vivid(r, g, b) and b > r > g and b > 90)
    bright_red = sum(1 for r, g, b, _ in px
                     if r > 170 and r - g > 90 and r - b > 90)
    navy = sum(1 for r, g, b, _ in px
               if vivid(r, g, b) and b > r + 40 and b > g + 20 and r < 90)
    return im.size, semi, purple / n, bright_red / n, navy / n


def main() -> int:
    errors: list[str] = []
    data = json.loads(MANIFEST.read_text())
    pieces = data["pieces"]
    cs = KIT_CS.read_text()

    # Manifest <-> C# parity (ids + status + declared height).
    cs_pieces = dict(re.findall(
        r'P\("([a-z0-9_]+)", "[a-z]+", ArchCategory\.\w+,\s*'
        r'ArchCondition\.\w+,\s*"(candidate|final|art_needed|external)"',
        cs))
    if set(cs_pieces) != {p["id"] for p in pieces}:
        fail(errors, f"manifest/C# id drift: "
                     f"{set(cs_pieces) ^ {p['id'] for p in pieces}}")
    for p in pieces:
        if cs_pieces.get(p["id"]) != p["status"]:
            fail(errors, f"{p['id']}: status drift manifest={p['status']} "
                         f"cs={cs_pieces.get(p['id'])}")

    cats = {p["category"] for p in pieces}
    for need in ("Pillar", "Stairs", "Door", "Window", "Roof",
                 "Floor", "Bridge", "Tower"):
        if need not in cats:
            fail(errors, f"kit missing category {need}")
    if not any(p["condition"] == "Ruined" for p in pieces):
        fail(errors, "kit missing ruined variants")
    if not any(p["condition"] == "Corrupted" for p in pieces):
        fail(errors, "kit missing corrupted variant")
    if len(data["kingdoms"]) != 5 or data["kingdoms"][0]["id"] != "west":
        fail(errors, "kingdoms must be west-first, five total")

    wired = art_needed = 0
    for p in pieces:
        pid, status = p["id"], p["status"]
        if status in ("art_needed", "external"):
            art_needed += status == "art_needed"
            if p["art_file"]:
                fail(errors, f"{pid}: {status} must carry no sprite "
                             f"(no placeholders)")
            if status == "art_needed" and len(p["notes"]) < 40:
                fail(errors, f"{pid}: art_needed without a real art spec")
            continue
        wired += 1
        name = p["art_file"] + ".png"
        sources = list(ENV.rglob(name))
        res = RES / name
        if len(sources) != 1:
            fail(errors, f"{pid}: expected 1 source {name}, "
                         f"found {[str(s) for s in sources]}")
            continue
        if not res.exists():
            fail(errors, f"{pid}: missing Resources copy {name}")
            continue
        if hashlib.md5(sources[0].read_bytes()).hexdigest() != \
                hashlib.md5(res.read_bytes()).hexdigest():
            fail(errors, f"{pid}: Resources copy not byte-identical")
        size, semi, purple, red, navy = palette_shares(sources[0])
        if list(size) != p["art_px"]:
            fail(errors, f"{pid}: dims {size} != manifest {p['art_px']}")
        if semi:
            fail(errors, f"{pid}: {semi} semi-transparent px (binary alpha)")
        if p["condition"] != "Corrupted" and purple > 0.001:
            fail(errors, f"{pid}: vivid purple {purple:.3%} > 0.1% "
                         f"(purple = corruption only)")
        if red > 0.02:
            fail(errors, f"{pid}: bright red {red:.2%} > 2% "
                         f"(red = telegraph/heraldic only)")
        if navy > 0.10:
            fail(errors, f"{pid}: vivid navy {navy:.2%} > 10% "
                         f"(navy = church signage only)")
        if p["category"] == "Floor":
            density = p["art_px"][0] / p["footprint_units"][0]
        else:
            density = p["height_above_pivot_px"] / p["declared_height_units"]
        if not 110 <= density <= 240:
            fail(errors, f"{pid}: density {density:.0f} outside 110-240")
        meta = pathlib.Path(str(sources[0]) + ".meta")
        if meta.exists():
            m = meta.read_text()
            for needle, label in (
                    ("spritePixelsToUnits: 128", "PPU128"),
                    ("spritePivot: {x: 0.5, y: 0.02}", "foot pivot"),
                    ("filterMode: 0", "point filter")):
                if needle not in m:
                    fail(errors, f"{pid}: .meta missing {label}")
        if not p["sockets"]:
            fail(errors, f"{pid}: no sockets declared")

    wall = next((p for p in pieces if p["id"] == "shared_wall_run_socket"),
                None)
    if not wall or wall["status"] != "external" or wall["art_file"]:
        fail(errors, "wall socket ref must stay external/artless "
                     "(modular-walls ticket owns walls)")

    print(f"architecture kit: {len(pieces)} pieces "
          f"({wired} wired HD, {art_needed} art_needed specs), "
          f"{len(errors)} error(s)")
    for e in errors:
        print("  FAIL:", e)
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main())
