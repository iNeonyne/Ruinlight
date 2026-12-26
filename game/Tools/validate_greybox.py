"""Greybox route / soft-lock / pacing validator (Framework V2 ticket B).

Checks, per level_design + eclipsia_game_dev skills:
- grid shape/legend sanity, spawn and POIs on walkable tiles;
- tile BFS (4-dir, no corner cutting) spawn -> sanctuary -> boss, every
  POI reachable, authored critical-path clearance >= half the minimum
  corridor width (>= 2.5x hero diameter), hazards off the critical path;
- room-graph reachability as a state-space search over
  (node, held grants): goal reachable, no grant behind its own gate,
  optional nodes never gate the goal;
- soft-lock sweep: from every reachable state a safe node (sanctuary /
  exit) is reachable again, including one-way shortcut landings;
- pacing lint: teach/rest opening, <= 2 consecutive beats >= 0.7
  intensity, rest immediately before the climax.

Usage: python3 validate_greybox.py [greybox.json]
"""
from __future__ import annotations

import math
from collections import deque

from validator_common import (Grid, Reporter, critical_polyline, load_data,
                              point_aabb_distance, polyline_points, run_module,
                              tile_centre)


def state_space(data: dict, drop_optional: bool = False):
    """Reachable (node, frozenset(grants)) states and their transitions."""
    nodes = {n["id"]: n for n in data["nodes"]}
    exits = {}
    for e in data["exits"]:
        if drop_optional and (nodes[e["from"]].get("optional")
                              or nodes[e["to"]].get("optional")):
            continue
        exits.setdefault(e["from"], []).append(e)
    start = (data["start_node"], frozenset(nodes[data["start_node"]].get("grants", [])))
    seen, transitions, queue = {start}, {}, deque([start])
    while queue:
        node, grants = queue.popleft()
        nxt = []
        for e in exits.get(node, []):
            if set(e.get("needs", [])) <= grants:
                new_grants = grants | set(nodes[e["to"]].get("grants", []))
                state = (e["to"], frozenset(new_grants))
                nxt.append(state)
                if state not in seen:
                    seen.add(state)
                    queue.append(state)
        transitions[(node, grants)] = nxt
    return seen, transitions


