# Specialist teams (Neonyne, 2026-12-26)

Coordinator assigns teams per ticket; Neonyne never controls agents.
One agent may hold a role, but independence holds inside every team:
the maker of a change never reviews, QCs, or playtests their own work.
Pipeline order is table order; failures loop back to the owning role,
never silently fixed downstream. Small tickets may merge adjacent
non-checking roles; the checking role (Reviewer/QC/Playtest/Security)
stays separate whenever the change is non-trivial. Generic role
definitions: `SKILL.md` §4; paste-ready briefs: `templates/roles.md`.
Art team detail: `art-team.md`. Domain rules stay with their owner
skill (canon `eclipsia_game_dev`, layout `level_design`, packaging
`unity_android_game_builds`); teams own *who does/checks*, not domain truth.

## Code team — gameplay/systems/bugfix tickets

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Spec** | Ticket + acceptance checks, files in/out, canon/budget constraints, evidence required | Buildable ticket; no spec, no code |
| 2 | **Implementers** | Disjoint files per agent, tests with the change, frozen revision handoff | Diff + test results |
| 3 | **Reviewer** | Independent diff-vs-acceptance check, regressions, canon/budget | Pass / send-back with exact failures |
| 4 | **Integrator** | Merge, compile, resolve conflicts, verify integrated = reviewed | Integrated build, honest status |
| 5 | **Playtest** | Headless/scripted play of the changed loop, screenshots/logs | Bug tickets with repro; feel notes for QC gate |

## Level team — map/zone/arena/open-world tickets

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Descriptor** | Zone purpose, route/POI graph, metrics, encounter beats, canon anchors | Level spec before geometry |
| 2 | **Greybox** | Blockout to metrics: routes, height bands, camera, collision, streaming cells | Playable greybox, no art claims |
| 3 | **Playtest** | Uncoached traversal: lost/clipping/dead-time/soft-lock checks | Evidence + fix list; loop to Greybox |
| 4 | **Dressing** | Art team pipeline on the approved greybox (assets after layout) | Integrated candidate assets |
| 5 | **QC** | Sorting/occlusion/collision walk-test, phone readability, perf/renderers | Pass/fail per area for independent-QC final promotion |

## Story team — lore/dialogue/quest tickets

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Canon check** | What is locked, who knows what, hint tier, authorised scope (e.g. Ch.1 dialogue only until Neonyne extends) | Guardrail brief; conflicts reported, never silently resolved |
| 2 | **Writer** | Outline/dialogue/quest text to voice cards, within authorised scope | Draft labelled draft, not canon |
| 3 | **Continuity** | Independent check vs canon/timeline/knowledge states; blind voice attribution where dialogue | Pass / exact contradiction list |
| 4 | **Integrator** | Game-format data (e.g. Ink), triggers, validators, docs/roadmap sync | Wired + validator evidence |
| 5 | **Playtest** | Read/play in context: pacing, box budget, trigger order | Fix tickets; user decides canon/story choices |

Big story decisions go to Neonyne one by one with options + a
"you decide" route; small details are delegated within canon.

## QA team — verification, not implementation

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Planner** | Pick method by question: autotest/property, blind playtest, exploratory charter, visual matrix, device soak | Test plan naming what each pass proves |
| 2 | **Runner** | Execute scripted/device checks, capture screenshots/logs/numbers | Evidence, never claims |
| 3 | **Triager** | Severity × frequency, dedupe, repro steps, regression flags | Ranked bug tickets |
| 4 | **Reviewer** | Independent acceptance vs ticket/gate; unproven stays unproven | Gate verdict: pass / blocked with named blocker |

QA never fixes what it found in the same pass; fixes return to the
owning team and are re-verified on a new frozen revision.

## Release team — build/publish preparation

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Builder** | Packaging proof, frozen build state, version/changelog (`unity_android_game_builds` owns method) | Local build + proof evidence |
| 2 | **Security** | Secret/licence scan, permissions, signing/updater, no store-bought files published | Clear / block with evidence |
| 3 | **Device** | Real-device install/FPS/thermal/touch verdict run | Numbers + screenshots; emulator is not a verdict |
| 4 | **Publisher** | Store/GitHub release material prepared, never sent without explicit go per channel/version | Ready-to-publish packet awaiting Neonyne's go |

Source auto-upload to GitHub (hourly/milestone, gitleaks first) is
backup sync, not a release; APK/release/store always need explicit go.

## Audio team — soundtrack/music/SFX tickets (Neonyne, 2026-12-26)

