# Eclipsia — Framework V2 (fresh Unity project)

Unity **6000.3.31f1**, Android-first (POCO X6 Pro 5G), isometric dimetric
pixel action RPG. This is the fresh Framework V2 skeleton; the old
`ruinlight-demo` project is not the production tree for this framework.

## Layout

| Path | Contents |
|---|---|
| `Assets/Core` | Pure C# rules, **no UnityEngine**: metrics, iso math, foot-box collision, height bands, camera rig math, `Combat/` (attack chain/hit resolution/skills/dash/telegraphs/TTK), `Save/` (atomic versioned saves), `Streaming/` (cell residency authority + delta persistence) |
| `Assets/Data` | Authored level data (stable string IDs) + zone-graph validator |
| `Assets/Gameplay` | Elyra controller (60 Hz sim + interpolation), greybox builder (exact iso diamond footprints), enemy brains/tokens, `Combat/ElyraAttackVerb`, `Sanctuary/` (discover/rest/fast-travel/death-return), `Streaming/` adapter (`ICellLoader` + fake loader + director; no Addressables loader yet) |
| `Assets/Presentation` | Bootstrap (HUD + Ch.1 enemy pack wired), camera, Input System adapter, touch HUD |
| `Assets/Editor` | Menu tools: open Gate 1A scene, validate level graph |
| `Assets/Scenes/GreyboxGate1A.unity` | Entry scene (bootstrap + camera only; world built from data) |
| `Assets/Tests/EditMode` | NUnit contract tests for core math/collision/camera/graph |
| `Packages/manifest.json` | Pinned: Input System, Cinemachine, Addressables, 2D + Tilemap Extras |
| `Tools/validate_gate1a_geometry.py` | Headless BFS walkability + structure evidence |

## Gate 1A greybox

Authored S-curve: **crater** (band 0, teach) → approach → **sanctuary**
(band 1 terrace, breather, Dawnbrand resonance at the shrine landmark) →
resonance gate → causeway → stairs → **clearing** (band 2, remnant arena).
Grey primitives only — placeholder, not production art. Controls: WASD /
arrows / gamepad stick, Shift run, Space dash.

## Verify

```bash
python3 Tools/validate_gate1a_geometry.py   # headless, no Unity needed
```

In Unity: open `Assets/Scenes/GreyboxGate1A.unity`, press Play; run
EditMode tests via Test Runner. First editor open will expand
`ProjectSettings` defaults and resolve packages — recheck pinned package
patches against the registry for 6000.3 before locking (Input 1.20.x and
Tilemap Extras 6.0.x are the 6000.3 lines per project skill notes).

**Status (2026-12-26):** attack/save/sanctuary/streaming implemented with
framework-free self-tests — **[integrator proof: compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0]**.
Headless only: no POCO/APK/production-art/Gate 1A proof yet.

No APK/publish from this ticket. Android packaging proof is a separate
milestone step requiring Neonyne's go.
