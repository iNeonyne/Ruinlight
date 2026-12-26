# Eclipsia — Next-gate docs audit notes (ticket D)

Date: 2026-12-26. Audit only — no source doc was edited by this ticket.
Skill: `game_making_workflow` (gardener/designer: stale-docs cleanup,
proof annotations, doc 06 is the only roadmap — edit it first, then mirror).

Sources read:
- Roadmap doc 06: `~/workspace/eclipsia-handoff-review/Eclipsia_Agent_Handoff/docs/06_ROADMAP_AND_ACCEPTANCE.md`
- Mechanics proposal: `~/workspace/ruinlight-design/mechanics-plan/PROPOSAL.md`
- Project README: `~/workspace/Eclipsia/README.md`
- Cross-checked against the observable tree in `~/workspace/Eclipsia/`
  (file listing, `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`,
  `Docs/GREYBOX-GATE1A.md`, module READMEs under `Assets/`).
  No build, test, validator, or device run was performed for this audit;
  anything not listed as observed below is `[unproven]`.

## Headline

The three docs describe three different moments. Doc 06's STATE digest says
Framework V2 is docs-only with no code built; the mechanics proposal says its
§11 decisions were applied and enemy code implemented; the README describes a
greybox skeleton. The tree now contains greybox + combat rules + enemy
brains/tokens + touch HUD + placeholder Elyra sprites + several validators.
Before the next gate verdict, doc 06's STATE digest and the README need a
status refresh, and the contradictions below need one owner decision each —
otherwise agents will keep citing whichever paragraph suits the ticket.

## Stale / contradictory claims

### Doc 06 (roadmap)

1. **"No Framework V2 code built yet — this update is docs only"** (STATE
   digest, Blockers) and **"stopped at Framework V2 kickoff docs… no code
   building until that ticket is approved/dispatched"** are stale.
   Observed: `~/workspace/Eclipsia/` is a Unity 6000.3.31f1 project with
   `Assets/Core` (incl. `Combat/`), `Assets/Data`, `Assets/Gameplay`
   (incl. `Enemies/`), `Assets/Presentation` (incl. `HUD/`, `Placeholder/`),
   `Assets/Scenes/GreyboxGate1A.unity`, EditMode tests, and `Tools/`
   validators. Update STATE to name the current project path, what tickets
   A/B/C delivered, and what is actually next.
2. **Sequencing conflict:** STATE says R0 audit/licence/packaging proof →
   greybox proof → Gate 1A POCO verdict, but greybox/HUD/combat code already
   exists and the README says "Android packaging proof is a separate
   milestone step." Either packaging proof was skipped/deferred (record the
   waiver + risk per doc 06's own release-checklist waiver rule) or it
   happened elsewhere `[unproven]`. Do not let the next gate inherit an
   unproven-packaging surprise — that is exactly the v0.1.3 failure mode.
3. **Unlabelled pre-V2 "Current reality" paragraph** below the history
   snapshot still claims production project = `~/workspace/ruinlight-demo`,
   "Production first-area assets are **done**", integration "in progress".
   This directly contradicts the STATE digest (old project archived to trash
   `20261226-053205`, production/final assets deleted). The snapshot above it
   is labelled history; this paragraph is not. Delete or label it history.
4. **Gate 1A scope vs Framework V2 reality:** Gate 1A section says "Built
   with the production assets above. Placeholder art is testing-only… must
   not ship in the gate build" and placeholder dialogue beats ship in the
   demo. STATE digest says fresh art only under greybox → style lock →
   pilot → batch, "no placeholder art in gate builds, or dialogue drafts
   for now", and mechanics §0 says "no dialogue/voice yet". Observed tree:
   grey primitives + placeholder Elyra sprites, Nia/Maren marker quads, no
   dialogue. Decide and write down: is the next gate a greybox/feel verdict
   (placeholder allowed, labelled) or the production Gate 1A as written?
   The acceptance list (production screenshots, readability, cast
   consistency) cannot pass on the current tree.
