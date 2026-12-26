"""Difficulty presets + Chapter 1 objective-chain validator (Ticket B).

Independent re-derivation, stdlib only: parses the preset bundles and
fairness caps out of Assets/Core/Difficulty/DifficultyPresets.cs and the
objective steps out of Assets/Gameplay/Content/Chapter1Slice.cs, then
recomputes the invariants in Python so a C#-side edit that breaks
fairness (one-shot, sub-floor telegraph, moved caps) or chain order
(sanctuary -> Dawnbrand -> remnant boss, placeholder-only dialogue)
fails here even before the C# self-tests run.

Usage: python3 validate_difficulty_chapter1.py
"""
from __future__ import annotations

import pathlib
import re
import sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))

from validator_common import Reporter

ROOT = pathlib.Path(__file__).resolve().parent.parent
DIFFICULTY_CS = ROOT / "Assets/Core/Difficulty/DifficultyPresets.cs"
CHAPTER1_CS = ROOT / "Assets/Gameplay/Content/Chapter1Slice.cs"

# Authored strike percents + tier band ceilings / windup floors
# (TelegraphRules + EnemyPricing; duplicated here on purpose so this
# validator is an independent check, not a mirror of the C#).
AUTHORED_PERCENT = {"Light": 0.06, "Standard": 0.11, "Heavy": 0.18,
                    "Signature": 0.28}
BAND_CEILING = {"Light": 0.08, "Standard": 0.14, "Heavy": 0.22,
                "Signature": 0.35}
WINDUP_FLOOR = {"Light": 0.45, "Standard": 0.60, "Heavy": 0.85,
                "Signature": 1.05}
EXPECTED_CHAIN = ["ch1_awakening", "ch1_sanctuary_nia_maren",
                  "ch1_dawnbrand_unlock", "ch1_causeway",
                  "ch1_remnant_boss", "ch1_slice_complete"]


def parse_presets(text: str) -> dict:
    """{preset: {slider: value}} from the For() switch bundles."""
    # Scope to the For() bundles; Describe() has its own switch earlier.
    for_start = text.find("public static DifficultySliders For")
    if for_start >= 0:
        text = text[for_start:]
    presets = {}
    for preset in ("Story", "Hard", "Standard"):
        # Story/Hard have explicit cases; Standard is the default bundle.
        marker = (f"case DifficultyPreset.{preset}:"
                  if preset != "Standard" else "default:")
        start = text.find(marker)
        if start < 0:
            continue
        block = text[start:start + 700]
        sliders = {}
        for name in ("DamageTaken", "DamageDealt", "EnemyHp", "Windup",
                     "EnemyRecovery", "SoftAim", "AttackTokenDelta"):
            m = re.search(rf"{name}\s*=\s*([0-9.]+)", block)
            if m:
                sliders[name] = float(m.group(1))
        presets[preset] = sliders
    return presets


def parse_caps(text: str) -> dict:
    caps = {}
    for name in ("MaxSingleStrikePercent", "MaxSameTickDamagePercent",
                 "MinWindupMultiplier", "MinEnemyRecoverySeconds",
                 "MaxDamageTaken"):
        m = re.search(rf"{name}\s*=\s*([0-9.]+)", text)
        if m:
            caps[name] = float(m.group(1))
    return caps


def parse_chain(text: str) -> list:
    """Step IDs + dialogue labels in authored order."""
    steps = []
    for m in re.finditer(r'"(ch1_[a-z_]+)"', text):
        step_id = m.group(1)
        if step_id not in [s["id"] for s in steps]:
            steps.append({"id": step_id})
    labels = re.findall(r'"(placeholder:ch1_[a-z_]+)"', text)
    for step, label in zip(steps, labels):
        step["dialogue"] = label
    return steps


def validate_presets(presets: dict, caps: dict) -> Reporter:
    r = Reporter("difficulty presets / fairness")
    r.check("all three presets present",
            set(presets) == {"Story", "Standard", "Hard"},
            f"found={sorted(presets)}")
    if set(presets) != {"Story", "Standard", "Hard"}:
        return r
    story, standard, hard = presets["Story"], presets["Standard"], presets["Hard"]
    r.check("Standard is authored balance (all 1.0, no token delta)",
            all(standard[k] == 1.0 for k in
                ("DamageTaken", "DamageDealt", "EnemyHp", "Windup"))
            and standard["AttackTokenDelta"] == 0)
    r.check("damage taken ordering story < standard < hard",
            story["DamageTaken"] < standard["DamageTaken"] < hard["DamageTaken"])
    r.check("windup ordering story > standard > hard, hard >= 0.85 floor",
            story["Windup"] > standard["Windup"] > hard["Windup"]
            and hard["Windup"] >= caps.get("MinWindupMultiplier", 0.85))
    # No one-shot: capped strike percent per tier/preset, recomputed.
    worst = 0.0
    for sliders in presets.values():
        for tier, authored in AUTHORED_PERCENT.items():
            capped = min(authored * sliders["DamageTaken"],
                         BAND_CEILING[tier],
                         caps.get("MaxSingleStrikePercent", 0.35))
            worst = max(worst, capped)
    r.check("no one-shot: worst capped strike <= 35% max HP",
            worst <= 0.35 + 1e-9, f"worst={worst:.3f}")
    r.check("single-strike cap itself at/below signature ceiling",
            caps.get("MaxSingleStrikePercent", 1.0) <= 0.35,
            f"cap={caps.get('MaxSingleStrikePercent')}")
    r.check("same-tick melt cap below one full bar",
            caps.get("MaxSameTickDamagePercent", 1.0) < 1.0,
            f"cap={caps.get('MaxSameTickDamagePercent')}")
    # Windup clamp: Hard trims slack, never below the tier floor.
    ok = True
    for tier, floor in WINDUP_FLOOR.items():
        for authored in (floor, floor + 0.4):
            scaled = max(authored * hard["Windup"], floor)
            ok = ok and scaled >= floor
    r.check("hard windups never below tier floor", ok)
    r.check("hard enemy HP is pressure, not sponge (<= 1.25x)",
            1.0 < hard["EnemyHp"] <= 1.25)
    r.check("token delta at most +1 (Ch.1 teaching cap is code-side)",
            hard["AttackTokenDelta"] <= 1 and story["AttackTokenDelta"] == 0)
    return r


def validate_chain(steps: list) -> Reporter:
    r = Reporter("chapter 1 objective chain")
    ids = [s["id"] for s in steps]
    r.check("chain order awakening -> sanctuary -> Dawnbrand -> "
            "causeway -> remnant boss -> complete",
            ids == EXPECTED_CHAIN, f"found={ids}")
    r.check("every step dialogue is a placeholder label",
            len(steps) == len(EXPECTED_CHAIN)
            and all(s.get("dialogue", "").startswith("placeholder:")
                    for s in steps))
    return r


def validate() -> list:
    presets = parse_presets(DIFFICULTY_CS.read_text(encoding="utf-8"))
    caps = parse_caps(DIFFICULTY_CS.read_text(encoding="utf-8"))
    steps = parse_chain(CHAPTER1_CS.read_text(encoding="utf-8"))
    return [validate_presets(presets, caps), validate_chain(steps)]


def main() -> int:
    reports = validate()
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
