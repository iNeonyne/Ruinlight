# yuki001 game-dev-skills — gaps only

Source: SkillMD plugin https://skillmd.com/plugins/yuki001/game-dev-skills
(12 skills). Licence unverified: upstream Yuki001/game-dev-skills has no
LICENSE detected (indexes conflict; treated as all-rights-reserved).
Generic ideas only, own wording, no text/scripts/art copied, no install.

## Already covered — not duplicated
Game architect (coding-skills-merge task-size tiers/layer test), balance
analysis (encounters-balance: TTK/Monte Carlo/dominance), design review
(workflow review + blind playtest + vertical slice), toon/animation shaders
(Built-in RP pixel game; vfx-deep/batch1-tech), ImageMagick (PIL/oxipng
pipeline, declined in apps scan), GPT/OpenRouter image+video generation
(paid/external backends rejected; concept images only via approved route),
Lucida background removal (chroma/alpha rules below cover need), Three.js
3D generator (Sculta-first always, Blender fallback).

## Gaps merged

### 1. Paradigm choice per system, not per project
Before a new system ticket, name its paradigm in one line and why:
data-driven tables for balance/content (enemies, skills, quests — designer-
editable, validator-checked), plain domain objects for rules with invariants
(combat state, save, economy transactions), prototype/component composition
for presentation variety (props, VFX, ambience). Mixing is normal; the seam
must be explicit (data → domain → presentation, never presentation owning
rules). Reject paradigm cargo-cult: DDD ceremony for a table, tables for
stateful invariants, inheritance trees for visual variants.

### 2. Generated-image production loop (concept/candidate only)
Backend-agnostic loop for any generated concept/candidate image: brief with
must/must-not + reference anchors → generate small batch → vision-evaluate
against a written rubric (silhouette, palette ownership, style family,
native-size read, white+dark+battlefield) → refine only the failing rubric
line, one change per round → package with prompt/seed/backend recorded.
Score before showing Neonyne; a candidate that fails silhouette or palette
ownership is not shown as near-final. Generated output is never production
sprite directly — it goes through LibreSprite/Sculta route + pixel cleanup
and cast lineup gate. Chroma-key transparency: key colour must not appear
in subject palette (never purple/red/gold for Elyra/cast), despill edge
check at native size, alpha fringe = fail; prefer authored alpha.

### 3. Video → frames for animation reference
ffmpeg frame extraction as reference input only: fixed FPS or exact count,
ordered names + timing metadata (source FPS, timestamps, loop point),
contact sheet before use. Extracted frames are timing/pose reference for
hand-authored cycles, never traced production frames; check licence of
source video first. Useful for dash/skill timing studies and trailer
frame picks.

### 4. Design-review smallest experiment
Every design critique ends with the smallest falsifiable prototype/playtest
that would settle the top finding (one greybox room, one encounter fixture,
one blind diary run), with pass/fail stated before running. Findings without
an experiment are opinion; rank by risk × cost-to-test, test cheapest
high-risk first. (Extends workflow review priority + continuous-improvement
A/B; does not replace them.)
