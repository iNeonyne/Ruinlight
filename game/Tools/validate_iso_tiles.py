#!/usr/bin/env python3
"""Validate true-2:1 isometric ground tiles + transition inventory.

Bible-gap ticket 1/5 (2026-12-26). Spec authority:
Assets/Core/Terrain/IsoTileSpec.cs + Docs/ISO-TILE-SYSTEM.md.
One ground cell = 1x1 ground units = a 2.0x1.0 world-unit diamond:
96x48 px at PPU 48, or 256x128 px at HD PPU 128, centre pivot.
The pasted-bible 64x32 diamond is the same 2:1 ratio at an
undeclared PPU 32; it is reference-only and must NOT appear as an
authored size (doc 04 section 6 forbids a third density tier).

Hard checks (exit 1): size/tier/PPU/pivot/filter/compression/
mipmap/binary-alpha for every Production tile_*.png.
Gap report (exit 0, or 1 with --strict): lattice coverage gaps,
alpha-mask deviation from the exact diamond, mask inconsistency
inside a family, and the missing directional edge/corner
transition inventory. Gaps are measured, never hidden: the
current set has fringe-ring transition tiles only (foreign
material on all four edges), zero directional edges/corners.
"""
from __future__ import annotations

import hashlib
import pathlib
import re
import sys

from PIL import Image

ROOT = pathlib.Path(__file__).resolve().parent.parent
ENV = ROOT / "Assets" / "Presentation" / "Production" / "Environment"

# (width, height) -> declared PPU tier. Anything else is a defect,
# including 64x32 (reference ratio at undeclared PPU 32).
TIERS = {(96, 48): 48, (256, 128): 128}

# Directional transition pieces the logic in TerrainTransition.cs
# can request. Presence is checked by filename suffix; the current
# fringe tiles (tile_hd_transition_*) match none of these.
DIRECTIONAL_SUFFIXES = (
    "_edge_n", "_edge_e", "_edge_s", "_edge_w",
    "_convex_ne", "_convex_nw", "_convex_se", "_convex_sw",
    "_concave_ne", "_concave_nw", "_concave_se", "_concave_sw",
    "_opposite_ns", "_opposite_ew", "_peninsula", "_island",
)


def meta_value(meta: str, key: str):
    m = re.search(rf"^\s*{re.escape(key)}:\s*(.+)$", meta, re.M)
    return m.group(1).strip() if m else None


def lattice_coverage(alpha: Image.Image) -> tuple[int, int, int]:
    """Composite the tile on the iso lattice (centres step
    (+-w/2, h/2) px per ground cell) and count interior gap /
    overlap pixels. Exact 2:1 diamonds tile with 0 gaps; inset
    masks leave seams, overhang (grass blades) overlaps."""
    w, h = alpha.size
    px = alpha.load()
    W, H = w * 3, h * 3
    count = [[0] * W for _ in range(H)]
    for gx in range(-2, 3):
        for gy in range(-2, 3):
            cx = int((gx - gy) * w / 2) + W // 2
            cy = int(-(gx + gy) * h / 2) + H // 2
            for y in range(h):
                Y = cy - h // 2 + y
                if not 0 <= Y < H:
                    continue
                row = count[Y]
                for x in range(w):
                    if px[x, y] > 0:
                        X = cx - w // 2 + x
                        if 0 <= X < W:
                            row[X] += 1
    gaps = overlaps = total = 0
    for Y in range(h, H - h):
        for X in range(w, W - w):
            total += 1
            if count[Y][X] == 0:
                gaps += 1
            elif count[Y][X] > 1:
                overlaps += 1
    return gaps, overlaps, total


def diamond_deviation(alpha: Image.Image) -> int:
    """Pixels where alpha disagrees with the exact 2:1 diamond
    mask |x-cx|/(w/2) + |y-cy|/(h/2) <= 1 (pixel centres)."""
    w, h = alpha.size
    px = alpha.load()
    mism = 0
    for y in range(h):
        for x in range(w):
            inside = (abs(x + 0.5 - w / 2) / (w / 2)
                      + abs(y + 0.5 - h / 2) / (h / 2) <= 1.0)
            if inside != (px[x, y] > 0):
                mism += 1
    return mism


