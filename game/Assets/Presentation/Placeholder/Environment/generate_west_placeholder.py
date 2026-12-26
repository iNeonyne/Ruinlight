#!/usr/bin/env python3
"""Eclipsia PLACEHOLDER West-map props/tiles (procedural PIL pixel sprites).

PLACEHOLDER ONLY - greybox/testing art, not production, not for the Final
Assets Space, not a Unity screenshot. Companion to
generate_placeholder_environment.py (same palette, 1px dark-plum outline,
front-left light, 48 PPU, foot pivot (48,120) in a 96x128 cell, tiles are
96x48 iso diamonds centred in their cell). Fills the West kinds that used
to render grey quads: house (Briarford/Millow/Veywatch variants), signpost,
gate, wall/fence segments, generic villager marker, dead tree, market
stall, PURPLE corruption crystal (white crystals stay Elyra's), plus
zone tiles (field, corruption ground, village plaza, graves ground, road).

Deterministic (seeded per asset). Regenerates: individual PNGs + .meta in
this folder, Resources/Placeholder/west_placeholder_sheet.png (+.meta),
west_placeholder.json, and the labelled contact sheet under
~/workspace/your_files/west-placeholder/ (PIL replica, light + dark +
zone vignettes; NOT a Unity screenshot).
Run: python3 generate_west_placeholder.py
"""
import hashlib, json, random, uuid
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import PIL.ImageChops as C

HERE = Path(__file__).resolve().parent
RES = HERE.parents[2] / "Resources" / "Placeholder"
SHOW = Path.home() / "workspace/your_files/west-placeholder"

# ---- palette: identical ramps to generate_placeholder_environment.py ----
OUT   = (43, 26, 46, 255)
STONE = [(232,217,184,255),(201,177,138,255),(154,130,102,255),(110,90,68,255)]
CRACK = (90,70,51,255)
MARBLE= [(255,255,255,255),(237,232,220,255),(207,198,180,255),(168,156,136,255)]
SILVER= [(235,238,242,255),(201,207,216,255),(158,166,178,255),(116,124,138,255)]
BLACK = [(46,40,51,255),(30,26,34,255),(18,15,22,255)]
RED   = [(201,58,69,255),(166,30,46,255),(112,18,31,255)]   # lining/banner cross only
NAVY  = [(46,64,112,255),(30,42,74,255),(19,29,54,255)]     # banner cloth only
GRASS = [(143,198,90,255),(95,160,62,255),(62,115,40,255),(44,82,32,255)]
DIRT  = [(190,150,104,255),(166,124,82,255),(132,96,60,255),(101,72,44,255)]
WOOD  = [(176,132,88,255),(140,100,62,255),(104,72,44,255),(74,50,32,255)]
GOLD  = [(246,220,140,255),(232,195,90,255),(201,154,46,255),(143,107,30,255)]
CORR  = [(199,125,255,255),(150,64,196,255),(122,47,160,255),(74,24,102,255),(46,13,66,255)]
CRYST = [(255,255,255,255),(240,238,232,255),(216,210,196,255),(176,168,150,255)]
SHADOW= (43,26,46,80)
CREAM = [(246,236,214,255),(232,214,182,255),(198,174,140,255),(158,134,102,255)]
STRAW = [(240,214,140,255),(222,186,102,255),(186,148,70,255),(142,108,48,255)]
ROOF  = [(150,84,62,255),(122,64,48,255),(92,46,36,255),(66,32,26,255)]

def canvas(w=96, h=128): return Image.new("RGBA", (w, h), (0,0,0,0))

def add_outline(img):
    a = img.split()[3].point(lambda v: 255 if v > 0 else 0)
    dil = a.filter(ImageFilter.MaxFilter(3))
    edge = Image.new("RGBA", img.size, OUT)
    edge.putalpha(C.subtract(dil, a))
    out = canvas(*img.size); out.alpha_composite(edge); out.alpha_composite(img)
    return out

def contact(d, cx=48, cy=119, rx=32, ry=7):
    d.ellipse([cx-rx, cy-ry, cx+rx, cy+ry], fill=SHADOW)

