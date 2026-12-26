#!/usr/bin/env python3
"""Validate the current HD sanctuary shrine contract.

The v3 192x256 animated set is historical/replaced. Runtime loads the
354x512 HD sprite at 128 PPU plus idle/resonance/secured state variants
(final-candidates, same canvas/pivot/PPU); candle flicker is a
scale/alpha pulse in ShrineStateView, not per-frame files.
"""
from __future__ import annotations

import hashlib
import json
import os
import re
import sys

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
INST = os.path.join(ROOT, "Assets/Presentation/Production/SanctuaryShrine")
RES = os.path.join(ROOT, "Assets/Resources/Production")
SPEC = next((c for c in (
    os.path.join(ROOT, "..", "docs", "chapter1-assets", "SPEC.md"),
    os.path.expanduser("~/workspace/ruinlight-design/chapter1-assets/SPEC.md"),
) if os.path.isfile(c)), os.path.join(ROOT, "..", "docs", "chapter1-assets", "SPEC.md"))
MANIFEST = os.path.join(INST, "sanctuary_shrine.json")
PRODUCTION_CODE = os.path.join(ROOT, "Assets/Gameplay/ProductionArt.cs")
STATE_CODE = os.path.join(ROOT, "Assets/Gameplay/ShrineStateView.cs")

SOURCE_PNG = os.path.join(INST, "sanctuary_shrine_hd.png")
RESOURCE_PNG = os.path.join(RES, "sanctuary_shrine_hd.png")
SOURCE_META = SOURCE_PNG + ".meta"
RESOURCE_META = RESOURCE_PNG + ".meta"

fails = []


def check(condition: bool, message: str) -> None:
    print(("PASS " if condition else "FAIL ") + message)
    if not condition:
        fails.append(message)


def digest(path: str) -> str:
    with open(path, "rb") as stream:
        return hashlib.sha256(stream.read()).hexdigest()


def read(path: str) -> str:
    with open(path, encoding="utf-8") as stream:
        return stream.read()


def meta_check(path: str, label: str) -> None:
    if not os.path.isfile(path):
        check(False, f"{label} importer metadata exists")
        return
    content = read(path)
    checks = (
        (r"spritePixelsToUnits:\s*128\b", "PPU 128"),
        (r"filterMode:\s*0\b", "point filtering"),
        (r"spriteMode:\s*1\b", "single sprite"),
        (r"textureType:\s*8\b", "Sprite texture type"),
        (r"spritePivot:\s*\{x:\s*0\.5,\s*y:\s*0\.02\}", "foot pivot 0.5/0.02"),
        (r"alphaIsTransparency:\s*1\b", "alpha transparency"),
    )
    for pattern, description in checks:
        check(re.search(pattern, content) is not None,
              f"{label} {description}")
    compression = re.findall(r"textureCompression:\s*(\d+)", content)
    check(bool(compression) and all(value == "0" for value in compression),
          f"{label} uncompressed on every declared platform")


_paths = [(SOURCE_PNG, "Production HD PNG"),
          (RESOURCE_PNG, "Resources HD PNG")]
for _state in ("idle", "resonance", "secured"):
    _paths.append((os.path.join(INST, f"sanctuary_shrine_hd_{_state}.png"),
                   f"Production HD {_state} PNG"))
    _paths.append((os.path.join(RES, f"sanctuary_shrine_hd_{_state}.png"),
                   f"Resources HD {_state} PNG"))
for path, label in _paths:
    check(os.path.isfile(path), f"{label} exists")
    if os.path.isfile(path):
        try:
            with Image.open(path) as image:
                check(image.size == (354, 512),
                      f"{label} dimensions 354x512 ({image.size})")
                check(image.format == "PNG", f"{label} is PNG")
        except Exception as exc:
            check(False, f"{label} decodes ({exc})")

for _name in ("sanctuary_shrine_hd.png", "sanctuary_shrine_hd_idle.png",
              "sanctuary_shrine_hd_resonance.png",
              "sanctuary_shrine_hd_secured.png"):
    _a, _b = os.path.join(INST, _name), os.path.join(RES, _name)
    if os.path.isfile(_a) and os.path.isfile(_b):
        check(digest(_a) == digest(_b),
              f"{_name} Production==Resources byte-identical")

meta_check(SOURCE_META, "Production")
meta_check(RESOURCE_META, "Resources")
for _state in ("idle", "resonance", "secured"):
    meta_check(os.path.join(INST, f"sanctuary_shrine_hd_{_state}.png.meta"),
               f"Production {_state}")
    meta_check(os.path.join(RES, f"sanctuary_shrine_hd_{_state}.png.meta"),
               f"Resources {_state}")

if os.path.isfile(MANIFEST):
    manifest = json.loads(read(MANIFEST))
    check(manifest.get("asset_file") == "sanctuary_shrine_hd.png",
          "manifest points to the HD runtime asset")
    check(manifest.get("cell") == [354, 512],
          "manifest dimensions are 354x512")
    check(manifest.get("ppu") == 128,
          "manifest PPU is 128")
    check(manifest.get("pivot") == [0.5, 0.02],
          "manifest foot pivot is 0.5/0.02")
    check(manifest.get("footprint_units") == [2.4, 1.6],
          "manifest footprint is 2.4x1.6 units")
    check(manifest.get("state_visuals") == "hd_state_variants_candidate",
          "manifest marks state variants as final-candidates")
else:
    check(False, "HD shrine manifest exists")

if os.path.isfile(PRODUCTION_CODE):
    code = read(PRODUCTION_CODE)
    compact = "".join(code.split())
    check('Resources.Load<Texture2D>("Production/sanctuary_shrine_hd")'
          in compact, "runtime loads the HD shrine resource")
    check("SanctuaryShrine(string state, int frame)" in code,
          "runtime loads HD state variants via state/frame overload")
    check('"Production/sanctuary_shrine_hd_" + state' in code,
          "state loader reads sanctuary_shrine_hd_{state} resources")
    check("[FINAL]" not in code,
          "ProductionArt has no stale [FINAL] label")
else:
    check(False, "ProductionArt.cs exists")

if os.path.isfile(STATE_CODE):
    code = read(STATE_CODE)
    check("ProductionArt.SanctuaryShrine(_state, frame)" in code,
          "shrine view applies the HD state-variant sprite")
    check("private void Update()" in code and "pulse" in code,
          "shrine view flicker is a scale/alpha pulse")
    check("[FINAL]" not in code and "[CANDIDATE]" in code,
          "shrine view log label is [CANDIDATE], not [FINAL]")
    check('state != "idle"' in code and 'state != "resonance"' in code
          and 'state != "secured"' in code,
          "idle/resonance/secured gameplay states remain accepted")
else:
    check(False, "ShrineStateView.cs exists")

if os.path.isfile(SPEC):
    spec = read(SPEC)
    row = next((line for line in spec.splitlines()
                if "**E-04 Sanctuary shrine" in line), "")
    check("354×512" in row and "128 PPU" in row,
          "SPEC E-04 records HD dimensions and PPU")
    check("state-specific HD visuals delivered as final-candidates" in row,
          "SPEC E-04 states HD state variants delivered as candidates")
else:
    check(False, "repository SPEC E-04 exists")

print("SHRINE VALIDATOR:", "FAIL " + str(fails) if fails else "ALL PASS")
sys.exit(1 if fails else 0)
