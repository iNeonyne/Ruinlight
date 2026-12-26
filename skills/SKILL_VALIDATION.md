# Skill validation

Run: `python3 ~/workspace/custom-skills/validate_skills.py` (exit 0 = pass). Checks:

- Four core skills present, `skill.yaml` metadata (name matches folder, description, include_in_prompt).
- Each `SKILL.md` has Contract sections (Purpose/Activation/Inputs/Procedure/Constraints/Outputs/References) and stays under 400 lines (always-loaded budget).
- Relative `.md` references in entry files + INDEX resolve; routed reference files exist.
- No long duplicated instruction lines (>90 chars) shared across two entry files.
- Deprecated-design terms (porcelain mourner as current, twin-tails as current Elyra, single-tier PPU) only allowed with superseded/two-tier context.
- Routing test prompts (gameplay, level, character art, Android build, bug, review) map to expected skills via keyword table mirrored from `SKILL_ROUTING.md`.

Conflicting-instruction scenario: canon/gdd > operating rules > specialist references; validator flags stale terms, humans report conflicts instead of choosing arbitrarily. Run after any skill edit, before commit.