def speckle(d, rng, box, colors, n, mask=None):
    for _ in range(n):
        x = rng.randint(box[0], box[2]); y = rng.randint(box[1], box[3])
        if mask is not None and mask.getpixel((x, y)) == 0: continue
        c = rng.choice(colors); s = rng.choice([1,1,2])
        d.rectangle([x, y, x+s-1, y+s-1], fill=c)

# ================= TILES 96x48 iso diamond =================
DIA = [(48,0),(95,24),(48,47),(0,24)]
def tile_base(base):
    img = canvas(96,48); d = ImageDraw.Draw(img)
    d.polygon(DIA, fill=base)
    return img, d

def tile_finish(img):
    # Clip every detail to the diamond so tiles seam cleanly in the grid.
    mask = Image.new("L", (96,48), 0)
    ImageDraw.Draw(mask).polygon(DIA, fill=255)
    img.putalpha(C.multiply(img.split()[3], mask))
    d = ImageDraw.Draw(img)
    d.line(DIA+[DIA[0]], fill=OUT, width=1)
    return img

def dia_mask(inset=3):
    m = Image.new("L",(96,48),0); ImageDraw.Draw(m).polygon(
        [(48,inset),(95-inset*2,24),(48,47-inset),(inset*2,24)], fill=255)
    return m

def t_field():
    """Millow crop field: green-gold furrows along one iso axis."""
    rng = random.Random(41); img,d = tile_base(GRASS[1]); m = dia_mask()
    for i in range(-4, 5):  # furrow bands parallel to NE edge
        y0 = 24 + i*6
        d.line([(0, y0-24), (48, y0), (96, y0-24)], fill=STRAW[1] if i % 2 else GRASS[2], width=3)
    speckle(d,rng,(6,3,90,45),[GRASS[0],STRAW[0],GRASS[3]],130,m)
    for _ in range(18):  # wheat heads
        x=rng.randint(12,84); y=rng.randint(8,40)
        if m.getpixel((x,y)): d.line([(x,y),(x,y-4)], fill=STRAW[0]); d.point((x-1,y-4), fill=GOLD[0])
    return tile_finish(img)

def t_corruption_ground():
    """Corruption front ground: dark plum-purple, bright flecks, NO white."""
    rng = random.Random(42); img,d = tile_base(CORR[4]); m = dia_mask()
    d.polygon([(48,2),(72,14),(48,26),(24,14)], fill=CORR[3])
    d.line([(20,30),(38,24),(52,30),(70,22)], fill=CORR[1], width=1)
    d.line([(34,38),(48,32),(62,37)], fill=CORR[2], width=1)
    speckle(d,rng,(6,3,90,45),[CORR[0],CORR[1],CORR[2],BLACK[0]],120,m)
    for (x,y) in [(30,18),(58,26),(44,34)]:  # glowing pools flecks
        d.ellipse([x,y,x+7,y+3], fill=CORR[1]); d.point((x+2,y), fill=CORR[0])
    return tile_finish(img)

def t_village_plaza():
    """Briarford/Millow packed-earth plaza: warm, worn centre."""
    rng = random.Random(43); img,d = tile_base(DIRT[0]); m = dia_mask()
    d.polygon([(48,2),(72,14),(48,26),(24,14)], fill=CREAM[1])
    d.ellipse([30,14,66,34], fill=DIRT[1])
    d.ellipse([38,18,58,30], fill=DIRT[0])
    speckle(d,rng,(6,3,90,45),[STONE[0],DIRT[2],CREAM[2]],110,m)
    for (x,y) in [(22,24),(70,20),(48,38)]:
        d.ellipse([x,y,x+5,y+3], fill=STONE[1])
    return tile_finish(img)

