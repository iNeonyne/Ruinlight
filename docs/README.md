# Eclipsia — Agent Handoff

Implementation handoff for **Eclipsia** (formerly Ruinlight), a dark-fantasy
pixel-art action RPG. This README, `AGENT.md`, and `docs/00`–`07` were
rewritten on 2026-12-26 to current reality and override older material where
they conflict. Everything under `docs/source/` (handoff package only; not copied into
the GitHub repo `docs/`) is unchanged source material: useful for canon
detail, but it may still contain superseded engine, camera, and process
assumptions. Do not follow those parts.

## Current reality

- **Title:** Eclipsia (formerly Ruinlight; use the old name only historically).
- **Production engine:** Unity + C#.
- **Production project:** `~/workspace/Eclipsia` (fresh Framework V2
  Unity 6000.3.31f1 project; repo copy `game/`). The old
  `ruinlight-demo` project was archived to recoverable trash
  `20261226-053205` on 2026-12-26 — not the production tree.
- **Repository:** `iNeonyne/Eclipsia` (public).
- **Godot:** stopped. The Godot project/fork research is reference and a
  reusable-assets source only — never the production path, never a dependency
  the Unity build needs at runtime.
- **Camera:** isometric dimetric, for now and for the demo/first area. A side
  camera is a parked, later authored option outside demo scope: no side
  segments, transitions, or profile art in current work, and no tickets for it
  until Neonyne explicitly reopens it.
- **Target device:** Android, POCO X6 Pro 5G. Controls: touch joystick +
  buttons, plus keyboard support.
- **Performance target:** 120 FPS render + 60 Hz combat simulation, with
  presentation interpolation between sim states and timestamped input
  buffering (~120 ms). This is a target to prove on the POCO, not a proven
  result yet.
- **Full-game scope:** five regions, all planned systems. **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon; the superseded 15-chapter outline must not be authored from.**
  **Current gate:** Gate 1A (formerly Phase 1A) — a playable Chapter 1
  slice in the Western Awakening Battlefield (awakening, Nia and Maren,
  one sanctuary, bounded exploration/combat, Dawnbrand Arc, corrupted
  battlefield remnant boss), split into two sequential sub-gates:
  **1A-Greybox** (playable proof, placeholder allowed if labelled) then
  **1A-Production** (production art/audio, POCO verdict). C1 passes only
  when 1A-Production passes; acceptance in doc 06.
- **Assets/code state (2026-12-26):** earlier production/final assets were
  deleted (recoverable trash); current tree is a 1A-Greybox candidate (greybox + Elyra
  white-crystal placeholder sprites (placeholder, not production) + touch
  HUD + enemy pack, plus labelled placeholder cast/enemy/environment
  sprites (environment: 20 sprites). Attack, save, sanctuary and
  streaming modules are implemented in code — **[integrator proof 2026-12-26: compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0]**;
  integrator wiring then landed (combat/enemy/boss/HUD wired, dash
  3.6 u / 0.32 s, buffer 200 ms, self-tests 9/9 suites, validators
  65/65; Unity licence dead, no Play proof). Headless only. Nothing is
  POCO-proven, neither 1A-Greybox nor 1A-Production passed, no APK,
  no publish without
  Neonyne's explicit go. Difficulty presets are still open pending
  Neonyne (doc 07 / mechanics §11.4). Detail: doc 06 STATE digest.
- **Development model:** agents-only. Agents do all development work — code,
  scenes, art, builds, tests, screenshots, docs, release preparation.
  Neonyne is director, decider, playtester, and gives publish go/no-go. Never
  ask Neonyne to perform manual editor, coding, asset, build, or debugging
  steps; bring decisions, evidence, playable builds, and real blockers.

## Canon snapshot

Canon imported 2026-12-26 from `~/workspace/ruinlight-design/gdd-canon.md`
(Q1–Q200 + World Q1–Q50 + §20 non-canon + §22 working proposals + later
decisions). That file wins on conflict. Labels: **[Confirmed]** canon/later
Neonyne decisions, **[Working]** authorised proposals Neonyne may revise,
**[Unresolved]** do not invent, **[Non-canon]** unapproved proposals.

- Protagonist **Elyra** **[Confirmed]**, android girl created by the
  Supreme God **Aevon** to protect the world from the outside entity
  **[Confirmed, 2026-12-26]**; **Aurelith** original name. She learns who
  created her only in the finale, told by Aevon — earlier hints allowed, no
  confirmation before then. Girl **Nia** **[Confirmed]** names her Elyra;
  staging settled (gdd §25.7); Chapter 1 dialogue v1 is drafted in Ink and is the only authorised dialogue source so far; later chapters are not authorised. Nia dies at the end of Chapter 3
  shielding Elyra from Ashwing, a corrupted grave-wyvern (not a true dragon, gdd §25.8). Healer **Maren Holt**
  **[Confirmed]** is a man (he/him) who only suspects Elyra's identity from
  forbidden texts; he lives with a corrupted arm/hand, loses his healing
  magic, and learns plant/herbal healing.
- Designed able to kill beings that normally cannot die in order to protect
  the world, free the trapped Aevon, and absorb corruption (not created simply
  to kill the Supreme God); ends choosing her own purpose, killing/freeing Aevon to
  protect the world, losing all crystal powers, keeping Elyra's name, no
  post-credits **[Confirmed]**.
- Fixed authored story, no branching; five regions, six
  major species, corruption from outside before the Divine War, full
  corruption irreversible **[Confirmed]**. **Exodus + gods scattered
  [Confirmed core, Neonyne, 2026-12-26; small details delegated]:** the
  races once lived together in the Center around Threnos, fled outward
  after Aevon's sacrifice, built the ring capitals (Aldenmere, Kharum
  Gathering — no permanent capital, Karadun, Lirathen) around ruined,
  unclaimed Threnos, and warred over land, resources, blame, and the gods;
  concentrations are settlement patterns, real but never exclusive, and
  blame myths are believed, never true. The eight lesser gods once worked
  under Aevon in one order centred on Threnos and went their separate ways
  after the sacrifice with no successor — Protector/Purist are
  philosophies, not blocs, and each god's stance toward Elyra is
  individual (Q29/Q31/Q32). The church's pantheon worship preserves the
  old shared order and Exodus sanctuary network; it does not mean the gods
  still act as one. Ending return to Threnos is a memorial/garden, not an
  empire. God names are **[Confirmed]** (delegated Q26); god domains,
  element/skill/chapter-beat names are **[Working]**.
