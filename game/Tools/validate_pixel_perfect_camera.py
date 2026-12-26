"""Pixel-perfect camera validator (bible-gap ticket 4/5).

Mirrors Assets/Core/PixelPerfectCameraMath.cs in Python and cross-checks
the C# constants/wiring, so the phone-resolution table is verified even
without Unity. Contract: integer 48-PPU texel scaling only inside the
deviation band (shrink <=10%, grow <=15% of the designed 6.0 ortho
half-height), snapped fallback at the exact designed ortho outside it,
final camera snapped to the screen-pixel grid inside the clamp bounds.
Two-tier conflict is asserted as measured fact: both 48 and HD 128
integer needs 384 screen px/unit (4608 px tall render) -- not a phone.

This proves the maths and wiring only. On-device shimmer/readability at
120 FPS still needs a POCO capture; dynamic resolution below scale 1
degrades integer texels (asserted below, flagged for the ladder owner).

Usage: python3 validate_pixel_perfect_camera.py [--self-test]
"""
from __future__ import annotations

import math
import pathlib
import re
import sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
from validator_common import Reporter

ROOT = pathlib.Path(__file__).resolve().parent.parent
BASE_PPU, HD_PPU = 48, 128
TARGET_ORTHO = 6.0
MAX_SHRINK, MAX_GROW = 0.10, 0.15

# (label, width, height) landscape phones; height drives the solve.
PHONES = [
    ("POCO X6 Pro class 2712x1220", 2712, 1220),
    ("2400x1080", 2400, 1080),
    ("2340x1080", 2340, 1080),
    ("1920x1080", 1920, 1080),
    ("2640x1200", 2640, 1200),
    ("1600x720 budget", 1600, 720),
    ("3120x1440 flagship", 3120, 1440),
]


def solve(height_px: int, target_ortho: float = TARGET_ORTHO, base_ppu: int = BASE_PPU):
    """Mirror of PixelPerfectCameraMath.Solve."""
    best = None
    for k in range(1, 9):
        ortho = height_px / (2 * base_ppu * k)
        deviation = ortho / target_ortho - 1
        if deviation < -MAX_SHRINK or deviation > MAX_GROW:
            continue
        if best is None or abs(deviation) < abs(best[2]) - 1e-6:
            best = (k, ortho, deviation)
    if best is None:
        s = height_px / (2 * target_ortho)
        return {"integer": False, "scale": 0, "ortho": target_ortho,
                "deviation": 0.0, "texel": s / base_ppu, "hd_texel": s / HD_PPU,
                "grid": 1 / s}
    k, ortho, deviation = best
    return {"integer": True, "scale": k, "ortho": ortho, "deviation": deviation,
            "texel": float(k), "hd_texel": base_ppu * k / HD_PPU,
            "grid": 1 / (base_ppu * k)}


def snap_axis(value: float, grid: float) -> float:
    return math.floor(value / grid + 0.5) * grid