def t_graves_ground():
    """Battlefield graves: pale ash-green, quiet, small stones."""
    rng = random.Random(44); img,d = tile_base((122,138,96,255)); m = dia_mask()
    d.polygon([(48,2),(72,14),(48,26),(24,14)], fill=(140,154,110,255))
    speckle(d,rng,(6,3,90,45),[(104,120,80,255),(158,168,128,255),SILVER[2]],120,m)
    for (x,y) in [(28,20),(62,16),(44,32),(70,30)]:
        d.rectangle([x,y,x+3,y+4], fill=MARBLE[2]); d.point((x,y), fill=MARBLE[0])
    for _ in range(10):  # sparse pale grass
        x=rng.randint(12,84); y=rng.randint(8,40)
        if m.getpixel((x,y)): d.line([(x,y),(x-1,y-3)], fill=(158,168,128,255))
    return tile_finish(img)

def t_road():
    """Banner Road: worn dirt track, edge stones, pale centre wear."""
    rng = random.Random(45); img,d = tile_base(DIRT[1]); m = dia_mask()
    d.polygon([(48,2),(74,15),(48,28),(22,15)], fill=DIRT[0])
    d.line([(8,20),(48,40),(88,20)], fill=CREAM[2], width=2)   # wheel wear
    d.line([(8,28),(48,48),(88,28)], fill=DIRT[2], width=1)
    speckle(d,rng,(6,3,90,45),[DIRT[0],DIRT[2],STONE[1]],110,m)
    for (x,y) in [(14,17),(78,17),(30,38),(64,38)]:  # edge stones
        d.ellipse([x,y,x+6,y+3], fill=STONE[1]); d.point((x+1,y), fill=STONE[0])
    return tile_finish(img)

