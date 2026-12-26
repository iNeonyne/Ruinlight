#!/usr/bin/env python3
"""Validate the West PLACEHOLDER props/tiles pass (headless, no Unity).

Checks: every authored prop kind (Gate 1A + West) has a placeholder
mapping case; west sheet JSON order == 16 assets with PNG + .meta each,
unique GUIDs, exact sizes, plum outline, tile diamonds clipped to the
diamond (transparent corners); blue/teal ration; builder has no leftover
hard-coded Gate 1A tile rects and zones are threaded through bootstrap,
WestCellLoader and the Addressables cell-scene generator.
Exit 0 = PASS. Placeholder only; this proves mapping/assets, not Unity
rendering, device performance or production quality.
"""
import json, re, sys
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
ENV = ROOT / "Assets/Presentation/Placeholder/Environment"
RES = ROOT / "Assets/Resources/Placeholder"
fails = []
def check(ok, msg):
    print(("PASS " if ok else "FAIL ") + msg)
    if not ok: fails.append(msg)

# Authored kinds from the one-line Prop(...) authoring format.
kinds = set()
for name in ("Gate1ALevel.cs", "WestMapLevel.cs"):
    text = (ROOT / "Assets/Data" / name).read_text()
    kinds |= set(re.findall(
        r'Prop\(level, "[^"]+",[^)]*,\s*[\d.]+f,\s*"(\w+)"\)', text))
check(len(kinds) >= 13, f"authored prop kinds found: {sorted(kinds)}")

vmap = (ROOT / "Assets/Data/PlaceholderVisualMap.cs").read_text()
for kind in sorted(kinds):
    check(f'case "{kind}":' in vmap, f"kind '{kind}' has placeholder mapping")
for key in ("prop_house_briarford", "prop_house_millow", "prop_house_veywatch",
            "prop_tree_dead", "prop_crystal_corruption", "prop_signpost",
            "prop_gate_marble", "prop_wall_marble", "prop_fence_wood",
            "prop_marker_villager", "prop_stall_market", "tile_field",
            "tile_corruption_ground", "tile_village_plaza",
            "tile_graves_ground", "tile_road"):
    check(f'"{key}"' in vmap, f"mapping emits {key}")

data = json.loads((ENV / "west_placeholder.json").read_text())
order = data["sheet_grid"]["order"]
check(data["status"] == "PLACEHOLDER" and len(order) == 16,
      f"west_placeholder.json PLACEHOLDER, 16 assets ({len(order)})")
guids = set(); total = blue = teal = 0
for asset in data["assets"]:
    path = ENV / asset["file"]
    check(path.exists() and Path(str(path) + ".meta").exists(),
          f"{asset['file']} + .meta exist")
    if not path.exists(): continue
    guid = re.search(r"guid: ([0-9a-f]{32})",
                     Path(str(path) + ".meta").read_text())
    check(bool(guid) and guid.group(1) not in guids,
          f"{asset['file']} unique guid")
    if guid: guids.add(guid.group(1))
    im = Image.open(path).convert("RGBA")
    check(list(im.size) == asset["size_px"], f"{asset['id']} size {im.size}")
    px = list(im.getdata())
    opaque = [p for p in px if p[3] > 10]
    check(any(p[:3] == (43, 26, 46) for p in opaque),
          f"{asset['id']} plum outline present")
    if asset["kind"] == "tile":
        corners = [im.getpixel((0, 0)), im.getpixel((95, 0)),
                   im.getpixel((0, 47)), im.getpixel((95, 47))]
        check(all(c[3] == 0 for c in corners),
              f"{asset['id']} diamond-clipped (transparent corners)")
    for r, g, b, a in opaque:
        total += 1
        if b > r + 40 and b > g + 20: blue += 1
        if g > r + 30 and b > r + 30 and abs(g - b) < 60: teal += 1
check(total > 0 and blue / total < 0.05,
      f"blue-dominant {blue/total:.2%} < 5% (navy banner only)")
check(total > 0 and teal / total < 0.01, f"teal {teal/total:.2%} < 1%")

sheet = RES / "west_placeholder_sheet.png"
check(sheet.exists() and Image.open(sheet).size == (384, 512),
      "Resources west sheet 384x512 (4x4 of 96x128)")
check(Path(str(sheet) + ".meta").exists(), "west sheet .meta exists")

art = (ROOT / "Assets/Gameplay/PlaceholderArt.cs").read_text()
check("west_placeholder_sheet" in art and "WestTile" in art,
      "PlaceholderArt slices west sheet + tiles")
builder = (ROOT / "Assets/Gameplay/GreyboxLevelBuilder.cs").read_text()
check("gx >= 10f" not in builder and "TileFor(gx" not in builder,
      "no hard-coded Gate 1A tile rects left in builder")
for token in ("PlaceholderVisualMap.TileKeyFor", "PlaceholderVisualMap.PropKeyFor",
              "BuildWallSegments", "ZoneTint", "_cast_shadow", "CliffFace"):
    check(token in builder, f"builder keeps {token}")
for path, token in (
        ("Assets/Presentation/GreyboxBootstrap.cs", "_level.Zones"),
        ("Assets/Gameplay/Streaming/WestCellLoader.cs", "_sourceZones"),
        ("Assets/Editor/AddressablesWestCells.cs", "sourceZones")):
    check(token in (ROOT / path).read_text(),
          f"zones threaded through {path}")

print("ALL PASS" if not fails else f"{len(fails)} FAILURE(S)")
sys.exit(1 if fails else 0)
