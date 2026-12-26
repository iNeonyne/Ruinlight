#!/usr/bin/env python3
"""Render a top-down West-region greybox map preview (PIL only).

Parses one-line authoring calls if present:
  Zone(level, "id", x, y, w, h, intensity, "beat", "flag")     (Gate1ALevel/WestMapLevel)
  Prop(level, "id", x, y, w, h, band, blocking, tall, height, "kind")
  Poi(level, "id", "name", "kind", x, y, "zone")               (WestMapLevel)

If Assets/Data/WestMapLevel.cs is absent, falls back to the SCHEMATIC
zone/POI layout defined below (from the ticket-C brief) and labels the
image SCHEMATIC. Gate1ALevel.cs zones/props are real authored data and
are drawn either way. This is a planning diagram, never production art
and never a Unity screenshot.

Output: ~/workspace/your_files/west-map/west-map-greybox-preview.png
"""
import math
import os
import re
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.expanduser("~/workspace/Eclipsia")
WEST_CS = os.path.join(ROOT, "Assets/Data/WestMapLevel.cs")
GATE_CS = os.path.join(ROOT, "Assets/Data/Gate1ALevel.cs")
OUT = os.path.expanduser("~/workspace/your_files/west-map/west-map-greybox-preview.png")

BOUNDS = (-64.0, -64.0, 64.0, 64.0)  # minx, miny, maxx, maxy (128x128 u)
RUN_SPEED = 5.2  # u/s, ElyraMetrics.RunSpeed

ZONE_RE = re.compile(
    r'Zone\(\s*level\s*,\s*"([^"]+)"\s*,\s*([-\d.]+)f?\s*,\s*([-\d.]+)f?\s*,'
    r'\s*([-\d.]+)f?\s*,\s*([-\d.]+)f?\s*,\s*([-\d.]+)f?\s*,\s*"([^"]*)"')
PROP_RE = re.compile(
    r'Prop\(\s*level\s*,\s*"([^"]+)"\s*,\s*([-\d.]+)f?\s*,\s*([-\d.]+)f?\s*,'
    r'\s*([-\d.]+)f?\s*,\s*([-\d.]+)f?\s*,\s*(\d+)\s*,\s*(true|false)\s*,'
    r'\s*(true|false)\s*,\s*([-\d.]+)f?\s*,\s*"([^"]+)"')
POI_RE = re.compile(
    r'Poi\(\s*level\s*,\s*"([^"]+)"\s*,\s*"([^"]*)"\s*,\s*"([^"]*)"\s*,'
    r'\s*([-\d.]+)f?\s*,\s*([-\d.]+)f?\s*,\s*"([^"]*)"')

# --- Schematic fallback (ticket-C brief; coordinates pending authoring) ---
# zone id -> (x, y, w, h, intensity, beat)   x,y = min corner, world units
SCHEMATIC_ZONES = {
    "west_wilds":        (-64, -64, 42, 42, 0.30, "wilds"),
    "corruption_front":  (-64, -22, 22, 46, 0.75, "danger"),
    "graves":            (-46,  20, 26, 22, 0.35, "quiet"),
    "millow":            (-12, -56, 26, 20, 0.10, "settlement"),
    "banner_road":       ( 14, -26, 12, 34, 0.30, "route"),
    "briarford":         ( 24, -42, 24, 22, 0.05, "settlement"),
    "veywatch":          ( 34,   0, 20, 20, 0.20, "settlement"),
    "aldenmere_approach": (-18, 36, 34, 24, 0.65, "approach"),
}
# poi id -> (name, kind, x, y, zone)
SCHEMATIC_POIS = [
    ("west_spawn_crater", "Awakening crater (spawn)", "spawn", -3, -3, "crater"),
    ("west_sanctuary_01", "Sanctuary 01 (first)", "sanctuary", 18, 13, "sanctuary"),
    ("west_remnant_boss", "Remnant boss (Ch.1)", "boss", 0, 30, "clearing"),
    ("west_briarford", "Briarford - Sister Alba", "settlement", 34, -30, "briarford"),
    ("west_millow", "Millow - Tomas Reed", "settlement", 2, -44, "millow"),
    ("west_veywatch", "Veywatch Post - Capt. Vey", "settlement", 42, 10, "veywatch"),
    ("west_aldenmere_gate", "Aldenmere gate (Ch.2)", "gate", 0, 54, "aldenmere_approach"),
    ("west_gate_widow_arena", "Gate-Widow arena (Ch.2)", "boss", 8, 48, "aldenmere_approach"),
    ("west_sanctuary_02", "Sanctuary 02 (planned)", "sanctuary", 28, -22, "banner_road"),
    ("west_sanctuary_03", "Sanctuary 03 (planned)", "sanctuary", -10, 44, "aldenmere_approach"),
    ("west_graves_memorial", "Graves memorial", "landmark", -34, 30, "graves"),
    ("west_corruption_front", "Corruption front", "danger", -52, 0, "corruption_front"),
    ("west_wilds_ruin", "Wilds ruin (optional)", "secret", -40, -40, "west_wilds"),
    ("west_banner_road_mid", "Banner Road milestone", "landmark", 20, -10, "banner_road"),
]
# Schematic routes (world-unit polylines): sanctuary/village/boss/Aldenmere spine
SCHEMATIC_ROUTES = [
    ("Ch.1 spine", [(-3, -3), (10, 2), (15, 10), (18, 13), (6, 16), (1, 20), (0, 30)]),
    ("To Briarford", [(18, 13), (20, -2), (20, -14), (28, -22), (34, -30)]),
    ("Village loop", [(34, -30), (18, -38), (2, -44)]),
    ("To Veywatch", [(34, -30), (40, -12), (42, 10)]),
    ("Aldenmere approach (Ch.2)", [(0, 30), (0, 42), (0, 54)]),
    ("Graves / wilds (optional)", [(0, 30), (-18, 32), (-34, 30), (-46, 12), (-52, 0)]),
]

