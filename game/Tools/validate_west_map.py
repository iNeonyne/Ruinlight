#!/usr/bin/env python3
"""Headless evidence for the bigger West map greybox (ticket A, no Unity).

Parses the one-line authoring calls in Assets/Data/Gate1ALevel.cs +
Assets/Data/WestMapLevel.cs (Prop/Terrace/Stair/Zone/Edge/Poi, plus
WestMap's RemoveProp/SetGrantsFlag mutations of the Gate 1A opening),
then BFS-proves walkability on a 1u grid with blocking props and the
HeightField band rule simplified to cells:

- cell band = round(height): stairs interpolate, else highest terrace
  under the cell centre, else band 0 (mirrors CollisionWorld.HeightField);
- a blocking prop blocks its footprint cells when tall or on the cell's
  band (mirrors Blocker.BlocksBand);
- a move is legal when the destination is unblocked and either the band
  does not rise (same band, or a one-way terrace drop), or the current /
  destination cell is a stair cell (stairs are the only legal ascent).

That band rule is what keeps the clearing enterable only via the
causeway stairs behind the Dawnbrand resonance gate even though its
north retaining wall now has a drop exit to the Aldenmere road, and the
crater SW breach + banner road open the rest of the West. NOTE: the
runtime controller does not enforce no-climb yet (BandAt only samples);
integrator TODO is recorded in WestMapLevel.cs header.

Checks: bounds/ids/kinds, POI count + zone containment, flag-ordered
zone graph, spawn->sanctuary, sanctuary->Briarford, crater->Millow,
clearing->Aldenmere approach via the north drop, spawn->every POI
(gate open), and resonance gate sealing crater->clearing (gate closed)
with a path once open. Exit 0 = PASS.
"""
import math
import re
import sys
from collections import deque
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
FAIL = []


def check(cond, msg):
    print(("PASS " if cond else "FAIL ") + msg)
    if not cond:
        FAIL.append(msg)


def num(s):
    return float(s.rstrip("f"))


PROP_RE = re.compile(
    r'(?m)^\s+Prop\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,'
    r'\s*([-\d.]+)f?,\s*(\d+),\s*(true|false),\s*(true|false),\s*([-\d.]+)f?,\s*"([^"]+)"\)')
TERRACE_RE = re.compile(
    r'(?m)^\s+Terrace\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,'
    r'\s*([-\d.]+)f?,\s*(\d+)\)')
STAIR_RE = re.compile(
    r'(?m)^\s+Stair\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,'
    r'\s*([-\d.]+)f?,\s*(\d+),\s*(\d+),\s*"([xy])"\)')
ZONE_RE = re.compile(
    r'(?m)^\s+Zone\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*([-\d.]+)f?,'
    r'\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*"([^"]+)",\s*(?:"([^"]*)"|(ResonanceFlag))\)')
EDGE_RE = re.compile(
    r'(?m)^\s+Edge\(level,\s*"([^"]+)",\s*"([^"]+)",\s*(?:"([^"]*)"|ResonanceFlag)\)')
POI_RE = re.compile(
    r'(?m)^\s+Poi\(level,\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*([-\d.]+)f?,'
    r'\s*([-\d.]+)f?,\s*"([^"]+)"\)')


def parse_props(src):
    props = [dict(id=m.group(1), x=num(m.group(2)), y=num(m.group(3)),
                  w=num(m.group(4)), h=num(m.group(5)), band=int(m.group(6)),
                  blocking=m.group(7) == "true", tall=m.group(8) == "true",
                  kind=m.group(10)) for m in PROP_RE.finditer(src)]
    # Gate 1A authors the resonance gate via its const id.
    for m in re.finditer(
            r'(?m)^\s+Prop\(level,\s*ResonanceGateId,\s*([-\d.]+)f?,\s*([-\d.]+)f?,'
            r'\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*(\d+),\s*(true|false),'
            r'\s*(true|false),\s*([-\d.]+)f?,\s*"([^"]+)"\)', src):
        props.append(dict(id="gate_resonance", x=num(m.group(1)), y=num(m.group(2)),
                          w=num(m.group(3)), h=num(m.group(4)), band=int(m.group(5)),
                          blocking=m.group(6) == "true", tall=m.group(7) == "true",
                          kind=m.group(9)))
    return props