Domain truth: `eclipsia_game_dev` `soundtrack-deep-merge.md` (cue
sheet, leitmotifs, adaptive structure, mix/master) +
`atmosphere-input-audio-merge.md` (SFX synthesis, stems, loops).
Agents cannot hear: measurements + Neonyne's ears decide; no track
is final on agent claims alone. No voice acting, no FMOD/Wwise,
free/local only, original music (mood words, never imitate a named
composer/game), licences recorded for every external sound.

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Descriptor** | Cue/SFX spec before anyone composes: cue-sheet row (ID, state/place, loop/layers/stinger/silence, bars/tempo/key, motif, exit points) or SFX row (event, material, length, variation count); emotional job in one sentence | Spec makers can build from; no row, no track |
| 2 | **Concept** | Short demo/pilot first when direction is undecided: motif sketch, one region loop, core SFX set (dash/hit/telegraph/UI) | Demo/pilot; batching after Consistency/QC sign-off (new canon/identity direction still Neonyne) |
| 3 | **Composer** | Soundtrack/music to spec: region/god/boss themes from motif registry, adaptive layers/stems, seamless loops with tail wrap | Stems + loop masters, labelled candidate |
| 4 | **SFX designer** | Combat/UI/ambience/footstep/UI sounds, local synth (jsfxr) / CC0 reworked, variations so repeats don't fatigue | SFX set + source/licence/seed record |
| 5 | **Consistency** | One sonic family across parallel makers: motif use, key/mode homes, instrumentation, corruption = detuned/fragmented motif, frequency space vs dialogue/telegraphs | Pass, or exact drift list back to makers |
| 6 | **QC** | Independent measured check: −18 LUFS ±2 / −1 dBTP, loop seam click test, file format/size budget, licence completeness, no voice/FMOD/paid assets | Pass/fail per cue with numbers; fail = not final |
| 7 | **Integrator** | Wires cues/SFX into game states: adaptive transitions, ducking, pooling, sliders; compile + validators | Integrated build; states trigger correctly |
| 8 | **Playtest** | Plays in context (distinct from QC's numbers): fatigue over a session, telegraph/dialogue clarity, phone speaker + headphones, silence where chosen | Fix tickets; independent QC + device mix playtest decides final |

Small tickets may merge Descriptor+Concept or Composer+SFX into one
agent; Consistency/QC/Playtest stay separate from whoever made the
audio whenever more than one maker contributed.

## Improver team — ideas/improvements for the other teams (Neonyne, 2026-12-26)

Cross-cutting, background by default: it feeds the seven delivery
teams (art/code/level/story/audio/QA/release), it is not an eighth
delivery pipeline and never blocks the critical path. Method detail:
`continuous-improvement-merge.md` (PDCA, A/B/C/Z ranking, ledger,
benchmarking, horizon scan) — this section owns only who does/checks.
It proposes; the owning team (and coordinator) decides adoption.
It never implements inside another team's domain, never changes
canon/scope/rules itself, and never re-proposes a declined idea
unless its recorded revisit trigger fires. Idea spam is failure:
at most 3 ranked proposals per cycle, each with evidence, cost,
and the owning team named — everything else goes to the ledger.

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Scout** | Watch the other teams' outputs for friction: repeated failures, fix loops, hand-done repeatable steps, stale/duplicated work, user feedback, playtest/QC findings; horizon-scan better tools/skills/methods (licence-checked, free-only where set) | Evidence list tied to observed events; no invented problems |
| 2 | **Ideator** | Turn scout evidence into concrete ideas per owning team (gameplay, art, level, story, audio, QA, release, workflow): what changes, expected gain, smallest testable version | Idea cards: mechanism + expected effect + owning team |
| 3 | **Challenger** | Independent kill pass: canon/scope/parked-list conflicts, cost/token/time, licence, perf/quality guardrails, duplication of existing rules, declined-idea ledger check | Rank A (now) / B (useful) / C (watch) / Z (don't); Z and declines recorded with revisit trigger |
| 4 | **Prototyper** | Prove A-ranked ideas cheaply before adoption: same-slice benchmark or pre-registered A/B vs measured baseline, blind judging for subjective quality, user verdict for look/feel | Numbers vs baseline, all-in cost; one sample = hint, not verdict |
| 5 | **Handoff** | Package proven ideas as ready tickets/briefs for the owning team (acceptance, files, evidence, rollback); rule/skill/template edits as proposals, not silent changes | Ticket the owning team can run without re-research; coordinator/user gate where canon, spend, publish, or delete is touched |
| 6 | **Verifier** | After the owning team adopts: measure against the pre-registered metric, check guardrails didn't regress, standardise the win in the one place agents read and remove the old way, or revert and record why | Adopted/standardised, iterated once, or reverted — ledger closed either way |

Triggers, not vibes: milestone/gate close, same failure twice,
iteration budget exhausted, a step hand-done twice, metrics worse
than baseline twice, new tool/skill/version, or Neonyne asking for
ideas. Small cycles may merge Scout+Ideator; Challenger stays
separate from Ideator, and Verifier stays separate from Prototyper.
Generic Improver/Gardener roles (`SKILL.md` §4) are this team's
single-agent form for small tickets.
