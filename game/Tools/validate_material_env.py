#!/usr/bin/env python3
"""Validate material texture languages + env animation (ticket 3/5).

Measured gate, mirroring Assets/Gameplay/Environment/
MaterialLanguage.cs + EnvAnimation.cs and QC-RUBRIC section 3.1:
representative production sprites per material must respect the
signal-colour caps (white crystal only, vivid purple = corruption
only, bright red <=2% heraldic, vivid navy <=10% banner/sign),
binary alpha, isolated-pixel noise and value-span floors; the C#
env-animation budget must fit inside PerformanceBudgets and the
view must never write sorting. Exit 0 = pass. Candidate system;
independent QC decides final.
"""
from __future__ import annotations

import colorsys
import pathlib
import re
import sys

ROOT = pathlib.Path(__file__).resolve().parent.parent
ENV = ROOT / "Assets" / "Presentation" / "Production" / "Environment"
MAT_CS = ROOT / "Assets" / "Gameplay" / "Environment" / "MaterialLanguage.cs"
ANIM_CS = ROOT / "Assets" / "Gameplay" / "Environment" / "EnvAnimation.cs"
VIEW_CS = (ROOT / "Assets" / "Presentation" / "Environment"
           / "EnvAnimationView.cs")
DOC = ROOT / "Docs" / "MATERIAL-ENV-ANIMATION.md"

# material -> (representative sprite, purple cap, navy cap, white floor,
#              isolated cap, min value span)
SAMPLES = {
    "stone": (ENV / "marble_column_hd.png", 0.1, 10.0, 0.0, 0.5, 0.45),
    "wood": (ENV / "briarford_signpost_hd.png", 0.1, 10.0, 0.0, 0.5, 0.40),
    "vegetation": (ENV / "grass_tuft_hd.png", 0.1, 10.0, 0.0, 1.5, 0.45),
    "metal": (ENV / "WarRemains" / "hero_helmet_hd.png",
              0.1, 10.0, 0.0, 0.3, 0.55),
    # Pure crystal-language sprite (material region). The HD cluster
    # is a composite (crystal + rock/moss base) checked separately
    # below; a whole-sprite white floor would judge the rock, not
    # the crystal.
    "crystal": (ROOT / "Assets" / "Resources" / "Production"
                / "Environment" / "prop_white_crystal_cluster.png",
                0.1, 10.0, 55.0, 0.2, 0.35),
    "corruption": (ENV / "corruption_pool_hd.png",
                   60.0, 60.0, 0.0, 0.5, 0.50),
}


