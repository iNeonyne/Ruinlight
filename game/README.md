# Eclipsia — Framework V2 (fresh Unity project)

Unity **6000.3.31f1**, Android-first (POCO X6 Pro 5G), isometric dimetric
pixel action RPG. This is the fresh Framework V2 skeleton; the old
`ruinlight-demo` project is not the production tree for this framework.

## Layout

| Path | Contents |
|---|---|
| `Assets/Core` | Pure C# rules, **no UnityEngine**: metrics, iso math, foot-box collision, height bands, camera rig math, `Combat/` (attack chain/hit resolution/skills/dash/telegraphs/TTK), `Save/` (atomic versioned saves), `Difficulty/` (Story/Standard/Hard/Custom presets + fairness clamps), `Streaming/` (cell residency authority + delta persistence) |
| `Assets/Data` | Authored level data (stable string IDs) + zone-graph validator |
| `Assets/Gameplay` | Elyra controller (60 Hz sim + interpolation), greybox builder (exact iso diamond footprints), enemy brains and attack budgeting, `Combat/ElyraAttackVerb`, `Content/` (Chapter 1 objective chain), `GameSaveSession` (save wiring), `Sanctuary/` (discover/rest/fast-travel/death-return), `Streaming/` adapter (`ICellLoader` + fake loader + director; no Addressables loader yet) |
| `Assets/Presentation` | Bootstrap (combat/enemy/boss/HUD wired), camera, Input System adapter, `HUD/` touch HUD, `Placeholder/` labelled placeholder sprites only (`Elyra/`, `Cast/` Nia+Maren, `Enemies/` incl. boss, `Environment/` 20 sprites) — never production art, never Final Assets |
| `Assets/Editor` | Menu tools: open Gate 1A scene, validate level graph, `AndroidBuild` (permanent APK entry point, GRADLE_USER_HOME note in header; never publishes) |
| `Assets/Scenes/GreyboxGate1A.unity` | Entry scene (bootstrap + camera only; world built from data) |
| `Assets/Tests/EditMode` | NUnit contract tests for core math/collision/camera/graph |
| `Assets/Resources/Placeholder` | Runtime-loaded placeholder copies (labelled placeholder) |
| `Docs/` | `GREYBOX-GATE1A.md` + screenshots, `NEXT-GATE-NOTES.md` audit (items 1–13 done in docs cleanup, 14–18 = this README refresh) |
| `Packages/manifest.json` | Pinned: 2D Animation 13.0.0, 2D Pixel Perfect 5.0.0, 2D Sprite/Tilemap 1.0.0, Tilemap Extras 6.0.0, Addressables 2.7.4, Cinemachine 3.1.5, Input System 1.20.0, Test Framework 1.6.0, uGUI 2.0.0 (+ built-in modules) |
| `Tools/` | Headless validators: `run_validators.py` (one-command suite: greybox, camera, collision/sorting, combat), `validate_gate1a_geometry.py`, `test_validators.py`, `run_self_tests.sh` (Roslyn compile-all + 12 self-test suites, no editor launch) |

## Gate 1A greybox

Authored S-curve: **crater** (band 0, teach) → approach → **sanctuary**
(band 1 terrace, breather, Dawnbrand resonance at the shrine landmark) →
resonance gate → causeway → stairs → **clearing** (band 2, remnant arena).
Grey primitives + labelled placeholder sprites (Elyra/cast/enemies/environment) — placeholder, not production art, must not ship in a Gate 1A build. **Gate identity:** this is the greybox/feel-proof tree serving Phase 1A; the canonical roadmap and Gate 1A acceptance bar live in handoff doc 06 (`docs/06_ROADMAP_AND_ACCEPTANCE.md` in the repo), layout detail in `Docs/GREYBOX-GATE1A.md`. Gate 1A is **not** passed. Controls (touch primary, Android-first): touch joystick + HUD buttons (dash, repair, Dawnbrand, ultimate; Cinder/Umbral locked until unlocked) — not yet device-tested; desktop fallback WASD / arrows / gamepad stick, Shift run, Space dash.

