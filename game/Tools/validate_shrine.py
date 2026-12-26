#!/usr/bin/env python3
"""Shrine v3 QC-fix validator (QC-SHRINE.md items 1-5).
Checks installed Production + Resources copies: byte-identical sync,
192x256, zero purple, no semi-alpha, colour budget, rim colour present,
states + 3-frame flicker distinct with idle<lit flame px, footprint
2.4x1.6 in metadata + SPEC E-04 + authored Gate1A/WestMap props."""
import hashlib, json, os, sys
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
INST = os.path.join(ROOT, "Assets/Presentation/Production/SanctuaryShrine")
RES = os.path.join(ROOT, "Assets/Resources/Production")
SPEC = os.path.expanduser(
    "~/workspace/ruinlight-design/chapter1-assets/SPEC.md")
FILES = ["sanctuary_shrine_v3.png"] + [
    f"sanctuary_shrine_v3_{s}_f{f}.png"
    for s in ("idle", "resonance", "secured") for f in (1, 2, 3)
    if not (s == "idle" and f == 2)]  # idle f2 = canonical file
RIM = (82, 96, 140)
fails = []
def check(cond, msg):
    print(("PASS " if cond else "FAIL ") + msg)
    if not cond: fails.append(msg)

def digest(p): return hashlib.md5(open(p, "rb").read()).hexdigest()
def stats(p):
    img = Image.open(p).convert("RGBA")
    cols, semi, purple, flame, rim = set(), 0, 0, 0, 0
    for r, g, b, a in img.getdata():
        if a == 0: continue
        semi += a != 255; cols.add((r, g, b))
        if b > r > g and r - g > 18 and b - g > 35: purple += 1
        if (r, g, b) in ((255, 200, 77), (240, 138, 36)): flame += 1
        if (r, g, b) == RIM: rim += 1
    return img.size, len(cols), semi, purple, flame, rim

flames, digests = {}, {}
for fn in FILES:
    a, b = os.path.join(INST, fn), os.path.join(RES, fn)
    check(os.path.exists(a) and os.path.exists(b), f"{fn} installed both")
    if not (os.path.exists(a) and os.path.exists(b)): continue
    check(digest(a) == digest(b), f"{fn} Production==Resources bytes")
    check(os.path.exists(a + ".meta") and os.path.exists(b + ".meta"),
          f"{fn} .meta both")
    size, ncol, semi, purple, flame, rim = stats(a)
    flames[fn], digests[fn] = flame, digest(a)
    check(size == (192, 256), f"{fn} 192x256 ({size})")
    check(purple == 0, f"{fn} purple px = 0 ({purple})")
    check(semi == 0 and ncol <= 64, f"{fn} semi={semi} colours={ncol}<=64")
    check(rim > 100, f"{fn} rim value-step px = {rim} > 100")
check(len(set(digests.values())) == len(FILES),
      "all state/flicker frames distinct")
check(flames["sanctuary_shrine_v3.png"] <
      flames["sanctuary_shrine_v3_resonance_f2.png"],
      "idle flame px < resonance (candle-count read)")

meta = json.load(open(os.path.join(INST, "sanctuary_shrine_v3.json")))
check(meta["footprint_units"] == [2.4, 1.6] and meta["purple_px"] == 0
      and meta["ppu"] == 48, "metadata footprint 2.4x1.6, purple 0, PPU48")
if os.path.exists(SPEC):
    spec = open(SPEC).read()
    check("Blocking footprint 2.4×1.6 u on record" in spec,
          "SPEC E-04 footprint 2.4x1.6 on record")
for src, needle in (("Assets/Data/Gate1ALevel.cs", '"shrine", 17f, 14f, 2.4f, 1.6f'),
                    ("Assets/Data/WestMapLevel.cs", '"shrine_banner_road", 35.5f, -7f, 2.4f, 1.6f')):
    check(needle in open(os.path.join(ROOT, src)).read(),
          f"authored prop 2.4x1.6 in {src}")
print("SHRINE VALIDATOR:", "FAIL " + str(fails) if fails else "ALL PASS")
sys.exit(1 if fails else 0)
