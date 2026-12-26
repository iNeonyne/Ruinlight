#!/usr/bin/env python3
"""Wall/fence variation set (Neonyne 2026-12-26: "They repeat too much").

Derives 4 extra variants per family from the existing HD segment
sprites (same art family/palette, hard alpha, same canvas/pivot) so a
long run no longer stamps the identical ivy/broken-top motif every
half module:

  marble v2 clean      ivy/grass removed, patched stone, hair cracks
  marble v3 mossy      darker ivy, moss at base/top, top notch cut
  marble v4 repaired   ivy removed, top rebuilt, paler, seam shifted
  marble v5 weathered  grey tint, top ivy only, chunk missing low
  fence  v2 clean      grass removed, lighter wood
  fence  v3 mossy      dark wood, vines on rails, moss at post feet
  fence  v4 broken     middle post top notched, cracked dark rail
  fence  v5 weathered  pale desaturated wood, knots/nails, no grass

_ne variants are exact mirrors (matching the existing _ne files).
Outputs to Resources/Production/Props (runtime; registered
in Tools/asset_naming_manifest.json), cloned .meta (fresh GUID).
Deterministic: seeded, re-running reproduces identical PNGs.
Candidate art until independent QC/playtest; not final.
"""
import os, random, re, uuid
from PIL import Image, ImageDraw

ROOT = os.path.join(os.path.dirname(__file__), "..")
RES = os.path.join(ROOT, "Assets/Resources/Production")
RES = os.path.join(RES, "Props")


def is_green(r, g, b):
    return g >= r - 6 and b < g - 22 and g > 28  # olive ivy/grass


def clean_green(im, keep_top_frac=0.0):
    """Remove ivy/grass: fringe growth (on the silhouette edge)
    becomes transparent; face growth is clone-stamped with stone/
    wood texture from elsewhere on the sprite, so no leaf-shaped
    ghost remains."""
    im = im.copy()
    px = im.load()
    w, h = im.size
    src = im.copy().load()
    # dilated mask: ivy outline pixels are near-black, not green;
    # without dilation they survive as a leaf-shaped ghost outline
    green = [[src[x, y][3] and is_green(*src[x, y][:3])
              for x in range(w)] for y in range(h)]
    mask = [[False] * w for _ in range(h)]
    for y in range(h):
        for x in range(w):
            if green[y][x]:
                for dy in range(-2, 3):
                    for dx in range(-2, 3):
                        if 0 <= x + dx < w and 0 <= y + dy < h:
                            mask[y + dy][x + dx] = True
    for y in range(h):
        if y < h * keep_top_frac:
            continue
        for x in range(w):
            r, g, b, a = src[x, y]
            if a == 0 or not mask[y][x]:
                continue
            if not green[y][x] and (r + g + b) / 3 > 110:
                continue  # bright stone beside ivy stays
            transparent_near = 0
            for dy in range(-3, 4):
                for dx in range(-3, 4):
                    nx, ny = x + dx, y + dy
                    if not (0 <= nx < w and 0 <= ny < h) \
                            or src[nx, ny][3] == 0:
                        transparent_near += 1
            if transparent_near >= 10 or y > h * 0.93:
                px[x, y] = (0, 0, 0, 0)
                continue
            fill = None
            for dx, dy in ((96, 54), (-96, -40), (124, 18),
                           (-124, 34), (58, 96), (-58, -84),
                           (46, 0), (-46, 0)):
                nx, ny = x + dx, y + dy
                if 0 <= nx < w and 0 <= ny < h:
                    nr, ng, nb, na = src[nx, ny]
                    if na and not is_green(nr, ng, nb):
                        fill = (nr, ng, nb, 255)
                        break
            px[x, y] = fill or (196, 190, 178, 255)
    return im


def tint(im, fr, fg, fb, only_opaque=True):
    im = im.copy()
    px = im.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a == 0 and only_opaque:
                continue
            px[x, y] = (min(255, int(r * fr)), min(255, int(g * fg)),
                        min(255, int(b * fb)), a)
    return im