def main(argv=None) -> int:
    argv = list(sys.argv[1:] if argv is None else argv)
    strict = "--strict" in argv
    failures: list[str] = []
    gaps: list[str] = []

    tiles = sorted(ENV.glob("tile_*.png"))
    if not tiles:
        print("FAIL: no Production tile_*.png found")
        return 1

    masks: dict[tuple, list[str]] = {}
    representatives: dict[tuple, pathlib.Path] = {}
    directional = []
    fringe = []

    for path in tiles:
        name = path.name
        im = Image.open(path).convert("RGBA")
        w, h = im.size
        if (w, h) not in TIERS:
            failures.append(
                f"{name}: size {w}x{h} is not a locked tier size "
                f"(96x48@48 or 256x128@128; 64x32 is reference-only)")
            continue
        if w != 2 * h:
            failures.append(f"{name}: ratio is not true 2:1")
        meta_path = path.with_suffix(".png.meta")
        if not meta_path.exists():
            failures.append(f"{name}: missing .meta")
            continue
        meta = meta_path.read_text()
        ppu = meta_value(meta, "spritePixelsToUnits")
        if ppu != str(TIERS[(w, h)]):
            failures.append(
                f"{name}: meta PPU {ppu} != tier PPU {TIERS[(w, h)]} "
                f"for {w}x{h} (world size would not be 2x1 u)")
        pivot = meta_value(meta, "spritePivot")
        if pivot != "{x: 0.5, y: 0.5}":
            failures.append(f"{name}: pivot {pivot} != centre (0.5, 0.5)")
        if meta_value(meta, "filterMode") != "0":
            failures.append(f"{name}: filterMode is not Point (0)")
        if meta_value(meta, "enableMipMap") != "0":
            failures.append(f"{name}: mipmaps enabled")
        # Default platform block carries the compression setting.
        if not re.search(r"textureCompression:\s*0\b", meta):
            failures.append(f"{name}: texture compression not None")
        alpha = im.getchannel("A")
        semi = sum(1 for v in alpha.getdata() if 0 < v < 255)
        if semi:
            failures.append(f"{name}: {semi} semi-transparent px "
                            f"(binary alpha required)")
        mask = bytes(1 if v > 0 else 0 for v in alpha.getdata())
        key = (im.size, hashlib.md5(mask).hexdigest()[:8])
        masks.setdefault(key, []).append(name)
        representatives.setdefault(key, path)
        stem = path.stem
        if any(stem.endswith(s) for s in DIRECTIONAL_SUFFIXES):
            directional.append(name)
        if "transition" in stem or stem.endswith("_edge"):
            fringe.append(name)

    # Coverage + diamond deviation once per distinct alpha mask.
    for (size, mask_id), names in sorted(masks.items()):
        rep = representatives[(size, mask_id)]
        alpha = Image.open(rep).convert("RGBA").getchannel("A")
        gaps_px, overlaps, total = lattice_coverage(alpha)
        deviation = diamond_deviation(alpha)
        print(f"mask {mask_id} {size[0]}x{size[1]} x{len(names)} "
              f"(e.g. {names[0]}): lattice gaps {gaps_px}/{total} px, "
              f"overlaps {overlaps} px, diamond deviation {deviation} px")
        if gaps_px:
            gaps.append(
                f"{names[0]} family ({len(names)} tiles): inset alpha "
                f"mask leaves {gaps_px} gap px per {total} interior px "
                f"on the iso lattice (seams show through)")
        if deviation > size[0] * size[1] // 50:  # >2% of sprite
            gaps.append(
                f"{names[0]} family: alpha deviates from exact 2:1 "
                f"diamond by {deviation} px (>2% of sprite)")

    hd_masks = [k for k in masks if k[0] == (256, 128)]
    if len(hd_masks) > 1:
        gaps.append(
            f"HD tiles use {len(hd_masks)} distinct alpha masks "
            f"(grass/transition overhang vs full diamond); family "
            f"geometry is not one shared diamond")

    print(f"tiles checked: {len(tiles)} "
          f"({sum(1 for t in tiles if Image.open(t).size == (96, 48))} "
          f"at 96x48@48, "
          f"{sum(1 for t in tiles if Image.open(t).size == (256, 128))} "
          f"at 256x128@128)")
    print(f"fringe-ring transition tiles: {sorted(fringe)}")
    print(f"directional edge/corner pieces: {sorted(directional)}")
    if not directional:
        gaps.append(
            "no directional edge/convex/concave/opposite/peninsula/"
            "island transition pieces exist; TerrainTransition logic "
            "needs 20 authored pieces per ordered material pair "
            "(47 blob under flips) or 8 for the simplified kind set "
            "- see Docs/ISO-TILE-SYSTEM.md")

    for f in failures:
        print(f"FAIL: {f}")
    for g in gaps:
        print(f"GAP: {g}")
    ok = not failures and (not strict or not gaps)
    print(f"RESULT: {'PASS' if ok else 'FAIL'} "
          f"({len(failures)} hard failures, {len(gaps)} gaps"
          f"{', strict' if strict else ''})")
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
