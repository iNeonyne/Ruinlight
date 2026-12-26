#!/usr/bin/env python3
"""Eclipsia PLACEHOLDER environment art generator (procedural PIL pixel sprites).

PLACEHOLDER ONLY - testing art, not production, not for final-assets viewer.
Style match: Elyra A porcelain mourner (silver, black/red lining, WHITE
crystals) + Western Awakening Battlefield (warm cracked stone, white marble,
navy banners with red cross, green reclaiming grass, purple corruption pools
kept distinct from white crystals / red lining).
Rules: 1px dark-plum outline, front-left light, 3-4 value ramps, no gradients/
blur/AA inside sprites, foot-centre pivot in metadata, 48 PPU.
Tiles: iso diamond 96x48. Props: 96x128 cell, foot pivot (48,120).
Deterministic (seeded per asset). Run: python3 generate_placeholder_environment.py
"""
import json, random
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageFilter

HERE = Path(__file__).resolve().parent
RES = HERE.parents[2] / "Resources" / "Placeholder"          # Assets/Resources/Placeholder
SHOW = Path.home() / "workspace/your_files/placeholder-art"

# ---- palette (hex ramps: highlight / base / shadow / deep) ----
OUT   = (43, 26, 46, 255)        # dark plum outline
STONE = [(232,217,184,255),(201,177,138,255),(154,130,102,255),(110,90,68,255)]
CRACK = (90,70,51,255)
MARBLE= [(255,255,255,255),(237,232,220,255),(207,198,180,255),(168,156,136,255)]
SILVER= [(235,238,242,255),(201,207,216,255),(158,166,178,255),(116,124,138,255)]
BLACK = [(46,40,51,255),(30,26,34,255),(18,15,22,255)]
RED   = [(201,58,69,255),(166,30,46,255),(112,18,31,255)]      # lining / banner cross only
NAVY  = [(46,64,112,255),(30,42,74,255),(19,29,54,255)]         # banner cloth only
GRASS = [(143,198,90,255),(95,160,62,255),(62,115,40,255),(44,82,32,255)]
DIRT  = [(190,150,104,255),(166,124,82,255),(132,96,60,255),(101,72,44,255)]
WOOD  = [(176,132,88,255),(140,100,62,255),(104,72,44,255),(74,50,32,255)]
GOLD  = [(246,220,140,255),(232,195,90,255),(201,154,46,255),(143,107,30,255)]
CORR  = [(199,125,255,255),(150,64,196,255),(122,47,160,255),(74,24,102,255),(46,13,66,255)]
CRYST = [(255,255,255,255),(240,238,232,255),(216,210,196,255),(176,168,150,255)]  # WHITE crystals
SHADOW= (43,26,46,80)

def canvas(w=96, h=128): return Image.new("RGBA", (w, h), (0,0,0,0))

def add_outline(img):
    """1px plum outline around opaque silhouette."""
    a = img.split()[3].point(lambda v: 255 if v > 0 else 0)
    dil = a.filter(ImageFilter.MaxFilter(3))
    edge = Image.new("RGBA", img.size, OUT)
    edge.putalpha(Image.composite(dil, Image.new("L", img.size, 0), dil))
    # keep only dilated-minus-original
    import PIL.ImageChops as C
    edge.putalpha(C.subtract(dil, a))
    out = canvas(*img.size); out.alpha_composite(edge); out.alpha_composite(img)
    return out

def contact(d, cx=48, cy=119, rx=30, ry=7):
    d.ellipse([cx-rx, cy-ry, cx+rx, cy+ry], fill=SHADOW)

def speckle(d, rng, box, colors, n, mask=None):
    for _ in range(n):
        x = rng.randint(box[0], box[2]); y = rng.randint(box[1], box[3])
        if mask is not None and mask.getpixel((x, y)) == 0: continue
        c = rng.choice(colors); s = rng.choice([1,1,2])
        d.rectangle([x, y, x+s-1, y+s-1], fill=c)

def crack_line(d, pts, color=CRACK):
    d.line(pts, fill=color, width=1)

# ================= TILES 96x48 iso diamond =================
DIA = [(48,0),(95,24),(48,47),(0,24)]
def tile_base(base):
    img = canvas(96,48); d = ImageDraw.Draw(img)
    d.polygon(DIA, fill=base)
    return img, d

def tile_finish(img):
    d = ImageDraw.Draw(img)
    d.line(DIA+[DIA[0]], fill=OUT, width=1)
    return img

