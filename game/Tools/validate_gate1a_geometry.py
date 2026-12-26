#!/usr/bin/env python3
"""Headless evidence for Gate 1A greybox (Framework V2 ticket A, no Unity needed).

Parses authored level data in Assets/Data/Gate1ALevel.cs, then BFS-proves
walkability spawn -> shrine (resonance gate closed, clearing sealed) and
spawn -> clearing (gate open), with foot-box collision + height bands +
stairs-only band changes. Also checks zone-graph flag order, manifest/asmdef
JSON, .meta GUID uniqueness, scene GUID resolution, C# brace balance
(syntax smoke only; real Unity compile still required on first editor open).
Exit 0 = PASS.
"""
import json, re, sys
from collections import deque
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
FAIL = []

def check(cond, msg):
    print(("PASS " if cond else "FAIL ") + msg)
    if not cond:
        FAIL.append(msg)

src = (ROOT / "Assets/Data/Gate1ALevel.cs").read_text()
num = lambda s: float(s.rstrip("f"))

props = []
for m in re.finditer(r'Prop\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*(\d+),\s*(true|false),\s*(true|false),\s*([-\d.]+)f?,\s*"([^"]+)"\)', src):
    props.append(dict(id=m.group(1), x=num(m.group(2)), y=num(m.group(3)), w=num(m.group(4)),
                      h=num(m.group(5)), band=int(m.group(6)), blocking=m.group(7) == "true",
                      tall=m.group(8) == "true", kind=m.group(10)))
for m in re.finditer(r'Prop\(level,\s*ResonanceGateId,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*(\d+),\s*(true|false),\s*(true|false),\s*([-\d.]+)f?,\s*"([^"]+)"\)', src):
    props.append(dict(id="gate_resonance", x=num(m.group(1)), y=num(m.group(2)), w=num(m.group(3)),
                      h=num(m.group(4)), band=int(m.group(5)), blocking=m.group(6) == "true",
                      tall=m.group(7) == "true", kind=m.group(9)))
terraces = [dict(id=m.group(1), x=num(m.group(2)), y=num(m.group(3)), w=num(m.group(4)),
                 h=num(m.group(5)), band=int(m.group(6)))
            for m in re.finditer(r'Terrace\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*(\d+)\)', src)]
stairs = [dict(id=m.group(1), x=num(m.group(2)), y=num(m.group(3)), w=num(m.group(4)),
               h=num(m.group(5)), frm=int(m.group(6)), to=int(m.group(7)), axis=m.group(8))
          for m in re.finditer(r'Stair\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*(\d+),\s*(\d+),\s*"([xy])"\)', src)]
zones = []
for m in re.finditer(r'Zone\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*"([^"]+)",\s*(?:"([^"]*)"|(ResonanceFlag))\)', src):
    zones.append(dict(id=m.group(1), intensity=float(m.group(6)), beat=m.group(7),
                      grants=m.group(8) if m.group(8) is not None else "dawnbrand_resonance"))
edges = [(m.group(1), m.group(2), m.group(3) if m.group(3) is not None else "dawnbrand_resonance")
         for m in re.finditer(r'Edge\(level,\s*"([^"]+)",\s*"([^"]+)",\s*(?:"([^"]*)"|ResonanceFlag)\)', src)]
spawn = (float(re.search(r"SpawnX = ([-\d.]+)f", src).group(1)),
         float(re.search(r"SpawnY = ([-\d.]+)f", src).group(1)))

check(len(props) >= 40, f"parsed {len(props)} props")
check(len(terraces) == 3 and len(stairs) == 2, f"terraces={len(terraces)} stairs={len(stairs)}")
check(len({p['id'] for p in props}) == len(props), "prop ids unique")
check([z['id'] for z in zones] == ["crater", "approach", "sanctuary", "causeway", "clearing"],
      f"zone order S-curve: {[z['id'] for z in zones]}")
inten = [z['intensity'] for z in zones]
check(inten[2] < inten[1] and inten[2] < inten[3] and inten[4] == max(inten),
      f"intensity sawtooth breather before climax: {inten}")

held, reached, progressed = set(), set(), True
while progressed:
    progressed = False
    for z in zones:
        if z['id'] in reached:
            continue
        if z['id'] == "crater" or any(to == z['id'] and frm in reached and (not req or req in held)
                                      for frm, to, req in edges):
            reached.add(z['id']); progressed = True
            if z['grants']:
                held.add(z['grants'])
check(reached == {z['id'] for z in zones}, f"zone graph flag-ordered reachable: {sorted(reached)}")

FOOT_W, FOOT_D, STEP = 0.60, 0.36, 0.25
BOUNDS = (-10.0, -10.0, 24.0, 36.0)

def height_at(x, y):
    for s in stairs:
        if s['x'] <= x <= s['x'] + s['w'] and s['y'] <= y <= s['y'] + s['h']:
            t = (x - s['x']) / s['w'] if s['axis'] == 'x' else (y - s['y']) / s['h']
            return s['frm'] + (s['to'] - s['frm']) * max(0.0, min(1.0, t))
    band = 0
    for t in terraces:
        if t['x'] <= x <= t['x'] + t['w'] and t['y'] <= y <= t['y'] + t['h']:
            band = max(band, t['band'])
    return float(band)

