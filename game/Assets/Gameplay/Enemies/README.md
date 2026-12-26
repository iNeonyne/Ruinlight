# Enemies — Framework V2 ticket C

Enemy AI roles, telegraphs and attack tokens. Source decisions:
`~/workspace/ruinlight-design/mechanics-plan/PROPOSAL.md` §5/§11, applied
2026-12-26 to `gdd-canon.md` §5.7 and handoff doc 03 (repair-energy
converter, neutral basic shards, level cap 50, free sanctuary respec,
time-only death penalty, ult Ch.8 — those live in docs/Core, not here).

| File | Owns |
|---|---|
| `EnemyRole.cs` | 10 roles = distinct answers, elite/rare modifiers, threat profiles, `EncounterComposer` (8–12 std / 14–18 peak pts, ≤6 live, ≤2 same-answer, ≤1 support-or-summoner) |
| `AttackTokens.cs` | Token pool 1 (Ch.1) / 2 / 3 (late), ≤3 telegraphs, 27-tick floor, big hits ≥39 ticks; token required before telegraph |
| `EnemyBrain.cs` | FSM Idle→Alert→Combat→Search→Return, leash 16u, sanctuary no-aggro, reset-to-home, interrupt points (no poise), role band/kite/circle steering intent, strike-once via Core `TelegraphInstance`/`Strike` |
| `EnemyEncounter.cs` | Atomic pack spawn validation, tick-all, strike callback, reset |
| `EnemySelfTests.cs` | Headless fixtures (`RunAll()` → failures; empty = pass), Core self-test pattern |

Boundaries: pure C# in `Eclipsia.Gameplay` (references Core only here),
no UnityEngine, no HUD/presentation, no damage pricing (encounter data
prices `TelegraphSpec.Damage`; brain passes placeholder 1.0), no boss
controller (bosses queue phases at decision boundaries separately),
collision/sorting remain movement code's job — brain emits `MoveIntent`.
Presentation reads `State`/`ActiveTelegraph.Progress` for pose+shape+
colour+sound cues; colour never carries the telegraph alone.

Reconciled at Framework V2 integration: Core now carries the applied
numbers (repair 25, resist ×0.65, threat 8–12 standard / 14–18 peak,
tokens 1/2/3) in `TelegraphRules`/`ElyraStats`; this folder references
those constants instead of forking them. One Ch.1 pack (threat 9) is
wired into `GreyboxBootstrap` with grey placeholder bodies.