- **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon; the superseded 15-chapter outline must not be authored from.**
- Crystal forms (Neonyne, 2026-12-26): her floating white crystal shards
  assemble into weapon forms — Dual Blades (Radiance, Ch.1), Sword (Ember,
  Ch.2), Scythe (Void, Ch.4) — each with its own basic chain, 3 skills and
  1 ultimate that enhances that form (Eclipse Requiem variants, Ch.8).
  Form button switches unlocked forms (0.35 s morph, 1.0 s switch cooldown,
  no i-frames; cooldowns persist across forms; ultimate locks the form).
  This supersedes the old "exactly 3 normal skills + 1 ultimate, no manual
  switching" loadout. Fixed element per skill, individual cooldowns,
  separate crystal-repair energy and ultimate gauge; ultimate self-damage
  never lethal/below 1 HP **[Confirmed]**. Design:
  `~/workspace/ruinlight-design/crystal-forms/DESIGN.md`; placeholder art
  only for forms until production form art passes its gate.
- Hit-to-analyse enemies, bestiary outside combat only, no defeat counts,
  locations as region/spawn areas/conditions; rare variants ~5%, readable but
  unmarked, Q200 unique-material drops yes, never a farm gate **[Confirmed]**.
- Levels + crystal progression, no conventional gear; everything scales
  including optional bosses; death always returns to last sanctuary, dungeon
  progress lost, story/crystal/bestiary kept **[Confirmed]**.
- Sanctuaries heal/repair/save/skill-reset/fast-travel, corrupted ones
  cleansed, resting respawns regular enemies only with anti-farm rules;
  optional dungeons are handcrafted rooms procedurally arranged
  **[Confirmed]**.
- Corruption is not an element, Void is distinct, corruption visuals stay
  distinct from Elyra's white crystal core/shards **[Confirmed]**.

Complete canon summary: `docs/00_MASTER_GDD.md`. Guardrails: `AGENT.md`.
Detail: docs 01–07. Unresolved/non-canon lists: master §§15–16.

## Read order

1. `README.md` (this file) — current reality.
2. `AGENT.md` — development rules, hierarchy, acceptance.
3. `docs/00_MASTER_GDD.md` — consolidated design.
4. `docs/01_LORE_WORLD_BIBLE.md` through `docs/07_DECISIONS_NEEDED.md` —
   lore, story, gameplay, art, Unity technical design, roadmap/acceptance,
   and genuinely open decisions, all rewritten to current reality.
5. `docs/source/` — original consolidated GDD and first-area asset brief.
   Preserve confirmed Q/World-Q decisions and the distinction between
   confirmed canon and authorised working-canon proposals. Never discard or
   silently rewrite source material.

## How work proceeds

- Roadmap canonical: `docs/06_ROADMAP_AND_ACCEPTANCE.md` in this handoff.
  `~/workspace/ruinlight-design/roadmap.md` mirrors it only; on conflict
  doc 06 wins — update doc 06 first, then mirror.
- Agents continue along the roadmap without stopping for approval at every
  milestone. Approval is required for **publishing** (including sending an APK
  anywhere) and for **major direction changes** (engine, camera, canon,
  scope, monetisation/distribution). Everything inside the approved direction
  is the agents' job to execute and verify.
- Production assets, not placeholders — with one named exception:
  placeholders are allowed in **1A-Greybox** (playable proof) if labelled
  placeholder wherever shown and listed in its placeholder inventory.
  They must never ship in, define, or be presented as the 1A-Production
  build/demo, and never enter the Final Assets Space.
- **Eclipsia Final Assets Space** (slug `ruinlight-final-assets`) is
  **frozen/history** until the Framework V2 art pipeline (greybox →
  style lock → pilot → batch) produces new final/production assets;
  then keep it organised and exclude placeholders, old replaced sets,
  and source/tool files.
- Free assets only, each with recorded licence and provenance. Unity Asset
  Store files stay out of the public repository.

## Acceptance in one line

A change is done when it compiles clean, passes its tests/QA, is shown working
in-game at phone size, and — for feel or performance claims — has POCO
evidence. Unverified work is labelled unverified.


**Elyra design (2026-12-26, production v3 colder/less-gold, Neonyne approved):** short white bob, half-lidded red eyes, flat mouth, pale porcelain skin, muted antique-gold halo/ear/belt accents only, black segmented armour dress with gunmetal/silver trim, purple lining only, red eyes/gems only, mechanical gloves/legs, white floating crystal shards on a separate layer. The A3 Cloak Wanderer / porcelain-mourner twin-tail design and v2 are superseded history.
