#!/usr/bin/env python3
"""DEPRECATED legacy concept generator — DO NOT RUN for current Eclipsia art.
This generator draws the superseded A3 porcelain-mourner/twin-tail character.
It is retained for history only; the current approved character is Elyra production v3.
Crystal form placeholder design source: ~/workspace/ruinlight-design/crystal-forms/DESIGN.md
Weapons = separated floating white crystal shards; element colour is edge glow only.
"""
raise SystemExit('Deprecated: this generator embeds the superseded Elyra design. Use the approved production v3 sprite and a separately authored crystal-form placeholder instead.')

import math, os
from PIL import Image, ImageDraw, ImageFont

OUT = os.path.dirname(os.path.abspath(__file__))
FONT_B = "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"
FONT_R = "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"

OUTLINE = (24, 16, 38)
CRYSTAL = (248, 250, 255)
CRYSTAL_SHADE = (178, 192, 220)
CRYSTAL_MID = (216, 226, 244)
SILVER = (222, 228, 240)
SILVER_SHADE = (150, 162, 190)
PORCELAIN = (246, 238, 232)
DRESS = (22, 18, 30)
DRESS_SHADE = (48, 40, 64)
LINING = (122, 24, 34)          # dark red: dress lining ONLY, never crystal
GOLD_GLOW = (255, 214, 120)     # Radiance warm white-gold
EMBER_GLOW = (255, 122, 26)     # Ember orange
VOID_GLOW = (38, 34, 92)        # Void indigo-black (white rim drawn separately)
WHITE = (255, 255, 255)

def font(size, bold=True):
    return ImageFont.truetype(FONT_B if bold else FONT_R, size)

def pt(origin, angle_deg, dist, perp=0.0):
    a = math.radians(angle_deg)
    return (origin[0] + dist * math.cos(a) - perp * math.sin(a),
            origin[1] + dist * math.sin(a) + perp * math.cos(a))

def shard(d, base, angle, length, width, glow=None, glow_side=1, fill=CRYSTAL):
    """One separated crystal shard: elongated hexagon, facet line, optional edge glow."""
    w = width / 2
    pts = [pt(base, angle, 0, 0),
           pt(base, angle, length * 0.22, -w),
           pt(base, angle, length * 0.68, -w * 0.52),
           pt(base, angle, length, 0),
           pt(base, angle, length * 0.68, w * 0.52),
           pt(base, angle, length * 0.22, w)]
    # shaded half (one facet)
    d.polygon(pts, fill=fill, outline=OUTLINE, width=5)
    shade = [pts[0], pts[5], pts[4], pts[3]]
    d.polygon(shade, fill=CRYSTAL_SHADE if fill == CRYSTAL else CRYSTAL_MID)
    d.polygon(pts, outline=OUTLINE, width=5)
    d.line([pts[0], pts[3]], fill=(140, 156, 190), width=3)
    if glow is not None:
        s = glow_side
        edge = [pt(base, angle, length * 0.10, s * w * 0.95),
                pt(base, angle, length * 0.68, s * w * 0.52),
                pt(base, angle, length * 0.99, 0)]
        if glow == VOID_GLOW:  # white rim outside the indigo-black edge
            rim = [pt(base, angle, length * 0.10, s * (w * 0.95 + 7)),
                   pt(base, angle, length * 0.68, s * (w * 0.52 + 7)),
                   pt(base, angle, length * 1.0, s * 4)]
            d.line(rim, fill=WHITE, width=7, joint="curve")
        d.line(edge, fill=glow, width=9, joint="curve")


