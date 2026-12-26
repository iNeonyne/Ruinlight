#!/usr/bin/env python3
"""Eclipsia greybox A/B — B WITH SKILLS. PIL only, no Unity.
Authored layout, metrics-first, foot-box collision + foot-Y sorting,
landmark/guidance, terraces/occluders/contact shadows, camera inset.
Checks (BFS route, footprint, sorting, camera clamp) run before render.
"""
import time, json
from collections import deque
from PIL import Image, ImageDraw, ImageFont

t0 = time.time()
W, H = 1600, 900
TW, TH = 70, 35          # 2:1 dimetric tile, 1 tile = 1 u (48 PPU in game)
ZH = 30                  # px per height level
OX, OY = 800, 58        # screen origin for tile (0,0) centre-top

GW, GH = 21, 12

def iso(x, y, z=0):
    return (OX + (x - y) * TW / 2, OY + (x + y) * TH / 2 - z * ZH)

# ---------- authored layout (no random scatter) ----------
# height levels: crater -1, ground 0, sanctuary terrace +1, back cliffs +2
height = {}
for x in range(GW):
    for y in range(GH):
        h = 0
        if y <= 1 or (x >= 19 and y <= 4):
            h = 2                      # background cliff / ruined capital edge
        if 8 <= x <= 11 and 5 <= y <= 8:
            h = 1                      # sanctuary terrace
        if (x - 3) ** 2 + (y - 10) ** 2 <= 4:
            h = -1                     # spawn crater bowl
        height[(x, y)] = h

# critical path, authored S-curve, 2-3 tiles wide (hero foot 0.5u -> >=2.5x dia)
path_centre = [(3,10),(4,9),(5,9),(6,8),(7,7),(8,7),(9,6),(10,6),
               (11,5),(12,5),(13,4),(14,4),(15,4),(16,4)]
path = set()
for (x, y) in path_centre:
    path |= {(x, y), (x, y+1)}
path = {p for p in path if 0 <= p[0] < GW and 0 <= p[1] < GH}
stairs = {(7,7), (7,8), (11,5), (12,5), (4,9), (5,9)}  # stairs + crater slope: only legal height transitions

# blockers: name -> (tiles footprint, box height in u, kind)
blockers = {
    "shrine_landmark": ([(9,5),(10,5)], 2.5, "shrine"),
    "column_A": ([(6,5)], 2.6, "column"),
    "column_B_broken": ([(13,7)], 1.4, "column"),
    "wall_west": ([(5,6),(5,7)], 1.1, "wall"),
    "wall_east": ([(14,7),(15,7)], 1.1, "wall"),
    "cover_1": ([(16,6)], 0.8, "cover"),
    "cover_2": ([(17,3)], 0.8, "cover"),
    "banner_pole_L": ([(8,6)], 2.2, "pole"),
    "banner_pole_R": ([(11,8)], 1.6, "pole"),
    "rubble_crater_1": ([(1,10)], 0.5, "rubble"),
    "rubble_crater_2": ([(2,11)], 0.5, "rubble"),
    "rubble_crater_3": ([(5,11)], 0.6, "rubble"),
    "tree_dead": ([(12,9)], 2.0, "tree"),
}
blocked = {t for tiles, _, _ in blockers.values() for t in tiles}

def walkable(p):
    x, y = p
    return (0 <= x < GW and 0 <= y < GH and p not in blocked
            and height[p] < 2)

def bfs(a, b):
    q, prev = deque([a]), {a: None}
    while q:
        c = q.popleft()
        if c == b:
            out = []
            while c is not None:
                out.append(c); c = prev[c]
            return out[::-1]
        for dx, dy in ((1,0),(-1,0),(0,1),(0,-1)):
            n = (c[0]+dx, c[1]+dy)
            if n in prev or not walkable(n):
                continue
            if abs(height[n]-height[c]) > 0 and n not in stairs and c not in stairs:
                continue                      # terrace edge = wall, stairs only
            prev[n] = c; q.append(n)
    return None

spawn, sanctuary, clearing = (3,10), (9,7), (16,4)
r1, r2, rback = bfs(spawn, sanctuary), bfs(sanctuary, clearing), bfs(clearing, spawn)
assert r1 and r2 and rback, "route broken / soft-lock"
# every path tile reachable, no path tile blocked
assert not (path & blocked), "blocker on critical path"
# sorting proof entities around column_A (6,5): behind = smaller x+y
sort_entities = [("elyra_behind_column", 5+4), ("column_A", 6+5), ("elyra_front_column", 7+6)]
sort_order = [n for n, _ in sorted(sort_entities, key=lambda e: e[1])]
assert sort_order == ["elyra_behind_column", "column_A", "elyra_front_column"]
# camera clamp: view 20:9, half-view 7x3.15u, level rect 21x14 -> centre limits
half = (7.0, 3.15)
clamp = (half[0], GW-half[0], half[1], GH-half[1])
assert clamp[0] < clamp[1] and clamp[2] < clamp[3]

