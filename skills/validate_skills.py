#!/usr/bin/env python3
"""Validate Eclipsia agent skills: structure, links, duplication, routing."""
import pathlib, re, sys
ROOT = pathlib.Path(__file__).parent
SKILLS = ["eclipsia_game_dev", "game_making_workflow", "level_design", "unity_android_game_builds"]
errors, warnings = [], []
entry_lines = {}
for s in SKILLS:
    d = ROOT / s
    yaml, skill = d / "skill.yaml", d / "SKILL.md"
    if not yaml.exists() or not skill.exists():
        errors.append(f"{s}: missing skill.yaml or SKILL.md"); continue
    y = yaml.read_text()
    for key in ("name:", "description:", "include_in_prompt:"):
        if key not in y: errors.append(f"{s}/skill.yaml missing {key}")
    if f'name: "{s}"' not in y: errors.append(f"{s}/skill.yaml name mismatch")
    t = skill.read_text(); lines = t.splitlines(); entry_lines[s] = lines
    if len(lines) > 400: errors.append(f"{s}/SKILL.md {len(lines)} lines > 400 budget")
    for sec in ("Purpose", "Activation", "Required inputs", "Procedure", "Constraints", "Expected outputs", "References"):
        if sec not in t: errors.append(f"{s}/SKILL.md missing contract section {sec}")
    # relative md references resolve (entry file, backticked or linked)
    for ref in sorted(set(re.findall(r'`((?:\.\./)?[\w./-]+\.md)`', t))):
        if ref.startswith("~/") or "/" in ref and not ref.startswith("../") and ref.count("/") > 1:
            continue
        target = (d / ref).resolve()
        if not target.exists() and not (ROOT / ref).exists():
            warnings.append(f"{s}/SKILL.md unresolved reference {ref}")

# Current Eclipsia visual-policy checks. Historical/legacy inventory is allowed
# to mention old densities, but active production contracts must agree.
policy_files = {
    "eclipsia_game_dev/SKILL.md": ("256 PPU", "ART_AND_LEVEL_DESIGN_BENCHMARK.md"),
    "eclipsia_game_dev/pixel-rig-spec.md": ("256 PPU", "legacy migration inputs"),
    "eclipsia_game_dev/workflow-deltas.md": ("direct 2D pixel",),
    "eclipsia_game_dev/vfx-deep-merge.md": ("256 PPU",),
    "eclipsia_game_dev/templates/asset-spec.md": ("256 PPU",),
    "level_design/SKILL.md": ("ART_AND_LEVEL_DESIGN_BENCHMARK.md", "meaningful"),
}
for rel, required in policy_files.items():
    path = ROOT / rel
    if not path.exists():
        errors.append(f"visual policy file missing: {rel}")
        continue
    text = path.read_text(encoding="utf-8")
    for phrase in required:
        if phrase.lower() not in text.lower():
            errors.append(f"{rel} missing current visual-policy phrase: {phrase}")
# These strings are forbidden as active production instructions. Historical
# references may remain only in explicitly superseded/archive documents.
active_visual_files = [
    "eclipsia_game_dev/SKILL.md",
    "eclipsia_game_dev/pixel-rig-spec.md",
    "eclipsia_game_dev/workflow-deltas.md",
    "eclipsia_game_dev/vfx-deep-merge.md",
    "eclipsia_game_dev/performance-and-packages.md",
    "eclipsia_game_dev/templates/asset-spec.md",
    "eclipsia_game_dev/templates/character-spec.md",
]
for rel in active_visual_files:
    path = ROOT / rel
    if not path.exists():
        continue
    text = path.read_text(encoding="utf-8").lower()
    for forbidden in ("48 ppu game-wide", "128 ppu exception", "sculta-first props", "blender fallback"):
        if forbidden in text:
            errors.append(f"{rel} contains superseded production instruction: {forbidden}")
benchmark = ROOT.parent / "docs" / "ART_AND_LEVEL_DESIGN_BENCHMARK.md"
if not benchmark.exists():
    errors.append("missing docs/ART_AND_LEVEL_DESIGN_BENCHMARK.md")
if "ART_AND_LEVEL_DESIGN_BENCHMARK.md" not in (ROOT / "INDEX.md").read_text():
    errors.append("INDEX.md missing art/level benchmark route")

# duplicate long lines across entry files
seen = {}
for s, lines in entry_lines.items():
    for ln in lines:
        ln = ln.strip()
        if len(ln) > 90:
            if ln in seen and seen[ln] != s:
                errors.append(f"duplicated instruction in {seen[ln]} and {s}: {ln[:80]}...")
            seen.setdefault(ln, s)
# deprecated terms need superseded context
for s in SKILLS:
    for f in (ROOT / s).glob("*.md"):
        for i, ln in enumerate(f.read_text().splitlines(), 1):
            low = ln.lower()
            if ("porcelain mourner" in low or "twin-tails" in low) and not any(w in low for w in ("supersed", "retir", "formerly", "old", "replaced", "audit", "deprecated")):
                warnings.append(f"{f.relative_to(ROOT)}:{i} deprecated Elyra term without superseded context")
# routing tests: parse SKILL_ROUTING.md table, verify expected rows exist
routing = (ROOT / "SKILL_ROUTING.md").read_text()
for task, skills in [
    ("Write gameplay code", ["eclipsia_game_dev", "game_making_workflow"]),
    ("Create a new level", ["eclipsia_game_dev", "level_design"]),
    ("Character art integration", ["eclipsia_game_dev", "game_making_workflow"]),
    ("Build Android APK", ["unity_android_game_builds", "game_making_workflow"]),
    ("Bug investigation", ["game_making_workflow"]),
    ("Independent code review", ["game_making_workflow"]),
]:
    row = next((ln for ln in routing.splitlines() if task in ln), "")
    if not row or not all(s in row for s in skills):
        errors.append(f"routing table missing/incorrect row: {task} -> {skills}")
if "SKILLS_ARCHITECTURE.md" not in (ROOT / "INDEX.md").read_text():
    errors.append("INDEX.md missing architecture routing row")
for w in warnings: print("WARN", w)
for e in errors: print("ERROR", e)
print(f"{'FAIL' if errors or warnings else 'PASS'}: {len(errors)} errors, {len(warnings)} warnings, "
      + ", ".join(f"{s}={len(entry_lines.get(s, []))} lines" for s in SKILLS))
sys.exit(1 if errors or warnings else 0)