ZONE_FILL = {
    "crater": (196, 178, 150), "approach": (205, 190, 160),
    "sanctuary": (240, 220, 150), "causeway": (210, 198, 168),
    "clearing": (198, 168, 158), "banner_road": (222, 206, 170),
    "briarford": (168, 205, 160), "millow": (190, 215, 150),
    "veywatch": (170, 190, 215), "aldenmere_approach": (200, 195, 205),
    "graves": (180, 185, 175), "corruption_front": (165, 140, 190),
    "west_wilds": (175, 195, 165),
}
KIND_STYLE = {  # kind -> (marker colour, radius px, shape)
    "spawn": ((40, 40, 40), 7, "star"), "sanctuary": ((200, 150, 20), 8, "diamond"),
    "boss": ((180, 40, 40), 8, "x"), "settlement": ((30, 110, 60), 8, "square"),
    "gate": ((90, 60, 140), 8, "triangle"), "landmark": ((70, 70, 70), 5, "circle"),
    "danger": ((130, 60, 170), 7, "triangle"), "secret": ((120, 120, 120), 5, "circle"),
}
DEFAULT_FILL = (200, 200, 200)


def parse_cs(path):
    zones, props, pois = {}, [], []
    if not os.path.exists(path):
        return zones, props, pois
    text = open(path, encoding="utf-8", errors="replace").read()
    for m in ZONE_RE.finditer(text):
        zid, x, y, w, h, inten, beat = m.groups()
        zones[zid] = (float(x), float(y), float(w), float(h), float(inten), beat)
    for m in PROP_RE.finditer(text):
        pid, x, y, w, h, band, blocking, tall, height, kind = m.groups()
        props.append((pid, float(x), float(y), float(w), float(h), kind))
    for m in POI_RE.finditer(text):
        pid, name, kind, x, y, zone = m.groups()
        pois.append((pid, name, kind, float(x), float(y), zone))
    return zones, props, pois


def font(size, bold=False):
    name = "DejaVuSans-Bold.ttf" if bold else "DejaVuSans.ttf"
    for base in ("/usr/share/fonts/truetype/dejavu/", "/usr/share/fonts/truetype/liberation/"):
        p = os.path.join(base, name)
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