def validate() -> Reporter:
    r = Reporter("pixel-perfect camera (phone resolutions)")
    rows = []
    for label, width, height in PHONES:
        s = solve(height)
        rows.append(f"{label}: {'k=' + str(s['scale']) if s['integer'] else 'fallback'} "
                    f"ortho={s['ortho']:.3f} dev={s['deviation'] * 100:+.1f}% "
                    f"texel={s['texel']:.2f}px hdTexel={s['hd_texel']:.2f}px "
                    f"view={2 * s['ortho'] * width / height:.1f}x{2 * s['ortho']:.2f}u")
        if s["integer"]:
            r.check(f"{label}: integer texel inside deviation band",
                    s["texel"] == s["scale"]
                    and -MAX_SHRINK <= s["deviation"] <= MAX_GROW, rows[-1])
        else:
            r.check(f"{label}: snapped fallback keeps designed ortho",
                    s["ortho"] == TARGET_ORTHO, rows[-1])
    print("\n".join("  " + row for row in rows))

    poco = solve(1220)
    r.check("POCO class is integer scale 2", poco["integer"] and poco["scale"] == 2)
    r.check("1080p is integer scale 2", solve(1080)["scale"] == 2)
    r.check("720p/1440p are honest fallbacks (no 25% view change)",
            not solve(720)["integer"] and not solve(1440)["integer"])
    r.check("both tiers integer would need lcm(48,128)=384 px/unit "
            "(4608px render for 12u view: measured conflict, flagged)",
            math.lcm(BASE_PPU, HD_PPU) == 384 and 384 * 12 == 4608)
    r.check("HD texel at scale 2 is 0.75 screen px (non-integer, flagged)",
            poco["hd_texel"] == 0.75)
    # Dynamic resolution 0.85 (quality ladder) breaks integer texels:
    # effective height 1037, texel = 1037/(2*ortho)/48 != integer.
    eff_texel = (1220 * 0.85) / (2 * poco["ortho"]) / BASE_PPU
    r.check("dynamic-res 0.85 degrades integer texels (ladder conflict, flagged)",
            abs(eff_texel - round(eff_texel)) > 0.1, f"effective texel={eff_texel:.2f}px")

    grid = poco["grid"]
    samples = [0.0, 0.001, -0.001, 3.14159, -7.77, 100.004]
    r.check("snap lands on grid within half a screen px (incl. negatives)",
            all(abs(snap_axis(v, grid) / grid - round(snap_axis(v, grid) / grid)) < 1e-6
                and abs(snap_axis(v, grid) - v) <= grid / 2 + 1e-9 for v in samples))

    # C# sync: constants and wiring must match this mirror.
    math_cs = (ROOT / "Assets/Core/PixelPerfectCameraMath.cs").read_text()
    metrics_cs = (ROOT / "Assets/Core/ElyraMetrics.cs").read_text()
    camera_cs = (ROOT / "Assets/Presentation/GreyboxCamera.cs").read_text()
    r.check("C# constants match mirror (48/128/384, band, ortho 6.0)",
            "BasePpu = 48" in math_cs and "HdPpu = 128" in math_cs
            and "CommonIntegerPixelsPerUnit = 384" in math_cs
            and "MaxShrinkFraction = 0.10f" in math_cs
            and "MaxGrowFraction = 0.15f" in math_cs
            and "CameraOrthoHalfHeight = 6.0f" in metrics_cs
            and "PixelsPerUnit = 48f" in metrics_cs)
    r.check("GreyboxCamera wires solve + snap-within-bounds, rig untouched",
            "PixelPerfectCameraMath.Solve" in camera_cs
            and "SnapWithinBounds" in camera_cs
            and "CameraRigMath" in camera_cs
            and "Confiner" not in camera_cs)
    return r


def self_test() -> int:
    """Mutation checks: the band logic must reject the unsafe scales."""
    r = Reporter("pixel-perfect camera self-test (synthetic)")
    r.check("720 k=1 (+25% grow) is outside the band",
            720 / (2 * 48 * 1) / TARGET_ORTHO - 1 > MAX_GROW)
    r.check("1440 k=3 (-16.7% shrink) is outside the band",
            1440 / (2 * 48 * 3) / TARGET_ORTHO - 1 < -MAX_SHRINK)
    r.check("exact reference 1152 solves to ortho 6.0 k=2",
            solve(1152)["ortho"] == 6.0 and solve(1152)["scale"] == 2)
    r.check("snap halves round deterministically",
            snap_axis(0.5, 1.0) == 1.0 and snap_axis(-0.5, 1.0) == 0.0)
    print(r.render())
    return 0 if r.ok else 1


def main(argv=None) -> int:
    argv = list(sys.argv[1:] if argv is None else argv)
    if "--self-test" in argv:
        return self_test()
    report = validate()
    print(report.render())
    return 0 if report.ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
