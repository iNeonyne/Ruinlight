# Skill audit and migration report (2026-12-26)

Stage A audit (3 parallel auditors, no files modified), then B architecture
(`SKILLS_ARCHITECTURE.md`), C refactor, D validation. Entry files:
1478 → 1070 lines total (eclipsia 406→302, workflow 502→350,
level 466→304, unity 104→114 with contract+routing). Total knowledge
lines grew (11263 → 11550+ (incl. this audit) md lines): moved verbatim, nothing deleted
except duplicated connector boilerplate in unity skill (preserved in
workflow skill).

## Findings (audit)

- **Duplicates:** canon stated 3× in eclipsia skill; workflow/process
  restated in eclipsia SKILL.md; art-team table 3×; level camera/iso/
  encounters restating eclipsia references; app-routing/gitleaks 3 copies;
  POI summary duplicating its reference; checklist re-listing body rules.
- **Conflicts:** PPU48 single-tier headers vs HD PPU-128 two-tier rule;
  Elyra v3 vs porcelain-mourner/A3 residue, lining colour, twin-tails rig
  rationale; placeholder gate-split vs pre-split wording; final/production/
  candidate undefined; dialogue ban unscoped vs Chapter 1 authorised;
  chapter cap vs "not a hard limit"; Addressables mandate vs "not a
  Gate 1A blocker"; ticket approval vs approved-roadmap dispatch;
  auto-merge vs user-approves-rule-changes; POCO as platform vs test target.
- **Oversized always-loaded:** eclipsia pixel/rig (52), scope budget (36),
  workflow deltas (44); workflow skill-meta (75), review lifecycle (54),
  art team (45); level open-world+ gaps (154), iso/encounters summaries (30).
- **Missing:** coordinator/integrator role briefs, reviewer scope/adjudication,
  unity Gradle/signing/licence procedure routing, unity THIRD_PARTY/templates,
  INDEX rows for workflow §6–§8 detail files, human-damage candidate status.
- **Broken/ambiguous:** BUILD_SPEED.md, props-3d-pixel/PLAN.md, imagine_media
  copy (all deleted pre-restart); bare cross-skill filenames.

## Changes (migration: every moved/merged/modified file)

Moved verbatim to new references (stub + pointer left in SKILL.md):
`eclipsia_game_dev/{pixel-rig-spec,scope-budget,workflow-deltas}.md`,
`game_making_workflow/{skill-meta,review-lifecycle,art-team}.md`,
`level_design/{open-world-streaming,open-world-gaps,isometric-encounters-summary}.md`.

Added: `SKILLS_ARCHITECTURE.md`, `SKILL_ROUTING.md`, `SKILL_AUDIT.md`
(this file), `SKILL_DEPENDENCIES.md`, `SKILL_VALIDATION.md`,
`validate_skills.py`; Contract block in all four SKILL.md; status-word
definitions + human-damage candidate status (eclipsia); procedure routing
(unity); coordinator/integrator/reviewer-scope briefs
(`game_making_workflow/templates/roles.md`); INDEX routing rows.

Modified (conflict fixes, no canon change): two-PPU-tier banner on
`model-pixel-merge/isometric-merge/pixel-design-deep-merge/2d-skills-merge/
vfx-deep-merge.md`; porcelain-mourner → v3 in `canon-guardrails.md`;
lining colour, most-mobiles framing, dialogue scope in eclipsia SKILL.md;
deleted-path pointers marked historical in `canon-guardrails.md`,
`performance-and-packages.md`, `model-pixel-merge.md`; bare cross-skill
references qualified with `../`; duplicated connector boilerplate trimmed
from unity SKILL.md.

## Open conflicts reported, not arbitrarily resolved

Elyra-vs-HD pixel density (≈192px proposal unapproved); chapter cap vs
non-hard limit; 16 vs 8 directions for minors; unity skill still lacks
its own Gradle/signing procedure + THIRD_PARTY (routed to eclipsia refs
for now); lore-writing/cutscene dialogue wording sweep beyond entry file.

## Validation

`validate_skills.py` PASS (0 errors/warnings) incl. 6 routing test prompts.
Independent review: Stage E reviewer report appended below when complete.

Stage E independent review: initially NOT clean (validator tautology,
pixel-rig split mid-bullet, dialogue/twin-tails residue, routing/anchor
issues). All blocking items fixed in follow-up: validator now parses
SKILL_ROUTING.md + INDEX and fails on warnings, split repaired, dialogue
scope swept in INDEX/lore/cutscene, twin-tails marked superseded,
anchors/table repaired. Validator re-run PASS. Remaining non-blocking:
entry files still invariant-dense (by design), semantic duplication
reduced not zero, unity generic-procedure gap routed not filled.