# ================= PROPS 96x128, foot (48,120) =================
def _house(wall, roof, trim, seed, timber=False, banner=False, sacks=False):
    rng = random.Random(seed); img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=38)
    # side wall (right, darker = away from front-left light) for volume
    d.polygon([(78,74),(90,64),(90,110),(78,120)], fill=wall[2])
    # front wall
    d.rectangle([14,74,78,120], fill=wall[1])
    d.rectangle([14,74,34,120], fill=wall[0])            # front-left light
    d.rectangle([62,74,78,120], fill=wall[2])
    # stone foot
    d.rectangle([12,114,92,120], fill=STONE[2]); d.rectangle([12,114,40,120], fill=STONE[1])
    if timber:
        for x in (14,30,46,62,76): d.rectangle([x,74,x+3,114], fill=WOOD[2])
        d.rectangle([14,74,78,77], fill=WOOD[2]); d.rectangle([14,94,78,97], fill=WOOD[3])
    # roof: gable front + side slope
    d.polygon([(46,26),(90,64),(78,74),(46,44)], fill=roof[2])   # side slope dark
    d.polygon([(8,76),(46,26),(84,76)], fill=roof[1])
    d.polygon([(8,76),(46,26),(46,76)], fill=roof[0])            # lit slope
    for i in range(4):  # shingle rows
        y = 44 + i*9; inset = (76-y)//2
        d.line([(14+inset//2, y+14),(78-inset//2, y+14)], fill=roof[2])
    d.rectangle([43,22,49,30], fill=trim[1])                     # ridge cap
    # door (dark, red lining edge rationed) + step
    d.rectangle([40,92,54,120], fill=BLACK[1]); d.rectangle([40,92,43,120], fill=RED[2])
    d.point((51,106), fill=GOLD[0])
    # windows: warm gold light, plum frames
    for (x,y) in [(20,84),(62,84)]:
        d.rectangle([x,y,x+11,y+13], fill=WOOD[3])
        d.rectangle([x+2,y+2,x+9,y+11], fill=GOLD[0])
        d.line([(x+5,y+2),(x+5,y+11)], fill=WOOD[3])
    d.rectangle([82,82,88,94], fill=GOLD[1])                     # side window
    if banner:  # Veywatch: navy banner by the door, small red cross
        d.rectangle([58,78,70,102], fill=NAVY[1])
        d.rectangle([62,84,66,96], fill=RED[1]); d.rectangle([59,88,69,92], fill=RED[1])
    if sacks:   # Millow: grain sacks + barrel by the wall
        d.ellipse([16,104,30,120], fill=STRAW[1]); d.ellipse([24,108,36,120], fill=STRAW[2])
        d.rectangle([64,104,76,120], fill=WOOD[1]); d.line([(64,110),(76,110)], fill=WOOD[3])
    speckle(d,rng,(16,78,76,112),[wall[2],wall[0]],36)
    return add_outline(img)

def p_house_briarford(): return _house(CREAM, ROOF, GOLD, 51)
def p_house_millow():    return _house(CREAM, STRAW, WOOD, 52, timber=True, sacks=True)
def p_house_veywatch():  return _house(SILVER, [(96,102,118,255),(74,80,96,255),(54,58,72,255),(38,40,52,255)], SILVER, 53, banner=True)  # slate roof; navy stays banner-only

def p_signpost():
    img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=20)
    d.polygon([(30,112),(66,112),(70,120),(26,120)], fill=STONE[2])
    d.rectangle([44,38,52,116], fill=WOOD[1]); d.rectangle([44,38,47,116], fill=WOOD[0])
    d.rectangle([42,32,54,40], fill=WOOD[2])                     # cap
    d.polygon([(48,46),(82,46),(90,54),(82,62),(48,62)], fill=WOOD[0])  # board ->
    d.polygon([(48,66),(16,66),(8,74),(16,82),(48,82)], fill=WOOD[1])   # board <-
    d.rectangle([74,50,82,58], fill=NAVY[0])                     # route paint
    d.rectangle([14,70,22,78], fill=GOLD[1])
    d.point((48,54), fill=BLACK[0]); d.point((48,74), fill=BLACK[0])
    return add_outline(img)

def p_gate():
    """Marble gate (Aldenmere vista / resonance): pylons, lintel, banner."""
    rng = random.Random(54); img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=40)
    d.rectangle([34,58,62,120], fill=BLACK[2])                   # dark opening
    d.rectangle([34,58,40,120], fill=BLACK[0])
    for x in (12,66):                                            # pylons
        d.rectangle([x,44,x+18,120], fill=MARBLE[1])
        d.rectangle([x,44,x+6,120], fill=MARBLE[0])
        d.rectangle([x+13,44,x+18,120], fill=MARBLE[2])
        d.rectangle([x-2,36,x+20,46], fill=MARBLE[1])            # capital
        d.rectangle([x-2,112,x+20,120], fill=STONE[2])           # foot
    d.rectangle([8,26,88,40], fill=MARBLE[1])                    # lintel
    d.rectangle([8,26,40,40], fill=MARBLE[0]); d.rectangle([70,26,88,40], fill=MARBLE[2])
    d.rectangle([8,38,88,42], fill=GOLD[2])                      # gold trim
    d.polygon([(40,42),(56,42),(56,72),(48,66),(40,72)], fill=NAVY[1])  # banner
    d.rectangle([46,48,50,62], fill=RED[1]); d.rectangle([42,52,54,56], fill=RED[1])
    for i in range(10):  # vine on left pylon
        x=rng.randint(13,26); y=rng.randint(50,108)
        d.ellipse([x,y,x+4,y+3], fill=GRASS[1])
    return add_outline(img)

def p_wall():
    """Marble/stone wall segment (repeated along long footprints)."""
    rng = random.Random(55); img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=40)
    d.rectangle([6,58,90,120], fill=STONE[1])
    d.rectangle([6,58,34,120], fill=STONE[0])                    # front-left light
    d.rectangle([66,58,90,120], fill=STONE[2])
    d.rectangle([4,50,92,60], fill=MARBLE[1])                    # cap stones
    d.rectangle([4,50,36,60], fill=MARBLE[0]); d.rectangle([68,50,92,60], fill=MARBLE[2])
    for y in (76,94,110): d.line([(6,y),(90,y)], fill=STONE[3])
    for (x,y) in [(24,60),(52,76),(36,94),(68,60),(80,94)]:
        d.line([(x,y),(x,y+16)], fill=STONE[3])
    d.line([(58,66),(64,78),(60,90)], fill=CRACK)                # crack
    for i in range(8):
        x=rng.randint(8,84); y=rng.randint(62,112)
        d.ellipse([x,y,x+4,y+3], fill=GRASS[1] if i%2 else GRASS[2])
    return add_outline(img)