def parse_zones(src):
    return [dict(id=m.group(1), x=num(m.group(2)), y=num(m.group(3)),
                 w=num(m.group(4)), h=num(m.group(5)),
                 intensity=float(m.group(6)), beat=m.group(7),
                 grants=m.group(8) if m.group(8) is not None
                 else "dawnbrand_resonance")
            for m in ZONE_RE.finditer(src)]


def parse_edges(src):
    return [(m.group(1), m.group(2),
             m.group(3) if m.group(3) is not None else "dawnbrand_resonance")
            for m in EDGE_RE.finditer(src)]


gate_src = (ROOT / "Assets/Data/Gate1ALevel.cs").read_text()
west_src = (ROOT / "Assets/Data/WestMapLevel.cs").read_text()

props = parse_props(gate_src)
terraces = [dict(id=m.group(1), x=num(m.group(2)), y=num(m.group(3)),
                 w=num(m.group(4)), h=num(m.group(5)), band=int(m.group(6)))
            for m in TERRACE_RE.finditer(gate_src)]
stairs = [dict(id=m.group(1), x=num(m.group(2)), y=num(m.group(3)),
               w=num(m.group(4)), h=num(m.group(5)), frm=int(m.group(6)),
               to=int(m.group(7)), axis=m.group(8))
          for m in STAIR_RE.finditer(gate_src + west_src)]
zones = parse_zones(gate_src)
edges = parse_edges(gate_src)
spawn = (float(re.search(r"SpawnX = ([-\d.]+)f", gate_src).group(1)),
         float(re.search(r"SpawnY = ([-\d.]+)f", gate_src).group(1)))

gate_clearing_grants = next(z["grants"] for z in zones if z["id"] == "clearing")
check(gate_clearing_grants == "",
      "Gate1A clearing grants '' before WestMap mutation")

# Apply WestMap mutations, then its authored additions.
removed = re.findall(r'(?m)^\s+RemoveProp\(level,\s*"([^"]+)"\)', west_src)
props = [p for p in props if p["id"] not in removed]
for zone_id, flag in re.findall(
        r'(?m)^\s+SetGrantsFlag\(level,\s*"([^"]+)",\s*"([^"]+)"\)', west_src):
    for z in zones:
        if z["id"] == zone_id:
            z["grants"] = flag
props += parse_props(west_src)
zones += parse_zones(west_src)
edges += parse_edges(west_src)
pois = [dict(id=m.group(1), name=m.group(2), kind=m.group(3),
             x=num(m.group(4)), y=num(m.group(5)), zone=m.group(6))
        for m in POI_RE.finditer(west_src)]

check('RegionId = "west"' in west_src, "WestMapLevel.RegionId == west")
check("new Rect2(-64f, -64f, 128f, 128f)" in west_src,
      "GroundBounds expanded to Rect2(-64,-64,128,128)")
check(sorted(removed) == ["clear_wall_n", "crater_rim_s", "crater_rim_w",
                          "sanct_wall_e"],
      f"opening walls replaced: {sorted(removed)}")
prop_ids = [p["id"] for p in props]
check(len(set(prop_ids)) == len(prop_ids), f"prop ids unique ({len(props)} props)")
check(not (set(removed) & set(prop_ids)), "removed opening walls absent")
for needed in ("gate_resonance", "remnant_boss", "shrine", "shrine_banner_road",
               "gate_aldenmere_vista", "marker_alba", "marker_tomas", "marker_vey"):
    check(needed in prop_ids, f"prop present: {needed}")
check("gate_aldenmere_road" not in prop_ids,
      "no unwired gate_aldenmere_road prop (graph flag documents intent)")

PROP_KINDS = {"wall", "column", "shrine", "banner", "pool", "rubble",
              "crystal", "marker", "boss", "gate",
              "house", "tree", "grave", "signpost"}
bad_kinds = sorted({p["kind"] for p in props} - PROP_KINDS)
check(not bad_kinds, f"prop kinds supported: bad={bad_kinds}")
outside = [p["id"] for p in props
           if p["x"] < -64 or p["y"] < -64
           or p["x"] + p["w"] > 64 or p["y"] + p["h"] > 64]