def dia_mask(inset=3):
    m = Image.new("L",(96,48),0); ImageDraw.Draw(m).polygon(
        [(48,inset),(95-inset*2,24),(48,47-inset),(inset*2,24)], fill=255)
    return m

def t_stone():
    rng = random.Random(11); img,d = tile_base(STONE[1]); m = dia_mask()
    # slab seams (iso lines) + front-left light: NW half lighter
    d.polygon([(48,2),(70,13),(48,24),(26,13)], fill=STONE[0])
    d.line([(26,13),(70,13)], fill=STONE[2]); d.line([(48,2),(48,45)], fill=STONE[2])
    d.line([(14,31),(48,45),(82,31)], fill=STONE[2])
    crack_line(d, [(58,10),(64,16),(62,22),(68,27)]); crack_line(d, [(30,28),(36,33),(34,38)])
    speckle(d,rng,(8,4,88,44),[STONE[0],STONE[2],STONE[3]],90,m)
    return tile_finish(img)

def t_grass():
    rng = random.Random(12); img,d = tile_base(GRASS[1]); m = dia_mask()
    d.polygon([(48,2),(72,14),(48,26),(24,14)], fill=(112,176,72,255))
    speckle(d,rng,(6,3,90,45),[GRASS[0],GRASS[2],GRASS[3]],170,m)
    for _ in range(26):  # blades
        x=rng.randint(10,86); y=rng.randint(8,42)
        if m.getpixel((x,y)): d.line([(x,y),(x-1,y-3)], fill=GRASS[0])
    for _ in range(4):   # tiny white flowers
        x=rng.randint(16,80); y=rng.randint(10,38)
        if m.getpixel((x,y)): d.point((x,y), fill=MARBLE[0])
    return tile_finish(img)

def t_dirt():
    rng = random.Random(13); img,d = tile_base(DIRT[1]); m = dia_mask()
    d.polygon([(48,3),(74,16),(48,29),(22,16)], fill=DIRT[0])
    speckle(d,rng,(6,3,90,45),[DIRT[0],DIRT[2],DIRT[3],STONE[2]],150,m)
    for (x,y) in [(34,20),(58,28),(44,34)]:  # embedded pebbles
        d.ellipse([x,y,x+6,y+3], fill=STONE[1]); d.point((x+1,y), fill=STONE[0])
    crack_line(d, [(62,12),(68,18),(66,24)], DIRT[3])
    return tile_finish(img)

def t_sanctuary_floor():
    rng = random.Random(14); img,d = tile_base(MARBLE[1]); m = dia_mask()
    d.polygon([(48,2),(71,13),(48,25),(25,13)], fill=MARBLE[0])
    d.line([(25,13),(71,13)], fill=MARBLE[2]); d.line([(48,2),(48,45)], fill=MARBLE[2])
    d.line([(13,31),(48,45),(83,31)], fill=MARBLE[2])
    # gold inlay diamond + red lining accent corners (small)
    d.line([(48,12),(66,24),(48,36),(30,24),(48,12)], fill=GOLD[2], width=1)
    d.point((48,24), fill=RED[1]); d.rectangle([47,23,49,25], fill=RED[1])
    speckle(d,rng,(8,4,88,44),[MARBLE[0],MARBLE[2]],45,m)
    return tile_finish(img)

def t_crater():
    rng = random.Random(15); img,d = tile_base(STONE[2]); m = dia_mask()
    speckle(d,rng,(6,3,90,45),[STONE[1],STONE[3]],110,m)
    d.ellipse([20,10,76,38], fill=(74,58,46,255))          # scorched rim
    d.ellipse([27,14,69,35], fill=(46,36,34,255))          # dark bowl
    d.ellipse([36,18,60,31], fill=(28,22,24,255))
    d.arc([20,10,76,38], 110, 250, fill=STONE[0], width=2) # front-left rim light
    for pts in [[(24,16),(16,12)],[(70,15),(80,11)],[(30,34),(20,38)],[(66,34),(76,37)]]:
        crack_line(d, pts)
    speckle(d,rng,(24,12,72,36),[CORR[3],(120,90,60,255)],14,m)  # faint corruption flecks
    return tile_finish(img)

