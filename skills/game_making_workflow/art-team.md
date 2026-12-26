# Art team and art/audio companions

> Moved verbatim from `game_making_workflow/SKILL.md` in the 2026-12-26 skills refactor (selective loading). Content preserved; this file is the canonical detail, SKILL.md keeps the stub.

## 7. Art and audio companions (adapted)

### Art team (Neonyne, 2026-12-26 — seven roles, every art batch)

Coordinator assigns these per batch; one agent may hold a role, but
independence holds: a maker never consistency-checks, QCs or
playtests their own batch. Pipeline order is the table order;
failures loop back to the owning role, never silently fixed downstream.

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Descriptor** | Writes the detailed asset description/spec before anyone draws: purpose, lore/canon anchors, dimensions, PPU tier, pivot/footprint, palette semantics, states/frames, readability + QC acceptance, placeholder vs production label | Spec entry makers can build from without guessing; no spec, no batch |
| 2 | **Concept** | Concept picture(s) first when look is undecided — genuinely different variants that follow the lore, not recolours of one idea; pilot 3 for a set | Concept sheet; batching after Consistency/QC sign-off (user sign-off only for new canon/identity direction) |
| 3 | **Makers** | Produce the sprites/assets to spec + approved concept, disjoint files per maker, scripted/replayable generation where possible, source + licence recorded | Assets + metadata, labelled candidate until gates pass |
| 4 | **Consistency** | Owns the one style family across parallel makers: identity sheets/anchors, palette, pixel density/PPU tier, outline, light direction, proportions; side-by-side at same scale on white/light/dark/in-scene, actual size + enlarged | Pass, or exact drift list sent back to makers; no set is production without this |
| 5 | **QC** | Independent rubric grading (static): spec compliance, dimensions/pivot/import settings, palette rules, contrast/readability, file/metadata/licence completeness | Pass/fail per asset with evidence; fail = not final, not integrated as final |
| 6 | **Integrator** | Wires QC-passed assets into the game (one integrator, disjoint ownership), compile + validators, sorting/collision/footprint unchanged unless ticketed, honest candidate/final labels in code and docs | Integrated build + real in-game screenshot |
| 7 | **Playtest** | Plays the integrated result in context (distinct from QC's static check): phone-size readability in motion, sorting/occlusion/clipping walk-test, HUD overlap, telegraph clarity, feel; real screenshots/video only, never mock substitutes | Bug/feel tickets with evidence; Playtest pass/fail feeds independent-QC final promotion (no user verdict awaited) |

Role briefs: `templates/roles.md` (Art team section). Small batches
may merge Descriptor+Concept or QC+Playtest into one agent only when
that agent made none of the assets; Consistency stays separate
whenever more than one maker contributed.

- Art: concept picture first when look is undecided; user sign-off from a
  render/contact sheet before modelling a set. State in the ticket whether
  the set is placeholder or production, and label every image shown as
  concept, mock, contact sheet or in-game screenshot, placeholder or
  production, so the user never has to ask which it is. Per-character
  consistency is not enough: before a cast set is done, integrated or put
  in a final-assets viewer, check it as one style family side by side at
  the same scale (proportions, pixel density, outline, face language,
  palette, light) on white, light, dark and in-scene backgrounds. Sets made
  by parallel agents drift apart unless one agent owns that comparison.
  Scripted, replayable asset
  generation (e.g. Sculta for machines/props, Blender for rig/animation)
  beats one-off generated meshes. Record source + licence for every asset;
  free/CC0 only when the user set that rule, and only if it fits the game.
- Audio has its own team (Neonyne, 2026-12-26): see `teams.md`
  audio section. Local synth/CC0, licences recorded; no API key or
  paid service without user approval.
- Placeholders first is a valid order only when the ticket says so and
  the user has not asked for production assets: prove the loop greyboxed,
  art after the milestone gate passes. When production quality is the
  requirement, placeholder work is testing support, never the deliverable.

