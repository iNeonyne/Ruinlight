#!/usr/bin/env python3
"""Eclipsia PLACEHOLDER enemy + boss pixel sprites (PIL, no AA, integer shapes).

Style family = Elyra Option A: black armour/cloth, dark-red lining, silver trim.
Corruption = saturated PURPLE crystals/eyes/cracks only (never Elyra's white
crystals, never red core). Selective dark-plum outline. Light from upper-left.

Enemy sheet : 4 rows (frontline, rusher, swarm, shield) x 16 cols.
  Col order = direction-major S,E,N,W; per direction idle0,idle1,attack0(windup),
  attack1(strike). Cell 96x128, foot pivot (48,112) from top-left, 48 PPU.
Boss sheet  : 1 row x 5 cols: idle0,idle1,attack0(windup),attack1(strike),
  telegraph. Cell 192x256, foot pivot (96,224), front (S) facing.
Placeholder only - testing art, NOT production, not in final-assets viewer.
"""
import json, os
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.expanduser("~/workspace")
OUT = f"{ROOT}/Eclipsia/Assets/Presentation/Placeholder/Enemies"
RES = f"{ROOT}/Eclipsia/Assets/Resources/Placeholder"
SHOW = f"{ROOT}/your_files/placeholder-art/enemy-boss-sheet.png"

PLUM   = (43, 24, 48, 255)      # outline
BLACK  = (34, 32, 42, 255)      # armour base
BLACK2 = (22, 20, 30, 255)      # armour shadow (right)
BLACK3 = (58, 55, 72, 255)      # armour highlight (upper-left)
SILVER = (201, 205, 214, 255)
SILVER_D = (128, 134, 150, 255)
SILVER_L = (232, 235, 242, 255)
RED    = (122, 26, 34, 255)     # dark-red lining / tabard / plume
RED_L  = (168, 44, 52, 255)
PURP   = (150, 64, 220, 255)    # corruption
PURP_L = (205, 140, 255, 255)
PURP_D = (92, 34, 140, 255)
SKIN   = (196, 188, 196, 255)   # grey-porcelain (swarm/rusher face shadow base)
DARK   = (14, 12, 20, 255)

DIRS = {"S": (0, 1), "E": (1, 0), "N": (0, -1), "W": (-1, 0)}
POSES = ["idle0", "idle1", "attack0", "attack1"]
ENEMIES = ["frontline", "rusher", "swarm", "shield"]


def P(d, pts, fill, outline=PLUM, w=2):
    d.polygon(pts, fill=fill)
    if outline:
        d.line(pts + [pts[0]], fill=outline, width=w, joint="curve")


def R(d, box, fill, outline=PLUM, w=2):
    d.rectangle(box, fill=fill, outline=outline, width=w)


def L(d, pts, fill, w=3):
    d.line(pts, fill=fill, width=w, joint="curve")


