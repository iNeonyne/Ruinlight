#!/usr/bin/env python3
"""Eclipsia Ch1 VFX flipbooks — procedural recipe (seed fixed, palette-snapped).
Authored 1x, PPU 48, hard pixel edges, alpha quantised to steps. No blur/AA
(glow/shadow sprites excepted per SPEC).
Palette semantics: white=crystal, gold=Radiance/sanctuary edge, purple=corruption ONLY,
red=enemy telegraph ONLY. Production-CANDIDATE: needs in-engine + POCO + Neonyne verdict.

QC fix pass (QC-VFX.md, 2026-12-26):
- ALL effects normal-alpha (no additive): opaque plum/dark edge carries white/gold
  on white/marble; preview composite == in-game composite.
- Dawnbrand cell 160x160, two genuinely crossing crescent arcs, >=6px margins, no ring.
- Telegraph/boss shapes are classified per-pixel in GROUND space through the IsoMath
  2:1 projection, so fill can never spill outside the outline: drawn == true shape.
  Cone authored facing ground SE (screen-east), lane ground E (iso parallelogram); other facings are re-authored
  parametrically from this recipe in ground space, NEVER bitmap-rotated (SPEC s1).
- Boss impact = black-violet/magenta only, ground-projected inside the telegraph shape.
- Analysis outline = plum-backed cyan-white iso footprint, readable on white+dark.
- V-04 split into one-item-per-sheet sliceable sprites; fade mask art removed
  (occluder fade is material alpha in engine, see JSON occluder_fade).
- V-03: gate seam white-gold (no purple), tapered wisps, 12f defeat dispersal sheet,
  8f soft glow, safe-boundary ring with diamond tick icons.
"""
import math, json, os, random
from PIL import Image, ImageDraw, ImageFont

OUT = os.path.dirname(os.path.abspath(__file__))
PPU = 48
# palette
W=(255,255,255); WS=(244,241,234); WD=(216,220,232); PLUM=(26,15,36)
GOLD=(255,217,138); GOLDM=(242,193,78); GOLDD=(217,164,65)
RED=(255,90,78); REDB=(255,122,92); REDP=(255,209,194); REDD=(176,32,28)  # dark coral edge step (>=3:1 on marble)
PUR=(217,70,239); PURM=(109,40,217); PURD=(76,29,149); BLACKC=(30,16,51); EYE=(240,171,252)
CYAN=(140,220,245)  # analysis, plum-backed (never a signal colour)
rng=random.Random(20261226)

def img(w,h): return Image.new("RGBA",(w,h),(0,0,0,0))
def px(im,x,y,c,a=255):
    if 0<=x<im.width and 0<=y<im.height:
        if a>=255: im.putpixel((int(x),int(y)),c+(255,))
        else:
            old=im.getpixel((int(x),int(y)))
            if a>old[3]: im.putpixel((int(x),int(y)),c+(a,))
def rect(im,x0,y0,x1,y1,c,a=255):
    for y in range(int(y0),int(y1)+1):
        for x in range(int(x0),int(x1)+1): px(im,x,y,c,a)
