# Device evidence + property testing gaps (2026-12-26)

Own wording, gaps only. No install, router, scripts, code or text copied.
Sources/licences: `THIRD_PARTY.md`. Open before POCO performance/ANR/memory
tickets and before save/parser/state-machine test tickets. Existing rules
win: 120 FPS render + 60 Hz sim, thermal soak on the POCO, placeholder vs
production labelling, no publish/APK without Neonyne's go.

## 1. Android device evidence beyond the Unity Profiler

The Unity Profiler explains managed/render-thread cost inside the player;
it cannot by itself prove what Android, the compositor, the scheduler or
memory pressure did to a frame. Pick the evidence by question, cheapest
first, and record package id, build hash/version, device, refresh rate,
thermal/battery state and route for every capture — a trace without that
header is not comparable to the next one.

| Question | Evidence | Reading rule |
|---|---|---|
| Are frames actually presenting evenly? | `gfxinfo` frame stats snapshot over the same route | Quick jank census only; it says frames missed, not why. Pair with a trace before fixing anything. |
| Why did this frame/stall happen? | Perfetto system trace over the exact route | Read main/render thread slices around the missed frame, scheduler gaps, binder/monitor contention and long startup sections. Claim frame-timeline detail only when those tracks are present in the capture. |
| Which native/IL2CPP code burns CPU? | Simpleperf CPU profile on the device build | Attribute to symbols of that exact build; unsymbolicated or wrong-build profiles are decoration. |
| Memory climbing / killed in background? | `meminfo` snapshots at fixed route points + heap/native allocation trace when growth is confirmed | Snapshot pairs at the same route point, before/after; a single snapshot proves size, never a leak. Distinguish LMK/OOM kill, ANR and crash — they have different fixes and different evidence. |
| Battery/heat over a session? | Trace power/wake-lock data where present + thermal state at capture start/end | Capture perturbs thermals: profiling runs never double as the FPS/thermal verdict run, and screen-recording (scrcpy) runs are separate again. |

Rules:

- One route, one variable: same save, route, enemy count and settings for
  before/after; compare p50/p95/max frame time and missed-frame count,
  never a single average FPS number.
- Symptom first, tool second: "jank in clearing", "slow cold start",
  "killed after backgrounding" each name their capture before recording;
  vague "profile the game" captures produce unanswerable traces.
- Emulator traces are method rehearsal only, never POCO evidence.
- Traces can contain package/device details: keep them local, share only
  derived numbers, never upload a raw trace to a public repo.
- Reject from source material: Compose/recomposition workflows (no Compose
  in a Unity player), backend/RPC profiling, aggregate telemetry as a
  substitute for device evidence, and any install/router machinery.

## 2. Property and fuzz testing for saves, parsers, state machines

Example tests check cases an agent imagined. Eclipsia's riskiest inputs are
the ones nobody imagines: an old/corrupt save, a malformed data file, a
combat/sanctuary/streaming state sequence in an order no ticket listed.
For those seams, state a rule that must hold for every generated input and
let a generator try to break it. This complements, never replaces, example
tests, mutation checks and device proof.

Where it applies first:

- **Save round-trip/migration:** any generated valid save survives
  write → read unchanged in meaning; older-schema saves migrate or are
  refused cleanly, newer-schema saves are never overwritten, corrupt bytes
  never crash and never partially apply (existing atomic-save rules).
- **Parsers/data:** Tiled/Ink-JSON/validated game data — generated
  near-valid and hostile inputs (truncated, oversized, wrong types,
  duplicate/unknown stable IDs, RTL/zero-width text) fail validation with
  a named error, never a crash, hang or silent default.
- **State machines:** combat cancel/cooldown, sanctuary rest/death,
  streaming residency — generated event sequences preserve invariants
  (resources never negative, ultimate never below 1 HP, one attack token
  in Ch.1, no cell resident after eviction, death never regresses story).

Method:

- Generators produce mostly-valid inputs with targeted corruption; pure
  random bytes mostly test the first length check and waste the run.
- Every failure shrinks to a minimal case, gets a fixed seed, and joins a
  retained regression corpus that runs in the normal test lane; open-ended
  fuzzing is time-boxed and scheduled, never an unbounded loop in a ticket.
- Deterministic seeds are recorded with the result; a failure that cannot
  be replayed from its seed is reported as unproven, not fixed.
- No new test package by default: first write properties with the existing
  self-test/EditMode harness and a seeded generator. FsCheck/CsCheck are
  candidates only through a tool-evaluation ticket proving Unity NUnit
  compatibility and IL2CPP safety — a package that only works in the
  Editor proves nothing about the player.
- Reject: smart-contract/EVM material, coverage-guided native fuzzers for
  managed C# seams, and any framework whose runner replaces the existing
  test lanes instead of joining them.

## 3. New-app routing (installed 2026-12-26, detail in tools/APPS.md)

- `inklecate`: compile-gate `.ink` → JSON before Unity import; compiler
  readiness is not permission to draft dialogue (still off until Neonyne).
- `gitleaks`: secret audit before every GitHub push, replacing ad-hoc grep;
  a clean scan is reported, findings are never printed with their values.
- `scrcpy`: POCO mirror/record for playtest evidence; recording runs are
  separate from FPS/thermal verdict runs (capture perturbs both).
- `spright`: QA/web/external atlas sheets only; Unity SpriteAtlas remains
  the in-engine route, pixel pages stay uncompressed at 48 PPU.
- `astcenc`: ASTC encode/QA for non-pixel textures only, unless a ticket
  proves otherwise on device.
- `jsfxr`: deterministic SFX synth from parameters/seed, cleaned in
  Audacity/ffmpeg; record seed+params so a sound is reproducible.
- `uv`/`uvx`: agent Python scripts on demand; nothing preinstalled into
  the game or repo by virtue of being runnable.