# ================= PROPS 96x128, foot (48,120) =================
def p_column():
    img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=26)
    d.polygon([(24,112),(72,112),(76,120),(20,120)], fill=MARBLE[2])   # plinth
    d.rectangle([26,104,70,112], fill=MARBLE[1])
    d.rectangle([32,34,64,104], fill=MARBLE[1])                          # shaft
    d.rectangle([32,34,42,104], fill=MARBLE[0])                          # front-left light
    d.rectangle([56,34,64,104], fill=MARBLE[2])
    for x in (44,50): d.line([(x,38),(x,100)], fill=MARBLE[2])
    d.rectangle([28,26,68,34], fill=MARBLE[1]); d.rectangle([28,26,40,34], fill=MARBLE[0])  # capital
    d.polygon([(28,26),(44,14),(58,20),(68,26)], fill=MARBLE[1])         # broken top
    crack_line(d,[(52,40),(48,58),(54,74),(50,92)], MARBLE[3])
    rng=random.Random(21)
    for _ in range(16):  # vine reclaiming
        x=rng.randint(30,40); y=rng.randint(44,104)
        d.ellipse([x,y,x+4,y+3], fill=rng.choice(GRASS[1:3]))
    return add_outline(img)

def p_banner():
    img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=20)
    d.rectangle([45,10,50,120], fill=WOOD[2]); d.rectangle([45,10,46,120], fill=WOOD[0])
    d.ellipse([43,4,52,13], fill=SILVER[1]); d.point((45,6), fill=SILVER[0])  # finial
    d.rectangle([24,16,74,20], fill=WOOD[1])                                   # crossbar
    d.polygon([(26,20),(72,20),(72,78),(60,68),(49,80),(38,68),(26,78)], fill=NAVY[1])
    d.polygon([(26,20),(40,20),(40,72),(26,78)], fill=NAVY[0])                 # front-left light
    d.rectangle([56,20,72,76], fill=NAVY[2])
    d.rectangle([45,30,53,62], fill=RED[1]); d.rectangle([35,40,63,48], fill=RED[1])  # red cross
    d.rectangle([45,30,47,62], fill=RED[0])
    d.polygon([(20,112),(76,112),(80,120),(16,120)], fill=STONE[2])           # stone foot
    return add_outline(img)

def p_wagon():
    img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=38)
    d.line([(70,88),(90,104)], fill=WOOD[2], width=3); d.line([(66,96),(86,112)], fill=WOOD[2], width=3)  # shafts
    d.polygon([(12,58),(72,58),(78,92),(18,92)], fill=WOOD[1])                 # bed
    d.polygon([(12,58),(34,58),(36,92),(18,92)], fill=WOOD[0])
    for y in (68,78): d.line([(15,y),(75,y)], fill=WOOD[3])
    for x in (30,46,62): d.line([(x,59),(x+2,91)], fill=WOOD[2])
    d.rectangle([20,40,44,58], fill=STONE[1]); d.line([(20,49),(44,49)], fill=STONE[3])   # crate
    d.polygon([(46,58),(52,38),(66,42),(70,58)], fill=BLACK[0])                # dark cloth bundle
    d.polygon([(52,38),(58,40),(56,58),(46,58)], fill=RED[2])                  # red lining edge
    for cx in (28,64):                                                          # wheels
        d.ellipse([cx-13,86,cx+13,112], fill=WOOD[2]); d.ellipse([cx-9,90,cx+9,108], fill=WOOD[1])
        d.line([(cx-9,99),(cx+9,99)], fill=WOOD[3]); d.line([(cx,90),(cx,108)], fill=WOOD[3])
        d.ellipse([cx-3,96,cx+3,102], fill=SILVER[2])
    return add_outline(img)