def desat(im, amount, lift=0):
    im = im.copy()
    px = im.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            r, g, b, a = px[x, y]
            if a == 0:
                continue
            m = (r + g + b) / 3.0
            px[x, y] = tuple(
                max(0, min(255, int(c + (m - c) * amount) + lift))
                for c in (r, g, b)) + (a,)
    return im


def cracks(im, seed, count, colour=(112, 102, 96, 255)):
    im = im.copy()
    d = ImageDraw.Draw(im)
    rng = random.Random(seed)
    w, h = im.size
    px = im.load()
    for _ in range(count):
        x = rng.randint(int(w * 0.15), int(w * 0.85))
        y = rng.randint(int(h * 0.25), int(h * 0.7))
        if px[x, y][3] == 0:
            continue
        pts = [(x, y)]
        for _ in range(rng.randint(3, 6)):
            x += rng.randint(-9, 9)
            y += rng.randint(7, 16)
            pts.append((x, y))
        d.line(pts, fill=colour, width=1)
    # restore alpha where a crack crossed transparent pixels
    base = None
    return im


def restore_alpha(im, base):
    im = im.copy()
    px, bp = im.load(), base.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            if bp[x, y][3] == 0:
                px[x, y] = (0, 0, 0, 0)
    return im


def moss(im, seed, count, y_lo, y_hi):
    im = im.copy()
    d = ImageDraw.Draw(im)
    rng = random.Random(seed)
    w, h = im.size
    px = im.load()
    for _ in range(count):
        x = rng.randint(int(w * 0.08), int(w * 0.92))
        y = rng.randint(int(h * y_lo), int(h * y_hi))
        if px[x, y][3] == 0:
            continue
        for _ in range(9):
            dx, dy = rng.randint(-9, 9), rng.randint(-4, 4)
            if 0 <= x+dx < w and 0 <= y+dy < h and px[x+dx, y+dy][3]:
                c = rng.choice([(74, 96, 52, 255), (92, 112, 60, 255),
                                (60, 82, 46, 255), (104, 118, 66, 255)])
                d.ellipse([x+dx-2, y+dy-1, x+dx+2, y+dy+1], fill=c)
    return im


def cut(im, polygon):
    im = im.copy()
    d = ImageDraw.Draw(im)
    d.polygon(polygon, fill=(0, 0, 0, 0))
    return im


def marble_variants(base):
    w, h = base.size
    v2 = clean_green(base)
    v2 = restore_alpha(cracks(v2, 21, 3), base)
    v2 = tint(v2, 1.0, 0.99, 0.96)
    # patched-stone rectangles (slightly darker blocks)
    d = ImageDraw.Draw(v2)
    for box in [(int(w*.34), int(h*.52), int(w*.58), int(h*.68)),
                (int(w*.62), int(h*.70), int(w*.84), int(h*.84))]:
        patch = v2.crop(box)
        patch = tint(patch, 0.90, 0.89, 0.86)
        v2.paste(patch, box[:2])
    v2 = restore_alpha(v2, base)

    v3 = tint(base, 0.94, 0.99, 0.92)
    v3 = moss(v3, 33, 26, 0.72, 0.97)
    v3 = moss(v3, 34, 10, 0.06, 0.30)
    v3 = restore_alpha(cracks(v3, 35, 4), base)
    # notch out of the top profile (new silhouette)
    v3 = cut(v3, [(int(w*.52), 0), (int(w*.70), 0),
                  (int(w*.66), int(h*.34)), (int(w*.46), int(h*.26))])

    v4 = clean_green(base)
    v4 = tint(v4, 1.04, 1.03, 1.0)
    d = ImageDraw.Draw(v4)
    # shifted block seams so the joint rhythm differs from v1/v2
    for x0, y0, x1, y1 in [(int(w*.44), int(h*.44), int(w*.44), int(h*.72)),
                           (int(w*.70), int(h*.58), int(w*.70), int(h*.86)),
                           (int(w*.20), int(h*.72), int(w*.20), int(h*.94))]:
        d.line([(x0, y0), (x1, y1)], fill=(150, 142, 134, 255), width=2)
    v4 = restore_alpha(v4, base)
    # lower, flatter top step (different silhouette, still connected)
    v4 = cut(v4, [(int(w*.78), 0), (w, 0), (w, int(h*.30)),
                  (int(w*.86), int(h*.26)), (int(w*.78), int(h*.18))])

    v5 = clean_green(base, keep_top_frac=0.22)
    v5 = desat(v5, 0.35, lift=-8)
    v5 = restore_alpha(cracks(v5, 55, 5), base)
    v5 = moss(v5, 56, 12, 0.80, 0.97)
    # missing chunk low on the face
    v5 = cut(v5, [(0, 0), (int(w*.30), 0), (int(w*.24), int(h*.10)),
                  (0, int(h*.14))])
    return {2: v2, 3: v3, 4: v4, 5: v5}


