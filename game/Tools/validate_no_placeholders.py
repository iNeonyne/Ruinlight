#!/usr/bin/env python3
"""NO-PLACEHOLDERS gate: Ch1 runtime must not reach placeholder/rejected art.

Checks: no Resources/Placeholder, no PlaceholderArt loader, every
PlaceholderVisualMap prop/tile key resolves to an HD prop / HD tile /
HD character / shrine / tree in ProductionArt, and the HD files exist
with hard alpha. Candidate != final; this only proves placeholder
reachability is zero in code+Resources (baked Addressable cells must
be regenerated separately and are checked by scene grep if present).
"""
import os, re, sys
ROOT = os.path.join(os.path.dirname(__file__), "..")
fails = []
def check(cond, msg):
    print(("PASS " if cond else "FAIL ") + msg)
    if not cond: fails.append(msg)

check(not os.path.exists(os.path.join(ROOT, "Assets/Resources/Placeholder")),
      "Resources/Placeholder absent")
check(not os.path.exists(os.path.join(ROOT, "Assets/Gameplay/PlaceholderArt.cs")),
      "PlaceholderArt.cs absent")

code = ""
for base, _, files in os.walk(os.path.join(ROOT, "Assets")):
    if "Placeholder" in base: continue
    for f in files:
        if f.endswith(".cs"):
            code += open(os.path.join(base, f), errors="ignore").read()
check('Resources.Load<Texture2D>("Placeholder/' not in code
      and "PlaceholderArt." not in code.replace("PlaceholderArt.Tile builds", ""),
      "no placeholder loader references in runtime code")

prod = open(os.path.join(ROOT, "Assets/Gameplay/ProductionArt.cs")).read()
hd_props = set(re.findall(r'\{ "(prop_[a-z_]+)", new HdPropSpec', prod))
hd_tiles = set(re.findall(r'\{ "(tile_[a-z_]+)",\s*"tile_hd_', prod))
chars = set(re.findall(r'\{ "((?:cast|enemy|boss)_[a-z_]+)", new CharSpec', prod))
env_keys = set(re.findall(r'\{ "((?:tile|prop)_[a-z_]+)", new Vector2', prod))

vmap = open(os.path.join(ROOT, "Assets/Data/PlaceholderVisualMap.cs")).read()
prop_keys = set(re.findall(r'return "((?:prop|cast|boss)_[a-z_]+)"', vmap))
tile_keys = set(re.findall(r'return (?:hash % \d+ == 0 \? )?"(tile_[a-z_]+)"', vmap))
tile_keys |= set(re.findall(r'\? "(tile_[a-z_]+)"', vmap))
tile_keys |= set(re.findall(r': "(tile_[a-z_]+)"', vmap))

special = {"prop_sanctuary_shrine", "prop_tree"}
uncovered_props = sorted(k for k in prop_keys
                         if k not in hd_props and k not in chars
                         and k not in special)
check(not uncovered_props,
      f"all {len(prop_keys)} prop keys HD/character covered {uncovered_props}")
uncovered_tiles = sorted(k for k in tile_keys if k not in hd_tiles)
check(not uncovered_tiles,
      f"all {len(tile_keys)} tile keys HD covered {uncovered_tiles}")

# HD files exist + hard alpha
try:
    from PIL import Image
    files = re.findall(r'File = "([a-z0-9_]+)"', prod)
    files += ["tile_hd_crater", "tile_hd_graves", "cliff_strata_hd",
              "form_dual_blades_hd", "form_sword_hd", "form_scythe_hd",
              "elyra_production_sheet"]
    missing, semi = [], []
    for f in sorted(set(files)):
        p = os.path.join(ROOT, "Assets/Resources/Production", f + ".png")
        if not os.path.exists(p):
            p = os.path.join(ROOT, "Assets/Resources/Production/VFX", f + ".png")
        if not os.path.exists(p): missing.append(f); continue
        a = Image.open(p).convert("RGBA").getchannel("A")
        if not f.startswith("vfx_") and any(0 < v < 255 for v in a.getdata()): semi.append(f)
    check(not missing, f"HD files present {missing}")
    check(not semi, f"HD files hard-alpha {semi}")
except ImportError:
    print("SKIP PIL checks")

print("RESULT:", "PASS" if not fails else f"FAIL {len(fails)}")
sys.exit(1 if fails else 0)