def blade_segment(d, base, angle, length, w0, w1, glow=None, glow_side=1, tip=False, fill=CRYSTAL):
    """One slice of a segmented blade: flat ends, clear gap to next slice."""
    if tip:
        pts = [pt(base, angle, 0, -w0/2), pt(base, angle, length*0.55, -w1/2),
               pt(base, angle, length, 0), pt(base, angle, length*0.55, w1/2),
               pt(base, angle, 0, w0/2)]
    else:
        pts = [pt(base, angle, 0, -w0/2), pt(base, angle, length, -w1/2),
               pt(base, angle, length, w1/2), pt(base, angle, 0, w0/2)]
    d.polygon(pts, fill=fill, outline=OUTLINE, width=5)
    # shaded facet half
    mid0, mid1 = pt(base, angle, 0, 0), pt(base, angle, length, 0)
    if tip:
        d.polygon([mid0, pts[4], pts[3], pts[2]], fill=CRYSTAL_SHADE if fill==CRYSTAL else CRYSTAL_MID)
    else:
        d.polygon([mid0, pts[3], pts[2], mid1], fill=CRYSTAL_SHADE if fill==CRYSTAL else CRYSTAL_MID)
    d.polygon(pts, outline=OUTLINE, width=5)
    d.line([mid0, mid1], fill=(140,156,190), width=3)
    if glow is not None:
        sg = glow_side
        edge = [pt(base, angle, 2, sg*w0/2), pt(base, angle, length*(0.55 if tip else 0.98), sg*w1/2)]
        if tip: edge.append(pt(base, angle, length*0.99, 0))
        if glow == VOID_GLOW:
            rim = [pt(base, angle, 2, sg*(w0/2+7)), pt(base, angle, length*0.98, sg*(w1/2+7))]
            d.line(rim, fill=WHITE, width=7)
        d.line(edge, fill=glow, width=9, joint="curve")

def blade(d, start, angle, total, width, glow, segments=4, gap=14, glow_side=1):
    """Segmented blade: separated crystal slices with gaps, tapering to a point."""
    seg = (total - gap * (segments - 1)) / segments
    pos = 0.0
    for i in range(segments):
        t0, t1 = i/segments, (i+1)/segments
        w0 = width * (1.0 - 0.42*t0); w1 = width * (1.0 - 0.42*t1)
        length = seg * (1.3 if i == segments-1 else 1.0)
        blade_segment(d, pt(start, angle, pos, 3 if i%2 else -3), angle, length, w0, w1,
                      glow, glow_side, tip=(i == segments-1))
        pos += seg + gap
    return pt(start, angle, total)

def shaft(d, start, angle, total, width=34, segments=6, gap=12):
    seg = (total - gap * (segments - 1)) / segments
    pos = 0.0
    for i in range(segments):
        blade_segment(d, pt(start, angle, pos, 2 if i%2 else -2), angle, seg, width, width*0.92,
                      None, fill=CRYSTAL_MID)
        pos += seg + gap
    return pt(start, angle, total)

def dual_blades(d, left_hand, right_hand, scale=1.0):
    # two short blades floating at the hands, angled outward/up
    blade(d, pt(left_hand, -118, 30 * scale), -118, 245 * scale, 56 * scale, GOLD_GLOW, 3, 14, glow_side=-1)
    blade(d, pt(right_hand, -62, 30 * scale), -62, 245 * scale, 56 * scale, GOLD_GLOW, 3, 14, glow_side=1)
    # small loose orbit shards
    for (x, y, a) in [(left_hand[0] - 30, left_hand[1] + 95, 130), (right_hand[0] + 30, right_hand[1] + 95, 50)]:
        shard(d, (x, y), a, 62 * scale, 30 * scale, GOLD_GLOW, 1)

def sword(d, grip, angle=-62, scale=1.0):
    # floating grip shards below guard (telekinetic, no physical hilt)
    shard(d, pt(grip, angle + 180, 8), angle + 180, 74 * scale, 36 * scale, None, fill=CRYSTAL_MID)
    shard(d, pt(grip, angle + 180, 96 * scale), angle + 180, 52 * scale, 30 * scale, None, fill=CRYSTAL_MID)
    # shard crossguard: two tapering shards each side
    for side in (-1, 1):
        ga = angle + side * 92
        blade_segment(d, pt(grip, ga, 12), ga, 78 * scale, 40 * scale, 32 * scale, EMBER_GLOW, side)
        blade_segment(d, pt(grip, ga, 104 * scale), ga, 58 * scale, 30 * scale, 18 * scale, EMBER_GLOW, side, tip=True)
    # long segmented blade
    blade(d, pt(grip, angle, 30 * scale), angle, 440 * scale, 64 * scale, EMBER_GLOW, 5, 14, glow_side=1)

