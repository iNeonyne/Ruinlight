"""Shared helpers for Eclipsia Framework V2 greybox validators.

Stdlib only. Data format is defined by greybox.json beside this file and
documented in README.md. Coordinates: 1 tile = 1 world unit, x east,
y south (foot-Y increases toward the viewer). Tile (x, y) covers the
square [x, x+1] x [y, y+1]; its centre is (x+0.5, y+0.5).
"""
from __future__ import annotations

import json
import math
import pathlib
from collections import deque
from dataclasses import dataclass


@dataclass
class Check:
    name: str
    ok: bool
    detail: str = ""


class Reporter:
    """Collect checks; a validator passes iff every check passes."""

    def __init__(self, title: str):
        self.title = title
        self.checks: list[Check] = []

    def check(self, name: str, ok: bool, detail: str = "") -> bool:
        self.checks.append(Check(name, bool(ok), detail))
        return bool(ok)

    @property
    def ok(self) -> bool:
        return all(c.ok for c in self.checks)

    def render(self) -> str:
        lines = [f"== {self.title} =="]
        for c in self.checks:
            mark = "PASS" if c.ok else "FAIL"
            lines.append(f"[{mark}] {c.name}" + (f" -- {c.detail}" if c.detail else ""))
        passed = sum(c.ok for c in self.checks)
        lines.append(f"-- {self.title}: {passed}/{len(self.checks)} checks passed")
        return "\n".join(lines)


def default_data_path() -> pathlib.Path:
    return pathlib.Path(__file__).resolve().parent / "greybox.json"


def load_data(path: str | pathlib.Path | None = None) -> dict:
    p = pathlib.Path(path) if path else default_data_path()
    with p.open(encoding="utf-8") as fh:
        return json.load(fh)


def tile_centre(tile) -> tuple[float, float]:
    return (tile[0] + 0.5, tile[1] + 0.5)


class Grid:
    def __init__(self, data: dict):
        g = data["grid"]
        self.width, self.height, self.rows = g["width"], g["height"], g["rows"]

    def in_bounds(self, x: int, y: int) -> bool:
        return 0 <= x < self.width and 0 <= y < self.height

    def cell(self, x: int, y: int) -> str:
        return self.rows[y][x] if self.in_bounds(x, y) else "#"

    def walkable(self, x: int, y: int) -> bool:
        return self.cell(x, y) != "#"

    def bfs_path(self, start, goal):
        """4-directional BFS (diagonals never cut blocked corners).

        Returns the tile path including both ends, or None if unreachable.
        """
        start, goal = tuple(start), tuple(goal)
        if not (self.walkable(*start) and self.walkable(*goal)):
            return None
        prev = {start: None}
        queue = deque([start])
        while queue:
            x, y = queue.popleft()
            if (x, y) == goal:
                break
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if (nx, ny) not in prev and self.walkable(nx, ny):
                    prev[(nx, ny)] = (x, y)
                    queue.append((nx, ny))
        if goal not in prev:
            return None
        path, node = [], goal
        while node is not None:
            path.append(node)
            node = prev[node]
        return path[::-1]

    def reachable(self, start) -> set:
        start = tuple(start)
        seen = {start} if self.walkable(*start) else set()
        queue = deque(seen)
        while queue:
            x, y = queue.popleft()
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if (nx, ny) not in seen and self.walkable(nx, ny):
                    seen.add((nx, ny))
                    queue.append((nx, ny))
        return seen

    def blocker_tiles(self):
        return [(x, y) for y in range(self.height) for x in range(self.width)
                if self.rows[y][x] == "#"]


def point_segment_distance(p, a, b) -> float:
    px, py = p
    ax, ay = a
    bx, by = b
    dx, dy = bx - ax, by - ay
    length_sq = dx * dx + dy * dy
    t = 0.0 if length_sq == 0 else max(0.0, min(1.0, ((px - ax) * dx + (py - ay) * dy) / length_sq))
    return math.hypot(px - (ax + t * dx), py - (ay + t * dy))