def _canopy(d,rng,cx,cy,r):
    for (ox,oy,rr) in [(0,0,r),(-r//2,r//3,r*2//3),(r//2,r//3,r*2//3),(0,-r//2,r*2//3)]:
        d.ellipse([cx+ox-rr,cy+oy-rr,cx+ox+rr,cy+oy+rr], fill=GRASS[2])
    for _ in range(46):  # cluster volume: light top-left, dark bottom-right
        x=rng.randint(cx-r, cx+r); y=rng.randint(cy-r, cy+r)
        if (x-cx)**2+(y-cy)**2 > r*r: continue
        c = GRASS[0] if (x<cx and y<cy) else (GRASS[3] if (x>cx and y>cy) else GRASS[1])
        d.ellipse([x,y,x+5,y+4], fill=c)

def p_tree():
    rng=random.Random(24); img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=30)
    d.polygon([(42,120),(46,72),(50,72),(55,120)], fill=WOOD[2])
    d.polygon([(42,120),(46,72),(48,72),(47,120)], fill=WOOD[0])
    d.line([(48,78),(30,58)], fill=WOOD[2], width=4); d.line([(49,74),(66,54)], fill=WOOD[2], width=4)
    d.polygon([(38,120),(58,120),(62,124),(34,124)], fill=WOOD[3])  # roots
    _canopy(d,rng,48,38,30); _canopy(d,rng,26,56,16); _canopy(d,rng,70,56,16)
    return add_outline(img)

def p_bush():
    rng=random.Random(25); img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=32,cy=118)
    _canopy(d,rng,48,96,24); _canopy(d,rng,26,106,14); _canopy(d,rng,70,106,14)
    for _ in range(7):
        x=rng.randint(28,68); y=rng.randint(82,110); d.point((x,y), fill=MARBLE[0])
    return add_outline(img)

def p_grass_tuft():
    rng=random.Random(26); img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=24,cy=118,ry=5)
    for i in range(17):
        x=24+i*3+rng.randint(-1,1); h=rng.randint(22,44); lean=rng.randint(-7,7)
        c=GRASS[0] if x<48 else GRASS[1]
        d.polygon([(x-2,120),(x+2,120),(x+lean,120-h)], fill=c)
        d.line([(x,120),(x+lean,120-h)], fill=GRASS[2])
    d.point((36,92), fill=MARBLE[0]); d.point((62,98), fill=MARBLE[0])
    return add_outline(img)

def p_rubble():
    rng=random.Random(27); img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=36)
    blocks=[([(14,120),(20,94),(44,88),(50,120)],STONE[1]),
            ([(44,120),(50,82),(74,90),(82,120)],MARBLE[1]),
            ([(30,120),(38,104),(58,102),(62,120)],STONE[2]),
            ([(58,120),(66,104),(84,110),(86,120)],STONE[1])]
    for pts,c in blocks:
        d.polygon(pts, fill=c)
        d.polygon([pts[0],pts[1],(pts[1][0]+8,pts[1][1]+6),(pts[0][0]+8,pts[0][1])], fill=STONE[0] if c!=MARBLE[1] else MARBLE[0])
    crack_line(d,[(56,88),(60,100),(56,112)], MARBLE[3])
    speckle(d,rng,(20,94,80,116),[STONE[3],GRASS[2]],26)
    return add_outline(img)

def p_grave():
    img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=28)
    d.ellipse([18,108,78,124], fill=DIRT[1]); d.ellipse([24,108,60,118], fill=GRASS[1])  # mound
    d.rounded_rectangle([32,44,64,112], radius=14, fill=MARBLE[1])
    d.rounded_rectangle([32,44,44,112], radius=10, fill=MARBLE[0])
    d.rectangle([56,52,64,112], fill=MARBLE[2])
    d.rectangle([45,60,51,86], fill=MARBLE[3]); d.rectangle([39,68,57,74], fill=MARBLE[3])  # engraved cross
    crack_line(d,[(58,84),(54,96),(58,106)], MARBLE[3])
    rng=random.Random(28)
    for _ in range(10):
        x=rng.randint(24,72); y=rng.randint(108,118); d.line([(x,y),(x-1,y-4)], fill=GRASS[0])
    d.point((30,110), fill=MARBLE[0]); d.point((66,112), fill=MARBLE[0])
    return add_outline(img)

def p_shrine():
    img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=36)
    d.polygon([(14,112),(82,112),(88,120),(8,120)], fill=MARBLE[2])
    d.rectangle([20,102,76,112], fill=MARBLE[1]); d.rectangle([20,102,34,112], fill=MARBLE[0])
    for x in (26,62):  # pillars
        d.rectangle([x,52,x+8,102], fill=MARBLE[1]); d.rectangle([x,52,x+3,102], fill=MARBLE[0])
        d.rectangle([x-2,46,x+10,52], fill=GOLD[1])
    d.polygon([(18,46),(48,28),(78,46)], fill=GOLD[1])                 # golden pediment
    d.polygon([(18,46),(48,28),(48,46)], fill=GOLD[0])
    d.ellipse([42,34,54,46], fill=GOLD[2]); d.ellipse([45,37,51,43], fill=MARBLE[0])
    d.polygon([(36,102),(38,66),(48,58),(58,66),(60,102)], fill=BLACK[1])  # dark niche
    d.polygon([(38,66),(44,62),(44,102),(36,102)], fill=RED[2])             # red lining drape
    d.polygon([(48,62),(54,76),(48,94),(42,76)], fill=CRYST[0])            # WHITE crystal
    d.polygon([(48,62),(54,76),(48,94)], fill=CRYST[2])
    d.line([(48,62),(48,94)], fill=SILVER[2])
    for x in (30,64): d.rectangle([x,94,x+3,102], fill=MARBLE[0]); d.point((x+1,92), fill=GOLD[0])  # candles
    return add_outline(img)