def validate(data: dict) -> Reporter:
    r = Reporter("greybox route / soft-lock")
    grid = Grid(data)
    metrics = data["metrics"]

    rows_ok = (len(grid.rows) == grid.height
               and all(len(row) == grid.width for row in grid.rows)
               and all(ch in "#.~" for row in grid.rows for ch in row))
    r.check("grid shape and legend (# blocker, . floor, ~ hazard)", rows_ok,
            f"{grid.width}x{grid.height}")

    spawn = tuple(data["spawn"])
    r.check("spawn on walkable tile", grid.walkable(*spawn), f"spawn={spawn}")
    bad_pois = [p["id"] for p in data["pois"] if not grid.walkable(*p["at"])]
    r.check("all POIs on walkable tiles", not bad_pois, f"bad={bad_pois}")

    pois = {p["id"]: tuple(p["at"]) for p in data["pois"]}
    route = grid.bfs_path(spawn, pois["sanctuary"])
    r.check("BFS route spawn -> sanctuary", route is not None,
            f"{len(route) - 1} steps" if route else "unreachable")
    route2 = grid.bfs_path(pois["sanctuary"], pois["clearing_boss"])
    r.check("BFS route sanctuary -> clearing boss", route2 is not None,
            f"{len(route2) - 1} steps" if route2 else "unreachable")
    full = grid.bfs_path(spawn, pois["clearing_exit"])
    r.check("BFS route spawn -> clearing exit (full S-curve)", full is not None,
            f"{len(full) - 1} steps" if full else "unreachable")

    reached = grid.reachable(spawn)
    unreached = [pid for pid, at in pois.items() if at not in reached]
    r.check("every POI reachable from spawn (incl. optional branches)",
            not unreached, f"unreached={unreached}")

    # Authored-path clearance: hero centre must keep half the minimum
    # corridor width from any blocker tile (corridor >= 2.5x diameter).
    polyline = critical_polyline(data)
    blockers = grid.blocker_tiles()
    # Only blockers near the path matter; pre-filter by bounding box.
    min_clear = math.inf
    for p in polyline_points(polyline, step=0.1):
        for bx, by in blockers:
            if abs(bx + 0.5 - p[0]) > 3 or abs(by + 0.5 - p[1]) > 3:
                continue
            min_clear = min(min_clear,
                            point_aabb_distance(p, (bx + 0.5, by + 0.5), 0.5, 0.5))
    need = metrics["min_corridor_width_u"] / 2
    r.check("critical-path clearance >= half min corridor width",
            min_clear >= need,
            f"min clearance {min_clear:.2f}u, need {need:.2f}u "
            f"(corridor {metrics['min_corridor_width_u']}u = 2.5x hero diameter)")

    hazards = [(x, y) for y in range(grid.height) for x in range(grid.width)
               if grid.rows[y][x] == "~"]
    hero_r = metrics["hero_foot_radius_u"]
    hazard_clear = min(
        (point_aabb_distance(p, tile_centre(h), 0.5, 0.5)
         for p in polyline_points(polyline, step=0.1) for h in hazards),
        default=math.inf)
    r.check("corruption hazards never touch critical path (foot circle)",
            hazard_clear > hero_r,
            f"min hazard distance {hazard_clear:.2f}u > hero radius {hero_r}u")

    # --- room graph: state-space reachability + soft-lock sweep ---
    seen, transitions = state_space(data)
    goal_states = [s for s in seen if s[0] == data["goal_node"]]
    r.check("graph: goal reachable tracking held grants (no grant behind own gate)",
            bool(goal_states),
            f"goal states={[(s[0], sorted(s[1])) for s in goal_states]}")
    all_nodes = {n["id"] for n in data["nodes"]}
    unreached_nodes = sorted(all_nodes - {s[0] for s in seen})
    r.check("graph: every node reachable", not unreached_nodes,
            f"unreached={unreached_nodes}")

    seen_no_opt, _ = state_space(data, drop_optional=True)
    r.check("graph: goal reachable with optional branches removed",
            any(s[0] == data["goal_node"] for s in seen_no_opt))

    # Reverse reachability to a safe node from every reachable state.
    reverse = {s: [] for s in seen}
    for src, dsts in transitions.items():
        for dst in dsts:
            reverse[dst].append(src)
    safe = {s for s in seen if s[0] in data["safe_nodes"]}
    can_return, queue = set(safe), deque(safe)
    while queue:
        state = queue.popleft()
        for src in reverse[state]:
            if src not in can_return:
                can_return.add(src)
                queue.append(src)
    stuck = sorted({s[0] for s in seen - can_return})
    r.check("soft-lock sweep: every reachable state can return to sanctuary/exit",
            not stuck, f"stuck nodes={stuck}, states checked={len(seen)}")

    one_way = [e for e in data["exits"] if e.get("one_way")]
    landing_ok = all(
        any(s[0] == e["to"] and s in can_return for s in seen) for e in one_way)
    r.check("one-way exits land somewhere that can return to safety",
            landing_ok, f"one-way={[(e['from'], e['to']) for e in one_way]}")

    # --- pacing lint ---
    beats = [n for n in data["nodes"] if not n.get("optional")]
    r.check("pacing: opens on teach/rest, not a peak",
            beats[0]["kind"] in ("teach", "rest") and beats[0]["intensity"] < 0.7,
            f"first beat {beats[0]['id']} {beats[0]['kind']} {beats[0]['intensity']}")
    run = worst = 0
    for beat in beats:
        run = run + 1 if beat["intensity"] >= 0.7 else 0
        worst = max(worst, run)
    r.check("pacing: <= 2 consecutive beats at intensity >= 0.7", worst <= 2,
            f"worst run={worst}, intensities={[b['intensity'] for b in beats]}")
    climax_idx = [i for i, b in enumerate(beats) if b["kind"] == "climax"]
    rest_before = all(i > 0 and beats[i - 1]["kind"] == "rest" for i in climax_idx)
    r.check("pacing: rest/sanctuary immediately before climax", rest_before,
            f"climax={[beats[i]['id'] for i in climax_idx]}")
    return r


if __name__ == "__main__":
    raise SystemExit(run_module("greybox route / soft-lock", validate))
