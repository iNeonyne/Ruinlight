#!/usr/bin/env python3
"""Headless evidence for the bigger West map greybox (ticket A, no Unity).

Parses the one-line authoring calls in Assets/Data/Gate1ALevel.cs +
Assets/Data/WestMapLevel.cs (Prop/Terrace/Stair/Zone/Edge/Poi, plus
WestMap's RemoveProp mutations of the Gate 1A opening),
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
crater SW breach + banner road open the rest of the West. The runtime
controller enforces the same no-climb rule (height rise without stairs
slides along the edge). remnant_broken is granted on boss defeat only
(GreyboxBootstrap/ElyraController.GrantRemnantBroken), never on zone
entry; this validator asserts no zone grants it.

Checks: bounds/ids/kinds, POI count + zone containment, flag-ordered
zone graph, Ch.1 route legs with travel budgets (crater->sanctuary->
causeway->boss, sanctuary->Briarford/Millow/Veywatch), POI cadence
(BFS nearest-POI leg per POI) and dead-time coverage, one-way drop
correctness (clearing->Aldenmere road, no ascent back, return loop to
sanctuary so the drop cannot soft-lock), Aldenmere vista precinct
sealed pre-boss (checkpoint gate keyed to remnant_broken) and open
post-boss with the locked city gate never bypassable, resonance gate
sealing crater->clearing, and streaming-seam residency (every
prop/terrace/stair owner cell within the radius-1 load ring of every
cell it intersects, so no border visual pops at a seam), zone-rect
overlaps (QC-07), meaningful-POI cadence excluding road micro-pulls
(QC-02), encounter placement (QC-01/QC-02: standard-pack threat,
spawn/respawn aggro margins, pack separation beyond combined aggro,
combat-zone coverage) and boss entry read (QC-04).
BFS states are (resonance gate open, remnant broken). Exit 0 = PASS.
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
      "Gate1A clearing grants '' (remnant_broken is boss-defeat only)")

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
               "gate_aldenmere_vista", "gate_aldenmere_checkpoint",
               "marker_alba", "marker_tomas", "marker_vey"):
    check(needed in prop_ids, f"prop present: {needed}")
check("gate_aldenmere_road" not in prop_ids,
      "no unwired gate_aldenmere_road prop (checkpoint gate is the wired one)")
edge_segments = [i for i in prop_ids if i.startswith("west_edge_")]
check(len(edge_segments) == 16,
      f"boundary walls authored per streaming cell: {len(edge_segments)} segments")

PROP_KINDS = {"wall", "column", "shrine", "banner", "pool", "rubble",
              "crystal", "marker", "boss", "gate",
              "house", "tree", "grave", "signpost",
              "wagon", "bush", "well", "stall"}
bad_kinds = sorted({p["kind"] for p in props} - PROP_KINDS)
check(not bad_kinds, f"prop kinds supported: bad={bad_kinds}")
outside = [p["id"] for p in props
           if p["x"] < -64 or p["y"] < -64
           or p["x"] + p["w"] > 64 or p["y"] + p["h"] > 64]
check(not outside, f"all props inside 128x128 bounds: outside={outside}")

# Streaming-seam residency (logic): CellPartition owns each item by its
# footprint-centre cell and keeps it whole; the load ring is radius 1
# (StreamingConfig). An item intersecting a cell whose owner is >1 ring
# away would pop out while in camera view at that seam (the old single
# 128u boundary walls did exactly this at map corners).
def seam_violations(items):
    bad = []
    for it in items:
        owner = (math.floor((it["x"] + it["w"] / 2) / 32),
                 math.floor((it["y"] + it["h"] / 2) / 32))
        for cx in range(math.floor(it["x"] / 32),
                        math.floor((it["x"] + it["w"] - 1e-6) / 32) + 1):
            for cy in range(math.floor(it["y"] / 32),
                            math.floor((it["y"] + it["h"] - 1e-6) / 32) + 1):
                if max(abs(cx - owner[0]), abs(cy - owner[1])) > 1:
                    bad.append(it["id"])
    return sorted(set(bad))

for label, items in (("props", props), ("terraces", terraces),
                     ("stairs", stairs)):
    bad = seam_violations(items)
    check(not bad, f"seam residency: every {label[:-1]} owner cell within "
                   f"load ring 1 of all cells it intersects: bad={bad}")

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
check(zone_by_id["clearing"]["grants"] == "",
      "clearing grants nothing on entry in WestMap (boss-defeat grant)")
check(not any(z["grants"] == "remnant_broken" for z in zones),
      "no zone grants remnant_broken on entry")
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
_shrine_prop = next(p for p in props if p["id"] == "shrine_banner_road")
_shrine_poi = next(p for p in pois if p["id"] == "sanctuary_banner_road")
_west_touch = (_shrine_prop["x"] - 0.3, _shrine_prop["y"] + _shrine_prop["h"] / 2)
check(math.dist(_west_touch, (_shrine_poi["x"], _shrine_poi["y"])) <= 3.0,
      f"banner shrine west-side touch {_west_touch} within 3u rest "
      f"radius of POI ({_shrine_poi['x']}, {_shrine_poi['y']})")
check(not (_shrine_prop["x"] <= _shrine_poi["x"]
           <= _shrine_prop["x"] + _shrine_prop["w"]
           and _shrine_prop["y"] <= _shrine_poi["y"]
           <= _shrine_prop["y"] + _shrine_prop["h"]),
      "banner shrine POI/respawn outside shrine prop footprint")
poi_bad_zone = []
for p in pois:
    z = zone_by_id.get(p["zone"])
    if z is None or not (z["x"] <= p["x"] <= z["x"] + z["w"]
                         and z["y"] <= p["y"] <= z["y"] + z["h"]):
        poi_bad_zone.append(p["id"])
check(not poi_bad_zone, f"every POI inside its zone rect: bad={poi_bad_zone}")
# POI cadence is BFS-proved below (walkable legs, not Euclidean).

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


def blocked_cells(resonance_open, remnant_broken):
    blocked = set()
    for p in props:
        if not p["blocking"]:
            continue
        if resonance_open and p["id"] == "gate_resonance":
            continue
        if remnant_broken and p["id"] == "gate_aldenmere_checkpoint":
            continue
        for x in range(math.ceil(p["x"]), math.floor(p["x"] + p["w"]) + 1):
            for y in range(math.ceil(p["y"]), math.floor(p["y"] + p["h"]) + 1):
                if -63 <= x <= 63 and -63 <= y <= 63 and \
                        (p["tall"] or p["band"] == BAND[(x, y)]):
                    blocked.add((x, y))
    return blocked


# States: (resonance_open, remnant_broken). Pre-boss exploration is
# (True, False) once Dawnbrand resonance is held; (False, False) is the
# fresh spawn; (True, True) is post-boss.
BLOCKED = {(r, b): blocked_cells(r, b)
           for r in (False, True) for b in (False, True)}


def bfs(start, resonance_open, remnant_broken=False):
    start = (round(start[0]), round(start[1]))
    dist = {start: 0}
    queue = deque([start])
    blocked = BLOCKED[(resonance_open, remnant_broken)]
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
    check(cell not in BLOCKED[(True, True)], f"POI cell walkable: {pid} {cell}")

fresh = bfs(spawn, False, False)          # no resonance, boss alive
pre_boss = bfs(spawn, True, False)        # resonance held, boss alive
post_boss = bfs(spawn, True, True)        # remnant broken


def leg(dist, pid):
    return dist.get(poi_at[pid])


def secs(steps):
    # 4-dir BFS steps overestimate diagonal travel; run speed 5.2u/s.
    return f"{steps} steps (~{steps / 5.2:.0f}s at run, Manhattan)"


# --- Ch.1 spine readability: crater -> sanctuary -> causeway -> boss ---
d = leg(fresh, "sanctuary_awakening")
check(d is not None and d <= 45,
      f"route crater -> sanctuary (fresh spawn): {secs(d) if d else d}")
check(leg(fresh, "remnant_clearing") is None,
      "resonance gate closed: clearing unreachable from spawn "
      "(SW breach / banner road / north drop give no alternate entry)")
check(fresh.get((5, 16)) is None, "resonance gate closed: causeway sealed")
from_sanctuary = bfs(poi_at["sanctuary_awakening"], True, False)
d = leg(from_sanctuary, "remnant_clearing")
check(d is not None and d <= 45,
      f"route sanctuary -> causeway -> boss (resonance open): "
      f"{secs(d) if d else d}")

# --- Sanctuary spokes: Briarford / Millow / Veywatch all readable ---
for pid, budget in (("briarford", 90), ("veywatch_post", 70),
                    ("sanctuary_banner_road", 60)):
    d = leg(from_sanctuary, pid)
    check(d is not None and d <= budget,
          f"route sanctuary -> {pid}: {secs(d) if d else d} (budget {budget})")
# Millow reads via the crater SW breach, not the banner road.
d = bfs(poi_at["awakening_crater"], False, False).get(poi_at["millow"])
check(d is not None and d <= 80,
      f"route crater -> Millow (SW breach): {secs(d) if d else d}")
d = leg(from_sanctuary, "millow")
check(d is not None and d <= 130,
      f"route sanctuary -> Millow (loop either way round): "
      f"{secs(d) if d else d}")
for a, b, budget in (("briarford", "millow", 120),
                     ("briarford", "veywatch_post", 90)):
    d = bfs(poi_at[a], True, False).get(poi_at[b])
    check(d is not None and d <= budget,
          f"route {a} -> {b}: {secs(d) if d else d} (budget {budget})")

# --- Pre-boss exploration: settlements/secrets/approach open, vista not
for pid in ("briarford", "millow", "veywatch_post", "aldenmere_road",
            "graves_secret", "corruption_front_secret"):
    check(leg(pre_boss, pid) is not None,
          f"pre-boss explorable: spawn -> {pid}")
check(leg(fresh, "aldenmere_gate_vista") is None
      and leg(pre_boss, "aldenmere_gate_vista") is None,
      "Aldenmere vista sealed pre-boss (checkpoint gate; Veywatch and "
      "corruption roads reach the approach, not the precinct)")
d = bfs(poi_at["veywatch_post"], True, False).get(poi_at["aldenmere_gate_vista"])
check(d is None, "Veywatch -> vista impossible pre-boss")

# --- Post-boss: drop -> road -> checkpoint -> vista; city stays shut ---
from_clearing = bfs(poi_at["remnant_clearing"], True, True)
d = leg(from_clearing, "aldenmere_road")
check(d is not None and d <= 30,
      f"one-way drop clearing -> Aldenmere road: {secs(d) if d else d} "
      "(short = drop exit, not the long way round)")
d = leg(from_clearing, "aldenmere_gate_vista")
check(d is not None and d <= 60,
      f"post-boss clearing -> vista via drop + checkpoint: "
      f"{secs(d) if d else d}")
check(leg(post_boss, "aldenmere_gate_vista") is not None,
      "post-boss spawn -> vista reachable (checkpoint open)")
for label, dist in (("pre-boss", pre_boss), ("post-boss", post_boss)):
    check(dist.get((16, 58)) is None,
          f"{label}: behind locked Aldenmere city gate unreachable "
          "(gate line pylon-to-wall, no walk-around)")

# --- One-way drop correctness: no ascent back, but no soft-lock ---
# Direct ascent back up the drop is impossible; with the resonance gate
# shut there is no path from the drop landing into the clearing at all.
# (Post-resonance the long loop road->Veywatch->sanctuary->causeway
# re-enters legitimately — that is the return loop proved next.)
d = bfs((0, 36), False, False).get(poi_at["remnant_clearing"])
check(d is None,
      "drop landing -> clearing impossible without resonance "
      "(band-2 ascent without stairs; no alternate boss entry)")
d = bfs(poi_at["aldenmere_road"], True, True).get(poi_at["sanctuary_awakening"])
check(d is not None and d <= 130,
      f"drop landing -> sanctuary return loop (Veywatch/banner road): "
      f"{secs(d) if d else d} (drop cannot soft-lock)")
d = leg(from_clearing, "sanctuary_awakening")
check(d is not None and d <= 60,
      f"clearing -> sanctuary back via causeway: {secs(d) if d else d}")

unreached = [pid for pid in poi_at if leg(post_boss, pid) is None]
check(not unreached,
      f"post-boss spawn -> every POI: unreached={unreached}")

# --- POI cadence / dead time (level_design: beat ~every 30s, p90 <=45s)
# Nearest-POI walkable leg from every POI (post-boss state, all open).
worst = (0, "")
for pid in poi_at:
    dist = bfs(poi_at[pid], True, True)
    nearest = min(dist[poi_at[q]] for q in poi_at if q != pid)
    if nearest > worst[0]:
        worst = (nearest, pid)
check(worst[0] <= 30 * 5.2,
      f"POI cadence: longest nearest-POI leg {worst[1]} {secs(worst[0])} "
      "(target <=30s of route travel)")
# Dead-time coverage: multi-source BFS from all POIs over walkable cells
# (direction-agnostic approximation; drops only shorten real routes).
coverage = {poi_at[pid]: 0 for pid in poi_at}
queue = deque(coverage)
blocked = BLOCKED[(True, True)]
while queue:
    cx, cy = queue.popleft()
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        n = (cx + dx, cy + dy)
        if n in coverage or n in blocked:
            continue
        if not (-63 <= n[0] <= 63 and -63 <= n[1] <= 63):
            continue
        if BAND[n] > BAND[(cx, cy)] and not (STAIR_CELL[(cx, cy)]
                                             or STAIR_CELL[n]):
            continue
        coverage[n] = coverage[(cx, cy)] + 1
        queue.append(n)
vals = sorted(coverage.values())
p90 = vals[int(len(vals) * 0.9)]
check(p90 <= 45 * 5.2 and vals[-1] <= 45 * 5.2,
      f"dead-time coverage: p90 {secs(p90)}, max {secs(vals[-1])} "
      "from nearest POI (p90 target <=45s; corners are boundary wilds)")

# --- Zone overlaps (QC-07): only the west_wilds fallback may overlap ---
overlaps = []
for i, a in enumerate(zones):
    for b in zones[i + 1:]:
        if "west_wilds" in (a["id"], b["id"]):
            continue
        ox = min(a["x"] + a["w"], b["x"] + b["w"]) - max(a["x"], b["x"])
        oy = min(a["y"] + a["h"], b["y"] + b["h"]) - max(a["y"], b["y"])
        if ox > 0 and oy > 0:
            overlaps.append(f"{a['id']}/{b['id']} {ox:.0f}x{oy:.0f}")
check(not overlaps, f"zone rects overlap only via west_wilds: {overlaps}")

# --- Meaningful POI cadence (QC-02): road POIs are micro-pulls and do
# not reset the ~30s beat clock, so re-run cadence/coverage without them.
meaningful = [p for p in pois if p["kind"] != "road"]
worst_m = (0, "")
for p in meaningful:
    dist = bfs(poi_at[p["id"]], True, True)
    nearest = min(dist[poi_at[q["id"]]] for q in meaningful
                  if q["id"] != p["id"])
    if nearest > worst_m[0]:
        worst_m = (nearest, p["id"])
check(worst_m[0] <= 30 * 5.2,
      f"meaningful POI cadence (road excluded): longest nearest leg "
      f"{worst_m[1]} {secs(worst_m[0])} (target <=30s)")
coverage_m = {poi_at[p["id"]]: 0 for p in meaningful}
queue = deque(coverage_m)
while queue:
    cx, cy = queue.popleft()
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        n = (cx + dx, cy + dy)
        if n in coverage_m or n in blocked:
            continue
        if not (-63 <= n[0] <= 63 and -63 <= n[1] <= 63):
            continue
        if BAND[n] > BAND[(cx, cy)] and not (STAIR_CELL[(cx, cy)]
                                             or STAIR_CELL[n]):
            continue
        coverage_m[n] = coverage_m[(cx, cy)] + 1
        queue.append(n)
vals_m = sorted(coverage_m.values())
p90_m = vals_m[int(len(vals_m) * 0.9)]
check(p90_m <= 45 * 5.2,
      f"meaningful dead-time coverage (road excluded): p90 "
      f"{secs(p90_m)}, max {secs(vals_m[-1])} (p90 target <=45s)")

# --- Encounter placement (QC-01/QC-02) ---
role_src = (ROOT / "Assets/Gameplay/Enemies/EnemyRole.cs").read_text()
profiles = {}
for m in re.finditer(
        r"new EnemyRoleProfile\(EnemyRole\.(\w+),\s*(\d+),\s*"
        r"[\d.]+f,\s*([\d.]+)f,", role_src):
    profiles[m.group(1)] = (int(m.group(2)), float(m.group(3)))
check(len(profiles) == 10, f"enemy role profiles parsed: {len(profiles)}")
placement_src = (ROOT / "Assets/Gameplay/Enemies/"
                 "WestEncounterPlacement.cs").read_text()
homes = [dict(pack=m.group(1), zone=m.group(2), role=m.group(3),
              x=num(m.group(4)), y=num(m.group(5)))
         for m in re.finditer(
             r'(?m)^\s+Add\(packs,\s*"([^"]+)",\s*"([^"]+)",\s*'
             r'EnemyRole\.(\w+),\s*([-\d.]+)f,\s*([-\d.]+)f\);',
             placement_src)]
packs = {}
for h in homes:
    packs.setdefault(h["pack"], []).append(h)
check(len(packs) == 5 and len(homes) == 23,
      f"encounter packs/homes authored: {len(packs)} packs, "
      f"{len(homes)} homes")
for pack_id, members in sorted(packs.items()):
    threat = sum(profiles[m["role"]][0] for m in members)
    roles = [m["role"] for m in members]
    check(8 <= threat <= 12 and len(members) <= 6
          and all(roles.count(r) <= 2 for r in set(roles)),
          f"pack {pack_id}: threat {threat} in 8..12, "
          f"{len(members)} live, roles {roles}")
banner_respawn = (38.15, -6.2)
sanctuary_respawn = (16.0, 11.0)
for h in homes:
    aggro = profiles[h["role"]][1]
    who = f"{h['pack']} {h['role']} ({h['x']},{h['y']})"
    check(math.dist((h["x"], h["y"]), spawn) > aggro + 1.5,
          f"{who} cannot aggro spawn (QC-01)")
    check(math.dist((h["x"], h["y"]), banner_respawn) > aggro + 1.5,
          f"{who} cannot camp banner respawn")
    check(math.dist((h["x"], h["y"]), sanctuary_respawn) > aggro,
          f"{who} outside sanctuary respawn aggro")
    containing = [z for z in zones
                  if z["x"] <= h["x"] <= z["x"] + z["w"]
                  and z["y"] <= h["y"] <= z["y"] + z["h"]]
    smallest = min(containing, key=lambda z: z["w"] * z["h"])
    check(smallest["id"] == h["zone"],
          f"{who} home zone {smallest['id']} == authored {h['zone']}")
    cell = (round(h["x"]), round(h["y"]))
    inside_prop = [p["id"] for p in props if p["blocking"]
                   and p["x"] <= h["x"] <= p["x"] + p["w"]
                   and p["y"] <= h["y"] <= p["y"] + p["h"]]
    check(cell not in BLOCKED[(True, True)] and not inside_prop,
          f"{who} home walkable, not in blocking prop {inside_prop}")
pack_ids = sorted(packs)
for i, a in enumerate(pack_ids):
    for b in pack_ids[i + 1:]:
        worst_sep = min(
            math.dist((x["x"], x["y"]), (y["x"], y["y"]))
            - profiles[x["role"]][1] - profiles[y["role"]][1]
            for x in packs[a] for y in packs[b])
        check(worst_sep > 0,
              f"packs {a}/{b} separated beyond combined aggro "
              f"(margin {worst_sep:.1f}u, one token pool engages)")
covered_zones = {h["zone"] for h in homes}
for z in zones:
    if z["beat"] == "combat" and z["intensity"] >= 0.30:
        check(z["id"] in covered_zones or z["id"] == "causeway",
              f"combat zone {z['id']} {z['intensity']} has a pack "
              "(causeway exempt: authored build beat)")

# --- Boss entry read (QC-04) + arena signposting props ---
boss_src = (ROOT / "Assets/Gameplay/Enemies/BossRemnant.cs").read_text()
aggro_range = float(re.search(r"AggroRange = ([\d.]+)f", boss_src).group(1))
boss_prop = next(p for p in props if p["id"] == "remnant_boss")
boss_home = (boss_prop["x"] + boss_prop["w"] / 2,
             boss_prop["y"] + boss_prop["h"] / 2)
crest = (1.0, 22.0)
check(math.dist(boss_home, crest) > aggro_range,
      f"boss home {boss_home} does not first-engage at stair crest "
      f"{crest} (dist {math.dist(boss_home, crest):.1f} > aggro "
      f"{aggro_range}, QC-04)")
for needed in ("signpost_clear_north_inside", "banner_clear_south_a",
               "banner_clear_south_b", "signpost_clear_south",
               "signpost_sanct_west", "cause_banner_north",
               "banner_spine_m_a", "banner_shortcut_a"):
    check(needed in prop_ids, f"signposting prop present: {needed}")

print(f"INFO walkable cells fresh={len(fresh)} pre-boss={len(pre_boss)} "
      f"post-boss={len(post_boss)} props={len(props)} zones={len(zones)} "
      f"pois={len(pois)} stairs={len(stairs)}")

print("\n" + ("ALL PASS" if not FAIL else f"{len(FAIL)} FAILURES"))
sys.exit(1 if FAIL else 0)