def free(x, y, gate_open):
    band = round(height_at(x, y))
    bx0, bx1, by0, by1 = x - FOOT_W/2, x + FOOT_W/2, y - FOOT_D/2, y + FOOT_D/2
    for p in props:
        if not p['blocking'] or (gate_open and p['id'] == "gate_resonance"):
            continue
        if not (p['tall'] or p['band'] == band):
            continue
        if bx0 < p['x'] + p['w'] and bx1 > p['x'] and by0 < p['y'] + p['h'] and by1 > p['y']:
            return False
    return True

def bfs(gate_open):
    start = (round(spawn[0] / STEP), round(spawn[1] / STEP))
    seen, q = {start}, deque([start])
    while q:
        cx, cy = q.popleft()
        x, y, h = cx * STEP, cy * STEP, height_at(cx * STEP, cy * STEP)
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (cx + dx, cy + dy)
            if n in seen:
                continue
            nx, ny = n[0] * STEP, n[1] * STEP
            if not (BOUNDS[0] <= nx <= BOUNDS[2] and BOUNDS[1] <= ny <= BOUNDS[3]):
                continue
            if abs(height_at(nx, ny) - h) > 0.6 or not free(nx, ny, gate_open):
                continue
            seen.add(n); q.append(n)
    return {(cx * STEP, cy * STEP) for cx, cy in seen}

def reaches(cells, x, y, r=0.75):
    return any(abs(cx - x) <= r and abs(cy - y) <= r for cx, cy in cells)

closed = bfs(False)
check(reaches(closed, spawn[0], spawn[1]), "spawn walkable")
check(reaches(closed, 15.0, 6.0), "stairs_sanctuary midpoint reachable (gate closed)")
check(reaches(closed, 16.0, 12.0), "sanctuary interior reachable (gate closed)")
shrine = next(p for p in props if p['id'] == "shrine")
sx, sy = shrine['x'] + shrine['w']/2, shrine['y'] + shrine['h']/2
check(any((cx-sx)**2 + (cy-sy)**2 <= (1.4*2.2)**2 for cx, cy in closed),
      "shrine resonance radius reachable (gate closed)")
check(not reaches(closed, 5.0, 16.0), "causeway sealed before resonance")
check(not reaches(closed, 0.0, 26.0), "clearing sealed before resonance")

opened = bfs(True)
check(reaches(opened, 5.0, 16.0), "causeway reachable after resonance")
check(reaches(opened, 1.25, 20.0), "stairs_clearing midpoint reachable after resonance")
check(reaches(opened, 0.0, 26.0), "clearing arena reachable after resonance")
check(reaches(opened, 0.0, 27.5), "remnant boss approach reachable after resonance")
print(f"INFO walkable cells gate-closed={len(closed)} gate-open={len(opened)} step={STEP}")

for s in stairs:
    width = s['w'] if s['axis'] == 'y' else s['h']
    check(width >= FOOT_W * 2.5, f"{s['id']} width {width} >= 2.5x foot width")

manifest = json.loads((ROOT / "Packages/manifest.json").read_text())
for pkg in ("com.unity.inputsystem", "com.unity.cinemachine",
            "com.unity.addressables", "com.unity.2d.tilemap.extras"):
    check(pkg in manifest["dependencies"], f"manifest pins {pkg}={manifest['dependencies'].get(pkg)}")
for asm in ROOT.glob("Assets/**/*.asmdef"):
    json.loads(asm.read_text())
check(True, "all asmdef JSON valid")
check("6000.3.31f1" in (ROOT / "ProjectSettings/ProjectVersion.txt").read_text(),
      "ProjectVersion pinned 6000.3.31f1")

guids = {}
for meta in ROOT.glob("Assets/**/*.meta"):
    m = re.search(r"guid: ([0-9a-f]{32})", meta.read_text())
    if m:
        check(m.group(1) not in guids, f"meta GUID unique {meta.relative_to(ROOT)}")
        guids[m.group(1)] = str(meta.relative_to(ROOT))
scene = (ROOT / "Assets/Scenes/GreyboxGate1A.unity").read_text()
for g in re.findall(r"guid: ([0-9a-f]{32})", scene):
    if set(g) != {"0"}:
        check(g in guids, f"scene GUID resolves to {guids.get(g, 'MISSING')}")

def balance(text):
    text = re.sub(r'//[^\n]*', '', text)
    text = re.sub(r'/\*.*?\*/', '', text, flags=re.S)
    text = re.sub(r'"(?:\\.|[^"\\])*"', '""', text)
    text = re.sub(r"'(?:\\.|[^'\\])'", "''", text)
    return (text.count('{') - text.count('}'), text.count('(') - text.count(')'),
            text.count('[') - text.count(']'))

for cs in sorted(ROOT.glob("Assets/**/*.cs")):
    check(balance(cs.read_text()) == (0, 0, 0), f"C# balance {cs.relative_to(ROOT)}")

print("\n" + ("ALL PASS" if not FAIL else f"{len(FAIL)} FAILURES"))
sys.exit(1 if FAIL else 0)
