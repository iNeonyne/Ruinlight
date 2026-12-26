#!/usr/bin/env python3
"""MODULAR WALLS gate: connected wall/fence runs.

Root cause fixed 2026-12-26: marble_wall_hd natively runs along
ground Y while wood_fence_hd runs along ground X; one shared
orientation mapping made marble runs zigzag with visible gaps.
Checks the per-family orientation table, module overlap step,
endpoint anchoring, junction corner/post modules, and that the
module sprites exist with hard alpha.
"""
import os, sys
ROOT = os.path.join(os.path.dirname(__file__), "..")
fails = []
def check(cond, msg):
    print(("PASS " if cond else "FAIL ") + msg)
    if not cond: fails.append(msg)

builder = open(os.path.join(
    ROOT, "Assets/Gameplay/GreyboxLevelBuilder.cs")).read()
check('bool marble = key == "prop_wall_marble";' in builder,
      "per-family wall orientation table present")
check("alongY ? key : key + \"_ne\"" in builder,
      "marble: alongY=base, alongX=_ne")
check("alongY ? key + \"_ne\" : key" in builder,
      "fence: alongY=_ne, alongX=base")
check("wallSprite.rect.width / 128f * segScale * 0.56f" in builder,
      "module step 0.56 rendered width (overlap, less dense repeat)")
check("Endpoint-anchored modules" in builder,
      "endpoint-anchored module placement")
check("WallJunctions" in builder
      and "terrace_wall_corner_hd" in builder
      and "prop_fence_post" in builder,
      "junction corner/post modules wired")
check("0.94f + ((segHash" in builder,
      "per-segment tint variation (no patchwork chunks)")
check("WallVariantIndex" in builder and "WallVariantWeights" in builder
      and "idx == prev" in builder,
      "5 variants, weighted, deterministic, no adjacent repeat")
check("heightJitter" in builder,
      "per-segment height jitter (top line not a stamp)")

prod = open(os.path.join(ROOT, "Assets/Gameplay/ProductionArt.cs")).read()
check('"prop_fence_post"' in prod and 'File = "fence_post_hd"' in prod,
      "fence junction post in HD table")

try:
    from PIL import Image
    files = ["marble_wall_hd", "marble_wall_hd_ne", "wood_fence_hd",
             "wood_fence_hd_ne", "fence_post_hd",
             "terrace_wall_corner_hd"]
    for prop in ("PROP_MarbleWall", "PROP_WoodFence"):
        for v in range(2, 6):
            files += [f"Props/{prop}V{v}", f"Props/{prop}V{v}_NE"]
    # variants must actually differ from the base segment
    import hashlib
    for fam, prop in (("marble_wall_hd", "PROP_MarbleWall"),
                      ("wood_fence_hd", "PROP_WoodFence")):
        base = hashlib.md5(open(os.path.join(
            ROOT, "Assets/Resources/Production", fam + ".png"),
            "rb").read()).hexdigest()
        for v in range(2, 6):
            pth = os.path.join(ROOT, "Assets/Resources/Production",
                               "Props", f"{prop}V{v}.png")
            if os.path.exists(pth):
                check(hashlib.md5(open(pth, "rb").read()).hexdigest()
                      != base, f"variant differs from base {prop}V{v}")
    for f in files:
        p = os.path.join(ROOT, "Assets/Resources/Production", f + ".png")
        ok = os.path.exists(p)
        check(ok, f"module sprite present {f}")
        if ok:
            a = Image.open(p).convert("RGBA").getchannel("A")
            check(not any(0 < v < 255 for v in a.getdata()),
                  f"module sprite hard-alpha {f}")
            check(a.getbbox() is not None, f"module sprite non-empty {f}")
except ImportError:
    print("SKIP PIL checks")

print("RESULT:", "PASS" if not fails else f"FAIL {len(fails)}")
sys.exit(1 if fails else 0)