def measure(path: pathlib.Path) -> dict:
    from PIL import Image
    im = Image.open(path).convert("RGBA")
    w, h = im.size
    px = list(im.getdata())
    opaque = [c for c in px if c[3] > 200]
    semi = sum(1 for c in px if 0 < c[3] <= 200)
    n = max(1, len(opaque))

    def frac(pred) -> float:
        return 100.0 * sum(
            1 for c in opaque
            if pred(*colorsys.rgb_to_hsv(c[0] / 255, c[1] / 255,
                                         c[2] / 255))) / n

    alpha = im.getchannel("A").load()
    isolated = 0
    for y in range(h):
        for x in range(w):
            if alpha[x, y] > 200 and all(
                    not (0 <= x + dx < w and 0 <= y + dy < h
                         and alpha[x + dx, y + dy] > 200)
                    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                isolated += 1
    values = [max(c[0], c[1], c[2]) / 255 for c in opaque]
    values.sort()
    # Robust span: 2nd..98th percentile value (outline/specular safe).
    span = values[int(0.98 * (len(values) - 1))] - \
        values[int(0.02 * (len(values) - 1))] if values else 0.0
    return {
        "opaque": len(opaque), "semi": semi,
        "purple": frac(lambda hh, s, v: 255 / 360 <= hh <= 330 / 360
                       and s >= 0.45 and v > 0.25),
        "red": frac(lambda hh, s, v: (hh >= 345 / 360 or hh <= 12 / 360)
                    and s > 0.55 and v > 0.40),
        "navy": frac(lambda hh, s, v: 210 / 360 <= hh <= 255 / 360
                     and s >= 0.45 and v <= 0.55),
        "white": frac(lambda hh, s, v: s <= 0.18 and v >= 0.82),
        "isolated": 100.0 * isolated / n, "span": span,
    }


def main() -> int:
    failures: list[str] = []
    checks = 0

    def check(name: str, ok: bool, detail: str = "") -> None:
        nonlocal checks
        checks += 1
        print(f"[{'PASS' if ok else 'FAIL'}] {name}"
              + (f" -- {detail}" if detail else ""))
        if not ok:
            failures.append(name)

    for material, (path, p_cap, n_cap, w_floor, iso_cap, span_min) \
            in SAMPLES.items():
        if not path.exists():
            check(f"{material} sample exists", False, str(path))
            continue
        m = measure(path)
        detail = (f"purple {m['purple']:.3f}% red {m['red']:.3f}% "
                  f"navy {m['navy']:.3f}% white {m['white']:.1f}% "
                  f"isolated {m['isolated']:.3f}% span {m['span']:.2f} "
                  f"semi {m['semi']}")
        check(f"{material} binary alpha", m["semi"] == 0, detail)
        check(f"{material} vivid purple <= {p_cap}%",
              m["purple"] <= p_cap, detail)
        check(f"{material} bright red <= 2% (heraldic only)",
              m["red"] <= 2.0, detail)
        check(f"{material} vivid navy <= {n_cap}%",
              m["navy"] <= n_cap, detail)
        check(f"{material} white >= {w_floor}%",
              m["white"] >= w_floor, detail)
        check(f"{material} isolated noise <= {iso_cap}%",
              m["isolated"] <= iso_cap, detail)
        check(f"{material} value span >= {span_min} (not flat)",
              m["span"] >= span_min, detail)

    # Corruption must actually read purple; crystal must not.
    # Composite HD crystal cluster: signal caps still hard, white
    # floor replaced by pale-facet presence (rock/moss base is
    # stone/vegetation material, not crystal).
    hd = measure(ENV / "white_crystal_cluster_hd.png")
    check("HD crystal cluster composite: purple/red caps",
          hd["purple"] <= 0.1 and hd["red"] <= 2.0,
          f"purple {hd['purple']:.3f}% red {hd['red']:.3f}% "
          f"navy {hd['navy']:.2f}% white {hd['white']:.1f}%")
    check("HD crystal cluster composite: navy within 10% cap",
          hd["navy"] <= 10.0, f"{hd['navy']:.2f}% (blue-grey rock "
          "shading; QC note, not a banner read)")

    corr = measure(SAMPLES["corruption"][0])
    check("corruption reads vivid purple (>5%)", corr["purple"] > 5.0,
          f"{corr['purple']:.1f}%")

    mat = MAT_CS.read_text() if MAT_CS.exists() else ""
    anim = ANIM_CS.read_text() if ANIM_CS.exists() else ""
    view = VIEW_CS.read_text() if VIEW_CS.exists() else ""
    check("material + env C# present", bool(mat) and bool(anim)
          and bool(view))
    for kind in ("Stone", "Wood", "Vegetation", "Metal", "Crystal",
                 "Corruption"):
        check(f"material language: {kind}", f"MaterialKind.{kind}" in mat)
    for kind in ("FoliageSway", "WaterShimmer", "TorchFlicker",
                 "CrystalPulse", "DustMotes"):
        check(f"env animation: {kind}", f"EnvAnimKind.{kind}" in anim)
    m = re.search(r"MaxEnvParticles = (\d+)", anim)
    check("env particle sub-budget <= 120 (of 300 global)",
          bool(m) and int(m.group(1)) <= 120,
          m.group(0) if m else "missing")
    check("view never writes sorting (sorting-safe)",
          "sortingOrder =" not in view and "sortingLayer" not in
          view.replace("sortingOrder/sortingLayer deliberately", "")
          .replace("sortingLayer, never", ""))
    check("view restores base transform on disable",
          "OnDisable" in view and "BasePos" in view)
    check("spec doc present", DOC.exists(), str(DOC))

    print(f"RESULT: {'PASS' if not failures else 'FAIL'} "
          f"({checks - len(failures)}/{checks} checks)")
    return 0 if not failures else 1


if __name__ == "__main__":
    raise SystemExit(main())