def line(im,x0,y0,x1,y1,c,a=255,w=1):
    n=max(abs(x1-x0),abs(y1-y0),1)
    for i in range(int(n)+1):
        x=x0+(x1-x0)*i/n; y=y0+(y1-y0)*i/n
        for dy in range(-(w//2),w//2+1):
            for dx in range(-(w//2),w//2+1): px(im,round(x+dx),round(y+dy),c,a)
def poly(im,pts,c,a=255):
    d=ImageDraw.Draw(im); d.polygon(pts,fill=c+(a,))
def shard(im,cx,cy,h,c=W,edge=PLUM,a=255,w=None):
    """White crystal shard: elongated diamond, plum edge, lavender shade facet."""
    w=w or max(4,h//2)
    for y in range(-h,h+1):
        t=1-abs(y)/max(h,1); half=int(round(w*t))
        for x in range(-half,half+1):
            col=c
            if abs(x)>=half-0 and half>1: col=edge
            elif x>0: col=WD if c==W else c
            elif x<0 and c==W: col=WS
            px(im,cx+x,cy+y,col,a)
    px(im,cx,cy-h,c,255); px(im,cx,cy+h,WD if c==W else c,a)
def sparkle(im,cx,cy,r,c,a=255):
    for i in range(-r,r+1):
        px(im,cx+i,cy,c,a); px(im,cx,cy+i,c,a)
    for i in range(1,r//2+1):
        px(im,cx+i,cy+i,c,a); px(im,cx-i,cy-i,c,a); px(im,cx+i,cy-i,c,a); px(im,cx-i,cy+i,c,a)
def ellipse_ring(im,cx,cy,rx,ry,c,a=255,w=2):
    for y in range(int(cy-ry-w),int(cy+ry+w)+1):
        for x in range(int(cx-rx-w),int(cx+rx+w)+1):
            d=math.hypot((x-cx)/max(rx,1),(y-cy)/max(ry,1))
            if abs(d-1)*min(rx,ry)<=w/2+0.4: px(im,x,y,c,a)
def ellipse_fill(im,cx,cy,rx,ry,c,a):
    for y in range(int(cy-ry),int(cy+ry)+1):
        for x in range(int(cx-rx),int(cx+rx)+1):
            if ((x-cx)/rx)**2+((y-cy)/ry)**2<=1: px(im,x,y,c,a)
def rays(im,cx,cy,r0,r1,n,c,a=255,phase=0,w=2,skip=()):
    for i in range(n):
        if i in skip: continue
        ang=phase+2*math.pi*i/n
        line(im,cx+math.cos(ang)*r0,cy+math.sin(ang)*r0,cx+math.cos(ang)*r1,cy+math.sin(ang)*r1,c,a,w)
def dots(im,pts,c,a=255,s=2):
    for (x,y) in pts: rect(im,x,y,x+s-1,y+s-1,c,a)
def bezier(p0,pc,p1,n=36):
    pts=[]
    for i in range(n+1):
        t=i/n; u=1-t
        pts.append((u*u*p0[0]+2*u*t*pc[0]+t*t*p1[0], u*u*p0[1]+2*u*t*pc[1]+t*t*p1[1]))
    return pts
def curve_band(im,pts,th_max,reveal=1.0,alpha=255,core=W,edge=GOLDM,shade=WD,outline=PLUM):
    """Tapered crescent band along a polyline: plum outline / gold edge / white core.
    Normal-alpha; opaque outline+edge so it reads on white, marble and dark alike."""
    import numpy as np
    xs=[p[0] for p in pts]; ys=[p[1] for p in pts]; pad=th_max
    x0=max(0,int(min(xs)-pad)); x1=min(im.width-1,int(max(xs)+pad))
    y0=max(0,int(min(ys)-pad)); y1=min(im.height-1,int(max(ys)+pad))
    gx,gy=np.meshgrid(np.arange(x0,x1+1,dtype=float),np.arange(y0,y1+1,dtype=float))
    best=np.full(gx.shape,1e18); bt=np.zeros(gx.shape); bside=np.ones(gx.shape)
    nseg=len(pts)-1
    for i in range(nseg):
        ax,ay=pts[i]; bx,by=pts[i+1]; vx,vy=bx-ax,by-ay; L2=vx*vx+vy*vy or 1
        t=np.clip(((gx-ax)*vx+(gy-ay)*vy)/L2,0,1)
        d=np.hypot(gx-(ax+vx*t),gy-(ay+vy*t))
        m=d<best
        best=np.where(m,d,best); bt=np.where(m,(i+t)/nseg,bt)
        bside=np.where(m,np.sign(vx*(gy-ay)-vy*(gx-ax)),bside)
    th=th_max*(0.22+0.78*np.sin(np.pi*np.clip(bt,0.02,0.98))**0.65)
    f=np.where(th>0,best/np.maximum(th/2,0.01),9)
    mask=(bt<=reveal)&(best<=th/2)
    arr=np.array(im)
    sub=arr[y0:y1+1,x0:x1+1]
    for cond,col,a in [(mask&(f>0.84),outline,255),(mask&(f>0.60)&(f<=0.84),edge,255),
                       (mask&(f>0.28)&(f<=0.60),core,alpha),
                       (mask&(f<=0.28)&(bside>0),shade,alpha),
                       (mask&(f<=0.28)&(bside<=0),core,alpha)]:
        write=cond&((a>=255)|(sub[:,:,3]<a))
        sub[write]=col+(a,)
    arr[y0:y1+1,x0:x1+1]=sub
    im.paste(Image.fromarray(arr,"RGBA"),(0,0))
    return pts[min(len(pts)-1,int(reveal*(len(pts)-1)))]

# ---- iso ground projection (IsoMath.GroundToRender, screen y down) ----
# render = (gx-gy, -(gx+gy)/2) in ground px (48px = 1 unit). Inverse below.
def screen_to_ground(sx,sy,cx,cy):
    dx,dy=sx-cx,sy-cy
    return ((dx-2*dy)/2.0, (-dx-2*dy)/2.0)
SE=(math.sqrt(0.5),-math.sqrt(0.5))   # ground SE unit vector -> screen-east
NE=(math.sqrt(0.5), math.sqrt(0.5))   # ground NE unit vector -> screen-north

def tele_pixel(kind,gx,gy):
    """Classify a ground-space point vs the TRUE telegraph shape.
    Returns None outside, else (edge, fill_coord) where fill_coord 0..1 is
    progress from origin/back to the true boundary. Geometry = GEOMETRY dict."""
    g=GEOMETRY[kind]
    if kind in ("circle","targeted","slam"):
        d=math.hypot(gx,gy); R=g["radius_ground_px"]
        if d>R: return None
        return (d>R-g["edge_ground_px"], d/R)
    if kind=="ring":
        d=math.hypot(gx,gy); R,ri=g["radius_ground_px"],g["inner_radius_ground_px"]
        if d>R or d<ri: return None
        return (d>R-g["edge_ground_px"] or d<ri+g["edge_ground_px"], (d-ri)/(R-ri))
    if kind in ("cone","sweep"):
        ax,ay=g["apex_ground_px"]; px_,py_=gx-ax,gy-ay
        along=px_*SE[0]+py_*SE[1]; across=px_*NE[0]+py_*NE[1]
        d=math.hypot(along,across); R=g["radius_ground_px"]; half=math.radians(g["half_angle_deg"])
        if along<0 or d>R: return None
        ang=math.atan2(abs(across),along)
        if ang>half: return None
        edge = d>R-g["edge_ground_px"] or (d>4 and ang>half-g["edge_ground_px"]/max(d,1))
        return (edge, d/R)
    if kind=="lane":  # along ground +x (east), across ground y: iso parallelogram
        along=gx; across=gy
        L,Wd=g["length_ground_px"],g["width_ground_px"]
        if abs(along)>L/2 or abs(across)>Wd/2: return None
        edge = abs(along)>L/2-g["edge_ground_px"] or abs(across)>Wd/2-g["edge_ground_px"]
        return (edge,(along+L/2)/L)
    raise ValueError(kind)

GEOMETRY={
 # enemy telegraph, cell 96x48, pivot centre (48,24). Scale sprite uniformly by
 # true_radius_units / (radius_ground_px/48); drawn boundary == true boundary.
 "circle":  dict(shape="circle",radius_ground_px=30,edge_ground_px=2.4),
 "cone":    dict(shape="sector",apex_ground_px=[-18,18],radius_ground_px=52,half_angle_deg=35,edge_ground_px=2.4,facing="ground SE (screen-east)"),
 "lane":    dict(shape="lane",length_ground_px=56,width_ground_px=24,edge_ground_px=2.4,facing="ground E (iso parallelogram)"),
 "ring":    dict(shape="ring",radius_ground_px=30,inner_radius_ground_px=16,edge_ground_px=2.4),
 "targeted":dict(shape="circle",radius_ground_px=24,edge_ground_px=2.4),
 # boss, cell 192x96, pivot (96,48)
 "sweep":   dict(shape="sector",apex_ground_px=[-36,36],radius_ground_px=104,half_angle_deg=35,edge_ground_px=3.6,facing="ground SE (screen-east)"),
 "slam":    dict(shape="circle",radius_ground_px=60,edge_ground_px=3.6),
}

def draw_telegraph(im,kind,cx,cy,fill_t,lock=False):
    """Fill + outline from ONE ground-space classification: spill is impossible.
    Edge = opaque dark-coral step inside the true boundary; lock = pale inner
    band + ticks ON the boundary (inside), never outside the shape."""
    for y in range(im.height):
        for x in range(im.width):
            gx,gy=screen_to_ground(x,y,cx,cy)
            hit=tele_pixel(kind,gx,gy)
            if hit is None: continue
            edge,fc=hit
            if edge:
                px(im,x,y,REDD,255)
            elif lock and fc>0.86:
                px(im,x,y,REDP,255)
            else:
                a=180 if fc<=fill_t else 90
                # iso seams on lane (ground grid lines) show projection, clipped inside
                if kind=="lane" and (abs(gx%12)<1.0 or abs(gy%12)<1.0):
                    px(im,x,y,(214,64,52),max(a,150))
                else:
                    px(im,x,y,RED,a)
    if lock:  # boundary ticks, drawn inward from the true edge
        for angd in range(0,360,45):
            a=math.radians(angd)
            if kind in ("circle","targeted","slam","ring"):
                R=GEOMETRY[kind]["radius_ground_px"]
                gx,gy=math.cos(a)*(R-5),math.sin(a)*(R-5)
                sx,sy=cx+(gx-gy),cy-(gx+gy)/2
                rect(im,int(sx)-1,int(sy)-1,int(sx)+1,int(sy)+1,REDP,255)

def draw_corruption_impact(im,kind,cx,cy,stage):
    """Boss impact: black-violet/magenta ONLY, ground-projected inside the same
    true shape as its telegraph. No white, no gold (Radiance language)."""
    for y in range(im.height):
        for x in range(im.width):
            gx,gy=screen_to_ground(x,y,cx,cy)
            hit=tele_pixel(kind,gx,gy)
            if hit is None: continue
            edge,fc=hit
            if edge: col=PUR
            elif fc<0.38: col=BLACKC
            elif fc<0.68: col=PURD
            elif fc<0.90: col=PURM
            else: col=PUR
            # cracks: ground-space spokes / grid, clipped inside shape
            th=math.atan2(gy,gx)
            if not edge and fc>0.25 and abs(math.sin(6*th+stage))<0.14: col=PUR
            if not edge and (abs((gx+stage*7)%18)<1.2 and abs(gy%14)<6): col=PURM if col==BLACKC else col
            px(im,x,y,col,[255,235,180][stage])

# ---------------- V-01 ----------------
def fx_dawnbrand():
    """Two crossing Radiance crescents in a 160x160 cell (was clipped 160x128).
    Arc A sweeps top->bottom, arc B bottom->top; they cross east of Elyra.
    No ring (ring language belongs to finisher/level-up). Normal-alpha."""
    frames=[]
    A=bezier((46,20),(124,44),(118,140)); B=bezier((46,140),(124,116),(118,20))
    r1=[0.35,0.62,0.86,1,1,1,1,1]; r2=[0,0.28,0.58,0.86,1,1,1,1]
    th=[14,18,22,26,26,20,14,9]; al=[210,255,255,255,255,235,190,130]
    for i in range(8):
        im=img(160,160)
        if r2[i]>0: curve_band(im,B,th[i]-3,r2[i],al[i],core=WS,edge=GOLD)
        tip=curve_band(im,A,th[i],r1[i],al[i])
        if 2<=i<=5:  # straight radiance rays from the crossing point, inside cell
            for angd in (-50,-25,0,25,50):
                a=math.radians(angd)
                line(im,104+math.cos(a)*16,80+math.sin(a)*16,104+math.cos(a)*34,80+math.sin(a)*34,GOLD,235,3)
        shard(im,int(tip[0]),int(tip[1]),9,a=al[i])
        if i>=4: dots(im,[(126+((j*9)%24),44+((j*27+i*7)%72)) for j in range(6)],GOLD,190,2)
        frames.append(im)
    return frames

def fx_dual():
    """4-hit chain, distinct silhouette per hit: down-arc / reverse-arc /
    thrust-cross (X) / finisher crossing crescents. Normal-alpha, margins>=8."""
    frames=[]
    reveal=[0.32,0.58,0.84,1,1,1]; al=[215,255,255,255,205,130]; th=[13,17,20,20,15,9]
    for hit in range(4):
        for i in range(6):
            im=img(128,128)
            if hit==0:
                tip=curve_band(im,bezier((32,18),(106,32),(94,110)),th[i],reveal[i],al[i])
                shard(im,int(tip[0]),int(tip[1]),8,a=al[i])
            elif hit==1:
                tip=curve_band(im,bezier((32,110),(106,96),(94,18)),th[i],reveal[i],al[i],core=WS,edge=GOLD)
                shard(im,int(tip[0]),int(tip[1]),8,a=al[i])
            elif hit==2:
                curve_band(im,[(36,32),(64,64),(96,96)],th[i]-4,reveal[i],al[i])
                curve_band(im,[(36,96),(64,64),(96,32)],th[i]-4,reveal[i],al[i],core=WS,edge=GOLD)
                if i>=2: sparkle(im,64,64,7,W,al[i])
            else:
                curve_band(im,bezier((38,16),(110,42),(102,112)),th[i],reveal[i],al[i])
                curve_band(im,bezier((38,112),(110,86),(102,16)),th[i]-3,reveal[i],al[i],core=WS,edge=GOLD)
                if i in (3,4):
                    for k in range(6):
                        a=2*math.pi*k/6+0.4; shard(im,int(88+math.cos(a)*20),int(64+math.sin(a)*20),7,a=al[i])
            if i>=3: dots(im,[(92+((j*9+i*5)%26),36+((j*21)%56)) for j in range(4)],GOLD,190,2)
            frames.append(im)
    return frames

def fx_dash():
    frames=[]
    for i in range(5):
        im=img(96,64); al=[140,220,255,200,110][i]; ln=[36,60,78,72,52][i]
        for k,(dy,w,c) in enumerate([(-13,4,WS),(-6,7,W),(2,6,WS),(9,4,GOLD)]):
            y=32+dy+((i+k)%2)
            for x in range(88-ln,89):
                t=(x-(88-ln))/ln
                if t<0.15 and (x%3==0): continue
                for yy in range(y,y+max(1,int(w*t))): px(im,x,yy,c,al if t>0.4 else min(al,140))
        shard(im,84,32,13,a=al); shard(im,62,22,8,a=min(al,200)); shard(im,44,42,7,a=min(al,160))
        line(im,16,54,86,54,GOLDD,min(al,160),2)
        frames.append(im)
    return frames

def blade(im,cx,cy,ang_deg,dim=False,cracked=False):
    """Segmented white blade: 4 tapered shard-segments, visible gaps, pointed tip.
    Same silhouette in every state (dim/cracked only change facet + hairline)."""
    a=math.radians(ang_deg); ux,uy=math.cos(a),math.sin(a); vx,vy=-uy,ux
    for seg in range(4):
        d0=5+seg*10; d1=d0+7  # 3px gap between segments
        hw0=5.2-seg*0.95; hw1=hw0-0.75
        def P(d,hw): return (cx+ux*d+vx*hw, cy+uy*d+vy*hw)
        poly(im,[P(d0-1.2,hw0+1.2),P(d1+1.2,hw1+1.2),P(d1+1.2,-hw1-1.2),P(d0-1.2,-hw0-1.2)],PLUM)
        poly(im,[P(d0,hw0),P(d1,hw1),P(d1,-hw1),P(d0,-hw0)],(196,202,218) if dim else W)
        poly(im,[P(d0,hw0*0.15),P(d1,hw1*0.15),P(d1,-hw1),P(d0,-hw0)],(170,175,190) if dim else WD)
        if cracked and seg==1:  # hairline crack only, blade stays readable
            line(im,*P(d0+2,hw0-0.5),*P(d0+4.5,-hw0+0.5),PLUM,255,1)
    # pointed tip
    def P(d,hw): return (cx+ux*d+vx*hw, cy+uy*d+vy*hw)
    poly(im,[P(44,3.4),P(54,0),P(44,-3.4)],PLUM)
    poly(im,[P(44.8,2.2),P(52.6,0),P(44.8,-2.2)],(196,202,218) if dim else W)

def fx_blades():
    frames=[]
    for i in range(6):  # row0 assembly: orbit -> two blade lines (0.35s morph)
        im=img(64,96); t=i/5
        for k in range(6):
            a=2*math.pi*k/6; ox,oy=32+math.cos(a)*20,48+math.sin(a)*20
            side=-1 if k<3 else 1; bx,by=32+side*13,24+(k%3)*24
            if i<4: shard(im,int(ox+(bx-ox)*t),int(oy+(by-oy)*t),9)
        if i>=4:
            blade(im,19,82,-82); blade(im,45,82,-98)
            if i==4:
                for k in range(4): sparkle(im,16+k*11,30+((k*13)%18),3,GOLD,230)
        frames.append(im)
    for st in ("bright","cracked","dim","core_glow","repair","lowhp"):  # row1: blade silhouette in EVERY state
        im=img(64,96)
        if st=="core_glow":
            ellipse_ring(im,32,50,22,22,GOLD,210,3); sparkle(im,32,50,8,W,255)
            blade(im,19,84,-82); blade(im,45,84,-98)
        elif st=="repair":
            blade(im,19,84,-82,dim=True); blade(im,45,84,-98,dim=True)
            for k in range(6): sparkle(im,14+k*8,72-((k*17)%44),3,GOLD,255)
        elif st=="lowhp":  # dim + drooped + hairline crack, still two blades, NO red
            blade(im,17,80,-64,dim=True,cracked=True); blade(im,47,80,-116,dim=True,cracked=True)
            ellipse_ring(im,32,52,24,18,WD,150,2)
        else:
            blade(im,19,84,-82,dim=(st=="dim"),cracked=(st=="cracked"))
            blade(im,45,84,-98,dim=(st=="dim"),cracked=(st=="cracked"))
        frames.append(im)
    for i in range(6):  # row2 idle orbit LAYOUT REFERENCE (orbit is procedural in engine, SPEC V-01)
        im=img(64,96); ph=2*math.pi*i/6
        ellipse_ring(im,32,46,23,15,GOLD,100,1)
        for k in range(6):
            a=ph+2*math.pi*k/6
            shard(im,int(32+math.cos(a)*23),int(46+math.sin(a)*15+3*math.sin(ph*2+k)),10)
        frames.append(im)
    return frames

def fx_death():
    frames=[]
    base=[(48,34,16),(30,52,10),(66,52,10),(40,74,8),(58,74,8),(48,92,7)]
    for i in range(10):
        im=img(96,128)
        if i<5:
            t=i/4
            for k,(x,y,h) in enumerate(base):
                if k/6 < t*0.9:
                    dots(im,[(x-8+((j*7+k*3)%16),y+int(t*16)+((j*5)%14)) for j in range(7)],WS,230,3)
                else: shard(im,x,y+int(t*6),h,a=255)
            ellipse_ring(im,48,108,26,10,WD,140,2)
        elif i==5:
            sparkle(im,48,64,5,WS,160); ellipse_ring(im,48,108,18,7,WD,100,2)
        else:
            t=(i-6)/3
            for k,(x,y,h) in enumerate(base):
                sx=48+int(math.cos(k*1.05)*(1-t)*30); sy=64+int(math.sin(k*1.05)*(1-t)*30)
                shard(im,int(sx+(x-sx)*t),int(sy+(y-sy)*t),max(4,int(h*(0.5+0.5*t))),a=230)
            for k in range(6): sparkle(im,24+k*10,104-int(t*40)-((k*13)%18),3,GOLD,230)
            ellipse_ring(im,48,108,20+int(t*10),8+int(t*4),GOLDM,200,2)
        frames.append(im)
    return frames

# ---------------- V-02 ----------------
def fx_telegraph():
    frames=[]
    for kind in ("circle","cone","lane","ring","targeted"):
        for i,t in enumerate((0.25,0.55,0.85,1.0)):
            im=img(96,48); draw_telegraph(im,kind,48,24,t,lock=(i==3))
            if kind=="targeted":  # centre diamond marker, inside true outline
                poly(im,[(48,19),(53,24),(48,29),(43,24)],REDP)
                poly(im,[(48,21),(51,24),(48,27),(45,24)],REDD)
            frames.append(im)
    return frames

def fx_boss():
    frames=[]
    for kind in ("sweep","slam"):
        for i in range(8):
            im=img(192,96)
            if i<5:
                draw_telegraph(im,kind,96,48,(i+1)/5,lock=(i==4))
            else:
                draw_corruption_impact(im,kind,96,48,i-5)
            frames.append(im)
    return frames

def fx_hit():
    frames=[]
    for row in range(4):
        for i in range(5):
            im=img(64,64); cx=cy=32; r=[5,12,19,25,28][i]; al=[255,255,255,215,140][i]
            if row==0:
                for angd in (-70,-40,-15,10,35,65):
                    a=math.radians(angd)
                    line(im,cx+math.cos(a)*3,cy+math.sin(a)*3,cx+math.cos(a)*r,cy+math.sin(a)*r,PLUM,255,5 if i<3 else 3)
                    line(im,cx+math.cos(a)*3,cy+math.sin(a)*3,cx+math.cos(a)*r,cy+math.sin(a)*r,W if angd in (-15,10) else GOLD,255,3 if i<3 else 2)
                sparkle(im,cx,cy,7 if i<3 else 4,W,al)
            elif row==1:
                sparkle(im,cx,cy,r,W,al); rays(im,cx,cy,6,r,4,GOLD,al,phase=0.78,w=3)
                if i>=2: ellipse_ring(im,cx,cy,r-3,r-3,GOLDM,al,2)
            elif row==3:
                ellipse_ring(im,cx,cy,r*0.55,r*0.55,(150,148,160),al,4)
                dots(im,[(cx-10+(j*6),cy+12+((j*7)%8)) for j in range(4)],(120,118,132),al,3)
            else:
                for angd in (-80,-55,-30,30,55,80):
                    a=math.radians(angd); line(im,cx,cy,cx+math.cos(a)*r*0.8,cy+math.sin(a)*r,WS,al,3)
                line(im,cx-4,cy-18,cx-4,cy+18,GOLDM,al,3); line(im,cx-8,cy-12,cx-8,cy+12,PLUM,al,2)
            frames.append(im)
    return frames

def fx_feedback_extra():
    frames=[]
    for row in range(3):
        for i in range(6):
            im=img(64,64); cx=cy=32; al=[170,225,255,255,210,140][i]
            if row==0:  # stagger: orbiting gold stars + break chevron
                for k in range(3):
                    a=i*0.55+k*2.1; sparkle(im,int(cx+math.cos(a)*16),int(cy-10+math.sin(a)*7),5,GOLD,al)
                if i>=3:
                    line(im,18,48,30,39,PLUM,al,3); line(im,30,39,42,49,PLUM,al,3)
                    line(im,18,48,30,39,GOLDM,255,1); line(im,30,39,42,49,GOLDM,255,1)
            elif row==1:  # analysis: plum-backed cyan-white iso footprint + corner posts + sweep
                # footprint diamond (ground square projected) at base, posts to top corners
                base=[(32,58),(58,45),(32,32),(6,45)]  # diamond rx26 ry13 centre (32,45)
                top=[(32,20),(58,7),(32,-6),(6,7)]
                # draw back posts + top diamond clipped to cell top margin via offset
                base=[(32,56),(57,44),(32,32),(7,44)]
                for (bx,by),h in zip(base,(18,13,20,13)):
                    line(im,bx,by,bx,by-h,PLUM,255,5)
                    line(im,bx,by,bx,by-h,CYAN,255,2)
                for k in range(4):
                    x0,y0=base[k]; x1,y1=base[(k+1)%4]
                    line(im,x0,y0,x1,y1,PLUM,255,5); line(im,x0,y0,x1,y1,CYAN,255,2)
                # sweep plane inside footprint columns
                sx=12+i*8
                line(im,sx,22,sx,50,PLUM,al,3); line(im,sx,22,sx,50,W,255,1)
                sparkle(im,32,30,4,W,al)
            else:  # pickup/XP: round white/gold motes rising (discs, not stars)
                for k in range(7):
                    x=14+k*6+int(math.sin(i+k)*2); y=54-i*7-((k*11)%16)
                    ellipse_fill(im,x,y,3,3,GOLDM,al); ellipse_fill(im,x,y,1,1,W,255)
            frames.append(im)
    return frames

def fx_levelup():
    frames=[]
    for i in range(12):
        im=img(128,128); cx=cy=64; ph=2*math.pi*i/12
        ellipse_ring(im,cx,cy,42,20,GOLDM,190,2)
        if i<6: ellipse_ring(im,cx,cy,12+i*7,12+i*7,GOLD,210-i*25,3)
        rays(im,cx,cy,10,20+(8 if i in (2,3) else 0),8,GOLD,210,phase=ph/2,w=2)
        for k in range(6):
            a=ph+2*math.pi*k/6; x=int(cx+math.cos(a)*42); y=int(cy+math.sin(a)*20)-14
            shard(im,x,y,10 if math.sin(a)>-0.3 else 8)
            if k%2==0: sparkle(im,x,y-14,3,GOLD,230)
        shard(im,cx,cy-8,15)
        for k in range(5): sparkle(im,34+k*15,104-((i*7+k*19)%52),3,GOLD,220)
        frames.append(im)
    return frames

# ---------------- V-03 ----------------
def fx_corruption():
    frames=[]
    for i in range(4):
        im=img(128,64); cx,cy=64,34; pulse=1+0.06*math.sin(2*math.pi*i/4)
        for y in range(64):
            for x in range(128):
                dx,dy=(x-cx)/52,(y-cy)/22; ang=math.atan2(dy,dx)
                wob=1+0.10*math.sin(3*ang+i*0.8)+0.06*math.sin(7*ang-i)
                d=math.hypot(dx,dy)/(pulse*wob)
                if d<=1:
                    c=BLACKC if d<0.45 else (PURD if d<0.72 else (PURM if d<0.92 else PUR))
                    if d>0.97: c=EYE
                    px(im,x,y,c,255)
        for k,angd in enumerate((200,250,300,340,20,140)):
            a=math.radians(angd)
            line(im,cx+math.cos(a)*8,cy+math.sin(a)*4,cx+math.cos(a)*(30+((i+k)%3)*4),cy+math.sin(a)*(13+((i+k)%3)*2),PUR,230,2)
        for (ex,ey) in [(44,30),(70,26),(86,38)]:
            ellipse_fill(im,ex,ey,5,3,EYE,255); rect(im,ex,ey-2,ex,ey+2,BLACKC,255)
        dots(im,[(30+((j*19+i*3)%68),14+((j*11+i*5)%10)) for j in range(5)],PUR,200,2)
        frames.append(im)
    return frames

def fx_sanctuary():
    frames=[]
    for i in range(8):
        im=img(96,128); cx=48
        ellipse_ring(im,cx,104,38,15,GOLDM,230,2); ellipse_ring(im,cx,104,27,10,GOLD,190,2)
        r=30+3*math.sin(2*math.pi*i/8); ellipse_ring(im,cx,104,r,r*0.4,W,140,2)
        shard(im,cx,62,20); shard(im,cx-22,76,9); shard(im,cx+22,76,9)
        for k in range(5):
            x=22+k*13; y=100-((i*9+k*17)%64); sparkle(im,x,y,3,GOLD,230)
        for dx in (-14,0,14): line(im,cx+dx,96,cx+dx,34,GOLD,80,3)
        ellipse_ring(im,cx,40,20,20,GOLD,170,2)
        frames.append(im)
    return frames

def fx_unlock():
    frames=[]
    for i in range(10):
        im=img(192,192); cx=cy=96; t=i/9
        r=14+t*72; al=[170,235,255,255,255,255,235,205,155,95][i]
        ellipse_ring(im,cx,cy,r,r,GOLDM,al,4 if i<6 else 2)
        if i>=2: ellipse_ring(im,cx,cy,r*0.65,r*0.65,W,min(al,215),2)
        rays(im,cx,cy,20,30+t*44,8,GOLD,al,phase=i*0.06,w=4)
        for k in range(6):
            a=2*math.pi*k/6+0.3; d=20+t*58
            shard(im,int(cx+math.cos(a)*d),int(cy+math.sin(a)*d),14 if i<6 else 10,a=al)
        shard(im,cx,cy,24 if i<5 else 17,a=al)
        sparkle(im,cx,cy,16 if i in (3,4) else 9,W,al)
        dots(im,[(cx+int(math.cos(j*2.4)*(30+t*60)),cy+int(math.sin(j*2.4)*(30+t*60))) for j in range(10)],GOLD,al,3)
        frames.append(im)
    return frames

def wisp(im,cx,cy,h,sway,alpha=215):
    """Tapered irregular corruption wisp: pointed tip, bulged body, magenta edge."""
    for dy in range(-h,h+1):
        t=(dy+h)/(2*h)  # 0 tip .. 1 tail
        half=max(0.6,(4.2*math.sin(math.pi*min(t*1.15,1))**0.8)*(1-0.35*t))
        xo=int(round(sway*math.sin(t*3.2)))
        for dx in range(-7,8):
            if abs(dx)<=half:
                col=PUR if abs(dx)>half-1.2 else (PURM if dx<0 else PURD)
                px(im,cx+xo+dx,cy+dy,col,alpha)
    px(im,cx,cy-h,EYE,alpha)

def fx_world_extra():
    frames=[]
    for i in range(8):  # row0 shrine idle glow 8f breathe (soft alpha falloff, glow exception) + safe boundary
        im=img(128,128); breathe=0.5+0.5*math.sin(2*math.pi*i/8)
        for r,a in [(44,26),(38,42),(31,64),(24,92),(17,128)]:
            ellipse_fill(im,64,58,int(r*(0.94+0.10*breathe)),int(r*(0.94+0.10*breathe)),GOLD,int(round(a*(0.75+0.45*breathe)/8)*8))
        shard(im,64,58,17); sparkle(im,64,58,7,W,230)
        # safe boundary: gold iso ring + diamond tick icons (shape backup, not colour-only)
        ellipse_ring(im,64,102,52,18,GOLDM,235,2)
        for k in range(8):
            a=2*math.pi*k/8; x,y=64+math.cos(a)*52,102+math.sin(a)*18
            poly(im,[(x,y-4),(x+3,y),(x,y+4),(x-3,y)],GOLDM)
            poly(im,[(x,y-2),(x+1,y),(x,y+2),(x-1,y)],PLUM)
        for k in range(4): sparkle(im,40+k*16,88-((i*8+k*13)%26),3,GOLD,220)
        frames.append(im)
    for i in range(8):  # row1 corruption wisps (tapered, magenta edge) rising loop
        im=img(128,128)
        ellipse_fill(im,64,110,42,12,BLACKC,215); ellipse_ring(im,64,110,42,12,PUR,190,2)
        for k in range(5):
            x=30+k*17+int(3*math.sin(i*0.8+k)); y=78-((i*6+k*13)%44)
            wisp(im,x,y,13,2.5,alpha=225)
        frames.append(im)
    for i in range(8):  # row2 resonance gate closed->open; seam WHITE-GOLD, open = seal-free, zero purple
        im=img(128,128); t=i/7
        rect(im,26,16,36,112,PLUM,255); rect(im,92,16,102,112,PLUM,255)
        rect(im,29,19,33,109,GOLDM,255); rect(im,95,19,99,109,GOLDM,255)
        gap=int(26*t)  # door panels slide apart
        if i<7:
            rect(im,38,24,62-gap,104,(74,64,58),255); rect(im,66+gap,24,90,104,(74,64,58),255)
            rect(im,38,24,62-gap,28,GOLDD,255); rect(im,66+gap,24,90,28,GOLDD,255)
        if i<4:  # white-gold resonance seam (Radiance family), fading as gate opens
            for k in range(4): line(im,64,26+k*22,64,40+k*22,W,255-i*45,3)
            sparkle(im,64,64,6-i,GOLD,255)
        if i>=4:  # open: seal-free gold ring + white shard, no seam
            ellipse_ring(im,64,64,24,38,GOLDM,235,3); shard(im,64,64,15)
            rays(im,64,64,14,22,6,GOLD,190,phase=i*0.4,w=2)
        frames.append(im)
    return frames

def fx_defeat():
    """Boss defeat dispersal, 12f (SPEC 10+): wisps burst, fragments fall+dull, pool shrinks."""
    frames=[]
    for i in range(12):
        im=img(128,128); t=i/11; al=int(255*(1-0.65*t))
        pr=int(44*(1-0.55*t))
        if pr>6:
            ellipse_fill(im,64,110,pr,max(4,pr//4),BLACKC,215); ellipse_ring(im,64,110,pr,max(4,pr//4),PUR,190,2)
        for k in range(9):
            a=2*math.pi*k/9+0.3
            x=int(64+math.cos(a)*(8+46*t)+4*math.sin(i+k))
            y=int(62+math.sin(a)*(6+22*t)+26*t*t-10*math.sin(math.pi*t))
            if i<4: wisp(im,x,y,12-i,2,alpha=al)
            elif i<9: rect(im,x,y,x+4,y+4,PURD if k%2 else BLACKC,al); px(im,x,y,PUR,255)
            else: rect(im,x,y,x+2,y+2,PURD,al)
        if i<3: sparkle(im,64,62,10-i*2,PUR,al)
        frames.append(im)
    return frames

# ---------------- V-04 (one item per sheet, sliceable) ----------------
def fx_shadow(rx,ry,alpha,cx=None,cy=None):
    def f():
        w,h=rx*2+16,ry*2+16; im=img(w,h)
        ellipse_fill(im,cx or w//2,cy or h//2,rx,ry,PLUM,alpha)
        ellipse_fill(im,cx or w//2,cy or h//2,int(rx*0.68),int(ry*0.68),PLUM,min(255,alpha+35))
        return [im]
    return f
def fx_dust():
    frames=[]
    for i in range(6):
        im=img(64,64)
        for k in range(10):
            x=6+((k*13+i*3)%50); y=8+((k*17+i*5)%46)
            rect(im,x,y,x+1,y+1,(190,178,155),150)
        frames.append(im)
    return frames
def fx_leaves():
    frames=[]
    for i in range(6):
        im=img(64,64)
        for k in range(4):
            x=12+k*12+int(math.sin(i*1.1+k*1.7)*4); y=10+((i*8+k*15)%42)
            poly(im,[(x-6,y),(x-2,y-3),(x+6,y-1),(x+2,y+3)],(110,132,78),225)
            line(im,x-5,y,x+5,y-1,(84,104,60),255,1)
        frames.append(im)
    return frames
def fx_steam():
    """Grey-blue shaded steam puffs: reads on white (shade step) and dark (pale core)."""
    frames=[]
    for i in range(3):
        im=img(64,96)
        for k in range(3):
            x0=20+k*12
            for j in range(4):
                y=82-j*17-((i*5+k*3+j*2)%8); x=x0+int(4*math.sin(j*1.4+k+i))
                rx,ry=6+j,5+j//2
                ellipse_fill(im,x,y,rx,ry,(150,168,188),165)
                ellipse_fill(im,x-1,y-1,rx-2,ry-2,(222,232,242),185)
        frames.append(im)
    return frames
def fx_hearth():
    frames=[]
    for i in range(3):
        im=img(64,64)
        ellipse_fill(im,32,38,24,18,(255,205,140),34)  # low ambient glow, not signal gold
        rect(im,16,52,48,56,(96,70,50),255); rect(im,20,48,44,52,(120,88,60),255)
        for k,hh in enumerate((24,32)):
            x=25+k*13; h=hh+(5 if i==1 else 0)
            for dy in range(h):  # teardrop flame, desaturated amber
                t=dy/h; half=max(0.6,6*math.sin(math.pi*min(0.15+t*0.95,1))**0.7*(1-t*0.55))
                rect(im,int(x-half),52-dy,int(x+half),52-dy,(196,124,64),240)
                if t<0.62: rect(im,int(x-half*0.5),52-dy,int(x+half*0.5),52-dy,(222,170,96),255)
        frames.append(im)
    return frames
def fx_ford():
    frames=[]
    for i in range(4):
        im=img(96,48)
        for k in range(5):
            y=10+k*7+((i+k)%2)*2; x0=12+((k*17+i*9)%30)
            line(im,x0,y,x0+26,y-4,(150,175,195),195,2)  # iso-diagonal shimmer
            line(im,x0+6,y+3,x0+20,y+1,(190,208,224),160,1)
        frames.append(im)
    return frames
def fx_splash():
    frames=[]
    for i in range(4):
        im=img(64,48); t=i/3
        ellipse_ring(im,32,36,int(8+18*t),int(3+5*t),(150,175,195),200,2)
        for k in range(7):
            a=math.pi*(0.15+0.7*k/6)
            x=int(32+math.cos(a)*(6+16*t)); y=int(36-math.sin(a)*(20*math.sin(math.pi*min(t*1.2,1))+4))
            rect(im,x,y,x+1,y+2,(178,200,220),225)
        frames.append(im)
    return frames
def fx_grass_sway():
    frames=[]
    for i in range(4):
        im=img(64,64)
        for k in range(7):
            x=12+k*7; sway=int(4*math.sin(2*math.pi*i/4+k*0.7))
            pts=bezier((x,58),(x+sway//2,40),(x+sway,24-((k*7)%10)),16)
            curve_band(im,pts,4,1.0,225,core=(122,148,88),edge=(96,122,68),shade=(84,104,60),outline=(70,92,52))
        frames.append(im)
    return frames
def fx_night_pool():
    im=img(128,64)
    ellipse_fill(im,64,32,56,24,(255,205,140),48)
    ellipse_fill(im,64,32,38,16,(255,214,160),72)
    ellipse_fill(im,64,32,20,8,(255,224,180),95)
    return [im]

RF="reduced-flash: half alpha, same shape/timing (telegraphs keep shape at every tier)"
DIR_ARC="authored facing screen-east reference; other facings re-authored parametrically from make_vfx.py in ground space, never bitmap-rotated/mirrored (SPEC s1)"
DIR_TELE="authored facing ground SE (screen-east) for cone, ground E for lane; other facings re-authored parametrically in ground space via IsoMath projection, never bitmap-rotated; uniform ground-space scale only"
DIR_NONE="direction-independent; no rotation/mirror"
EFFECTS=[
 dict(id="vfx_dawnbrand_arc",set="V-01 CrystalDualBlades",folder="CrystalDualBlades",fn=fx_dawnbrand,cols=8,rows=1,cell=[160,160],pivot=[0.30,0.5],fps=14,blend="normal alpha (opaque plum outline + gold edge, white core)",role="skill contact",owner="Elyra",element="Radiance",particles=18,pool=2,worst=1,fse=0.22,loop=False,wiring="Skill1 Dawnbrand Arc; spawn at Elyra foot_center socket, pivot (0.30,0.5) = Elyra position, arcs cross east of her. Peak f3-4 = damage tick, startup 12t/recovery 18t",notes="TWO crossing Radiance crescents (QC fix: cell 160x160 unclipped, no ring). White core, warm-gold edge, plum outline reads on white/marble/dark.",direction_policy=DIR_ARC),
 dict(id="vfx_dual_blade_slash",set="V-01 CrystalDualBlades",folder="CrystalDualBlades",fn=fx_dual,cols=6,rows=4,cell=[128,128],pivot=[0.30,0.5],fps=16,blend="normal alpha (opaque plum outline + gold edge)",role="basic contact",owner="Elyra",element="Radiance (form)",particles=8,pool=3,worst=1,fse=0.10,loop=False,wiring="Basic 4-hit chain rows 0-3, synced 0.92s chain; pivot (0.30,0.5) at Elyra foot_center, arc body east of pivot",notes="Distinct silhouettes (QC fix): row0 down-arc, row1 reverse-arc, row2 thrust-cross X, row3 finisher crossing crescents + shard burst.",direction_policy=DIR_ARC),
 dict(id="vfx_dash_trail",set="V-01 CrystalDualBlades",folder="CrystalDualBlades",fn=fx_dash,cols=5,rows=1,cell=[96,64],pivot=[0.92,0.5],fps=18,blend="normal alpha (quantised steps)",role="movement trail",owner="Elyra",element="Radiance (form)",particles=0,pool=5,worst=5,fse=0.05,loop=False,wiring="Stamp every 2 sim ticks during dash i-frames, behind Elyra, head at right",notes="Low ground-hugging streaks + shard afterimages; gone <0.35s, never a second Elyra.",direction_policy=DIR_ARC),
 dict(id="vfx_shard_blades_states",set="V-01 CrystalDualBlades",folder="CrystalDualBlades",fn=fx_blades,cols=6,rows=3,cell=[64,96],pivot=[0.5,0.5],fps=14,blend="normal (opaque white crystal, plum outline)",role="weapon/shard rig",owner="Elyra",element="Radiance",particles=6,pool=1,worst=1,fse=0.06,loop=False,wiring="Row0 assembly morph 0.35s/21 ticks (orbit->two blade lines), row1 states bright/cracked/dim/core-glow/repair/low-HP (blade silhouette in every state), row2 idle orbit LAYOUT REFERENCE ONLY - orbit itself is procedural pixel-snapped in engine (SPEC V-01), retime assembly to 21 ticks",notes="Tapered shard-segments with gaps + pointed tips (QC fix); crack = 1px hairline + dim facet. Idle blades white, gold only on arcs/skill. No red/purple crystal.",direction_policy=DIR_NONE),
 dict(id="vfx_death_respawn",set="V-01 CrystalDualBlades (+V-03 fade)",folder="CrystalDualBlades",fn=fx_death,cols=10,rows=1,cell=[96,128],pivot=[0.5,0.16],fps=10,blend="normal alpha; full-screen fade is UI overlay, not this sprite",role="death/respawn presentation",owner="Elyra",element="Radiance",particles=16,pool=1,worst=1,fse=0.12,loop=False,wiring="Cols0-4 shard dissolve at death point, col5 beat, cols6-9 reform at sanctuary. No in-story respawn explanation",notes="No body silhouette; shards fragment/fall, then converge with gold motes.",direction_policy=DIR_NONE),
 dict(id="vfx_enemy_telegraph",set="V-02 CombatFeedback",folder="CombatFeedback",fn=fx_telegraph,cols=4,rows=5,cell=[96,48],pivot=[0.5,0.5],fps=8,blend="normal alpha, GroundDecals band; edge above decorative VFX",role="telegraph",owner="enemy",element="none",particles=0,pool=3,worst=3,fse=0.12,loop=False,wiring="Rows circle/cone/lane/ring/targeted; cols fill 25/55/85/100%+lock. SAFETY: fill+outline classified from one ground-space shape (true_geometry), drawn==true; scale uniformly in ground space to true radius. >=0.45s floor, <=3 simultaneous, never culled/hidden under player VFX",notes="RED only, zero purple. Opaque dark-coral edge inside true boundary (>=3:1 on marble), fill=time-to-impact, lock=pale inner band+ticks ON boundary. Cone/lane iso-projected (IsoMath), lane iso seams clipped inside.",direction_policy=DIR_TELE,true_geometry={k:GEOMETRY[k] for k in ("circle","cone","lane","ring","targeted")}),
 dict(id="vfx_boss_sweep_slam",set="V-02 CombatFeedback (+V-03 corruption impact)",folder="CombatFeedback",fn=fx_boss,cols=8,rows=2,cell=[192,96],pivot=[0.5,0.46],fps=10,blend="normal alpha, GroundDecals band",role="boss telegraph+impact",owner="boss (corrupted remnant)",element="corruption",particles=20,pool=2,worst=2,fse=0.35,loop=False,wiring="Row0 sweep sector, row1 slam circle; cols0-4 red telegraph fill+lock, cols5-7 corruption impact INSIDE same true shape. Stretch cols0-4 to boss timing (>=0.85s heavy), never shorten",notes="Danger=RED telegraph; impact=black-violet/magenta ONLY (QC fix: no white/gold Radiance colours), ground-projected, unclipped.",direction_policy=DIR_TELE,true_geometry={k:GEOMETRY[k] for k in ("sweep","slam")}),
 dict(id="vfx_hit_spark",set="V-02 CombatFeedback",folder="CombatFeedback",fn=fx_hit,cols=5,rows=4,cell=[64,64],pivot=[0.5,0.5],fps=18,blend="normal alpha (plum-backed strokes)",role="contact",owner="Elyra/enemy",element="Radiance",particles=10,pool=12,worst=6,fse=0.04,loop=False,wiring="Rows normal/weakness-crit/block/resist at confirmed contact point",notes="Shape encodes result (fan/cross-star+ring/deflect fan/grey thud), not colour alone.",direction_policy=DIR_ARC),
 dict(id="vfx_feedback_extra",set="V-02 CombatFeedback",folder="CombatFeedback",fn=fx_feedback_extra,cols=6,rows=3,cell=[64,64],pivot=[0.5,0.5],fps=12,blend="normal alpha",role="feedback",owner="enemy/Elyra",element="none",particles=8,pool=6,worst=3,fse=0.04,loop=False,wiring="Rows stagger stars+break chevron / analysis iso-footprint outline sweep / pickup-XP round motes rising. Enemy hit flash=material flash, guard-break=block+stagger",notes="Analysis = plum-backed cyan-white footprint+posts (QC fix: readable on white/marble/dark, not a plain rectangle, never a signal colour). Pickup discs vs stagger stars differentiated by shape+motion.",direction_policy=DIR_NONE),
 dict(id="vfx_levelup_shard_orbit",set="V-02 CombatFeedback",folder="CombatFeedback",fn=fx_levelup,cols=12,rows=1,cell=[128,128],pivot=[0.5,0.5],fps=12,blend="normal alpha",role="progression",owner="Elyra",element="Radiance",particles=18,pool=1,worst=1,fse=0.14,loop=True,wiring="Level-up/crystal upgrade: 12f orbit loop x2 + expanding ring first pass; orbit radius 42px, shards never cover face/core",notes="6 white shards orbit iso ellipse, gold ring/motes.",direction_policy=DIR_NONE),
 dict(id="vfx_sanctuary_heal",set="V-03 SanctuaryCorruption",folder="SanctuaryCorruption",fn=fx_sanctuary,cols=8,rows=1,cell=[96,128],pivot=[0.5,0.19],fps=10,blend="normal alpha",role="status/ambient",owner="world/Elyra",element="Radiance/sanctuary",particles=14,pool=2,worst=1,fse=0.10,loop=True,wiring="Sanctuary rest/heal loop at shrine crystal + Elyra repair; pivot at ground ring",notes="Gold motes + white shards + slow ring. No purple, no red.",direction_policy=DIR_NONE),
 dict(id="vfx_shrine_unlock_burst",set="V-03 SanctuaryCorruption",folder="SanctuaryCorruption",fn=fx_unlock,cols=10,rows=1,cell=[192,192],pivot=[0.5,0.5],fps=12,blend="normal alpha",role="story burst",owner="world",element="Radiance",particles=28,pool=1,worst=1,fse=0.30,loop=False,wiring="Resonance/Dawnbrand unlock beat centred on shrine crystal; resonance build 10-16f synced to dialogue beats, fires once, skip-safe (engine wiring); reduced-flash = frames 0,3,6,9 half alpha",notes="Expanding gold ring, straight rays, 6 white shards. One-off spectacle, below ult.",direction_policy=DIR_NONE),
 dict(id="vfx_corruption_pool",set="V-03 SanctuaryCorruption",folder="SanctuaryCorruption",fn=fx_corruption,cols=4,rows=1,cell=[128,64],pivot=[0.5,0.53],fps=8,blend="normal (opaque core), GroundDecals",role="hazard/ambient",owner="world",element="corruption (not an element)",particles=6,pool=8,worst=6,fse=0.08,loop=True,wiring="Ground hazard decal; scale to pool footprint, 2:1 iso",notes="PURPLE only: black core, violet-magenta rim, cracks, eyes. Irregular edge != telegraph geometry. Zero coral.",direction_policy=DIR_NONE),
 dict(id="vfx_world_extra",set="V-03 SanctuaryCorruption",folder="SanctuaryCorruption",fn=fx_world_extra,cols=8,rows=3,cell=[128,128],pivot=[0.5,0.5],fps=10,blend="normal alpha (glow row soft alpha falloff, glow exception)",role="world",owner="world/boss",element="Radiance/corruption",particles=12,pool=2,worst=1,fse=0.16,loop=True,wiring="Row0 shrine idle glow 8f breathe + safe-boundary ring with diamond ticks (secured=steady, stop breathe), row1 tapered corruption wisps loop, row2 resonance gate closed->open (white-gold seam fading, open frame seal-free)",notes="QC conditional fixes: gate seam white-gold zero purple in gate row; wisps tapered+magenta edge; glow soft falloff 8f; boundary shape+icon backup. Gold/violet never swap.",direction_policy=DIR_NONE),
 dict(id="vfx_boss_defeat_dispersal",set="V-03 SanctuaryCorruption",folder="SanctuaryCorruption",fn=fx_defeat,cols=12,rows=1,cell=[128,128],pivot=[0.5,0.5],fps=10,blend="normal alpha",role="boss defeat",owner="boss",element="corruption",particles=16,pool=1,worst=1,fse=0.20,loop=False,wiring="Boss defeat: 12f dispersal (SPEC 10+), wisps burst -> dull fragments fall -> pool shrinks; sanctuary-secured steady light follows",notes="Black-violet/magenta only, gradual dispersal (QC fix, was ~3 dot frames).",direction_policy=DIR_NONE),
 # V-04: one item per sheet, own pivot, independently placeable/culled
 dict(id="vfx_shadow_small",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_shadow(24,8,115),cols=1,rows=1,cell=[64,32],pivot=[0.5,0.5],fps=1,blend="normal alpha, dark-plum translucent",role="contact shadow",owner="world",element="none",particles=0,pool=24,worst=12,fse=0.02,loop=False,wiring="Static single sprite under small actors/props, separate layer never baked; scale per footprint",notes="Neutral dark-plum alpha 115/150 core (QC fix: was identical grey frames packed with large shadow).",direction_policy=DIR_NONE),
 dict(id="vfx_shadow_large",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_shadow(56,24,100),cols=1,rows=1,cell=[128,64],pivot=[0.5,0.5],fps=1,blend="normal alpha, dark-plum translucent",role="contact shadow",owner="world",element="none",particles=0,pool=12,worst=6,fse=0.04,loop=False,wiring="Static single sprite under large actors/props/boss, separate layer never baked",notes="Dark-plum alpha 100/135 core, iso ellipse.",direction_policy=DIR_NONE),
 dict(id="vfx_cast_shadow_blob",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_shadow(52,17,80,cx=60,cy=25),cols=1,rows=1,cell=[120,50],pivot=[0.5,0.5],fps=1,blend="normal alpha, dark-plum translucent",role="cast shadow",owner="world",element="none",particles=0,pool=8,worst=6,fse=0.04,loop=False,wiring="Tall-prop cast blob, offset SE of prop foot (locked light above/front-left), separate layer",notes="Softer/lighter than contact shadow; direction fixed by locked light.",direction_policy=DIR_NONE),
 dict(id="vfx_ambient_dust",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_dust,cols=6,rows=1,cell=[64,64],pivot=[0.5,0.5],fps=8,blend="normal alpha",role="ambient particles",owner="world",element="none",particles=10,pool=4,worst=2,fse=0.03,loop=True,wiring="Dust motes loop, first cull layer",notes="Desaturated warm dots, lowest contrast.",direction_policy=DIR_NONE),
 dict(id="vfx_ambient_leaves",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_leaves,cols=6,rows=1,cell=[64,64],pivot=[0.5,0.5],fps=8,blend="normal alpha",role="ambient particles",owner="world",element="none",particles=4,pool=4,worst=2,fse=0.03,loop=True,wiring="Falling leaves loop, first cull layer",notes="Leaf shapes with vein (QC fix: not green plus-sparkles).",direction_policy=DIR_NONE),
 dict(id="vfx_ambient_steam",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_steam,cols=3,rows=1,cell=[64,96],pivot=[0.5,0.08],fps=6,blend="normal alpha",role="ambient",owner="world",element="none",particles=3,pool=2,worst=1,fse=0.03,loop=True,wiring="Soup steam 3f loop at pot socket, pivot at base",notes="Grey-blue shade step + pale core (QC fix: visible on white and dark).",direction_policy=DIR_NONE),
 dict(id="vfx_ambient_hearth",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_hearth,cols=3,rows=1,cell=[64,64],pivot=[0.5,0.12],fps=8,blend="normal alpha (low glow)",role="ambient",owner="world",element="none",particles=4,pool=2,worst=1,fse=0.04,loop=True,wiring="Hearth flame 3f loop + logs + low glow, pivot at hearth base",notes="Desaturated amber (QC fix: below signal strength, not sanctuary gold).",direction_policy=DIR_NONE),
 dict(id="vfx_ambient_ford_shimmer",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_ford,cols=4,rows=1,cell=[96,48],pivot=[0.5,0.5],fps=6,blend="normal alpha, GroundDecals",role="ambient",owner="world",element="none",particles=0,pool=4,worst=2,fse=0.03,loop=True,wiring="Ford water shimmer decal loop, first cull layer",notes="Muted blue-grey iso-diagonal shimmer, region water only.",direction_policy=DIR_NONE),
 dict(id="vfx_ambient_splash",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_splash,cols=4,rows=1,cell=[64,48],pivot=[0.5,0.2],fps=12,blend="normal alpha",role="ambient feedback",owner="world",element="none",particles=7,pool=6,worst=3,fse=0.03,loop=False,wiring="Ford step splash at foot point, pivot at waterline",notes="Droplet arc + expanding ripple ring.",direction_policy=DIR_NONE),
 dict(id="vfx_ambient_grass_sway",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_grass_sway,cols=4,rows=1,cell=[64,64],pivot=[0.5,0.08],fps=6,blend="normal alpha",role="ambient",owner="world",element="none",particles=0,pool=8,worst=4,fse=0.03,loop=True,wiring="Grass sway support loop, pivot at tuft base, first cull layer; banner sway is E-09 prop frames, title backdrop UI F-05 (recorded, not duplicated here)",notes="Desaturated reclaim green blades.",direction_policy=DIR_NONE),
 dict(id="vfx_ambient_night_pool",set="V-04 AmbientStaging",folder="AmbientStaging",fn=fx_night_pool,cols=1,rows=1,cell=[128,64],pivot=[0.5,0.5],fps=1,blend="normal alpha soft falloff (glow exception)",role="ambient staging",owner="world",element="none",particles=0,pool=4,worst=2,fse=0.05,loop=False,wiring="Night-close window/hearth light pool decal (L-04), GroundDecals",notes="Warm low-alpha pool below sanctuary-gold signal strength.",direction_policy=DIR_NONE),
]

def sheet(frames,cols,rows,cell):
    im=img(cols*cell[0],rows*cell[1])
    for idx,f in enumerate(frames):
        im.alpha_composite(f,((idx%cols)*cell[0],(idx//cols)*cell[1]))
    return im

def validate(frames,cell,loop):
    cols=set(); semi=0; opaque=0; bboxes=[]; margins=[]
    for f in frames:
        b=f.getbbox(); bboxes.append(b)
        margins.append(min(b[0],b[1],f.width-b[2],f.height-b[3]) if b else -1)
        for p in f.getdata():
            if p[3]==255: opaque+=1; cols.add(p[:3])
            elif p[3]>0: semi+=1; cols.add(p[:3])
    loopdiff=None
    if loop and len(frames)>1:
        loopdiff=sum(1 for x,y in zip(frames[0].getdata(),frames[-1].getdata()) if x!=y)
    return dict(frames=len(frames),cell=cell,sheet_px=None,unique_colours=len(cols),
                opaque_px=opaque,semi_alpha_px=semi,
                alpha_steps=sorted({p[3] for f in frames for p in f.getdata() if p[3]>0}),
                empty_frames=[i for i,b in enumerate(bboxes) if b is None],
                min_frame_margin_px=min(margins),loop_first_last_diff_px=loopdiff)

def main():
    registry=[]; previews=[]
    for e in EFFECTS:
        frames=e["fn"](); assert len(frames)==e["cols"]*e["rows"], e["id"]
        assert all(f.size==tuple(e["cell"]) for f in frames), e["id"]
        sh=sheet(frames,e["cols"],e["rows"],e["cell"])
        fn=e["id"]+"_sheet.png"; sh.save(os.path.join(OUT,fn))
        v=validate(frames,e["cell"],e["loop"]); v["sheet_px"]=[sh.width,sh.height]
        assert not v["empty_frames"], (e["id"],v)
        assert v["min_frame_margin_px"]>=2, (e["id"],"clipped/edge-touching frame",v)
        row=dict(e); row.pop("fn")
        row.update(file=fn,ppu=PPU,validation=v,reduced_flash=RF,
            world_size_units=[round(e["cell"][0]/PPU,3),round(e["cell"][1]/PPU,3)],
            duration_s=round(len(frames)/e["fps"],3) if not e["loop"] else None,
            status="production-candidate (QC fix pass applied; not production: needs re-QC + in-engine slice, drawn-vs-true measurement, cast side-by-side, POCO thermal/FPS, Neonyne verdict)")
        registry.append(row); previews.append((e,frames))
        print(fn,sh.size,"colours",v["unique_colours"],"margin",v["min_frame_margin_px"],"empty",v["empty_frames"])
    normal=8+10+0+6; peak=18+10*3+20+28
    meta=dict(game="Eclipsia",chapter=1,gate="1A-Production candidate (QC fix pass)",ppu=PPU,
        spec="ruinlight-design/chapter1-assets/SPEC.md s4 VFX 4 sets (V-01..V-04); Dual Blades + Dawnbrand only, no Sword/Scythe/ult/Twinfall/Waltz art; no characters",
        label="PRODUCTION-CANDIDATE VFX — QC-VFX.md FAIL fixes applied, awaiting re-QC; not production, not in Final Assets until re-QC + Neonyne verdict",
        blend_policy="normal alpha for every effect (no additive): opaque plum/dark-coral edge carries white/gold/coral on white, marble and dark; preview composite == in-game composite",
        iso_projection="IsoMath.GroundToRender: render=(gx-gy, -(gx+gy)/2) screen px, ground px 48=1 unit; telegraph fill+outline classified per-pixel in ground space so drawn==true, spill impossible",
        occluder_fade=dict(art="NONE - fade-mask sprite removed (QC V-04.3)",
            engine="per-occluder material alpha 0.35 using the prop sprite's own alpha silhouette; fade never applies to telegraphs/Elyra (sorting band), occluders fade only when Elyra is behind them (QC-SORT walk-test owed in engine)"),
        atlas_plan="pack per set into <=2048x2048 atlases, >=4px padding, point filter, no compression; largest sheet 1920x192 (unlock); total residency to prove in engine (QC-PERF)",
        placeholder_inventory_notes="Title-card backdrop = UI F-05; banner sway = E-09 prop frames; damage numbers = UI F-07. Ambient particles first cull layer if thermal tight.",
        palette_semantics=dict(white_crystal=["#FFFFFF","#F4F1EA","#D8DCE8"],plum_outline="#1A0F24",
            gold_radiance_sanctuary=["#FFD98A","#F2C14E","#D9A441"],
            red_telegraph_only=["#FF5A4E","#FF7A5C","#FFD1C2","#B0201C dark edge step"],
            purple_corruption_only=["#D946EF","#6D28D9","#4C1D95","#1E1033","#F0ABFC"],
            analysis_proposal="#8CDC F5 plum-backed cyan-white, never a signal colour".replace(" ","")),
        particle_budget=dict(cap_normal=300,cap_peak=500,per_emitter_cap=100,
            estimated_normal_combat=normal,estimated_absolute_peak_upper_bound=peak,
            note="Flipbooks carry main shape; particles are breakup only. Verify on POCO."),
        sorting=dict(telegraphs="GroundDecals: above floor, below actors, edge above decorative VFX",
            ground="corruption/sanctuary ring below actors",contact="above actors, below HUD"),
        effects=registry)
    with open(os.path.join(OUT,"ch1-vfx.json"),"w") as f: json.dump(meta,f,indent=2)
    # preview: white | marble | dark thirds per frame, normal composite (= in-game), 2x nearest
    font=ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",22)
    font2=ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",17)
    scale=2; labelw=330; pad=14
    widths=[labelw+pad+e["cols"]*e["cell"][0]*scale for e,_ in previews]
    Wd=min(max(widths),2600); heights=[]
    for e,_ in previews:
        sw=e["cols"]*e["cell"][0]*scale; s=min(1,(Wd-labelw-pad)/sw)
        heights.append(int(e["rows"]*e["cell"][1]*scale*s)+pad)
    H=sum(heights)+76
    prev=Image.new("RGB",(Wd,H),(24,20,32)); d=ImageDraw.Draw(prev)
    d.text((pad,14),"Eclipsia Ch1 VFX — PRODUCTION-CANDIDATE (QC fix pass) contact sheet",font=font,fill=(255,240,200))
    d.text((pad,42),"each frame: white | marble | dark, normal-alpha composite (= in-game), 2x nearest",font=font2,fill=(220,214,235))
    y=70
    for (e,frames),h in zip(previews,heights):
        d.text((pad,y+6),e["id"].replace("vfx_",""),font=font,fill=(255,255,255))
        d.text((pad,y+36),f'{e["cols"]}x{e["rows"]} cell {e["cell"][0]}x{e["cell"][1]} PPU48',font=font2,fill=(200,195,220))
        d.text((pad,y+58),f'{e["fps"]}fps normal-alpha',font=font2,fill=(200,195,220))
        sw=e["cols"]*e["cell"][0]*scale; s=min(1,(Wd-labelw-pad)/sw)
        cw,ch=int(e["cell"][0]*scale*s),int(e["cell"][1]*scale*s)
        for idx,f in enumerate(frames):
            x=labelw+pad+(idx%e["cols"])*cw; yy=y+(idx//e["cols"])*ch
            bg=Image.new("RGB",(cw,ch),(255,255,255)); bd=ImageDraw.Draw(bg)
            bd.rectangle([cw//3,0,2*cw//3,ch],fill=(232,226,212))
            bd.rectangle([2*cw//3,0,cw,ch],fill=(28,24,40))
            fr=f.resize((cw,ch),Image.NEAREST)
            bg.paste(fr,(0,0),fr); prev.paste(bg,(x,yy))
            d.rectangle([x,yy,x+cw-1,yy+ch-1],outline=(90,80,110))
        y+=h
    prev.save(os.path.join(OUT,"ch1-vfx-preview.png"))
    print("preview",prev.size,"sheets",len(registry))

if __name__=="__main__": main()
