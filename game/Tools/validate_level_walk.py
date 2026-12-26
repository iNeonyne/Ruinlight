"""Level walk-test validator: sorting / occlusion / HD footprint proof
against the AUTHORED West data (Gate1ALevel.cs + WestMapLevel.cs).

Why this exists (level audit 2026-12-26): validate_collision_sorting.py
only probes the old 15-prop greybox.json schematic, so the real
328-prop West map, the HD prop integration and the actor sorting code
had no walk-test coverage. That hole hid three bugs, all fixed with
this validator as regression proof:
  1. Props sorted by front (min x+y) footprint corner, so Elyra
     standing against a house/shrine/stall front face drew BEHIND it
     until ~half the footprint width away (every tall kind failed).
  2. Elyra's sprite sorted at height band 0 always, so on the band-1
     sanctuary / band-2 clearing she drew in front of same-band props
     she was standing behind.
  3. LOS occluder kinds omitted house/tree/wagon/well/stall, so
     enemies saw and struck through HD houses and ancient trees.

Checks (static geometry + source guards; not a runtime/device verdict):
- sorting face probe for every tall non-wall prop: actor 0.35u outside
  SE/SW faces draws in front, NE/NW faces behind (centre-sort rule,
  IsoMath.SortingOrder replicated exactly, actor offset +2);
- source guards: builder sorts props/wall segments by centre, Elyra
  sprite sorts with her height band;
- HD props: authored HeightUnits == declared HD world height (dead
  tree was 3.0 authored vs 3.6 visual), visual base width vs footprint
  iso width inside a sane band (canopy/pole kinds excepted by name:
  tree/dead-tree/signpost bases include roots/boards, footprint is
  the trunk/post foot box by design);
- every solid blocking kind present in the map is an LOS occluder
  kind (thin/soft kinds banner/signpost/bush/grave/pool/marker
  excepted by name);
- sanctuary/boss readability numbers: shrine interact reach from its
  front face, boss arena free-floor share.

Usage: python3 Tools/validate_level_walk.py
"""
from __future__ import annotations

import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent

PROP_RE = re.compile(
    r'Prop\(level,\s*"([^"]+)",\s*([-\d.]+)f?,\s*([-\d.]+)f?,'
    r'\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*(\d+),\s*(true|false),'
    r'\s*(true|false),\s*([-\d.]+)f?,\s*"([^"]+)"\)')
REMOVE_RE = re.compile(r'RemoveProp\(level,\s*"([^"]+)"\)')
# Gate 1A authors the resonance gate via its const id.
GATE_RE = re.compile(
    r'Prop\(level,\s*ResonanceGateId,\s*([-\d.]+)f?,\s*([-\d.]+)f?,'
    r'\s*([-\d.]+)f?,\s*([-\d.]+)f?,\s*(\d+),\s*(true|false),'
    r'\s*(true|false),\s*([-\d.]+)f?,\s*"([^"]+)"\)')

# HD declared world heights (ProductionArt scale table, 2026-12-26).
# kind -> (declared world height or None = per-instance HeightUnits,
#          measured visual base width u at declared height,
#          base/footprint-iso-width sane band)
# Base widths measured from alpha (bottom 12% of content rows) at the
# declared scale; re-measure if an HD file is replaced.
HD = {
    "shrine": (None, 2.21, (0.40, 1.10)),   # at 4.0u; scales with hu
    "tree": (None, 1.96, (0.40, 1.45)),     # living 3.0u, roots excepted
    "wagon": (3.2, 2.04, (0.40, 1.10)),
    "stall": (3.2, 2.61, (0.40, 1.10)),
    "well": (2.8, 1.78, (0.40, 1.10)),
    "house": (4.0, 2.55, (0.40, 1.10)),     # Briarford HD; others PPU48
    "bush": (1.15, 1.01, (0.40, 1.10)),
    "signpost": (1.9, 0.76, (0.40, 1.45)),  # board/stones excepted
}
DEAD_TREE_DECLARED = 3.6  # prop_tree_dead HD height (kind "tree")
SOLID_KINDS = {"wall", "column", "shrine", "crystal", "gate", "boss",
               "rubble", "house", "tree", "wagon", "well", "stall"}
THIN_KINDS = {"banner", "signpost", "bush", "grave", "pool", "marker"}


def load_props() -> dict:
    props: dict = {}
    for rel in ("Assets/Data/Gate1ALevel.cs",
                "Assets/Data/WestMapLevel.cs"):
        src = (ROOT / rel).read_text()
        events = [(m.start(), "rm", m.group(1))
                  for m in REMOVE_RE.finditer(src)]
        events += [(m.start(), "add", m.groups())
                   for m in PROP_RE.finditer(src)]
        events += [(m.start(), "add", ("gate_resonance",) + m.groups())
                   for m in GATE_RE.finditer(src)]
        for _, kind, g in sorted(events, key=lambda e: e[0]):
            if kind == "rm":
                props.pop(g, None)
            else:
                pid, x, y, w, h, band, blk, tall, hu, pkind = g
                props[pid] = dict(
                    id=pid, x=float(x), y=float(y), w=float(w),
                    h=float(h), band=int(band), blocking=blk == "true",
                    tall=tall == "true", hu=float(hu), kind=pkind)
    return props


def sorting_order(x: float, y: float, band: float) -> int:
    # IsoMath.SortingOrder: 1000 + round((-(x+y) - band*0.85*1.8)*50)
    return 1000 + round((-(x + y) - band * 0.85 * 1.8) * 50)


