"""Run Framework V2 validators; exit non-zero on any failure.

Usage: python3 run_validators.py [greybox.json]   # 4 greybox validators
       python3 run_validators.py --all            # + every other validator
                                                  # script in Tools/ (QC-09:
                                                  # one command is the gate)
"""
from __future__ import annotations

import pathlib
import subprocess
import sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))

import validate_audio
import validate_camera
import validate_collision_sorting
import validate_combat
import validate_greybox
from validator_common import load_data

VALIDATORS = [
    validate_audio.validate,
    validate_greybox.validate,
    validate_collision_sorting.validate,
    validate_camera.validate,
    validate_combat.validate,
]


# Standalone validators (own data sources, run as subprocesses so a crash
# in one cannot mask the rest). Keep in sync when adding a validator.
EXTRA_VALIDATORS = [
    "validate_dialogue.py",
    "validate_difficulty_chapter1.py",
    "validate_gate1a_geometry.py",
    "validate_level_walk.py",
    "validate_shrine.py",
    "validate_west_map.py",
    "validate_west_placeholder.py",
    "validate_candidate_integration.py",
    "validate_material_env.py",
    "validate_architecture_kit.py",
    "validate_modular_walls.py",
    "validate_no_placeholders.py",
    "validate_iso_tiles.py",
    "validate_pixel_perfect_camera.py",
    "validate_asset_naming.py",
]


def run_extra() -> list[tuple[str, bool]]:
    here = pathlib.Path(__file__).resolve().parent
    results = []
    for name in EXTRA_VALIDATORS:
        print(f"== {name} ==")
        proc = subprocess.run([sys.executable, str(here / name)],
                              capture_output=True, text=True, timeout=300)
        tail = (proc.stdout + proc.stderr).strip().splitlines()
        for line in tail[-2:]:
            print("  " + line)
        results.append((name, proc.returncode == 0))
    return results


def main(argv=None) -> int:
    argv = list(sys.argv[1:] if argv is None else argv)
    run_all = "--all" in argv
    argv = [a for a in argv if a != "--all"]
    data = load_data(argv[0] if argv else None)
    reports = [validate(data) for validate in VALIDATORS]
    for report in reports:
        print(report.render())
        print()
    total = sum(len(r.checks) for r in reports)
    passed = sum(c.ok for r in reports for c in r.checks)
    ok = all(r.ok for r in reports)
    print(f"RESULT: {'PASS' if ok else 'FAIL'} ({passed}/{total} checks, "
          f"{len(reports)} validators)")
    if run_all:
        extra = run_extra()
        for name, passed_extra in extra:
            print(f"{'PASS' if passed_extra else 'FAIL'} {name}")
        ok = ok and all(p for _, p in extra)
        print(f"ALL VALIDATORS: {'PASS' if ok else 'FAIL'} "
              f"({len(reports) + len(extra)} validators)")
    return 0 if ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