5. **"Building remains stopped"** appears in the snapshot, the
   chapter-roadmap intro, and the Rework section, while Framework V2 code
   plainly got built. Replace with the current authorisation state and its
   scope (what may be built, what still needs Neonyne's go: publish/APK).
6. **Two roadmaps in one doc:** "Later phases" keeps Phase 2–9 with arc
   gates (Phase 4 = Ch.1–4, Phase 5 = Ch.5–8, Phase 6 = Ch.9–12), while the
   appended Rework section says "C1–C12 chapter gates (not arc gates)".
   Also Phase 2 says "Addressables only when content packs are real" while
   Rework says "persistent base + Addressables cells" as framework. Pick
   one sequencing and demote the other to history, per the skill rule that
   doc 06 is the only roadmap and invents no parallel plan.
7. **Canon section references drift:** header says §22 proposals, "§23 lore
   fix-all + §24 story fix-all 12 are the latest"; STATE says "§23–§25
   latest"; mechanics header says decisions applied to gdd §§3.3/4.3/4.5/
   5.7/6.1. One line stating the current canon revision would stop agents
   citing different "latest" sections. `[unproven: gdd-canon itself was
   out of scope for this ticket]`
8. **Final Assets Space upkeep** (Working model, Phase 7) still reads as
   live process while STATE says final assets were deleted and fresh art
   comes later. State whether the Space is frozen/history until the art
   pipeline produces new finals.

### Mechanics proposal

9. **Status header vs body:** header says "recommended §11 decisions
   APPLIED 2026-12-26", but §4 is still titled "Healing / repair (key open
   decision)", §11 is still "Open decisions for Neonyne", and §5 still says
   difficulty presets "Needs Neonyne approval". Mark each §11 item
   applied / deferred / still-open individually (esp. §11.4 difficulty and
   §11.7 scope counts, which the header itself calls "trimmable proposal").
   Enemy README confirms applied set includes repair-energy, neutral
   shards, cap 50, free respec, time-only death, ult Ch.8 — difficulty
   presets are not in that list.
10. **Movement numbers disagree with code/greybox doc:** proposal §2 walk
    2.6 u/s, dash 3.6 u / 0.32 s; `Assets/Core/ElyraMetrics.cs` and
    `Docs/GREYBOX-GATE1A.md` say walk 3.2, dash 2.6 u / 0.16 s (cooldown
    0.55 s agrees; `DashRules.cs` comment cites the proposal's 3.6/0.32).
    One of these is the tune; the other is stale. Feel verdict at the gate
    is meaningless if the spec and the build differ silently.
11. **"Story-driven 12 chapters" as a locked rule (§0)** vs doc 06
    "Chapter count is not a hard limit (Neonyne, 2026-12-26)". Proposal
    should cite 12 as the working outline, not a lock.
12. **Campaign route simplification:** §1 "West→South→East→North→Center"
    omits doc 06's settled route (North Ch.7 → Inland Sea Ch.8 → West
    grave/church lands Ch.9 → East return Ch.10 via dragon terms → Center).
    Fine as a summary only if labelled as such; as written it contradicts
    the roadmap's gating design.
13. **Implementation claim needs its limits inline:** header "enemy
    roles/telegraph/tokens implemented" is true for the module, but the
    enemy README bounds it: no damage pricing (placeholder 1.0), no boss
    controller, no LOS model (greybox doc). §10's headless fixtures
    (dominance matrix, economy, rare sweep, zero-rare completion) are
    acceptance criteria, not results — none were run in this audit
    `[unproven]`.

### Project README (`~/workspace/Eclipsia/README.md`)

14. **Layout table is behind the tree:** omits `Assets/Core/Combat`,
    `Assets/Gameplay/Enemies`, `Assets/Presentation/HUD`,
    `Assets/Presentation/Placeholder/Elyra` (placeholder sprites + JSON),
    and the extra `Tools/` validators (`run_validators.py`,
    `validate_combat.py`, `validate_camera.py`,
    `validate_collision_sorting.py`, `validate_greybox.py`,
    `test_validators.py`). "Grey primitives only" is no longer accurate
    once placeholder Elyra sprites are in the tree — label them placeholder
    in the README so nobody mistakes them for production art.
15. **Controls line is stale:** "WASD / arrows / gamepad stick, Shift run,
    Space dash" omits the wired touch HUD (joystick + repair/Dawnbrand/
    ultimate presses, Cinder/Umbral locked per greybox doc). For an
    Android-first project the touch route is the primary one; document it
    and its untested-on-device status.
16. **Verify section undersells/overstates:** only
    `validate_gate1a_geometry.py` is listed though a validator suite
    exists; "First editor open will expand ProjectSettings defaults and
    resolve packages" reads as not-yet-opened, yet `Library/` and
    `ProjectSettings/` are populated in the tree. State plainly what has
    actually been run (headless compile/screenshot per greybox doc;
    POCO check not yet run) with proof annotations, and which command is
    the one-command check.
17. **Package pin list incomplete:** README says "Input System, Cinemachine,
    Addressables, 2D + Tilemap Extras"; `Packages/manifest.json` also pins
    2D Animation 13.0.0, 2D Pixel Perfect 5.0.0, Test Framework 1.6.0,
    uGUI 2.0.0, Input System 1.20.0, Cinemachine 3.1.5, Addressables
    2.7.4, Tilemap Extras 6.0.0. The "recheck pinned package patches…
    before locking" caveat should say whether that recheck happened.
18. **Gate identity missing:** README never states which gate this skeleton
    serves, what its acceptance bar is, or that doc 06 owns the roadmap —
    a cold-start agent cannot tell greybox proof from Gate 1A from this
    file alone. One line pointing at doc 06 + `Docs/GREYBOX-GATE1A.md`
    fixes it.

## Suggested update order (for the integrator, not done here)

1. Doc 06 STATE digest refresh (items 1, 2, 5) + label/delete the
   "Current reality" paragraph (3); then sync `roadmap.md` mirror.
2. One owner decision on next-gate identity (4): greybox feel verdict vs
   production Gate 1A — this decides which acceptance list applies.
3. Mechanics proposal status pass (9–12) and dash/walk tune reconciliation
   (10) before any feel playtest.
4. README layout/controls/verify refresh (14–18).
5. Roadmap de-duplication (6) and canon-revision line (7) when doc 06 is
   next edited for content, not as a standalone rewrite.

## Not verified in this audit

- Whether validators/EditMode tests currently pass `[unproven: not run]`.
- Whether an Android APK has been built from `~/workspace/Eclipsia/`
  `[unproven: no build run; README says packaging proof is separate]`.
- POCO/device behaviour, FPS/thermals, touch feel `[unproven: no device run]`.
- gdd-canon / doc 03 contents behind the mechanics header's "applied" claim
  `[unproven: out of scope for ticket D]`.
- Trash entries for the archived project / deleted assets `[unproven: not inspected]`.