def fence_variants(base):
    w, h = base.size
    v2 = clean_green(base)
    v2 = restore_alpha(v2, base)
    v2 = tint(v2, 1.08, 1.04, 0.98)

    v3 = tint(base, 0.88, 0.94, 0.84)
    v3 = moss(v3, 63, 30, 0.30, 0.95)
    v3 = restore_alpha(v3, base)

    v4 = tint(base, 0.95, 0.92, 0.88)
    # notch the middle post top + crack down it
    v4 = cut(v4, [(int(w*.43), 0), (int(w*.59), 0),
                  (int(w*.55), int(h*.22)), (int(w*.45), int(h*.17))])
    v4 = restore_alpha(cracks(v4, 74, 6, colour=(52, 34, 20, 255)), v4)
    # dark patched rail section
    d = ImageDraw.Draw(v4)
    box = (int(w*.58), int(h*.42), int(w*.80), int(h*.56))
    patch = tint(v4.crop(box), 0.72, 0.70, 0.68)
    v4.paste(patch, box[:2])
    v4 = restore_alpha(v4, base)

    v5 = clean_green(base)
    v5 = restore_alpha(v5, base)
    v5 = desat(v5, 0.45, lift=14)
    d = ImageDraw.Draw(v5)
    rng = random.Random(85)
    px = v5.load()
    for _ in range(14):  # knots / nails
        x = rng.randint(int(w*.1), int(w*.9))
        y = rng.randint(int(h*.25), int(h*.8))
        if px[x, y][3]:
            d.ellipse([x-3, y-3, x+3, y+3], fill=(70, 48, 30, 255))
    v5 = restore_alpha(v5, base)
    return {2: v2, 3: v3, 4: v4, 5: v5}


def save_with_meta(im, stem, base_stem):
    for folder in (RES,):  # no mirror copy: duplicate basenames fail naming gate
        os.makedirs(folder, exist_ok=True)
        path = os.path.join(folder, stem + ".png")
        im.save(path)
        meta = path + ".meta"
        if not os.path.exists(meta):
            src = open(os.path.join(ROOT, "Assets/Resources/Production",
                                    base_stem + ".png.meta")).read()
            src = re.sub(r"guid: [0-9a-f]{32}",
                         "guid: " + uuid.uuid4().hex, src, count=1)
            src = src.replace("navy_banner_hd_0", stem + "_0")
            open(meta, "w").write(src)
    print("wrote", stem, im.size)


def main():
    for stem, prop, maker in (("marble_wall_hd", "PROP_MarbleWall",
                               marble_variants),
                              ("wood_fence_hd", "PROP_WoodFence",
                               fence_variants)):
        base = Image.open(os.path.join(
            ROOT, "Assets/Resources/Production", stem + ".png")
        ).convert("RGBA")
        for n, im in sorted(maker(base).items()):
            # hard alpha only (resized donor patch can soften edges)
            px = im.load()
            for y in range(im.height):
                for x in range(im.width):
                    r, g, b, a = px[x, y]
                    px[x, y] = (r, g, b, 255) if a >= 128 else (0, 0, 0, 0)
            assert im.size == base.size
            alpha = im.getchannel("A")
            assert not any(0 < v < 255 for v in alpha.getdata()), stem
            save_with_meta(im, f"{prop}V{n}", stem)
            save_with_meta(im.transpose(Image.FLIP_LEFT_RIGHT),
                           f"{prop}V{n}_NE", stem)


if __name__ == "__main__":
    main()