def p_fence():
    img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=40)
    for x in (10,32,54,76):                                      # posts
        d.rectangle([x,72,x+7,120], fill=WOOD[1]); d.rectangle([x,72,x+3,120], fill=WOOD[0])
        d.polygon([(x-1,74),(x+3,66),(x+8,74)], fill=WOOD[2])
    d.rectangle([6,82,90,89], fill=WOOD[0]); d.rectangle([6,100,90,107], fill=WOOD[1])
    d.rectangle([60,82,90,89], fill=WOOD[1]); d.rectangle([60,100,90,107], fill=WOOD[2])
    return add_outline(img)

def p_marker():
    """Generic villager marker (Alba/Vey/Tomas stand-in, NOT a character):
    hooded cloak, porcelain face, no twin-tails, no white crystal."""
    img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=18)
    d.polygon([(48,44),(66,66),(70,120),(26,120),(30,66)], fill=BLACK[0])  # cloak
    d.polygon([(48,44),(40,66),(34,120),(26,120),(30,66)], fill=(62,54,68,255))
    d.polygon([(48,58),(58,72),(56,120),(48,120)], fill=RED[2])  # lining edge
    d.ellipse([38,30,58,54], fill=BLACK[1])                      # hood
    d.ellipse([41,34,55,52], fill=CREAM[0])                      # porcelain face
    d.point((45,42), fill=BLACK[2]); d.point((51,42), fill=BLACK[2])
    d.rectangle([64,62,68,118], fill=WOOD[2])                    # staff
    d.ellipse([62,54,70,64], fill=GOLD[1])                       # lamp head
    d.point((65,57), fill=GOLD[0])
    return add_outline(img)

def p_tree_dead():
    rng = random.Random(56); img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=26)
    d.polygon([(42,120),(54,120),(51,74),(45,74)], fill=BLACK[0])
    d.polygon([(42,120),(47,120),(46,74),(45,74)], fill=(62,54,68,255))
    branches = [((48,80),(24,52)),((48,74),(70,44)),((47,86),(30,66)),
                ((49,82),(74,64)),((48,74),(46,38)),((24,52),(14,40)),
                ((70,44),(80,34)),((46,38),(36,26)),((74,64),(86,58))]
    for a,b in branches: d.line([a,b], fill=BLACK[0], width=4)
    for a,b in branches: d.line([a,b], fill=(62,54,68,255), width=1)
    for (x,y) in [(20,48),(72,50),(44,32),(60,66)]:              # corruption flecks
        d.point((x,y), fill=CORR[0]); d.point((x+2,y+2), fill=CORR[1])
    d.polygon([(36,120),(60,120),(64,124),(32,124)], fill=WOOD[3])  # roots
    return add_outline(img)

def p_stall():
    img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=38)
    d.rectangle([14,88,82,120], fill=WOOD[1])                    # counter
    d.rectangle([14,88,34,120], fill=WOOD[0]); d.rectangle([64,88,82,120], fill=WOOD[2])
    d.line([(14,102),(82,102)], fill=WOOD[3])
    for x in (16,76): d.rectangle([x,52,x+5,92], fill=WOOD[2])   # poles
    for i in range(6):                                           # striped canopy
        x0 = 8 + i*14
        d.polygon([(x0,58),(x0+14,58),(x0+18,44),(x0+4,44)],
                  fill=CREAM[0] if i%2==0 else ROOF[1])
    d.rectangle([8,56,90,62], fill=CREAM[1])
    for (x,c) in [(22,GOLD[1]),(36,GRASS[1]),(50,STRAW[1]),(64,RED[1])]:  # goods
        d.ellipse([x,80,x+12,92], fill=c)
    d.rectangle([58,104,72,118], fill=STONE[1])                  # crate
    return add_outline(img)

def p_crystal_corruption():
    """PURPLE corruption crystal cluster - never white (Elyra's colour)."""
    img = canvas(); d = ImageDraw.Draw(img)
    contact(d, rx=32)
    d.polygon([(18,120),(30,104),(66,104),(80,120)], fill=CORR[4])
    shards=[(48,30,15),(30,54,11),(66,50,12),(40,70,9),(58,74,8)]
    for cx,tip,hw in shards:
        base=112
        d.polygon([(cx-hw,base),(cx,tip),(cx,base)], fill=CORR[0])   # lit facet
        d.polygon([(cx,base),(cx,tip),(cx+hw,base)], fill=CORR[2])
        d.line([(cx,tip),(cx,base)], fill=CORR[1])
    for (x,y) in [(24,44),(74,40),(62,86)]:
        d.point((x,y), fill=CORR[0])
    return add_outline(img)

