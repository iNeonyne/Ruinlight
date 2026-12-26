# Skills architecture

Four core skills only; no new core skill without demonstrated need.

| Skill | Owns | Does not own |
|---|---|---|
| `eclipsia_game_dev` | Eclipsia canon, gameplay, story/lore, art direction/asset standards, project constraints | generic process, level method, packaging mechanics |
| `game_making_workflow` | planning, orchestration, tickets, main/reviewer coordination, QA, handoffs | canon/specs, layout, packaging |
| `level_design` | isometric level method, greybox, spatial composition, navigation, encounter spaces | balance numbers, story, character art, builds |
| `unity_android_game_builds` | Unity/Android packaging, updater, device proof, release engineering | ticket process, canon, layout |

## Authority hierarchy (higher wins; conflicts are reported, never silently resolved downward)

1. **Project authority:** Neonyne's explicit decisions; GDD/canon (`gdd-canon.md`), approved art/technical specs, gameplay/story decisions in handoff docs.
2. **Agent operating rules:** `game_making_workflow` + `agent-orchestration.md` (main/coordinator, independent reviewer, approval gates).
3. **Specialist knowledge:** the other three skills' references (level techniques, Unity/Android, art production, testing).

System/developer/safety instructions outrank all of the above; a skill never authorises scope expansion, publishing, spending or installing.

## Entry vs reference

Each `SKILL.md` is a concise contract (purpose, activation, inputs, procedure, constraints, outputs, references) plus invariants and a routing table. Detail, tutorials, examples and checklists live in selectively loaded reference files beside it. Never read a whole skill folder; open the routed file(s) only.

## Main agent / reviewer

Main: understand, route skills, plan, delegate, integrate, report honestly. Reviewer: independent, loads domain canon, re-runs cheap checks, challenges assumptions, reports blocking/non-blocking. Main addresses findings before DONE. Briefs: `game_making_workflow/templates/roles.md`.

See `SKILL_ROUTING.md`, `SKILL_DEPENDENCIES.md`, `SKILL_AUDIT.md`, `SKILL_VALIDATION.md`.