check(not outside, f"all props inside 128x128 bounds: outside={outside}")

zone_by_id = {z["id"]: z for z in zones}
check(len(zone_by_id) == len(zones), f"zone ids unique ({len(zones)} zones)")
expected_zones = {"crater", "approach", "sanctuary", "causeway", "clearing",
                  "banner_road", "briarford", "millow", "veywatch",
                  "aldenmere_approach", "graves", "corruption_front",
                  "west_wilds"}
check(set(zone_by_id) == expected_zones,
      f"zone set: {sorted(zone_by_id)}")
check(zone_by_id["sanctuary"]["grants"] == "dawnbrand_resonance",
      "sanctuary grants dawnbrand_resonance (Ch.1 intact)")
check(zone_by_id["clearing"]["grants"] == "remnant_broken",
      "clearing grants remnant_broken in WestMap only")
check(("clearing", "aldenmere_approach", "remnant_broken") in edges,
      "edge clearing->aldenmere_approach requires remnant_broken")
check(not any(f == "aldenmere_approach" and t == "clearing"
              for f, t, _ in edges),
      "no aldenmere_approach->clearing edge (one-way drop)")

# Flag-ordered zone graph reachability (mirrors LevelGraphValidator).
held, reached, progressed = set(), set(), True
while progressed:
    progressed = False
    for z in zones:
        if z["id"] in reached:
            continue
        if z["id"] == "crater" or any(
                to == z["id"] and frm in reached and (not req or req in held)
                for frm, to, req in edges):
            reached.add(z["id"])
            progressed = True
            if z["grants"]:
                held.add(z["grants"])
check(reached == set(zone_by_id),
      f"every zone reachable in graph (flags held: {sorted(held)})")

# POIs.
POI_KINDS = {"sanctuary", "village", "boss", "landmark", "secret", "road", "ruin"}
check(14 <= len(pois) <= 18, f"POI count {len(pois)} in 14..18")
check(len({p["id"] for p in pois}) == len(pois), "POI ids unique")
check(all(p["kind"] in POI_KINDS for p in pois),
      f"POI kinds valid: {sorted({p['kind'] for p in pois})}")
counts = {k: sum(1 for p in pois if p["kind"] == k) for k in POI_KINDS}
check(counts["sanctuary"] == 2 and counts["village"] == 3 and counts["boss"] == 1,
      f"sanctuary/village/boss POIs: {counts} (caps 3/region, <=4/region, no new boss)")
check(any(p["id"] == "sanctuary_banner_road" and p["kind"] == "sanctuary"
          for p in pois), "sanctuary_banner_road POI present")
poi_bad_zone = []
for p in pois:
    z = zone_by_id.get(p["zone"])
    if z is None or not (z["x"] <= p["x"] <= z["x"] + z["w"]
                         and z["y"] <= p["y"] <= z["y"] + z["h"]):
        poi_bad_zone.append(p["id"])
check(not poi_bad_zone, f"every POI inside its zone rect: bad={poi_bad_zone}")
nearest = max(min(math.hypot(p["x"] - q["x"], p["y"] - q["y"])
                  for q in pois if q is not p) for p in pois)
check(nearest <= 80, f"POI spacing: farthest nearest-neighbour leg {nearest:.0f}u "
                     f"(~{nearest / 5.2:.0f}s at run 5.2u/s, target <=30s)")

# ---- BFS on 1u grid with blocking props + band rule ----
def height_at(x, y):
    for s in stairs:
        if s["x"] <= x <= s["x"] + s["w"] and s["y"] <= y <= s["y"] + s["h"]:
            t = (x - s["x"]) / s["w"] if s["axis"] == "x" else (y - s["y"]) / s["h"]
            return s["frm"] + (s["to"] - s["frm"]) * max(0.0, min(1.0, t))
    band = 0
    for t in terraces:
        if t["x"] <= x <= t["x"] + t["w"] and t["y"] <= y <= t["y"] + t["h"]:
            band = max(band, t["band"])
    return float(band)


def on_stair(x, y):
    return any(s["x"] <= x <= s["x"] + s["w"] and s["y"] <= y <= s["y"] + s["h"]
               for s in stairs)