def scythe(d, butt, angle=-80, scale=1.0, direction=1, crescent=1.0):
    top = shaft(d, butt, angle, 560 * scale, 34 * scale, 6, 14)
    # crescent blade: overlapping shards along an arc from the shaft top;
    # indigo-black edge + white rim on the outer (cutting) edge
    cx, cy = top[0] + direction * 150 * crescent, top[1] + 132 * crescent
    radius = 172 * crescent
    start_a = -140 if direction > 0 else -40
    sweep, n = 132 * direction, 6
    for i in range(n):
        a = start_a + sweep * i / (n - 1)
        ar = math.radians(a)
        base = (cx + radius * math.cos(ar), cy + radius * math.sin(ar))
        tangent = a + 90 * direction
        length = (215 - 13 * i) * crescent
        width = (86 - 6 * i) * crescent
        shard(d, base, tangent, length, width, VOID_GLOW, glow_side=-direction)
    shard(d, top, angle - direction * 120, 88 * crescent, 38 * crescent, VOID_GLOW, glow_side=direction)

def elyra(d, cx, ground, pose):
    """Porcelain mourner: silver twin-tails, cracked porcelain face,
    black torn dress / dark-red lining, white crystal core."""
    head_y = ground - 565
    # twin-tails (behind body)
    for s in (-1, 1):
        tail = [(cx + s * 52, head_y - 30), (cx + s * 118, head_y + 60),
                (cx + s * 104, head_y + 300), (cx + s * 128, ground - 96),
                (cx + s * 84, ground - 60), (cx + s * 66, head_y + 260),
                (cx + s * 58, head_y + 90)]
        d.polygon(tail, fill=SILVER, outline=OUTLINE, width=5)
        d.line([(cx + s * 92, head_y + 70), (cx + s * 88, head_y + 290), (cx + s * 104, ground - 110)],
               fill=SILVER_SHADE, width=7)
    for s_ in (-1, 1):
        d.polygon([(cx + s_ * 58, head_y - 34), (cx + s_ * 92, head_y - 52),
                   (cx + s_ * 88, head_y - 6), (cx + s_ * 60, head_y - 2)], fill=LINING, outline=OUTLINE, width=3)
    # legs + shoes
    for s in (-1, 1):
        d.line([(cx + s * 30, ground - 120), (cx + s * 36, ground - 14)], fill=(30, 26, 42), width=30)
        d.polygon([(cx + s * 36 - 22, ground), (cx + s * 36 + 30, ground),
                   (cx + s * 36 + 18, ground - 20), (cx + s * 36 - 16, ground - 20)],
                  fill=DRESS, outline=OUTLINE, width=4)
    # torn dress
    hem = ground - 108
    dress = [(cx - 58, head_y + 108), (cx + 58, head_y + 108), (cx + 96, hem - 60),
             (cx + 118, hem), (cx + 76, hem - 34), (cx + 44, hem + 6), (cx + 12, hem - 40),
             (cx - 18, hem + 4), (cx - 52, hem - 36), (cx - 86, hem + 2), (cx - 112, hem - 28),
             (cx - 92, hem - 70)]
    d.polygon(dress, fill=DRESS, outline=OUTLINE, width=5)
    # dark-red lining: centre slit + hem flashes
    d.polygon([(cx - 6, head_y + 210), (cx + 22, head_y + 210), (cx + 34, hem - 26), (cx + 2, hem - 52)],
              fill=LINING)
    for x in (-78, -34, 58):
        d.polygon([(cx + x, hem - 44), (cx + x + 26, hem - 44), (cx + x + 12, hem - 6)], fill=LINING)
    d.line([(cx - 58, head_y + 196), (cx + 58, head_y + 196)], fill=DRESS_SHADE, width=8)
    # arms per pose -> returns hand positions
    if pose == "dual":
        hands = [(cx - 152, head_y + 252), (cx + 152, head_y + 252)]
    elif pose == "sword":
        hands = [(cx - 104, head_y + 300), (cx + 150, head_y + 248)]
    else:  # scythe: both hands reach to the shaft
        hands = [(cx + 82, head_y + 252), (cx + 100, head_y + 158)]
    shoulders = [(cx - 54, head_y + 126), (cx + 54, head_y + 126)]
    for (sx, sy), (hx, hy) in zip(shoulders, hands):
        d.line([(sx, sy), (hx, hy)], fill=DRESS, width=34)
        d.line([(sx, sy), (hx, hy)], fill=OUTLINE, width=38)  # under-stroke trick reversed below
        d.line([(sx, sy), (hx, hy)], fill=DRESS, width=30)
        d.ellipse([hx - 17, hy - 17, hx + 17, hy + 17], fill=PORCELAIN, outline=OUTLINE, width=4)
    # head: cracked porcelain face
    d.ellipse([cx - 56, head_y - 62, cx + 56, head_y + 76], fill=PORCELAIN, outline=OUTLINE, width=5)
    # silver fringe
    fringe = [(cx - 58, head_y - 18), (cx - 58, head_y - 58), (cx - 30, head_y - 78),
              (cx + 30, head_y - 78), (cx + 58, head_y - 58), (cx + 58, head_y - 18),
              (cx + 36, head_y - 40), (cx + 16, head_y - 14), (cx - 4, head_y - 42),
              (cx - 26, head_y - 14), (cx - 44, head_y - 40)]
    d.polygon(fringe, fill=SILVER, outline=OUTLINE, width=4)
    # eyes + mouth
    for s in (-1, 1):
        d.ellipse([cx + s * 26 - 8, head_y + 8, cx + s * 26 + 8, head_y + 30], fill=(32, 22, 44))
        d.ellipse([cx + s * 26 - 3, head_y + 11, cx + s * 26 + 3, head_y + 18], fill=WHITE)
    d.line([(cx - 9, head_y + 52), (cx + 9, head_y + 52)], fill=(90, 60, 70), width=4)
    # porcelain cracks
    d.line([(cx + 34, head_y - 6), (cx + 44, head_y + 18), (cx + 38, head_y + 40), (cx + 48, head_y + 58)],
           fill=(70, 58, 84), width=3)
    d.line([(cx - 42, head_y + 34), (cx - 30, head_y + 48), (cx - 36, head_y + 64)], fill=(70, 58, 84), width=3)
    # white crystal core (never red/purple)
    cy = head_y + 152
    d.polygon([(cx, cy - 34), (cx + 24, cy), (cx, cy + 40), (cx - 24, cy)],
              fill=CRYSTAL, outline=OUTLINE, width=5)
    d.polygon([(cx, cy - 34), (cx + 24, cy), (cx, cy + 40)], fill=CRYSTAL_SHADE)
    d.polygon([(cx, cy - 34), (cx + 24, cy), (cx, cy + 40), (cx - 24, cy)], outline=OUTLINE, width=5)
    return hands

