"""Run every Framework V2 greybox validator; exit non-zero on any failure.

Usage: python3 run_validators.py [greybox.json]
"""
from __future__ import annotations

import pathlib
import sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))

import validate_camera
import validate_collision_sorting
import validate_combat
import validate_greybox
from validator_common import load_data

VALIDATORS = [
    validate_greybox.validate,
    validate_collision_sorting.validate,
    validate_camera.validate,
    validate_combat.validate,
]


def main(argv=None) -> int:
    argv = list(sys.argv[1:] if argv is None else argv)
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
    return 0 if ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