def main() -> int:
    failures: list[str] = []
    checks = 0

    def check(name: str, ok: bool, detail: str = "") -> None:
        nonlocal checks
        checks += 1
        print(f"{'PASS' if ok else 'FAIL'} {name}"
              + (f" -- {detail}" if detail else ""))
        if not ok:
            failures.append(name)

    props = load_props()
    check("authored props parsed", len(props) >= 300,
          f"{len(props)} props")

    # 1. Sorting face probe (centre-sort rule).
    probe_fail = []
    probed = 0
    for p in props.values():
        if not p["tall"] or p["kind"] == "wall":
            continue
        probed += 1
        cx, cy = p["x"] + p["w"] / 2, p["y"] + p["h"] / 2
        po = sorting_order(cx, cy, p["band"])
        faces = {
            "SE": (cx, p["y"] - 0.35, True),
            "SW": (p["x"] - 0.35, cy, True),
            "NE": (cx, p["y"] + p["h"] + 0.35, False),
            "NW": (p["x"] + p["w"] + 0.35, cy, False),
        }
        for name, (ax, ay, front) in faces.items():
            ao = sorting_order(ax, ay, p["band"]) + 2  # Elyra offset
            if (ao > po) != front:
                probe_fail.append(f"{p['id']}:{name}")
    check("sorting face probe: front faces in front, back faces behind",
          not probe_fail,
          f"tall props probed={probed}, failures={probe_fail[:12]}")

    # 2. Source guards for the three fixed bugs.
    builder = (ROOT / "Assets/Gameplay/GreyboxLevelBuilder.cs").read_text()
    check("builder sorts props by footprint centre",
          "SortingOrder(centre, prop.Band)" in builder
          and "frontCorner" not in builder)
    check("builder sorts wall segments by segment centre",
          "SortingOrder(ground, prop.Band)" in builder)
    elyra = (ROOT / "Assets/Presentation/"
             "ElyraPlaceholderSprite.cs").read_text()
    check("Elyra sprite sorts with her height band (not 0)",
          elyra.count("_controller.HeightUnits) + 2") == 2
          and "GroundPosition, 0f" not in elyra)
    los = (ROOT / "Assets/Gameplay/LevelLineOfSight.cs").read_text()
    occluder_kinds = set(re.findall(r'case "(\w+)":', los))
    present_solid = {p["kind"] for p in props.values()
                     if p["blocking"]} & SOLID_KINDS
    check("every solid blocking kind occludes LOS",
          present_solid <= occluder_kinds,
          f"missing={sorted(present_solid - occluder_kinds)}")
    present_thin = {p["kind"] for p in props.values()} & THIN_KINDS
    check("thin/soft kinds stay non-occluding (by design)",
          not (present_thin & occluder_kinds),
          f"thin={sorted(present_thin)}")

    # 3. HD footprint vs visual.
    hd_fail = []
    for p in props.values():
        if p["kind"] not in HD:
            continue
        declared, base_w, (lo, hi) = HD[p["kind"]]
        is_dead_tree = p["kind"] == "tree" and (
            "graves" in p["id"] or "corruption" in p["id"])
        if is_dead_tree and abs(p["hu"] - DEAD_TREE_DECLARED) > 0.01:
            hd_fail.append(f"{p['id']} hu {p['hu']} != HD "
                           f"{DEAD_TREE_DECLARED}")
        if declared is not None and p["kind"] != "house" \
                and abs(p["hu"] - declared) > 0.01:
            hd_fail.append(f"{p['id']} hu {p['hu']} != HD {declared}")
        # House: only Briarford houses use the HD sprite; Millow/
        # Veywatch keep PPU48 sprites, so only check base band there.
        scale = (p["hu"] / 4.0) if p["kind"] == "shrine" else \
            (p["hu"] / 3.0) if p["kind"] == "tree" and not is_dead_tree \
            else 1.0
        ratio = (base_w * scale) / (p["w"] + p["h"])
        if not lo <= ratio <= hi:
            hd_fail.append(f"{p['id']} base/footIso {ratio:.2f} "
                           f"outside {lo}..{hi}")
    check("HD authored height == declared visual height; base width "
          "vs footprint sane", not hd_fail, f"bad={hd_fail[:12]}")

    # 4. Sanctuary / boss readability numbers.
    shrine = props.get("shrine")
    if shrine:
        # Resonance/rest reach: InteractRadius 1.4 (rest 3.0u, resonance
        # 1.4*2.2=3.08u from centre); actor at front face + foot radius.
        face_dist = shrine["h"] / 2 + 0.35
        check("first shrine interactable from its front face",
              face_dist <= 1.4 * 2.2,
              f"face actor {face_dist:.2f}u from centre, "
              f"reach {1.4 * 2.2:.2f}u")
    boss = props.get("remnant_boss")
    pillars = [p for p in props.values()
               if p["id"].startswith("clear_pillar")]
    if boss and pillars:
        # Clearing 16x12 (x -8..8, y 22..34): free floor after boss +
        # pillars + pools inside it.
        arena = 16 * 12
        blocked = boss["w"] * boss["h"] + sum(
            p["w"] * p["h"] for p in pillars)
        pools = [p for p in props.values() if p["kind"] == "pool"
                 and -8 <= p["x"] <= 8 and 22 <= p["y"] <= 34]
        blocked += sum(p["w"] * p["h"] for p in pools)
        free = 1 - blocked / arena
        check("boss arena free floor >= 70% (telegraph dodge space)",
              free >= 0.70,
              f"free={free:.0%}, pillars={len(pillars)}, "
              f"pools={len(pools)}")

    print(f"\n{'ALL PASS' if not failures else 'FAILURES: ' + str(failures)}"
          f" ({checks - len(failures)}/{checks})")
    return 1 if failures else 0


if __name__ == "__main__":
    raise SystemExit(main())