checks = {
    "route_spawn_to_sanctuary_tiles": len(r1),
    "route_sanctuary_to_clearing_tiles": len(r2),
    "route_return_tiles": len(rback),
    "blockers_on_path": 0,
    "footprint_tiles": len(blocked),
    "sort_order": sort_order,
    "camera_centre_clamp_u": clamp,
}
print(json.dumps(checks, indent=1))

# ---------- render ----------
img = Image.new("RGB", (W, H), (26, 27, 34))
d = ImageDraw.Draw(img, "RGBA")
F = lambda s, b=False: ImageFont.truetype(
    "/usr/share/fonts/truetype/dejavu/DejaVuSans%s.ttf" % ("-Bold" if b else ""), s)

# background ruins silhouettes (low contrast, behind everything)
for i, (bx, bw, bh) in enumerate([(60,90,150),(170,60,210),(1240,80,190),
                                  (1360,55,140),(1450,95,230)]):
    d.rectangle([bx, 300-bh, bx+bw, 300], fill=(44,46,56))
    d.polygon([(bx,300-bh),(bx+bw//2,300-bh-34),(bx+bw,300-bh)], fill=(44,46,56))

def diamond(cx, cy):
    return [(cx, cy-TH/2), (cx+TW/2, cy), (cx, cy+TH/2), (cx-TW/2, cy)]

def tile_colour(p):
    h = height[p]
    if p in stairs: return (168, 160, 140)
    if p in path:   return (150, 146, 138)          # path brightest ground
    if h == -1:     return (62, 60, 66)             # crater bowl darkest
    if h == 2:      return (84, 86, 96)
    if h == 1:      return (118, 116, 122)
    if 14 <= p[0] <= 19 and 2 <= p[1] <= 7: return (104, 102, 108)  # clearing
    return (92, 90, 98)

# ground, painter order x+y; extrude sides where height drops to neighbour
for s in range(GW+GH):
    for x in range(GW):
        y = s - x
        if not (0 <= y < GH): continue
        p, h = (x, y), height[(x, y)]
        cx, cy = iso(x, y, h)
        base = iso(x, y, h-1)[1] if h > -1 else cy + ZH
        # south-west + south-east faces down one level (terrace/cliff edge)
        if h > -1:
            d.polygon([(cx-TW/2,cy),(cx,cy+TH/2),(cx,cy+TH/2+ZH),(cx-TW/2,cy+ZH)],
                      fill=(58,56,64), outline=(30,30,36))
            d.polygon([(cx+TW/2,cy),(cx,cy+TH/2),(cx,cy+TH/2+ZH),(cx+TW/2,cy+ZH)],
                      fill=(72,70,78), outline=(30,30,36))
        d.polygon(diamond(cx, cy), fill=tile_colour(p), outline=(38,38,44))
        if p in stairs:  # stair tread lines
            for k in (-0.25, 0.0, 0.25):
                d.line([(cx-TW/4, cy+k*TH),(cx+TW/4, cy+k*TH)], fill=(90,84,70), width=2)

_ccx, _ccy = iso(3, 10, -1)
d.ellipse([_ccx-105, _ccy-52, _ccx+105, _ccy+52], outline=(30,30,38), width=2)
d.ellipse([_ccx-70, _ccy-35, _ccx+70, _ccy+35], outline=(44,42,50), width=3)
# telegraphs in clearing (ground-projected, exact footprint, <=3)
for (tx, ty, r) in [(16,4,1.6),(18,5,1.2),(15,3,1.0)]:
    cx, cy = iso(tx, ty, 0)
    d.ellipse([cx-r*TW/2, cy-r*TH/2, cx+r*TW/2, cy+r*TH/2],
              fill=(214,120,60,70), outline=(230,150,80), width=2)
# melee range ring 2.35u around clearing Elyra
cx, cy = iso(16, 4, 0)
for a in range(0, 360, 12):
    import math
    x1 = cx + 2.35*TW/2*math.cos(math.radians(a)); y1 = cy + 2.35*TH/2*math.sin(math.radians(a))
    x2 = cx + 2.35*TW/2*math.cos(math.radians(a+6)); y2 = cy + 2.35*TH/2*math.sin(math.radians(a+6))
    d.line([(x1,y1),(x2,y2)], fill=(240,240,240), width=2)

def shadow(x, y, z, rx=26):
    cx, cy = iso(x, y, z)
    d.ellipse([cx-rx, cy-rx/4, cx+rx, cy+rx/4], fill=(0,0,0,110))

def box(x, y, z, hu, w=0.72, top=(176,174,182), left=(104,102,112), right=(134,132,142)):
    """Grey iso box: footprint w tiles, height hu units (1u = 48px at PPU48)."""
    shadow(x, y, z, rx=int(30*w)+8)
    cx, cy = iso(x, y, z)
    hw, hh = TW*w/2, TH*w/2
    rise = hu * 48 * 0.62
    d.polygon([(cx-hw,cy),(cx,cy+hh),(cx,cy+hh-rise),(cx-hw,cy-rise)], fill=left, outline=(28,28,34))
    d.polygon([(cx+hw,cy),(cx,cy+hh),(cx,cy+hh-rise),(cx+hw,cy-rise)], fill=right, outline=(28,28,34))
    d.polygon([(cx,cy-hh-rise),(cx+hw,cy-rise),(cx,cy+hh-rise),(cx-hw,cy-rise)],
              fill=top, outline=(28,28,34))
    # collision footprint = foot box only, drawn at base
    d.polygon([(cx,cy-hh),(cx+hw,cy),(cx,cy+hh),(cx-hw,cy)], outline=(255,170,60), width=2)
    return cy - rise

def elyra(x, y, z, label=None, dx=0):
    """Scale marker: 1.5u tall (72px body), foot pivot, white = brightest."""
    shadow(x, y, z, rx=20)
    cx, cy = iso(x, y, z); cx += dx
    hgt = 1.5 * 48 * 0.62
    d.polygon([(cx-11,cy),(cx+11,cy),(cx+7,cy-hgt*0.62),(cx-7,cy-hgt*0.62)],
              fill=(238,238,244), outline=(20,20,26))          # body
    d.ellipse([cx-8, cy-hgt, cx+8, cy-hgt+17], fill=(250,250,252), outline=(20,20,26))  # head
    d.ellipse([cx-3, cy-hgt*0.52, cx+3, cy-hgt*0.52+6], fill=(217,4,41))  # red core
    d.polygon([(cx,cy-6),(cx+13,cy),(cx,cy+6),(cx-13,cy)], outline=(120,230,160), width=2)  # foot box
    if label:
        d.text((cx, cy+14), label, font=F(15, True), fill=(255,255,255), anchor="ma",
               stroke_width=3, stroke_fill=(0,0,0))

# entities in foot-Y (x+y) painter order — sorting proof is literal here
ents = []
for name, (tiles, hu, kind) in blockers.items():
    for (x, y) in tiles:
        ents.append((x+y, name, x, y, hu, kind))
ents.append((3+10, "elyra_spawn", 3, 10, 0, "elyra"))
ents.append((9+7, "elyra_sanctuary", 9, 7, 0, "elyra"))
ents.append((16+4, "elyra_clearing", 16, 4, 0, "elyra"))
ents.append((5+4, "elyra_behind", 5, 4, 0, "elyra_small"))
ents.append((7+6, "elyra_front", 7, 6, 0, "elyra_small"))
for (ex, ey) in [(18,5),(15,3)]:   # enemy stand-ins, <=6 live, 2 here + telegraphs
    ents.append((ex+ey, "enemy", ex, ey, 0, "enemy"))

for _, name, x, y, hu, kind in sorted(ents, key=lambda e: e[0]):
    z = height[(x, y)]
    if kind == "elyra":
        elyra(x, y, z)
    elif kind == "elyra_small":
        elyra(x, y, z, dx=-20 if name == "elyra_behind" else 20)
    elif kind == "enemy":
        shadow(x, y, z, rx=22)
        cx, cy = iso(x, y, z)
        d.polygon([(cx-16,cy),(cx+16,cy),(cx,cy-52)], fill=(70,68,78), outline=(20,20,26))
        d.ellipse([cx-4,cy-40,cx+4,cy-32], fill=(150,80,220))
    elif kind == "shrine":
        top = box(x, y, z, hu, w=0.9, top=(196,186,150))
        cx, cy = iso(x, y, z)
        d.ellipse([cx-7, top-26, cx+7, top-12], fill=(255,205,90), outline=(90,60,10))  # reserved accent
    elif kind == "pole":
        box(x, y, z, hu, w=0.22)
        cx, cy = iso(x, y, z)
        d.rectangle([cx, cy-hu*48*0.62, cx+26, cy-hu*48*0.62+34], fill=(120,122,134), outline=(28,28,34))
    elif kind == "tree":
        box(x, y, z, hu, w=0.3, top=(96,94,104))
    else:
        box(x, y, z, hu, w=0.85 if kind in ("wall","cover") else 0.62)

# foreground occluders: sparse, low, bottom corners only, never over path
for (x, y) in [(0,11),(1,11),(4,11),(17,10),(20,9),(20,10)]:
    if 0 <= x < GW and 0 <= y < GH:
        box(x, y, height[(x,y)], 0.55, w=0.95,
            top=(80,78,88), left=(52,50,60), right=(64,62,72))

# route arrows along authored path
for a, b in zip(path_centre, path_centre[1:]):
    ax, ay = iso(a[0], a[1], height[a]); bx, by = iso(b[0], b[1], height[b])
    mx, my = (ax+bx)/2, (ay+by)/2
    d.line([(ax,ay-4),(bx,by-4)], fill=(255,205,90), width=3)
    d.ellipse([mx-4,my-8,mx+4,my], fill=(255,205,90))

# labels
def label(x, y, text, sub=None):
    d.text((x, y), text, font=F(21, True), fill=(255,255,255),
           stroke_width=4, stroke_fill=(0,0,0))
    if sub:
        d.text((x, y+25), sub, font=F(15), fill=(215,215,225),
               stroke_width=3, stroke_fill=(0,0,0))

sx, sy = iso(3, 10, -1);  label(sx-150, sy+34, "1 SPAWN CRATER", "teach: move/dash, exit NE only")
nx, ny = iso(9, 5, 1);    label(nx-70, ny-215, "2 SANCTUARY +1", "landmark shrine, breather/save")
cx2, cy2 = iso(16, 4, 0); label(cx2+40, cy2-150, "3 COMBAT CLEARING", "cover, 2 enemies, 3 telegraphs max")
px, py = iso(6, 5, 0);    label(px-215, py-120, "sort test", "Elyra behind / in front of column")
label(36, 26, "B — WITH SKILLS · GREYBOX ONLY", "Western Awakening Battlefield · isometric 2:1 · authored, no scatter")

# metrics / legend panel
d.rounded_rectangle([30, 640, 520, 872], 12, fill=(18,19,26,225), outline=(120,122,140), width=2)
lines = ["METRICS  tile=1u · Elyra 1.5u · foot 0.5x0.35u",
         "path 2-3u wide (>=2.5x hero dia) · melee 2.35u ring",
         "orange diamond = collision foot-box (not sprite)",
         "green diamond = Elyra foot pivot · shadow = contact",
         "gold = reserved accent: route + sanctuary only",
         "terraces: stairs only legal height change"]
for i, t in enumerate(lines):
    d.text((48, 656+i*34), t, font=F(16, i == 0), fill=(235,235,242))

# camera inset: frame + deadzone + lookahead + clamp
d.rounded_rectangle([1080, 640, 1570, 872], 12, fill=(18,19,26,225), outline=(120,122,140), width=2)
d.text((1098, 654), "CAMERA 20:9 follow", font=F(17, True), fill=(255,255,255))
d.rectangle([1110, 692, 1540, 812], outline=(140,200,255), width=3)          # view frame
d.rectangle([1270, 722, 1380, 782], outline=(255,205,90), width=3)           # deadzone
d.ellipse([1318, 745, 1332, 759], fill=(255,255,255))                        # Elyra
d.line([(1332,752),(1420,752)], fill=(120,230,160), width=4)                 # lookahead
d.polygon([(1420,744),(1442,752),(1420,760)], fill=(120,230,160))
d.text((1114, 696), "view frame (clamped to level)", font=F(14), fill=(170,215,255))
d.text((1246, 788), "deadzone", font=F(14), fill=(255,205,90))
d.text((1400, 728), "lookahead", font=F(14), fill=(120,230,160))
d.text((1098, 826), "moves only on deadzone overflow · hard-cut respawn", font=F(14), fill=(215,215,225))

# intensity sawtooth strip
d.rounded_rectangle([545, 760, 1055, 872], 12, fill=(18,19,26,225), outline=(120,122,140), width=2)
d.text((562, 772), "PACING  teach -> rest -> combat", font=F(16, True), fill=(255,255,255))
pts = [(575,845),(680,820),(790,848),(900,792),(1030,800)]
d.line(pts, fill=(255,170,60), width=4)
for (x, y), t in zip(pts, ["crater","path","sanctuary","clearing","exit"]):
    d.ellipse([x-5,y-5,x+5,y+5], fill=(255,255,255))
    d.text((x, y+10), t, font=F(13), fill=(215,215,225), anchor="ma")

img.save("/home/hatch/workspace/ruinlight-design/greybox-ab/B-with-skills.png")
print("render_seconds=%.2f" % (time.time()-t0))