def p_corruption_pool():
    rng=random.Random(30); img=canvas(); d=ImageDraw.Draw(img)
    d.ellipse([6,88,90,122], fill=CORR[3])
    d.ellipse([12,92,84,119], fill=CORR[2])
    d.ellipse([24,97,72,115], fill=CORR[4])
    d.arc([6,88,90,122], 100, 260, fill=CORR[0], width=2)   # bright rim, front-left
    for (x,y,r) in [(30,102,4),(58,108,5),(66,100,3),(42,111,3)]:
        d.ellipse([x-r,y-r//2,x+r,y+r//2], fill=CORR[1]); d.point((x-1,y-1), fill=CORR[0])
    for pts in [[(14,104),(4,108)],[(82,104),(92,100)],[(48,119),(46,126)]]:  # tendrils
        d.line(pts, fill=CORR[2], width=3)
    speckle(d,rng,(14,94,82,116),[CORR[0],CORR[1]],26)
    return add_outline(img)

def p_crystal_cluster():
    img=canvas(); d=ImageDraw.Draw(img); contact(d,rx=30)
    d.polygon([(18,120),(30,104),(66,104),(80,120)], fill=STONE[2])  # rock base
    d.polygon([(18,120),(30,104),(44,104),(40,120)], fill=STONE[1])
    shards=[(48,34,15),(30,58,11),(66,54,12),(40,72,9),(58,76,8)]    # cx, tip y, half-width
    for cx,tip,hw in shards:
        base=112
        d.polygon([(cx-hw,base),(cx,tip),(cx+hw,base)], fill=CRYST[1])
        d.polygon([(cx-hw,base),(cx,tip),(cx,base)], fill=CRYST[0])   # front-left facet lit
        d.polygon([(cx,tip),(cx+hw,base),(cx,base)], fill=CRYST[2])
        d.line([(cx,tip),(cx,base)], fill=SILVER[2])
    for (x,y) in [(24,48),(74,40),(62,88)]:  # sparkles
        d.line([(x-3,y),(x+3,y)], fill=GOLD[0]); d.line([(x,y-3),(x,y+3)], fill=GOLD[0])
    return add_outline(img)

ASSETS = [  # name, kind, fn, foot pivot, footprint/collision role
 ("tile_stone","tile",t_stone,(48,24),"walkable"),
 ("tile_grass","tile",t_grass,(48,24),"walkable"),
 ("tile_dirt_path","tile",t_dirt,(48,24),"walkable"),
 ("tile_sanctuary_floor","tile",t_sanctuary_floor,(48,24),"walkable"),
 ("tile_crater","tile",t_crater,(48,24),"walkable_slow_or_blocked_authored"),
 ("prop_column","prop",p_column,(48,120),"blocking_footprint_1tile"),
 ("prop_banner","prop",p_banner,(48,120),"blocking_small_footprint"),
 ("prop_wagon","prop",p_wagon,(48,120),"blocking_footprint_2tile_authored"),
 ("prop_tree","prop",p_tree,(48,120),"blocking_trunk_only_canopy_occluder"),
 ("prop_bush","prop",p_bush,(48,120),"soft_blocking_or_decor_authored"),
 ("prop_grass_tuft","prop",p_grass_tuft,(48,120),"decor_walkthrough"),
 ("prop_rubble","prop",p_rubble,(48,120),"blocking_footprint_1tile"),
 ("prop_grave","prop",p_grave,(48,120),"blocking_small_footprint"),
 ("prop_sanctuary_shrine","prop",p_shrine,(48,120),"blocking_landmark_interact"),
 ("prop_corruption_pool","prop",p_corruption_pool,(48,120),"hazard_zone_authored_not_walkable_default"),
 ("prop_white_crystal_cluster","prop",p_crystal_cluster,(48,120),"blocking_small_footprint"),
]

def font(sz,bold=False):
    p=f"/usr/share/fonts/truetype/dejavu/DejaVuSans{'-Bold' if bold else ''}.ttf"
    try: return ImageFont.truetype(p,sz)
    except Exception: return ImageFont.load_default()

def main():
    HERE.mkdir(parents=True,exist_ok=True); RES.mkdir(parents=True,exist_ok=True); SHOW.mkdir(parents=True,exist_ok=True)
    meta=[]; imgs={}
    for name,kind,fn,pivot,role in ASSETS:
        im=fn(); imgs[name]=im
        im.save(HERE/f"{name}.png")
        meta.append({"id":name,"file":f"{name}.png","kind":kind,"status":"PLACEHOLDER",
            "size_px":list(im.size),"ppu":48,"pivot_px":list(pivot),
            "pivot_normalized":[round(pivot[0]/im.width,4),round(1-pivot[1]/im.height,4)],
            "sort":"foot_y","collision_role":role,"light":"front-left","outline":"1px dark plum #2B1A2E"})
    # Resources sheet: clean 4x4 grid of 96x128 cells (tiles centred), transparent
    sheet=canvas(96*4,128*4)
    for i,(name,kind,_,_,_) in enumerate(ASSETS):
        im=imgs[name]; x=(i%4)*96; y=(i//4)*128
        sheet.alpha_composite(im,(x+(96-im.width)//2, y+(128-im.height)//2 if kind=="tile" else y))
    sheet.save(RES/"environment_placeholder_sheet.png")
    (HERE/"environment_placeholder.json").write_text(json.dumps(
        {"status":"PLACEHOLDER","ppu":48,"sheet":"Resources/Placeholder/environment_placeholder_sheet.png",
         "sheet_grid":{"cols":4,"rows":4,"cell_px":[96,128],"order":[a[0] for a in ASSETS]},
         "assets":meta},indent=2)+"\n")
    # Show sheet: labelled, white panel + dark panel, 2x nearest
    S=2; cw,ch=96*S+12,128*S+34; W=cw*4+12; panel_h=44+ch*4+8
    show=Image.new("RGB",(W,panel_h*2),(255,255,255)); d=ImageDraw.Draw(show)
    for panel,(bg,fg) in enumerate([((255,255,255),(30,26,34)),((24,20,30),(240,238,232))]):
        oy=panel*panel_h; d.rectangle([0,oy,W,oy+panel_h],fill=bg)
        d.text((12,oy+8),f"PLACEHOLDER - Eclipsia environment (NOT production) - {'white' if panel==0 else 'dark'}",
               font=font(22,True),fill=(166,30,46) if panel==0 else (246,220,140))
        for i,(name,kind,_,_,_) in enumerate(ASSETS):
            im=imgs[name].resize((imgs[name].width*S,imgs[name].height*S),Image.NEAREST)
            x=12+(i%4)*cw; y=oy+44+(i//4)*ch
            show.paste(im,(x+(96*S-im.width)//2,y+(128*S-im.height)//2 if kind=="tile" else y),im)
            d.text((x,y+128*S+6),name,font=font(15),fill=fg)
    show.save(SHOW/"environment-sheet.png")
    # ---- validation ----
    total=blue=teal=0; report=[]
    for name,kind,_,_,_ in ASSETS:
        im=Image.open(HERE/f"{name}.png"); px=list(im.getdata())
        opaque=[p for p in px if p[3]>10]; transp=sum(1 for p in px if p[3]==0)
        assert im.size==((96,48) if kind=="tile" else (96,128)), (name,im.size)
        assert transp>0 and opaque, name
        assert any(p[:3]==OUT[:3] for p in opaque), f"no plum outline {name}"
        for r,g,b,a in opaque:
            total+=1
            if b>r+40 and b>g+20: blue+=1
            if g>r+30 and b>r+30 and abs(g-b)<60: teal+=1
        report.append(f"{name}: {im.size} opaque={len(opaque)} transparent={transp}")
    print("\n".join(report))
    print(f"assets={len(ASSETS)} tiles={sum(1 for a in ASSETS if a[1]=='tile')} props={sum(1 for a in ASSETS if a[1]=='prop')}")
    print(f"blue-dominant={blue/total:.2%} teal={teal/total:.2%} (navy banner is the only blue; limit 5%)")
    assert blue/total<0.05 and teal/total<0.01
    print("VALIDATION PASS")

if __name__=="__main__": main()
