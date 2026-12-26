#!/usr/bin/env python3
"""Validate the shared workflow contracts and supporting process documents."""
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
SKILLS = ROOT / "skills"
WORKFLOW = SKILLS / "game_making_workflow"
REQUIRED = {
    "quality-gates.md": ["Gate matrix", "blocking failures", "UNVERIFIABLE"],
    "visual-regression.md": ["capture fixture", "baseline", "human reviewer"],
    "asset-lifecycle.md": ["Lifecycle", "Manifest fields", "TOMBSTONED", "independent"],
    "agent-decision-protocol.md": ["Decision loop", "Evidence language", "Reviewer challenge"],
}
errors = []
for name, phrases in REQUIRED.items():
    path = WORKFLOW / name
    if not path.is_file():
        errors.append(f"missing required workflow document: {path.relative_to(ROOT)}")
        continue
    content = path.read_text(encoding="utf-8")
    for phrase in phrases:
        if phrase.casefold() not in content.casefold():
            errors.append(f"{path.relative_to(ROOT)} missing required phrase: {phrase}")

# Validate local Markdown links in the new workflow documents.
for path in [WORKFLOW / name for name in REQUIRED]:
    if not path.exists():
        continue
    for target in re.findall(r"\[[^]]+\]\(([^)]+)\)", path.read_text(encoding="utf-8")):
        if target.startswith(("http://", "https://", "#", "mailto:")):
            continue
        target_path = (path.parent / target.split("#", 1)[0]).resolve()
        if not target_path.exists():
            errors.append(f"{path.relative_to(ROOT)} has broken local link: {target}")

# Ensure the index routes the new process entry points.
index = (SKILLS / "INDEX.md").read_text(encoding="utf-8")
for term in ("quality-gates.md", "visual-regression.md", "asset-lifecycle.md", "agent-decision-protocol.md", "templates/asset-manifest-entry.yaml"):
    if term not in index:
        errors.append(f"skills/INDEX.md does not route to {term}")

# The process skill must stay portable: no vendor-specific runtime is required.
entry = (WORKFLOW / "SKILL.md").read_text(encoding="utf-8")
for term in ("quality-gates.md", "visual-regression.md", "asset-lifecycle.md", "agent-decision-protocol.md"):
    if term not in entry:
        errors.append(f"game_making_workflow/SKILL.md does not route to {term}")
for forbidden in ("Muse subagents", "Muse edition", "muse.skill_search", "/opt/muse/skills"):
    if forbidden.casefold() in entry.casefold():
        errors.append(f"game_making_workflow/SKILL.md contains vendor-specific dependency: {forbidden}")

print("\n".join(f"ERROR: {e}" for e in errors))
print(f"{'FAIL' if errors else 'PASS'}: workflow asset validation ({len(errors)} errors)")
sys.exit(1 if errors else 0)