def main():
    west_zones, west_props, west_pois = parse_cs(WEST_CS)
    gate_zones, gate_props, _ = parse_cs(GATE_CS)
    schematic = not west_zones and not west_pois

    zones = dict(SCHEMATIC_ZONES if schematic else {})
    zones.update(gate_zones)          # real authored Gate 1A zones
    zones.update(west_zones)          # real authored West zones win
    pois = list(SCHEMATIC_POIS if schematic else west_pois)
    props = gate_props + west_props
    routes = SCHEMATIC_ROUTES  # route polylines are planning overlays either way

    # Canvas: title band + square map + right legend column
    W, H = 1920, 1280
    img = Image.new("RGB", (W, H), (245, 243, 238))
    d = ImageDraw.Draw(img)
    mx0, my0, msize = 92, 120, 1064
    scale = msize / (BOUNDS[2] - BOUNDS[0])

    def px(x, y):  # world -> image (y north up)
        return (mx0 + (x - BOUNDS[0]) * scale, my0 + (BOUNDS[3] - y) * scale)

    title = "West map greybox — PLACEHOLDER, not production art, not Unity screenshot"
    d.text((40, 28), title, font=font(34, bold=True), fill=(30, 30, 30))
    mode = ("SCHEMATIC fallback: WestMapLevel.cs not authored yet — zone/POI "
            "coordinates pending authoring, integrator reconciles. "
            "Gate 1A zones/props are real authored data."
            if schematic else
            "Authored data parsed from WestMapLevel.cs + Gate1ALevel.cs.")
    d.text((40, 74), mode, font=font(19), fill=(150, 40, 40) if schematic else (40, 90, 40))

    # Map background + zones (largest first so small zones stay visible)
    d.rectangle([mx0, my0, mx0 + msize, my0 + msize], fill=(232, 230, 222),
                outline=(60, 60, 60), width=3)
    for zid, (x, y, w, h, inten, beat) in sorted(zones.items(), key=lambda kv: -kv[1][2] * kv[1][3]):
        ax, ay = px(x, y + h)
        bx, by = px(x + w, y)
        d.rectangle([ax, ay, bx, by], fill=ZONE_FILL.get(zid, DEFAULT_FILL),
                    outline=(90, 90, 90), width=2)
    # Zone labels at the rect's NW corner (keeps centres free for POI labels)
    for zid, (x, y, w, h, inten, beat) in zones.items():
        if w * scale < 70 or h * scale < 30:
            continue
        cx, cy = px(x, y + h)
        label = f"{zid} {inten:.2f} {beat}" if w * scale > 200 else zid
        d.text((cx + 6, cy + 5), label, font=font(16, bold=True), fill=(45, 45, 45))

    # Gate 1A props (real authored footprints, drawn as grey blocks)
    for pid, x, y, w, h, kind in props:
        ax, ay = px(x, y + h)
        bx, by = px(x + w, y)
        col = (150, 60, 170) if kind == "pool" else (110, 110, 110)
        d.rectangle([ax, ay, max(bx, ax + 3), max(by, ay + 3)], fill=col)

    # 32u cell grid + axis labels
    for gx in range(int(BOUNDS[0]), int(BOUNDS[2]) + 1, 32):
        ax, _ = px(gx, 0)
        d.line([ax, my0, ax, my0 + msize], fill=(120, 140, 170), width=2)
        d.text((ax, my0 + msize + 8), f"x={gx}", font=font(16), fill=(70, 90, 120), anchor="ma")
    for gy in range(int(BOUNDS[1]), int(BOUNDS[3]) + 1, 32):
        _, ay = px(0, gy)
        d.line([mx0, ay, mx0 + msize, ay], fill=(120, 140, 170), width=2)
        d.text((mx0 - 8, ay), f"y={gy}", font=font(16), fill=(70, 90, 120), anchor="rm")
    for col in range(4):
        for row in range(4):
            cx, cy = px(BOUNDS[0] + col * 32 + 3, BOUNDS[1] + row * 32 + 29)
            d.text((cx, cy), f"C{col},{row}", font=font(15), fill=(70, 90, 120))

    # Routes
    for name, pts in routes:
        img_pts = [px(x, y) for x, y in pts]
        d.line(img_pts, fill=(160, 90, 30), width=5, joint="curve")
        for p in img_pts:
            d.ellipse([p[0] - 4, p[1] - 4, p[0] + 4, p[1] + 4], fill=(160, 90, 30))

    # POI markers + labels with simple collision nudge
    placed = []
    for pid, name, kind, x, y, zone in pois:
        cx, cy = px(x, y)
        col, r, shape = KIND_STYLE.get(kind, ((60, 60, 60), 6, "circle"))
        if shape == "square":
            d.rectangle([cx - r, cy - r, cx + r, cy + r], fill=col, outline=(255, 255, 255), width=2)
        elif shape == "diamond":
            d.polygon([(cx, cy - r - 2), (cx + r, cy), (cx, cy + r + 2), (cx - r, cy)],
                      fill=col, outline=(255, 255, 255))
        elif shape == "triangle":
            d.polygon([(cx, cy - r - 2), (cx + r, cy + r), (cx - r, cy + r)],
                      fill=col, outline=(255, 255, 255))
        elif shape == "x":
            d.line([cx - r, cy - r, cx + r, cy + r], fill=col, width=5)
            d.line([cx - r, cy + r, cx + r, cy - r], fill=col, width=5)
        elif shape == "star":
            for ang in range(0, 360, 72):
                ex = cx + (r + 3) * math.cos(math.radians(ang - 90))
                ey = cy + (r + 3) * math.sin(math.radians(ang - 90))
                d.line([cx, cy, ex, ey], fill=col, width=4)
            d.ellipse([cx - 4, cy - 4, cx + 4, cy + 4], fill=col)
        else:
            d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=col, outline=(255, 255, 255), width=2)
        # label: try right / below / above / left, first in-bounds + collision-free
        f = font(19, bold=True)
        tw = d.textlength(name, font=f)
        candidates = [(cx + 14, cy - 10), (cx + 14, cy + 14), (cx - tw / 2, cy + 16),
                      (cx - tw / 2, cy - 38), (cx - 14 - tw, cy - 10),
                      (cx + 14, cy - 34), (cx + 14, cy + 38)]
        lx, ly = candidates[0]
        for cand_x, cand_y in candidates:
            box = (cand_x, cand_y, cand_x + tw, cand_y + 22)
            in_bounds = (mx0 + 4 <= box[0] and box[2] <= mx0 + msize - 4
                         and my0 + 4 <= box[1] and box[3] <= my0 + msize - 4)
            free = not any(not (box[2] < b[0] or box[0] > b[2] or box[3] < b[1] or box[1] > b[3])
                           for b in placed)
            if in_bounds and free:
                lx, ly = cand_x, cand_y
                break
        placed.append((lx, ly, lx + tw, ly + 22))
        d.rectangle([lx - 3, ly - 2, lx + tw + 3, ly + 23], fill=(255, 255, 255, 210))
        d.text((lx, ly), name, font=f, fill=(25, 25, 25))

    # North arrow + scale bar (32u cell = 6.2 s at run 5.2 u/s)
    nx, ny = mx0 + msize - 46, my0 + 66
    d.polygon([(nx, ny - 40), (nx - 14, ny + 6), (nx + 14, ny + 6)], fill=(40, 40, 40))
    d.text((nx, ny + 12), "N", font=font(22, bold=True), fill=(40, 40, 40), anchor="ma")
    sx, sy = mx0 + 24, my0 + msize - 34
    d.rectangle([sx, sy, sx + 32 * scale, sy + 12], fill=(40, 40, 40))
    d.text((sx, sy - 26), f"32u cell = {32 / RUN_SPEED:.1f}s at run {RUN_SPEED} u/s",
           font=font(17, bold=True), fill=(40, 40, 40))

    # Legend column
    lx = mx0 + msize + 36
    ly = my0
    d.text((lx, ly), "Legend", font=font(26, bold=True), fill=(30, 30, 30)); ly += 44
    legend = [
        ("zone rect + intensity/beat", (200, 200, 200)),
        ("32u streaming cell grid", (120, 140, 170)),
        ("route (planning overlay)", (160, 90, 30)),
        ("settlement", (30, 110, 60)), ("sanctuary", (200, 150, 20)),
        ("boss", (180, 40, 40)), ("gate / danger", (90, 60, 140)),
        ("spawn", (40, 40, 40)), ("landmark / secret", (100, 100, 100)),
        ("Gate 1A prop footprint", (110, 110, 110)),
        ("corruption pool prop", (150, 60, 170)),
    ]
    for label, col in legend:
        d.rectangle([lx, ly + 3, lx + 26, ly + 21], fill=col, outline=(90, 90, 90))
        d.text((lx + 36, ly), label, font=font(19), fill=(35, 35, 35)); ly += 32
    ly += 14
    notes = [
        "Bounds -64..64 x -64..64 (128x128u).",
        "Crossing the whole map at run:",
        f"128u / {RUN_SPEED} = {128 / RUN_SPEED:.1f}s straight-line.",
        "Settlements ~9-16s apart (route est.):",
        "dense/small - see WEST-MAP.md",
        "open decision: final map size.",
        "",
        "Canon anchors: Aldenmere (ruined",
        "capital, approach only Ch.1;",
        "Gate-Widow = Ch.2 boss),",
        "Briarford (Sister Alba, first meal),",
        "Millow (Tomas Reed),",
        "Veywatch Post (Captain Vey),",
        "first sanctuary + remnant boss in",
        "Western Awakening Battlefield.",
        "",
        "Caps: <=4 settlements/region,",
        "3 sanctuaries/region,",
        "10 side quests total (2 West).",
        "",
        "Everything here is greybox/",
        "placeholder. No production art,",
        "no dialogue, no publish/APK.",
    ]
    for line in notes:
        d.text((lx, ly), line, font=font(18), fill=(55, 55, 55)); ly += 26

    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    img.save(OUT)
    print(f"wrote {OUT} {img.size[0]}x{img.size[1]} "
          f"mode={'SCHEMATIC' if schematic else 'AUTHORED'} "
          f"zones={len(zones)} pois={len(pois)} props={len(props)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