def crystal(d, cx, cy, s, pulse=0):
    s += pulse
    P(d, [(cx, cy - s), (cx + s * 0.62, cy), (cx, cy + s), (cx - s * 0.62, cy)], PURP, w=2)
    P(d, [(cx, cy - s), (cx + s * 0.62, cy), (cx, cy)], PURP_L, outline=None)
    d.point((cx - 1, cy - s // 3), fill=(240, 220, 255, 255))


def blade(d, hx, hy, dx, dy, length, width=5):
    """Silver blade from hand (hx,hy) toward unit-ish (dx,dy)."""
    px, py = -dy, dx
    tip = (hx + dx * length, hy + dy * length)
    P(d, [(hx + px * width / 2, hy + py * width / 2), tip,
          (hx - px * width / 2, hy - py * width / 2)], SILVER, w=2)
    L(d, [(hx, hy), (hx + dx * length * 0.82, hy + dy * length * 0.82)], SILVER_L, 2)
    # guard + grip
    L(d, [(hx + px * 7, hy + py * 7), (hx - px * 7, hy - py * 7)], SILVER_D, 3)
    L(d, [(hx, hy), (hx - dx * 7, hy - dy * 7)], DARK, 4)


def claws(d, hx, hy, dx, dy, length=16):
    px, py = -dy, dx
    for o in (-5, 0, 5):
        L(d, [(hx + px * o * 0.5, hy + py * o * 0.5),
              (hx + dx * length + px * o, hy + dy * length + py * o)], SILVER, 3)
        L(d, [(hx + dx * length * 0.6 + px * o * 0.8, hy + dy * length * 0.6 + py * o * 0.8),
              (hx + dx * length + px * o, hy + dy * length + py * o)], PURP_L, 1)


def slash_arc(d, cx, cy, fx, fy):
    """Purple corruption trail + silver edge on strike frame, toward facing."""
    box = [cx - 27, cy - 27, cx + 27, cy + 27]
    ang = {(0, 1): (20, 160), (1, 0): (-70, 70), (0, -1): (200, 340), (-1, 0): (110, 250)}[(fx, fy)]
    d.arc(box, ang[0], ang[1], fill=PURP, width=6)
    d.arc([box[0] + 5, box[1] + 5, box[2] - 5, box[3] - 5], ang[0], ang[1], fill=SILVER_L, width=2)


def draw_enemy(kind, direction, pose):
    img = Image.new("RGBA", (96, 128), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    fx, fy = DIRS[direction]
    side = fx != 0
    back = direction == "N"
    bob = 2 if pose == "idle1" else 0
    pulse = 1 if pose in ("idle1", "attack0") else 0
    # lean: windup pulls back, strike lunges toward facing (S lunges down)
    lean = {"idle0": 0, "idle1": 0, "attack0": -5, "attack1": 7}[pose]
    lx, ly = fx * lean, (3 if (pose == "attack1" and fy == 1) else
                        -3 if (pose == "attack0" and fy == 1) else 0)
    cx, foot = 48 + lx, 112
    cfg = {  # height, shoulder half-width, head r, hunch
        "frontline": (76, 17, 10, 0, 24), "rusher": (72, 13, 9, 7, 20),
        "swarm": (50, 13, 13, 2, 22), "shield": (74, 20, 10, 0, 24)}[kind]
    h, sw, hr, hunch, sh_off = cfg
    if side:
        sw = int(sw * 0.62)
    top = foot - h + bob + ly + hunch
    hip_y = foot - (16 if kind == "swarm" else 30) + (bob // 2)
    sh_y = top + sh_off          # shoulder line
    head_cy = top + hr

    # --- cape / scarf behind (not swarm) ---
    if kind in ("frontline", "shield"):
        sway = 3 if pose == "idle1" else -2 if pose == "attack1" else 0
        P(d, [(cx - sw, sh_y), (cx + sw, sh_y), (cx + sw + 4 + sway, foot - 6),
              (cx + 4, foot - 14), (cx - 6, foot - 4), (cx - sw - 4 + sway, foot - 10)], RED)
        P(d, [(cx - sw, sh_y), (cx, sh_y), (cx - 2, foot - 12), (cx - sw - 3, foot - 10)], RED_L, outline=None)
    if kind == "rusher":  # trailing red scarf
        tx = cx - fx * 16 - (6 if not side else 0)
        P(d, [(cx - 6, sh_y + 2), (cx + 6, sh_y + 2), (tx, sh_y + 26 + bob), (tx - 7, sh_y + 20)], RED)

    # --- shield behind body when facing away ---
    def shield(sx, sy):
        P(d, [(sx - 17, sy - 26), (sx + 17, sy - 26), (sx + 17, sy + 14),
              (sx, sy + 30), (sx - 17, sy + 14)], BLACK, w=2)
        P(d, [(sx - 17, sy - 26), (sx - 6, sy - 26), (sx - 6, sy + 20), (sx - 17, sy + 14)], BLACK3, outline=None)
        d.rectangle([sx - 17, sy - 26, sx + 17, sy + 14], outline=SILVER_D, width=3)
        L(d, [(sx, sy - 24), (sx, sy + 26)], RED, 5)          # dark-red stripe
        crystal(d, sx, sy - 2, 8, pulse)
        for ox, oy in [(-13, -21), (13, -21), (-13, 9), (13, 9)]:
            d.ellipse([sx + ox - 2, sy + oy - 2, sx + ox + 2, sy + oy + 2], fill=SILVER, outline=PLUM)
    if kind == "shield" and back:
        shield(cx, hip_y - 12)

    # --- legs / boots (stance widens on strike) ---
    spread = 11 if pose == "attack1" else 8
    if kind == "swarm":
        spread = 9
    for sgn in (-1, 1):
        fwd = fx * (7 if (side and sgn == 1) else -5 if side else 0)
        kx, ky = cx + sgn * (spread - 3) + fwd // 2, (hip_y + foot) // 2
        bx = cx + sgn * spread + fwd
        P(d, [(cx + sgn * 5 - 5, hip_y - 4), (cx + sgn * 5 + 5, hip_y - 4),
              (kx + 5, ky), (bx + 5, foot - 5), (bx - 5, foot - 5), (kx - 5, ky)],
          BLACK if sgn < 0 else BLACK2)
        P(d, [(bx - 6, foot - 6), (bx + 7, foot - 6), (bx + 8, foot), (bx - 6, foot)], DARK)  # boot, sole=foot row
        L(d, [(kx - 4, ky), (kx + 4, ky)], SILVER_D, 2)      # knee trim

    # --- torso ---
    P(d, [(cx - sw, sh_y), (cx + sw, sh_y), (cx + sw - 5, hip_y), (cx - sw + 5, hip_y)], BLACK)
    P(d, [(cx - sw, sh_y), (cx - 2, sh_y), (cx - 4, hip_y), (cx - sw + 5, hip_y)], BLACK3, outline=None)
    P(d, [(cx + 4, sh_y), (cx + sw, sh_y), (cx + sw - 5, hip_y), (cx + 3, hip_y)], BLACK2, outline=None)
    if not back:  # dark-red tabard / lining V
        P(d, [(cx - 6, sh_y + 2), (cx + 6, sh_y + 2), (cx + 4, hip_y + 8), (cx, hip_y + 13), (cx - 4, hip_y + 8)], RED, w=1)
    else:         # back: corruption cracks
        L(d, [(cx - 6, sh_y + 6), (cx, sh_y + 16), (cx - 4, hip_y - 4)], PURP, 2)
        L(d, [(cx + 7, sh_y + 4), (cx + 2, sh_y + 15), (cx + 8, hip_y - 6)], PURP_D, 2)
    R(d, [cx - sw + 3, hip_y - 5, cx + sw - 3, hip_y], SILVER_D, w=1)  # belt
    # pauldrons
    for sgn in (-1, 1):
        px = cx + sgn * sw
        P(d, [(px - 8, sh_y + 8), (px - 7, sh_y - 4), (px + 7, sh_y - 5), (px + 8, sh_y + 8)],
          SILVER_D if kind != "rusher" else BLACK3)
        L(d, [(px - 7, sh_y + 3), (px + 7, sh_y + 3)], SILVER if kind != "rusher" else RED, 2)
    if kind == "shield":  # horned helm pauldron spikes
        for sgn in (-1, 1):
            P(d, [(cx + sgn * (sw + 2), sh_y - 2), (cx + sgn * (sw + 11), sh_y - 12), (cx + sgn * (sw + 6), sh_y + 4)], SILVER)

    # --- arms + weapons ---
    # weapon hand target per pose, in facing space
    def hand(sgn, raised):
        base_x = cx + sgn * (sw + 4) + fx * 6
        base_y = sh_y + 16
        if pose == "attack0" and raised:
            return (cx + sgn * (sw + 2) - fx * 10, sh_y - 16)
        if pose == "attack1" and raised:
            return (cx + fx * 20 + (sgn * 6 if not side else 0),
                    sh_y + 12 + fy * (6 if kind == "swarm" else 16))
        return (base_x, base_y + bob)
    # far arm first
    for sgn, raised in [(-1, kind == "rusher"), (1, True)]:
        hx, hy = hand(sgn, raised)
        sx0, sy0 = cx + sgn * sw, sh_y + 5
        L(d, [(sx0, sy0), ((sx0 + hx) // 2 + sgn * 3, (sy0 + hy) // 2 + 4), (hx, hy)],
          BLACK if sgn < 0 else BLACK2, 8)
        d.ellipse([hx - 4, hy - 4, hx + 4, hy + 4], fill=SILVER_D, outline=PLUM, width=2)  # gauntlet
        if kind == "frontline" and sgn == 1:
            if pose == "attack1":
                slash_arc(d, cx + fx * 14, sh_y + 18 + fy * 10, fx, fy)
                blade(d, hx, hy, fx if side else 0.6, fy * 0.72 if not side else 0.45, 30)
            elif pose == "attack0":
                blade(d, hx, hy, -fx * 0.6 if side else 0.5, -1, 34)
                crystal(d, hx - fx * 14 + 8, hy - 26, 4, 1)  # windup glint
            else:
                blade(d, hx, hy, 0.45 if not side else fx * 0.7, 1, 30)
        elif kind == "rusher":
            if pose == "attack1":
                claws(d, hx, hy, fx if side else sgn * 0.4, fy if not side else 0.5, 18)
                if sgn == 1:
                    slash_arc(d, cx + fx * 12, sh_y + 16 + fy * 8, fx, fy)
            elif pose == "attack0":
                claws(d, hx, hy, -fx * 0.5 if side else sgn * 0.6, -1, 16)
            else:
                claws(d, hx, hy, sgn * 0.5, 1, 14)
        elif kind == "swarm":
            if pose == "attack1":
                claws(d, hx, hy, fx if side else sgn * 0.5, fy if not side else 0.4, 13)
            elif pose == "attack0":
                claws(d, hx, hy, sgn * 0.6, -1, 12)
            else:
                claws(d, hx, hy, sgn * 0.6, 1, 8)
        elif kind == "shield" and sgn == 1:  # mace
            if pose == "attack1":
                mx, my = hx + (fx * 24 if side else 16), hy + (fy * 20 if not side else 8)
                slash_arc(d, cx + fx * 12, sh_y + 18 + fy * 8, fx, fy)
            elif pose == "attack0":
                mx, my = hx + 8, hy - 24
            else:
                mx, my = hx + 6, hy + 18
            L(d, [(hx, hy), (mx, my)], SILVER_D, 4)
            d.ellipse([mx - 8, my - 8, mx + 8, my + 8], fill=BLACK3, outline=PLUM, width=2)
            for ox, oy in [(0, -11), (0, 11), (-11, 0), (11, 0), (-8, -8), (8, -8), (-8, 8), (8, 8)]:
                P(d, [(mx + ox * 0.6 - 2, my + oy * 0.6), (mx + ox, my + oy), (mx + ox * 0.6 + 2, my + oy * 0.6)], SILVER, w=1)
            crystal(d, mx, my, 4, pulse)

    # --- head ---
    hx0 = cx + fx * (4 if side else 0)
    if kind == "swarm":
        for sgn in (-1, 1):  # purple horns
            P(d, [(hx0 + sgn * 10, head_cy - 8), (hx0 + sgn * 19, head_cy - 20), (hx0 + sgn * 15, head_cy - 4)], PURP_D)
        d.ellipse([hx0 - hr, head_cy - hr, hx0 + hr, head_cy + hr], fill=SKIN, outline=PLUM, width=2)
        P(d, [(hx0 - hr, head_cy - 4), (hx0 - hr + 3, head_cy - hr), (hx0 + 2, head_cy - hr - 2),
              (hx0 + hr - 2, head_cy - 6), (hx0 + 4, head_cy - 2), (hx0 - 5, head_cy - 3)], BLACK)  # hair cap
        if not back:
            for sgn in (-1, 1):
                ex = hx0 + (sgn * 6 if not side else fx * 6)
                if side and sgn < 0:
                    continue
                d.ellipse([ex - 3, head_cy - 1, ex + 3, head_cy + 6], fill=PURP, outline=PLUM)
                d.point((ex - 1, head_cy + 1), fill=PURP_L)
            P(d, [(hx0 - 5 + fx * 5, head_cy + 9), (hx0 + 5 + fx * 5, head_cy + 9), (hx0 + fx * 5, head_cy + 13)], DARK, w=1)
            P(d, [(hx0 - 4 + fx * 5, head_cy + 9), (hx0 - 1 + fx * 5, head_cy + 9), (hx0 - 3 + fx * 5, head_cy + 13)], SILVER_L, w=1)  # fang
        crystal(d, cx, sh_y + 14, 6, pulse)  # belly crystal
    elif kind == "rusher":
        P(d, [(hx0 - hr - 2, head_cy + hr), (hx0 - hr, head_cy - hr), (hx0, head_cy - hr - 5),
              (hx0 + hr, head_cy - hr), (hx0 + hr + 2, head_cy + hr), (hx0, head_cy + hr - 4)], BLACK)  # hood
        for i, ox in enumerate((-6, 0, 6)):  # silver hair spikes
            P(d, [(hx0 + ox - 3, head_cy - hr + 2), (hx0 + ox + (fx * 4), head_cy - hr - 8), (hx0 + ox + 4, head_cy - hr + 2)], SILVER)
        if not back:
            d.ellipse([hx0 - 7 + fx * 3, head_cy - 4, hx0 + 7 + fx * 3, head_cy + 8], fill=DARK, outline=PLUM)
            for sgn in (-1, 1):
                if side and sgn != fx:
                    continue
                ex = hx0 + fx * 4 + (sgn * 4 if not side else 0)
                R(d, [ex - 2, head_cy, ex + 2, head_cy + 3], PURP_L, outline=None)
        crystal(d, cx + fx * 8, sh_y + 13, 5, pulse)
    else:  # helmets: frontline / shield
        P(d, [(hx0 - hr, head_cy + hr), (hx0 - hr, head_cy - hr + 3), (hx0 - 4, head_cy - hr - 2),
              (hx0 + 5, head_cy - hr - 2), (hx0 + hr, head_cy - hr + 3), (hx0 + hr, head_cy + hr)], BLACK3)
        P(d, [(hx0, head_cy - hr - 2), (hx0 + hr, head_cy - hr + 3), (hx0 + hr, head_cy + hr), (hx0, head_cy + hr)], BLACK2, outline=None)
        L(d, [(hx0 - hr, head_cy + hr - 3), (hx0 + hr, head_cy + hr - 3)], SILVER_D, 2)
        if kind == "frontline":  # red plume, sweeps back
            P(d, [(hx0 - 2, head_cy - hr - 2), (hx0 - fx * 14 - 4, head_cy - hr - 10),
                  (hx0 - fx * 16 - 2, head_cy - hr + 2), (hx0 + 3, head_cy - hr)], RED)
        else:  # shield: silver horns
            for sgn in (-1, 1):
                P(d, [(hx0 + sgn * (hr - 2), head_cy - 6), (hx0 + sgn * (hr + 10), head_cy - hr - 6),
                      (hx0 + sgn * hr, head_cy + 1)], SILVER)
        if not back:
            vy = head_cy + 1
            R(d, [hx0 - 7 + fx * 3, vy, hx0 + 7 + fx * 3, vy + 4], DARK, outline=None)       # visor slit
            R(d, [hx0 - 5 + fx * 3, vy + 1, hx0 + 5 + fx * 3, vy + 3], PURP_L, outline=None)  # corruption eyes
            L(d, [(hx0 + fx * 3, vy + 4), (hx0 + fx * 3, head_cy + hr - 3)], SILVER_D, 2)    # nose guard
        else:
            L(d, [(hx0 - 5, head_cy - 6), (hx0, head_cy + 2), (hx0 - 3, head_cy + hr - 2)], PURP, 2)
        if kind == "frontline":
            crystal(d, cx + fx * 6, sh_y + 13, 6, pulse)

    # --- shield in front (S/E/W) ---
    if kind == "shield" and not back:
        shield(cx + fx * 16 - (10 if not side else 0), hip_y - 10)
    return img


def draw_boss(pose):
    """Ch.1 corrupted battlefield remnant: huge husk-knight, broken banner,
    greatsword, purple core/cracks. Front facing, cell 192x256, foot (96,224)."""
    img = Image.new("RGBA", (192, 256), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    bob = 3 if pose == "idle1" else 0
    pulse = 2 if pose in ("idle1", "telegraph") else 0
    cx, foot = 96, 224
    lean = {"idle0": 0, "idle1": 0, "attack0": -6, "attack1": 8, "telegraph": 0}[pose]
    cx += lean
    sh_y, hip_y, head_cy = 78 + bob, 168, 52 + bob
    if pose == "telegraph":  # corruption ring + ground cracks at feet
        d.ellipse([cx - 72, foot - 18, cx + 72, foot + 8], outline=PURP, width=5)
        d.ellipse([cx - 52, foot - 12, cx + 52, foot + 8], outline=PURP_L, width=2)
        for ex, ey in [(-66, 4), (-40, 8), (44, 8), (68, 3), (0, 9)]:
            L(d, [(cx, foot - 2), (cx + ex // 2, foot + ey // 2), (cx + ex, foot + ey)], PURP, 3)
    # broken banner pole + tattered navy/red banner behind left shoulder
    L(d, [(cx - 50, 150), (cx - 60, 16)], SILVER_D, 5)
    P(d, [(cx - 60, 18), (cx - 26, 22), (cx - 30, 48), (cx - 42, 40), (cx - 48, 58), (cx - 58, 46)], (38, 44, 84, 255))
    L(d, [(cx - 43, 24), (cx - 43, 46)], RED_L, 5)
    L(d, [(cx - 54, 34), (cx - 32, 34)], RED_L, 5)
    crystal(d, cx - 60, 12, 6, pulse)  # corruption crystal crowning pole
    # cape
    sway = 5 if pose == "idle1" else -4 if pose == "attack1" else 0
    P(d, [(cx - 42, sh_y), (cx + 42, sh_y), (cx + 52 + sway, foot - 8), (cx + 10, foot - 22),
          (cx - 14, foot - 6), (cx - 52 + sway, foot - 16)], RED)
    P(d, [(cx - 42, sh_y), (cx - 6, sh_y), (cx - 10, foot - 18), (cx - 50, foot - 16)], RED_L, outline=None)
    # legs: massive greaves
    spread = 30 if pose in ("attack1", "telegraph") else 24
    for sgn in (-1, 1):
        bx = cx + sgn * spread
        P(d, [(cx + sgn * 14 - 13, hip_y - 8), (cx + sgn * 14 + 13, hip_y - 8),
              (bx + 13, foot - 12), (bx - 13, foot - 12)], BLACK if sgn < 0 else BLACK2)
        P(d, [(bx - 15, foot - 13), (bx + 16, foot - 13), (bx + 19, foot), (bx - 15, foot)], DARK)
        L(d, [(bx - 11, foot - 38), (bx + 11, foot - 38)], SILVER_D, 4)
        crystal(d, bx, foot - 52, 5, 0) if sgn > 0 else None  # corruption in right greave
    # torso: broad cuirass, cracked
    P(d, [(cx - 44, sh_y), (cx + 44, sh_y), (cx + 34, hip_y), (cx - 34, hip_y)], BLACK)
    P(d, [(cx - 44, sh_y), (cx - 6, sh_y), (cx - 8, hip_y), (cx - 34, hip_y)], BLACK3, outline=None)
    P(d, [(cx + 10, sh_y), (cx + 44, sh_y), (cx + 34, hip_y), (cx + 8, hip_y)], BLACK2, outline=None)
    P(d, [(cx - 13, sh_y + 6), (cx + 13, sh_y + 6), (cx + 9, hip_y + 8), (cx, hip_y + 16), (cx - 9, hip_y + 8)], RED, w=1)
    for pts in [[(cx - 30, sh_y + 18), (cx - 16, sh_y + 38), (cx - 24, sh_y + 62)],
                [(cx + 32, sh_y + 14), (cx + 20, sh_y + 36), (cx + 30, sh_y + 58)],
                [(cx - 8, hip_y - 30), (cx + 2, hip_y - 14), (cx - 4, hip_y - 2)]]:
        L(d, pts, PURP, 3)
    R(d, [cx - 36, hip_y - 10, cx + 36, hip_y], SILVER_D, w=2)
    crystal(d, cx, sh_y + 34, 13, pulse)  # big purple core (NOT Elyra white)
    # pauldrons: left oversized, right spiked
    P(d, [(cx - 66, sh_y + 26), (cx - 62, sh_y - 16), (cx - 34, sh_y - 20), (cx - 30, sh_y + 26)], SILVER_D)
    L(d, [(cx - 64, sh_y + 8), (cx - 32, sh_y + 8)], SILVER, 4)
    crystal(d, cx - 48, sh_y - 4, 7, pulse)
    P(d, [(cx + 32, sh_y + 24), (cx + 38, sh_y - 14), (cx + 62, sh_y - 10), (cx + 64, sh_y + 24)], BLACK3)
    for ox in (40, 52, 62):
        P(d, [(cx + ox - 5, sh_y - 8), (cx + ox, sh_y - 30), (cx + ox + 6, sh_y - 6)], SILVER)
    # arms + greatsword
    if pose == "telegraph":      # both hands raise sword overhead
        rh, lh = (cx + 16, 34), (cx - 2, 44)
        blade(d, rh[0], rh[1], 0.12, -1, 24, 8)
        crystal(d, cx + 22, 22, 6, 2)
        for a in range(0, 360, 45):
            import math
            ex, ey = cx + 22 + 15 * math.cos(math.radians(a)), 22 + 15 * math.sin(math.radians(a))
            L(d, [(cx + 22, 22), (ex, ey)], PURP_L, 2)
    elif pose == "attack0":      # windup: sword hauled back over right shoulder
        rh, lh = (cx + 58, sh_y - 26), (cx + 30, sh_y + 30)
        blade(d, rh[0], rh[1], 0.72, -0.82, 52, 8)
        crystal(d, cx + 82, sh_y - 62, 5, 1)
    elif pose == "attack1":      # strike: overhead chop down-forward + arc
        rh, lh = (cx + 34, sh_y + 52), (cx - 6, sh_y + 44)
        slash_arc(d, cx + 26, sh_y + 62, 0, 1)
        d.arc([cx - 54, sh_y - 2, cx + 76, sh_y + 128], 15, 165, fill=PURP, width=9)
        blade(d, rh[0], rh[1], 0.35, 0.9, 62, 8)
    else:                        # idle: sword point-down, resting
        rh, lh = (cx + 56, sh_y + 44 + bob), (cx - 54, sh_y + 48 - bob)
        blade(d, rh[0], rh[1], 0.18, 1, 78, 8)
    for (hx, hy), sgn in [(lh, -1), (rh, 1)]:
        sx0 = cx + sgn * 48
        L(d, [(sx0, sh_y + 14), ((sx0 + hx) // 2 + sgn * 6, (sh_y + hy) // 2 + 10), (hx, hy)],
          BLACK if sgn < 0 else BLACK2, 17)
        d.ellipse([hx - 9, hy - 9, hx + 9, hy + 9], fill=SILVER_D, outline=PLUM, width=2)
    # horned helm, cracked, purple visor
    hr = 23
    for sgn in (-1, 1):
        P(d, [(cx + sgn * 16, head_cy - 8), (cx + sgn * 40, head_cy - 34), (cx + sgn * 22, head_cy + 4)], SILVER)
        P(d, [(cx + sgn * 24, head_cy - 16), (cx + sgn * 34, head_cy - 26), (cx + sgn * 26, head_cy - 6)], PURP_D, outline=None)
    P(d, [(cx - hr, head_cy + hr + 6), (cx - hr, head_cy - hr + 6), (cx - 8, head_cy - hr - 4),
          (cx + 9, head_cy - hr - 4), (cx + hr, head_cy - hr + 6), (cx + hr, head_cy + hr + 6)], BLACK3)
    P(d, [(cx, head_cy - hr - 4), (cx + hr, head_cy - hr + 6), (cx + hr, head_cy + hr + 6), (cx, head_cy + hr + 6)], BLACK2, outline=None)
    P(d, [(cx - 3, head_cy - hr - 4), (cx + 4, head_cy - hr - 4), (cx + 2, head_cy - 6), (cx - 5, head_cy - 8)], RED)  # plume stub
    R(d, [cx - 15, head_cy + 2, cx + 15, head_cy + 10], DARK, outline=None)
    R(d, [cx - 11, head_cy + 4, cx + 11, head_cy + 8], PURP_L, outline=None)
    for ox in (-8, 0, 8):  # grille teeth
        L(d, [(cx + ox, head_cy + 12), (cx + ox, head_cy + hr + 4)], SILVER_D, 3)
    L(d, [(cx + 12, head_cy - 14), (cx + 7, head_cy - 2), (cx + 13, head_cy + 12)], PURP, 3)  # helm crack
    return img


def main():
    os.makedirs(OUT, exist_ok=True); os.makedirs(RES, exist_ok=True)
    os.makedirs(os.path.dirname(SHOW), exist_ok=True)
    frames = {}
    sheet = Image.new("RGBA", (96 * 16, 128 * 4), (0, 0, 0, 0))
    for r, kind in enumerate(ENEMIES):
        os.makedirs(f"{OUT}/{kind}", exist_ok=True)
        c = 0
        for direction in ["S", "E", "N", "W"]:
            for pose in POSES:
                im = draw_enemy(kind, direction, pose)
                frames[(kind, direction, pose)] = im
                im.save(f"{OUT}/{kind}/{kind}_{direction.lower()}_{pose}.png")
                sheet.alpha_composite(im, (c * 96, r * 128)); c += 1
    sheet.save(f"{OUT}/enemy_placeholder_sheet.png")
    sheet.save(f"{RES}/enemy_placeholder_sheet.png")

    boss_poses = ["idle0", "idle1", "attack0", "attack1", "telegraph"]
    os.makedirs(f"{OUT}/boss_remnant", exist_ok=True)
    bsheet = Image.new("RGBA", (192 * 5, 256), (0, 0, 0, 0))
    boss = {}
    for c, pose in enumerate(boss_poses):
        im = draw_boss(pose); boss[pose] = im
        im.save(f"{OUT}/boss_remnant/boss_remnant_s_{pose}.png")
        bsheet.alpha_composite(im, (c * 192, 0))
    bsheet.save(f"{OUT}/boss_placeholder_sheet.png")
    bsheet.save(f"{RES}/boss_placeholder_sheet.png")

    meta = {
        "status": "PLACEHOLDER - testing only, not production, not final-assets",
        "ppu": 48, "outline": "dark plum #2B1830",
        "palette": {"armour": "#22202A/#16141E/#3A3748", "silver": "#C9CDD6",
                    "dark_red_lining": "#7A1A22", "corruption_purple": "#9640DC",
                    "note": "white crystals reserved for Elyra; enemies use purple corruption only"},
        "enemy_sheet": {"file": "enemy_placeholder_sheet.png", "cell": [96, 128],
                        "foot_pivot_px_from_top_left": [48, 112],
                        "rows": ENEMIES, "cols": "S,E,N,W x idle0,idle1,attack0_windup,attack1_strike",
                        "frames_per_enemy": 16},
        "boss_sheet": {"file": "boss_placeholder_sheet.png", "cell": [192, 256],
                       "foot_pivot_px_from_top_left": [96, 224],
                       "cols": boss_poses, "facing": "S"},
    }
    with open(f"{OUT}/placeholder_enemies_metadata.json", "w") as f:
        json.dump(meta, f, indent=2)

    # ---- labelled show sheet: white panel + dark panel ----
    try:
        font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", 22)
        small = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 15)
    except Exception:
        font = small = ImageFont.load_default()
    sel = [("S", "idle0"), ("S", "attack0"), ("S", "attack1"), ("E", "idle0"),
           ("E", "attack1"), ("N", "idle0"), ("W", "attack1"), ("S", "idle1")]
    labels = {"frontline": "FrontLine\nsoldier", "rusher": "Rusher", "swarm": "Swarm\n(small)",
              "shield": "Shield", "boss": "BOSS Ch.1\nremnant x0.75"}
    LW, W = 150, 150 + 8 * 96 + 16
    panel_h = 4 * 128 + 192 + 34
    show = Image.new("RGB", (W, 64 + panel_h * 2), (24, 20, 34))
    d = ImageDraw.Draw(show)
    d.text((16, 10), "ECLIPSIA  PLACEHOLDER  -  ENEMIES + BOSS  (not production art)", font=font, fill=(255, 210, 90))
    d.text((16, 38), "cols: S idle / S windup / S strike / E idle / E strike / N idle / W strike / S idle1"
                     "   boss: idle0 idle1 windup strike telegraph", font=small, fill=(220, 215, 230))
    for pi, bg in enumerate([(250, 249, 246), (30, 27, 42)]):
        y0 = 64 + pi * panel_h
        d.rectangle([0, y0, W, y0 + panel_h], fill=bg)
        ink = (40, 30, 50) if pi == 0 else (235, 230, 245)
        d.text((16, y0 + 6), "WHITE" if pi == 0 else "DARK", font=small, fill=ink)
        for r, kind in enumerate(ENEMIES):
            y = y0 + 28 + r * 128
            d.multiline_text((14, y + 42), labels[kind], font=small, fill=ink)
            for c, (direction, pose) in enumerate(sel):
                show.paste(frames[(kind, direction, pose)], (LW + c * 96, y),
                           frames[(kind, direction, pose)])
                d.line([(LW + c * 96 + 48, y + 112), (LW + c * 96 + 48, y + 118)], fill=(255, 90, 90), width=2)
        y = y0 + 28 + 4 * 128
        d.multiline_text((14, y + 70), labels["boss"], font=small, fill=ink)
        for c, pose in enumerate(boss_poses):
            im = boss[pose].resize((144, 192), Image.NEAREST)
            show.paste(im, (LW + c * 150, y), im)
    show.save(SHOW)

    # ---- validation ----
    def check(name, im, cell, foot_y):
        a = im.getchannel("A")
        bbox = a.getbbox()
        assert im.size == cell, (name, im.size)
        assert bbox and bbox[3] <= foot_y + 14, (name, bbox)  # telegraph ring may pass foot
        px = im.load()
        purp = sum(1 for y in range(im.height) for x in range(im.width)
                   if px[x, y][3] > 0 and px[x, y][2] > 150 and px[x, y][0] > 70 and px[x, y][1] < 170)
        assert purp > 20, (name, purp)
        return bbox, purp
    for k, im in frames.items():
        check(str(k), im, (96, 128), 112)
    for k, im in boss.items():
        check(f"boss {k}", im, (192, 256), 224)
    assert sheet.size == (1536, 512) and bsheet.size == (960, 256)
    # every frame distinct from its idle0 (animation actually changes pixels)
    for kind in ENEMIES:
        base = frames[(kind, "S", "idle0")].tobytes()
        for pose in POSES[1:]:
            assert frames[(kind, "S", pose)].tobytes() != base, (kind, pose)
    print(f"OK enemies={len(frames)} (4x16) boss={len(boss)} sheet={sheet.size} "
          f"boss_sheet={bsheet.size} show={show.size}")
    for kind in ENEMIES:
        print(kind, "S idle bbox", frames[(kind, 'S', 'idle0')].getchannel('A').getbbox())
    print("boss idle bbox", boss['idle0'].getchannel('A').getbbox(),
          "telegraph bbox", boss['telegraph'].getchannel('A').getbbox())


if __name__ == "__main__":
    main()