ASSETS = [  # name, kind, fn, pivot_px, collision role (authored data owns it)
 ("prop_house_briarford","prop",p_house_briarford,(48,120),"blocking_house_footprint_authored"),
 ("prop_house_millow","prop",p_house_millow,(48,120),"blocking_house_footprint_authored"),
 ("prop_house_veywatch","prop",p_house_veywatch,(48,120),"blocking_house_footprint_authored"),
 ("prop_signpost","prop",p_signpost,(48,120),"blocking_small_footprint"),
 ("prop_gate_marble","prop",p_gate,(48,120),"blocking_gate_footprint_authored"),
 ("prop_wall_marble","prop",p_wall,(48,120),"blocking_wall_segment_repeated_along_footprint"),
 ("prop_fence_wood","prop",p_fence,(48,120),"blocking_fence_segment_repeated_along_footprint"),
 ("prop_marker_villager","prop",p_marker,(48,120),"decor_marker_nonblocking_authored"),
 ("prop_tree_dead","prop",p_tree_dead,(48,120),"blocking_trunk_only_canopy_occluder"),
 ("prop_stall_market","prop",p_stall,(48,120),"blocking_stall_footprint_authored"),
 ("prop_crystal_corruption","prop",p_crystal_corruption,(48,120),"blocking_small_footprint"),
 ("tile_field","tile",t_field,(48,24),"walkable"),
 ("tile_corruption_ground","tile",t_corruption_ground,(48,24),"walkable_hazard_visual_authored"),
 ("tile_village_plaza","tile",t_village_plaza,(48,24),"walkable"),
 ("tile_graves_ground","tile",t_graves_ground,(48,24),"walkable"),
 ("tile_road","tile",t_road,(48,24),"walkable"),
]