CELLS = [(x, y) for x in range(-63, 64) for y in range(-63, 64)]
BAND = {c: round(height_at(*c)) for c in CELLS}
STAIR_CELL = {c: on_stair(*c) for c in CELLS}


def blocked_cells(gate_open):
    blocked = set()
    for p in props:
        if not p["blocking"] or (gate_open and p["id"] == "gate_resonance"):
            continue
        for x in range(math.ceil(p["x"]), math.floor(p["x"] + p["w"]) + 1):
            for y in range(math.ceil(p["y"]), math.floor(p["y"] + p["h"]) + 1):
                if -63 <= x <= 63 and -63 <= y <= 63 and \
                        (p["tall"] or p["band"] == BAND[(x, y)]):
                    blocked.add((x, y))
    return blocked


BLOCKED = {False: blocked_cells(False), True: blocked_cells(True)}


def bfs(start, gate_open):
    start = (round(start[0]), round(start[1]))
    dist = {start: 0}
    queue = deque([start])
    blocked = BLOCKED[gate_open]
    while queue:
        cx, cy = queue.popleft()
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (cx + dx, cy + dy)
            if n in dist or n in blocked:
                continue
            if not (-63 <= n[0] <= 63 and -63 <= n[1] <= 63):
                continue
            # Band rule: same band or drop is fine; ascent only on stairs.
            if BAND[n] > BAND[(cx, cy)] and not (STAIR_CELL[(cx, cy)]
                                                 or STAIR_CELL[n]):
                continue
            dist[n] = dist[(cx, cy)] + 1
            queue.append(n)
    return dist


poi_at = {p["id"]: (round(p["x"]), round(p["y"])) for p in pois}
for pid, cell in poi_at.items():
    check(cell not in BLOCKED[True], f"POI cell walkable: {pid} {cell}")

closed = bfs(spawn, gate_open=False)
opened = bfs(spawn, gate_open=True)


def route(dist, target):
    return dist.get((round(target[0]), round(target[1])))


d = route(closed, poi_at["sanctuary_awakening"])
check(d is not None, f"BFS spawn -> sanctuary (gate closed): {d} steps")
d = bfs(poi_at["sanctuary_awakening"], gate_open=False).get(poi_at["briarford"])
check(d is not None and d <= 90,
      f"BFS sanctuary -> Briarford (east exit + banner road): {d} steps")
d = bfs(poi_at["awakening_crater"], gate_open=False).get(poi_at["millow"])
check(d is not None and d <= 80,  # 4-dir Manhattan; ~50u diagonal
      f"BFS crater -> Millow (SW breach): {d} steps")
for pid in ("briarford", "millow", "veywatch_post", "aldenmere_gate_vista",
            "graves_secret", "corruption_front_secret"):
    check(route(closed, poi_at[pid]) is not None,
          f"BFS spawn -> {pid} explorable before boss (gate closed)")
check(route(closed, poi_at["remnant_clearing"]) is None,
      "resonance gate closed: clearing unreachable from spawn "
      "(SW breach / banner road / north drop give no alternate entry)")
check(route(closed, (5, 16)) is None,
      "resonance gate closed: causeway sealed")
check(route(opened, poi_at["remnant_clearing"]) is not None,
      f"resonance gate open: spawn -> clearing {route(opened, poi_at['remnant_clearing'])} steps")
unreached = [pid for pid, cell in poi_at.items() if route(opened, cell) is None]
check(not unreached, f"BFS spawn -> every POI (gate open): unreached={unreached}")
d = bfs(poi_at["remnant_clearing"], gate_open=True).get(poi_at["aldenmere_road"])
check(d is not None and d <= 30,
      f"BFS clearing -> Aldenmere approach via north drop: {d} steps "
      "(short = drop exit, not the long way round)")
d = bfs(poi_at["aldenmere_road"], gate_open=False).get(poi_at["remnant_clearing"])
check(d is None,
      "Aldenmere road -> clearing impossible (band-2 ascent without stairs)")
print(f"INFO walkable cells gate-closed={len(closed)} gate-open={len(opened)} "
      f"props={len(props)} zones={len(zones)} pois={len(pois)} stairs={len(stairs)}")

print("\n" + ("ALL PASS" if not FAIL else f"{len(FAIL)} FAILURES"))
sys.exit(1 if FAIL else 0)