## Verify

```bash
python3 Tools/run_validators.py   # one-command headless validator suite, no Unity needed
bash Tools/run_self_tests.sh      # Roslyn compile-all + self-test suites (exit 2 = toolchain missing, tests NOT run)
```

In Unity: open `Assets/Scenes/GreyboxGate1A.unity`, press Play; run
EditMode tests via Test Runner. The project has been opened headless
(`Library/`/`ProjectSettings/` populated); pinned package versions are
listed in Layout above — registry patch recheck for 6000.3 is still
`[unproven: not recorded as done]` before locking.

**Status (2026-12-26):** attack/save/sanctuary/streaming implemented —
**[integrator proof: compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0]**;
then integrator wiring: combat loop, enemy loop, boss and HUD wired,
dash 3.6 u / 0.32 s, input buffer 200 ms, self-tests 9/9 suites,
validators 65/65 `[ran: python3 Tools/run_validators.py → PASS 65/65, 2026-12-26 ticket D]`.
Then Ticket B hooks wired into bootstrap/combat (integrator):
Chapter1Slice chain drives HUD objective/boss name/placeholder dialogue
label (zone/resonance/boss-death feeds, death never regresses);
DifficultyRules price strikes at resolve (band ceiling + same-tick melt
guard), windups at telegraph begin (tier floor held), enemy/boss HP at
spawn/reset, attack tokens (Ch.1 always 1), Elyra damage/soft-aim;
pending difficulty applies only at encounter boundaries (sanctuary rest,
resonance, respawn, encounter cleared, boss clear). `CurrentStepId` +
difficulty sliders/label persist in the save (additive fields, schema
stays v1; legacy saves reconcile from boss-cleared/Dawnbrand unlock).
Difficulty + Chapter1 + wiring self-tests registered in the headless
runner and EditMode wrappers; permanent Editor Android build script
(`Assets/Editor/AndroidBuild.cs`, GRADLE_USER_HOME note in header).
`[ran 2026-12-26: validators PASS 65/65; self-tests 12/12 suites ALL
GREEN (Roslyn compile 6/6); Unity batchmode compile exit 0, 0 error CS;
EditMode 21/21 passed]`. No Play-mode/POCO/production-art/Gate 1A proof
yet. Difficulty presets (Story/Standard/Hard/Custom) are wired as a
proposal but **still open, pending Neonyne** — not canon; default
Standard, no settings UI yet (selection restores from save).

Chapter 1 spine (CODE ticket, 2026-12-26): wake (`game_start` at boot)
-> first fight (`first_combat` on first enemy Alert/Combat, never at
boot, never after meet/naming) -> meet Nia/Maren (sanctuary entry,
queued before resonance so a shrine-side restore cannot reorder it)
-> sanctuary/Dawnbrand resonance -> naming -> remnant intro/outro ->
Alba first meal -> close (AlbaInteraction gate + chain). Boot recovery
re-queues meet/sanctuary/naming/outro when world state proves them but
the seen flag never landed (quit mid-scene; resonance/boss autosaves
precede their scenes); meal/close recover at Alba. Shipped
`Resources/Dialogue/chapter1.json.txt` is byte-identical to inklecate
output from `chapter1.ink` (md5 `0e6be397…`, checked 2026-12-26).
`[ran 2026-12-26: Roslyn compile 8/8, self-tests 20/20 ALL GREEN,
validators 65/65, validate_dialogue 14/14, validate_west_map ALL PASS,
Unity batchmode screenshot exit 0 (edit-mode proof staging, not play;
~/workspace/your_files/ch1-code-spine/unity-spawn.png), EditMode 27/27]`.
Still unproven: PlayMode/device playthrough of the full spine, POCO
120 FPS/thermal, production cast/enemy/boss art. Gate 1A not passed.

No APK/publish from this ticket. Android packaging proof is a separate
milestone step requiring Neonyne's go.
