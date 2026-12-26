"""Collision foot-box + sorting-order validator (Framework V2 ticket B).

Per level_design / eclipsia_game_dev: collision footprint is the foot box
only, never sprite bounds; every prop declares walkable / blocking /
occluder; sorting is by foot Y (front-most occupied tile for multi-tile
props) inside depth bands floor -> telegraph -> decal -> Y-sorted ->
VFX -> floating text -> UI, telegraphs above floor and never under VFX.

Checks:
- every prop declares a valid role and a positive foot box;
- blocking/occluder prop tiles are blocker tiles in the grid (so tile
  BFS respects them) and walkable props sit on walkable tiles;
- no blocking/occluder foot box intrudes on the authored critical path
  (hero foot circle swept along the polyline keeps clearance > 0);
- no blocking/occluder foot box covers a POI, spawn, or encounter spawn
  (boss spawn exempt from the path-lane rule only, not from foot boxes);
- encounter spawns are off the critical-path lane (not on player/door
  lane), except the boss itself at the path end;
- depth bands are exactly the contracted order; sort keys
  (band, front foot-Y, id) are unique and deterministic;
- walk-behind / walk-in-front probe for every tall prop: an actor whose
  foot Y is north of the prop front sorts before it, south sorts after.

Usage: python3 validate_collision_sorting.py [greybox.json]
"""
from __future__ import annotations

from validator_common import (Grid, Reporter, critical_polyline,
                              point_aabb_distance, point_polyline_distance,
                              polyline_aabb_distance, run_module, tile_centre)

EXPECTED_BANDS = ["floor", "telegraph", "decal", "ysorted",
                  "vfx", "floating_text", "ui"]
ROLES = {"walkable", "blocking", "occluder"}


def sort_key(prop: dict, bands: list) -> tuple:
    """Draw-order key: depth band, then front-most foot Y, then id.

    Multi-tile props sort by their front-most (max-Y) occupied tile so
    an actor south of any part of the prop draws in front of all of it.
    """
    front_y = max(t[1] for t in prop["tiles"]) + 1.0  # south edge of front tile
    foot_front = prop["at"][1] + prop["foot_d"] / 2
    return (bands.index("ysorted"), max(front_y, foot_front), prop["id"])


def validate(data: dict) -> Reporter:
    r = Reporter("collision foot-box / sorting")
    grid = Grid(data)
    props = data["props"]
    hero_r = data["metrics"]["hero_foot_radius_u"]
    polyline = critical_polyline(data)

    bad_role = [p["id"] for p in props if p.get("role") not in ROLES]
    r.check("every prop declares walkable/blocking/occluder", not bad_role,
            f"bad={bad_role}")
    bad_box = [p["id"] for p in props
               if not (p["foot_w"] > 0 and p["foot_d"] > 0)]
    r.check("every prop has a positive foot box (not sprite bounds)",
            not bad_box, f"bad={bad_box}")

    tile_mismatch = []
    for p in props:
        for t in p["tiles"]:
            cell = grid.cell(*t)
            if p["role"] in ("blocking", "occluder") and cell != "#":
                tile_mismatch.append((p["id"], t, cell))
            if p["role"] == "walkable" and cell == "#":
                tile_mismatch.append((p["id"], t, cell))
    r.check("prop tiles match grid (blocking/occluder = #, walkable != #)",
            not tile_mismatch, f"mismatches={tile_mismatch}")

    blockers = [p for p in props if p["role"] in ("blocking", "occluder")]
    worst = min(
        ((polyline_aabb_distance(polyline, p["at"], p["foot_w"] / 2, p["foot_d"] / 2), p["id"])
         for p in blockers),
        default=(float("inf"), "-"))
    r.check("no blocker foot box on critical path (swept hero foot circle)",
            worst[0] > hero_r,
            f"closest blocker {worst[1]} at {worst[0]:.2f}u from path centreline, "
            f"hero radius {hero_r}u")

    points = {"spawn": tile_centre(data["spawn"])}
    points.update({p["id"]: tile_centre(p["at"]) for p in data["pois"]})
    for enc in data["encounters"]:
        for i, s in enumerate(enc["spawns"]):
            points[f"{enc['id']}[{i}]"] = tile_centre(s)
    covered = [(pid, prop["id"]) for pid, pt in points.items() for prop in blockers
               if point_aabb_distance(pt, prop["at"], prop["foot_w"] / 2,
                                      prop["foot_d"] / 2) <= hero_r]
    r.check("no blocker foot box covers spawn / POI / encounter spawn",
            not covered, f"covered={covered}")

    lane_hits = []
    for enc in data["encounters"]:
        for i, s in enumerate(enc["spawns"]):
            if enc["id"] == "clearing_boss" and i == 0:
                continue  # the boss itself stands at the path end
            d = point_polyline_distance(tile_centre(s), polyline)
            if d < 0.9:
                lane_hits.append((enc["id"], s, round(d, 2)))
    r.check("encounter spawns off critical-path / door lane (>= 0.9u)",
            not lane_hits, f"lane hits={lane_hits}")

    bands = data["depth_bands"]
    r.check("depth bands in contracted order (telegraph above floor, below actors/VFX)",
            bands == EXPECTED_BANDS, f"bands={bands}")

    keys = [sort_key(p, bands) for p in props]
    r.check("sort keys unique and deterministic (band, front foot-Y, id)",
            len(set(keys)) == len(keys), f"{len(keys)} props")

    # Multi-tile props must sort by front-most tile, not by origin.
    multi_bad = []
    for p in props:
        if len(p["tiles"]) > 1:
            front = max(t[1] for t in p["tiles"]) + 1.0
            if sort_key(p, bands)[1] < front:
                multi_bad.append(p["id"])
    r.check("multi-tile props sort by front-most occupied tile", not multi_bad,
            f"bad={multi_bad}")

    # Walk-behind / in-front probe for tall props.
    probe_fail = []
    for p in props:
        if p["height_u"] < 1.5:
            continue
        foot_front = p["at"][1] + p["foot_d"] / 2
        actor_north = (bands.index("ysorted"), foot_front - 0.5, "elyra")
        actor_south = (bands.index("ysorted"), foot_front + 0.5, "elyra")
        prop_key = sort_key(p, bands)
        if not (actor_north < prop_key < actor_south):
            probe_fail.append(p["id"])
    tall = [p["id"] for p in props if p["height_u"] >= 1.5]
    r.check("foot-Y sorting: actor north of tall prop draws behind, south in front",
            not probe_fail, f"tall props probed={len(tall)}, failures={probe_fail}")
    return r


if __name__ == "__main__":
    raise SystemExit(run_module("collision foot-box / sorting", validate))