def pixelate(img, factor=3):
    small = img.resize((img.width // factor, img.height // factor), Image.BOX)
    return small.resize((small.width * factor, small.height * factor), Image.NEAREST)

def centre_text(d, cx, y, text, f, fill):
    box = d.textbbox((0, 0), text, font=f)
    d.text((cx - (box[2] - box[0]) / 2, y), text, font=f, fill=fill)

PANELS = [("DUAL BLADES — Radiance", GOLD_GLOW, "dual"),
          ("SWORD — Ember", EMBER_GLOW, "sword"),
          ("SCYTHE — Void", (150, 160, 255), "scythe")]

def sheet():
    W, H = 1920, 1080
    art = Image.new("RGB", (W, H), (16, 13, 26))
    pw = (W - 80 - 60) // 3
    for i, (label, accent, pose) in enumerate(PANELS):
        x0 = 40 + i * (pw + 30)
        layer = Image.new("RGB", (pw, H - 180), (26, 21, 42))
        d = ImageDraw.Draw(layer)
        d.ellipse([70, layer.height - 110, pw - 70, layer.height - 16], fill=(38, 31, 60))
        cx, ground = pw // 2, layer.height - 62
        if pose == "scythe":
            cx -= 62
            elyra(d, cx, ground, pose)
            scythe(d, (cx + 34, ground - 14), -84, 1.08, direction=-1, crescent=0.84)
        elif pose == "sword":
            hands = elyra(d, cx - 88, ground, pose)
            sword(d, (hands[1][0] + 26, hands[1][1] - 6), -74, 0.90)
        else:
            hands = elyra(d, cx, ground, pose)
            dual_blades(d, hands[0], hands[1], 0.92)
        art.paste(layer, (x0, 140))
    img = pixelate(art, 3).resize((W, H), Image.NEAREST)
    d = ImageDraw.Draw(img)
    d.rectangle([0, 0, W, 118], fill=(122, 24, 34))
    centre_text(d, W // 2, 22, "PLACEHOLDER — NOT PRODUCTION", font(62), WHITE)
    for i, (label, accent, pose) in enumerate(PANELS):
        x0 = 40 + i * (pw + 30)
        d.rectangle([x0, 140, x0 + pw, 214], fill=(12, 10, 22))
        centre_text(d, x0 + pw // 2, 158, label, font(37), accent)
        d.rectangle([x0, 140, x0 + pw, H - 40], outline=(90, 80, 120), width=4)
    path = os.path.join(OUT, "crystal-forms-placeholder-sheet.png")
    img.save(path)
    return path

def weapons_only():
    W, H = 1920, 1040
    art = Image.new("RGB", (W, H), (16, 13, 26))
    pw = (W - 80 - 60) // 3
    for i, (label, accent, pose) in enumerate(PANELS):
        layer = Image.new("RGB", (pw, H - 180), (26, 21, 42))
        d = ImageDraw.Draw(layer)
        d.rectangle([0, layer.height // 2, pw, layer.height], fill=(232, 228, 218))  # light half
        cx = pw // 2
        if pose == "dual":  # crossed pair, large
            blade(d, (cx - 176, layer.height - 96), -54, 520, 64, GOLD_GLOW, 4, 16, glow_side=1)
            blade(d, (cx + 176, layer.height - 96), -126, 520, 64, GOLD_GLOW, 4, 16, glow_side=-1)
        elif pose == "sword":
            sword(d, (cx, layer.height - 178), -90, 1.08)
        else:
            scythe(d, (cx - 206, layer.height - 60), -80, 1.02, direction=1, crescent=0.96)
        art.paste(layer, (40 + i * (pw + 30), 140))
    img = pixelate(art, 3).resize((W, H), Image.NEAREST)
    d = ImageDraw.Draw(img)
    d.rectangle([0, 0, W, 118], fill=(122, 24, 34))
    centre_text(d, W // 2, 22, "PLACEHOLDER — NOT PRODUCTION", font(62), WHITE)
    for i, (label, accent, pose) in enumerate(PANELS):
        x0 = 40 + i * (pw + 30)
        d.rectangle([x0, 140, x0 + pw, 214], fill=(12, 10, 22))
        centre_text(d, x0 + pw // 2, 158, label, font(37), accent)
        d.rectangle([x0, 140, x0 + pw, H - 40], outline=(90, 80, 120), width=4)
    path = os.path.join(OUT, "crystal-forms-weapons-only.png")
    img.save(path)
    return path

if __name__ == "__main__":
    for p in (sheet(), weapons_only()):
        print(p, os.path.getsize(p), "bytes")
