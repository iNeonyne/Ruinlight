"""Camera clamp / follow validator (Framework V2 ticket B).

Contract (level_design + eclipsia_game_dev design-specs):
- clamp the view, not the centre: centre limits = level rect shrunk by
  half-view at current aspect; centre on any axis where the level is
  smaller than the view; never show outside the level;
- follow with a deadzone (focus moves only by overflow beyond the box)
  plus eased lookahead in the move direction;
- frame-rate-independent smoothing 1 - exp(-rate*dt): trail distance at
  run speed must match between dt 1/30 and 1/120 within a few px
  (48 PPU, so 0.1u = 4.8px);
- objective/landmark visible at every decision point with the camera
  clamped on the player.

The follow model here is the reference the Unity Cinemachine rig must
match; it is not a replacement for device verification.

Usage: python3 validate_camera.py [greybox.json]
"""
from __future__ import annotations

import math

from validator_common import Reporter, run_module, tile_centre


def clamp_centre(target, bounds, half_view):
    """Clamp camera centre so the whole view stays inside bounds."""
    out = []
    for axis in (0, 1):
        lo = bounds[axis] + half_view[axis]
        hi = bounds[axis + 2] - half_view[axis]
        if lo > hi:  # level smaller than view on this axis: centre it
            out.append((bounds[axis] + bounds[axis + 2]) / 2)
        else:
            out.append(max(lo, min(hi, target[axis])))
    return tuple(out)


def view_inside(centre, bounds, half_view, eps=1e-9) -> bool:
    return all(bounds[a] - eps <= centre[a] - half_view[a]
               and centre[a] + half_view[a] <= bounds[a + 2] + eps
               for a in (0, 1))


def deadzone_focus(desired, centre, deadzone):
    """Focus moves only by the overflow beyond the deadzone box.

    `desired` is player + lookahead; applying the deadzone to the
    desired point (not the raw player) keeps lookahead from pushing
    the camera ahead of the player at equilibrium.
    """
    focus = []
    for axis in (0, 1):
        overflow = desired[axis] - centre[axis]
        dead = deadzone[axis]
        focus.append(centre[axis] + (overflow - math.copysign(dead, overflow)
                                     if abs(overflow) > dead else 0.0))
    return tuple(focus)


def simulate_follow(data: dict, dt: float, seconds: float = 4.0):
    """Run east at run speed from spawn; return (trail_u, final centre).

    Deadzone overflow moves the focus, lookahead eases toward the move
    direction, smoothing is 1-exp(-rate*dt), clamp applied last.
    """
    cam = data["metrics"]["camera"]
    bounds, half = data["metrics"]["level_bounds_u"], cam["half_view_u"]
    run = data["metrics"]["run_speed_u_s"]
    player = list(tile_centre(data["spawn"]))
    centre = list(clamp_centre(player, bounds, half))
    lookahead = [0.0, 0.0]
    steps = int(seconds / dt)
    for _ in range(steps):
        player[0] += run * dt
        ease = 1 - math.exp(-cam["lookahead_rate_per_s"] * dt)
        lookahead[0] += (cam["lookahead_max_u"] - lookahead[0]) * ease
        desired = (player[0] + lookahead[0], player[1] + lookahead[1])
        target = deadzone_focus(desired, centre, cam["deadzone_u"])
        alpha = 1 - math.exp(-cam["follow_rate_per_s"] * dt)
        centre = [centre[a] + (target[a] - centre[a]) * alpha for a in (0, 1)]
        centre = list(clamp_centre(centre, bounds, half))
    trail = player[0] - centre[0]
    return trail, tuple(centre), tuple(player)


def validate(data: dict) -> Reporter:
    r = Reporter("camera clamp / follow")
    cam = data["metrics"]["camera"]
    bounds, half = data["metrics"]["level_bounds_u"], cam["half_view_u"]

    corners = [(bounds[0], bounds[1]), (bounds[2], bounds[1]),
               (bounds[0], bounds[3]), (bounds[2], bounds[3]),
               tile_centre(data["spawn"])]
    corners += [tile_centre(p["at"]) for p in data["pois"]]
    corners += [tile_centre(w) for w in data["critical_path_waypoints"]]
    outside = [t for t in corners
               if not view_inside(clamp_centre(t, bounds, half), bounds, half)]
    r.check("clamped view never shows outside level (corners/POIs/waypoints)",
            not outside, f"targets checked={len(corners)}, outside={outside}")

    small_bounds = [0, 0, 10, 6]  # smaller than the 18 x 8.1 view
    centred = clamp_centre((0, 0), small_bounds, half)
    r.check("level smaller than view: centre on that axis",
            centred == (5.0, 3.0), f"centre={centred} for bounds {small_bounds}")

    # Deadzone: inside the box the focus holds; outside it moves by overflow only.
    centre0 = (28.0, 18.0)
    dz = cam["deadzone_u"]
    held = deadzone_focus((centre0[0] + dz[0] * 0.5, centre0[1]), centre0, dz)
    moved = deadzone_focus((centre0[0] + dz[0] + 0.4, centre0[1]), centre0, dz)
    r.check("deadzone: focus holds inside box, moves by overflow only outside",
            held == centre0 and abs(moved[0] - (centre0[0] + 0.4)) < 1e-9,
            f"deadzone={dz}u held={held} overflow focus={moved}")

    trails = {}
    for fps in (30, 60, 120):
        trail, centre, player = simulate_follow(data, 1.0 / fps)
        trails[fps] = trail
        r.check(f"follow sim at {fps} FPS stays clamped and trails player",
                view_inside(centre, bounds, half) and 0 <= trail < half[0],
                f"trail={trail:.3f}u centre={tuple(round(c,2) for c in centre)} "
                f"player={tuple(round(p,2) for p in player)}")
    spread = max(trails.values()) - min(trails.values())
    r.check("frame-rate independence: trail spread 30/60/120 FPS < 0.1u (4.8px @48PPU)",
            spread < 0.1,
            f"trails={ {k: round(v, 3) for k, v in trails.items()} } spread={spread:.3f}u")

    landmarks = {lm["id"]: lm["at"] for lm in data["landmarks"]}
    invisible = []
    for dp in data["decision_points"]:
        centre = clamp_centre(tile_centre(dp["at"]), bounds, half)
        lm = landmarks[dp["landmark"]]
        if not (abs(lm[0] - centre[0]) <= half[0]
                and abs(lm[1] - centre[1]) <= half[1]):
            invisible.append((dp["id"], dp["landmark"]))
    r.check("landmark visible at every decision point (clamped camera)",
            not invisible,
            f"decision points={len(data['decision_points'])}, invisible={invisible}")
    return r


if __name__ == "__main__":
    raise SystemExit(run_module("camera clamp / follow", validate))