META = """fileFormatVersion: 2
guid: {guid}
TextureImporter:
  internalIDToNameTable:
  - first:
      213: {internal}
    second: {name}_0
  externalObjects: {{}}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 0
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 1
  alignment: 9
  spritePivot: {{x: {px}, y: {py}}}
  spritePixelsToUnits: 48
  spriteBorder: {{x: 0, y: 0, z: 0, w: 0}}
  spriteGenerateFallbackPhysicsShape: 1
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationDetail: -1
  textureType: 8
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  swizzle: 50462976
  cookieLightType: 0
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  - serializedVersion: 4
    buildTarget: Standalone
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  - serializedVersion: 4
    buildTarget: Android
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spriteSheet:
    serializedVersion: 2
    sprites:
    - serializedVersion: 2
      name: {name}_0
      rect:
        serializedVersion: 2
        x: 0
        y: 0
        width: {w}
        height: {h}
      alignment: 0
      pivot: {{x: 0, y: 0}}
      border: {{x: 0, y: 0, z: 0, w: 0}}
      customData: 
      outline: []
      physicsShape: []
      tessellationDetail: -1
      bones: []
      spriteID: {sprite_id}
      internalID: {internal}
      vertices: []
      indices: 
      edges: []
      weights: []
    outline: []
    customData: 
    physicsShape: []
    bones: []
    spriteID: {sprite_id2}
    internalID: 0
    vertices: []
    indices: 
    edges: []
    weights: []
    secondaryTextures: []
    spriteCustomMetadata:
      entries: []
    nameFileIdTable: {{}}
  mipmapLimitGroupName: 
  pSDRemoveMatte: 0
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""

def write_meta(path, name, w, h, pivot):
    guid = uuid.uuid5(uuid.NAMESPACE_URL, "eclipsia-placeholder-west/" + name).hex
    digest = hashlib.md5(("eclipsia-west-" + name).encode()).hexdigest()
    internal = -int(digest[:15], 16)
    Path(str(path) + ".meta").write_text(META.format(
        guid=guid, name=name, w=w, h=h, internal=internal,
        px=round(pivot[0]/w, 4), py=round(1-pivot[1]/h, 4),
        sprite_id=digest, sprite_id2=hashlib.md5((digest+"b").encode()).hexdigest()))

def font(sz, bold=False):
    p = f"/usr/share/fonts/truetype/dejavu/DejaVuSans{'-Bold' if bold else ''}.ttf"
    try: return ImageFont.truetype(p, sz)
    except Exception: return ImageFont.load_default()

def main():
    HERE.mkdir(parents=True, exist_ok=True); RES.mkdir(parents=True, exist_ok=True)
    SHOW.mkdir(parents=True, exist_ok=True)
    meta, imgs = [], {}
    for name, kind, fn, pivot, role in ASSETS:
        im = fn(); imgs[name] = im
        im.save(HERE / f"{name}.png")
        write_meta(HERE / f"{name}.png", name, im.width, im.height, pivot)
        meta.append({"id": name, "file": f"{name}.png", "kind": kind,
            "status": "PLACEHOLDER", "size_px": list(im.size), "ppu": 48,
            "pivot_px": list(pivot),
            "pivot_normalized": [round(pivot[0]/im.width,4), round(1-pivot[1]/im.height,4)],
            "sort": "foot_y", "collision_role": role, "light": "front-left",
            "outline": "1px dark plum #2B1A2E"})
    # Resources sheet: clean 4x4 grid of 96x128 cells (tiles centred)
    sheet = canvas(96*4, 128*4)
    for i, (name, kind, _, _, _) in enumerate(ASSETS):
        im = imgs[name]; x, y = (i%4)*96, (i//4)*128
        sheet.alpha_composite(im, (x+(96-im.width)//2,
                                   y+(128-im.height)//2 if kind=="tile" else y))
    sheet.save(RES / "west_placeholder_sheet.png")
    write_meta(RES / "west_placeholder_sheet.png", "west_placeholder_sheet",
               sheet.width, sheet.height, (192, 256))
    (HERE / "west_placeholder.json").write_text(json.dumps(
        {"status": "PLACEHOLDER", "ppu": 48,
         "sheet": "Resources/Placeholder/west_placeholder_sheet.png",
         "sheet_grid": {"cols": 4, "rows": 4, "cell_px": [96,128],
                        "order": [a[0] for a in ASSETS]},
         "assets": meta}, indent=2) + "\n")

    # ---- contact sheet: light panel + dark panel + zone vignettes ----
    # PIL replica only (sprites pasted on tile diamonds), NOT Unity.
    env = {}
    for n in ("prop_tree","prop_grave","prop_banner","prop_sanctuary_shrine",
              "prop_corruption_pool","prop_white_crystal_cluster","tile_grass",
              "tile_stone","prop_column","prop_rubble"):
        p = HERE / f"{n}.png"
        if p.exists(): env[n] = Image.open(p).convert("RGBA")
    allimgs = dict(env); allimgs.update(imgs)
    S = 2; cw, ch = 96*S+12, 128*S+34; W = cw*4+12; panel_h = 46+ch*4+8
    vig_h = 430
    show = Image.new("RGB", (W, panel_h*2+vig_h), (255,255,255))
    d = ImageDraw.Draw(show)
    for panel, (bg, fg) in enumerate([((255,255,255),(30,26,34)),
                                      ((24,20,30),(240,238,232))]):
        oy = panel*panel_h; d.rectangle([0,oy,W,oy+panel_h], fill=bg)
        d.text((12,oy+8), "PLACEHOLDER - West map props/tiles (NOT production, PIL replica) - "
               + ("light" if panel==0 else "dark"),
               font=font(20,True), fill=(166,30,46) if panel==0 else (246,220,140))
        for i, (name, kind, _, _, _) in enumerate(ASSETS):
            im = imgs[name].resize((imgs[name].width*S, imgs[name].height*S), Image.NEAREST)
            x, y = 12+(i%4)*cw, oy+46+(i//4)*ch
            show.paste(im, (x+(96*S-im.width)//2,
                            y+(128*S-im.height)//2 if kind=="tile" else y), im)
            d.text((x, y+128*S+6), name, font=font(15), fill=fg)
    # Zone vignettes: iso tile patch + props sorted back-to-front (foot Y).
    oy = panel_h*2
    d.rectangle([0,oy,W,oy+vig_h], fill=(34,30,42))
    d.text((12,oy+8), "PLACEHOLDER zone vignettes (PIL replica, not a Unity screenshot)",
           font=font(20,True), fill=(246,220,140))
    scenes = [
        ("briarford", "tile_village_plaza", ["prop_house_briarford","prop_stall_market","prop_marker_villager","prop_tree","prop_fence_wood"]),
        ("millow", "tile_field", ["prop_house_millow","prop_stall_market","prop_signpost","prop_tree","prop_fence_wood"]),
        ("banner_road", "tile_road", ["prop_banner","prop_signpost","prop_sanctuary_shrine","prop_banner","prop_tree"]),
        ("graves", "tile_graves_ground", ["prop_grave","prop_tree_dead","prop_grave","prop_white_crystal_cluster","prop_grave"]),
        ("corruption_front", "tile_corruption_ground", ["prop_crystal_corruption","prop_tree_dead","prop_corruption_pool","prop_column","prop_crystal_corruption"]),
        ("aldenmere_approach", "tile_stone", ["prop_gate_marble","prop_column","prop_banner","prop_rubble","prop_wall_marble"]),
    ]
    vw = W//3
    for si, (zone, tile, props) in enumerate(scenes):
        vx, vy = (si%3)*vw, oy+42+(si//3)*((vig_h-42)//2)
        d.text((vx+12, vy), zone, font=font(17,True), fill=(240,238,232))
        t = allimgs[tile].resize((96,48), Image.NEAREST)
        for gy in range(3):
            for gx in range(3):
                px = vx+vw//2 + (gx-gy)*48 - 48
                py = vy+64 + (gx+gy)*24
                show.paste(t, (px,py), t)
        spots = [(0.18,0.42),(0.38,0.30),(0.58,0.40),(0.78,0.28),(0.48,0.55)]
        order = sorted(range(len(props)), key=lambda i: spots[i][1])
        for i in order:
            im = allimgs[props[i]]
            scale = 0.85 if "house" in props[i] or "gate" in props[i] else 0.62
            im2 = im.resize((int(im.width*scale), int(im.height*scale)), Image.NEAREST)
            px = vx + int(spots[i][0]*vw) - im2.width//2
            py = vy + 36 + int(spots[i][1]*150) - im2.height + 40
            show.paste(im2, (px,py), im2)
    show.save(SHOW / "west-placeholder-contact-sheet.png")

    # ---- validation ----
    total = blue = teal = 0; report = []
    for name, kind, _, _, _ in ASSETS:
        im = Image.open(HERE / f"{name}.png"); px = list(im.getdata())
        opaque = [p for p in px if p[3] > 10]; transp = sum(1 for p in px if p[3] == 0)
        assert im.size == ((96,48) if kind=="tile" else (96,128)), (name, im.size)
        assert transp > 0 and opaque, name
        assert any(p[:3] == OUT[:3] for p in opaque), f"no plum outline {name}"
        for r,g,b,a in opaque:
            total += 1
            if b > r+40 and b > g+20: blue += 1
            if g > r+30 and b > r+30 and abs(g-b) < 60: teal += 1
        report.append(f"{name}: {im.size} opaque={len(opaque)} transparent={transp}")
    print("\n".join(report))
    print(f"assets={len(ASSETS)} tiles={sum(1 for a in ASSETS if a[1]=='tile')} "
          f"props={sum(1 for a in ASSETS if a[1]=='prop')}")
    print(f"blue-dominant={blue/total:.2%} teal={teal/total:.2%} "
          f"(navy banner/roof only; limit 5%)")
    assert blue/total < 0.05 and teal/total < 0.01
    print("VALIDATION PASS")
    print("contact sheet:", SHOW / "west-placeholder-contact-sheet.png")

if __name__ == "__main__": main()