def point_polyline_distance(p, polyline) -> float:
    return min(point_segment_distance(p, a, b)
               for a, b in zip(polyline, polyline[1:]))


def point_aabb_distance(p, centre, half_w: float, half_d: float) -> float:
    """Distance from a point to an axis-aligned box (0 when inside)."""
    dx = max(abs(p[0] - centre[0]) - half_w, 0.0)
    dy = max(abs(p[1] - centre[1]) - half_d, 0.0)
    return math.hypot(dx, dy)


def polyline_aabb_distance(polyline, centre, half_w: float, half_d: float,
                           step: float = 0.05) -> float:
    """Min distance from a polyline to an AABB, sampled along the line."""
    best = math.inf
    for a, b in zip(polyline, polyline[1:]):
        seg_len = math.hypot(b[0] - a[0], b[1] - a[1])
        steps = max(1, math.ceil(seg_len / step))
        for i in range(steps + 1):
            t = i / steps
            p = (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t)
            best = min(best, point_aabb_distance(p, centre, half_w, half_d))
    return best


def polyline_points(polyline, step: float = 0.1):
    for a, b in zip(polyline, polyline[1:]):
        seg_len = math.hypot(b[0] - a[0], b[1] - a[1])
        steps = max(1, math.ceil(seg_len / step))
        for i in range(steps + 1):
            t = i / steps
            yield (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t)


def critical_polyline(data: dict):
    """Authored critical path as world-space points (tile centres)."""
    return [tile_centre(t) for t in data["critical_path_waypoints"]]


def run_module(title: str, validate_fn, argv=None) -> int:
    import sys
    argv = list(sys.argv[1:] if argv is None else argv)
    data = load_data(argv[0] if argv else None)
    report = validate_fn(data)
    print(report.render())
    return 0 if report.ok else 1


def csharp_balance(text: str) -> tuple[int, int, int]:
    """Net ({}, (), []) counts in C# source, ignoring comments/strings/chars.

    Single-pass scanner (regex stripping is order-sensitive: '//' inside a
    string or an apostrophe in a comment corrupts every later match, which
    is how SaveSerializer.cs / SimpleJson.cs false-failed QC-09). Handles
    line/block comments, regular, verbatim (@""), interpolated ($"") and
    raw (\"\"\"...\"\"\") strings, and char literals. Interpolated holes are
    skipped with the string: their braces are internally balanced, so the
    net count is unaffected. Syntax smoke only, not a compiler.
    """
    counts = [0, 0, 0]
    pairs = {"{": (0, 1), "}": (0, -1), "(": (1, 1), ")": (1, -1),
             "[": (2, 1), "]": (2, -1)}
    i, n = 0, len(text)
    while i < n:
        c = text[i]
        nxt = text[i + 1] if i + 1 < n else ""
        if c == "/" and nxt == "/":
            j = text.find("\n", i)
            i = n if j < 0 else j + 1
        elif c == "/" and nxt == "*":
            j = text.find("*/", i + 2)
            i = n if j < 0 else j + 2
        elif c == '"' and text.startswith('"""', i):
            j = text.find('"""', i + 3)
            i = n if j < 0 else j + 3
        elif c == '"' or (c in "@$" and nxt == '"') or (
                c == "$" and text.startswith('@"', i + 1)) or (
                c == "@" and text.startswith('$"', i + 1)):
            verbatim = "@" in text[i:i + 3].split('"')[0]
            i = text.index('"', i) + 1
            while i < n:
                if verbatim:
                    if text[i] == '"':
                        if text[i + 1:i + 2] == '"':
                            i += 2
                            continue
                        i += 1
                        break
                elif text[i] == "\\":
                    i += 2
                    continue
                elif text[i] == '"':
                    i += 1
                    break
                i += 1
        elif c == "'":
            i += 1
            while i < n:
                if text[i] == "\\":
                    i += 2
                    continue
                if text[i] == "'":
                    i += 1
                    break
                if text[i] == "\n":  # not a char literal; bail out
                    break
                i += 1
        else:
            if c in pairs:
                idx, delta = pairs[c]
                counts[idx] += delta
            i += 1
    return tuple(counts)
