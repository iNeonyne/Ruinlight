# Eclipsia Chapter 1 — Level QC / playtest-path review (West)

Reviewer: level-design agent B (independent QC). Date: 2026-12-26.
Skills used: `level_design`, `eclipsia_game_dev`.
Scope reviewed (authored data + wiring, placeholder greybox only — no art,
no publish, no device playtest): `Assets/Data/Gate1ALevel.cs`,
`Assets/Data/WestMapLevel.cs` (128×128, 13 zones, 17 POIs, 313 props),
`Assets/Gameplay/Content/Chapter1Slice.cs`,
`Assets/Gameplay/Dialogue/AlbaInteraction.cs`,
`Assets/Gameplay/Enemies/*`, `Assets/Gameplay/Sanctuary/*`,
`Assets/Core/Streaming/StreamingConfig.cs`,
`Assets/Presentation/GreyboxBootstrap.cs` (spawn/sanctuary/enemy/boss wiring),
`Docs/WEST-MAP.md`, `Docs/ADDRESSABLES-PROOF.md`.

Method: ran the validators (below) plus an independent 1 u-grid BFS probe
(blocking props + HeightField band rule, resonance/remnant flag states)
for Alba reachability, respawn-point legs, and spawn-aggro geometry.
Static/BFS evidence only — nothing here is a runtime, visual, or POCO verdict.

## Validator results (2026-12-26)

| Validator | Result |
|---|---|
| `Tools/run_validators.py` (greybox, collision/sorting, camera, combat) | PASS 65/65 |
| `Tools/validate_west_map.py` | ALL PASS (spine, spokes, cadence, drop+return, vista sealed pre-boss/open post-boss, city gate unbypassable, seam residency) |
| `Tools/validate_dialogue.py` | PASS 14/14, 2 localisation-length warnings |
| `Tools/validate_difficulty_chapter1.py` | PASS 12/12 |
| `Tools/validate_west_placeholder.py` | ALL PASS |
| `Tools/validate_gate1a_geometry.py` | **FAIL, exit 1** — 2 failures, both "C# balance": `Assets/Core/Save/SaveSerializer.cs`, `Assets/ThirdParty/InkRuntime/SimpleJson.cs` (see QC-09). All geometry/route checks in it pass. |

## Verdict summary

**No soft-lock, no unreachable POI, no one-way trap found.** The flag-ordered
spine (crater → sanctuary/Dawnbrand → causeway → clearing), the clearing
north drop + return loop, the Aldenmere vista precinct sealing, and Alba's
first-meal reachability all hold under BFS in every flag state. The real
risks are playtest-feel, not topology: a teach zone that aggros on spawn
(QC-01), a whole West with exactly one enemy pack (QC-02), and a respawn
regression trap at the Banner Road shrine (QC-03). Fix those three before
any uncoached playtest; the rest is polish/evidence debt.

## Findings

### QC-01 — HIGH — Teach crater aggros on spawn; first fight is a 5-pack
Spawn is (-3,-3). The only authored pack (`GreyboxBootstrap.BuildEnemyPack`)
homes in the crater teach zone (intensity 0.15): FrontLine (4.5,-2) is
7.57 u from spawn with aggro range 8 and clear tall-prop LOS; Rusher
(5.5,0.5) is 9.19 u with aggro 10, also clear LOS. Both aggro before the
player has taken a step or learned move/dash/attack; Shield (4,-4.5,
7.16 u, aggro 8) joins as soon as its LOS past `crater_column_b` clears.
Threat 9 / 5 live enemies with 1 attack token is a *standard* pack placed
where level_design wants introduce-safe → develop-low-stakes. Death before
the first sanctuary respawns at crater spawn with the pack reset
(`Respawn()` → fallback spawn + `_encounter.ResetAll()`), so a new player
can loop the hardest version of the first fight with no breather.
Fix: split the teach — 1 Swarm (Light telegraph) east of `crater_heart`
with aggro range that cannot reach spawn (home ≥ aggro+2 u from spawn or
LOS-blocked), then FrontLine/Rusher in `approach` (intensity 0.35, currently
empty), Shield+Swarm as the pre-sanctuary combine. Add a validator check:
no enemy home within its aggro range + LOS of spawn or any respawn point.

### QC-02 — HIGH — West is combat-empty outside the crater; intensity labels lie
`TrySpawnPack` has exactly one production call site (the crater pack).
Zones labelled combat at 0.30–0.75 (`approach` 0.35, `banner_road` 0.30,
`graves` 0.45, `aldenmere_approach` 0.55, `corruption_front` 0.75,
`west_wilds` 0.40) contain no enemies, hazards with rules (pools are
non-blocking visual only), or beats. POI cadence passes geometrically
(validator: longest nearest-POI leg ~9 s, dead-time p90 ~8 s, max ~13 s),
but 6 of 17 POIs are `road` signposts — micro-pulls, which per
level_design do not reset the ~30 s beat clock. Real content legs:
sanctuary→Briarford ~13 s, Briarford→Millow ~19 s, crater→Millow ~14 s,
all empty walking. This also flattens the sawtooth: after the boss (0.90)
the Alba leg is ~19 s of nothing (clearing→Alba, probe).
Fix: encounter cards per combat zone (≤6 live, ≤3 telegraphs, role =
distinct answer) or relabel zones honestly as traversal/quiet and cut
space. Minimum viable: approach pack (QC-01), one banner-road ambush
pocket off the spine, graves/corruption optional pockets guarding the
secrets so the curiosity contract pays in risk+reward. Re-run dead-time
with road POIs excluded from "beat" status.

### QC-03 — MEDIUM — Banner Road shrine is a respawn regression trap
Resting at `sanctuary_banner_road` (respawn 38.15,-6.2) silently moves the
death point away from the boss: boss retry becomes ~13.7 s
(banner→clearing, probe) vs ~6.2 s from the first sanctuary, and the
return passes the banner-road spine with no shortcut. A player who
explores to Briarford/Alba early (explicitly allowed), rests, then dies
to the remnant pays double runback with no in-world signal that resting
moved their respawn. Not a soft-lock — banner→sanctuary ~7.9 s, all
reachable — but a classic "punished for exploring" loop.
Fix (pick one, cheapest first): (a) objective/HUD hint on first banner
rest naming it the new return point; (b) gated shortcut banner-road →
sanctuary terrace (the east stairs exist; the cost is the road leg);
(c) don't move respawn on banner rest until `remnant_broken`. Also add
the same check for any future sanctuary: respawn leg to current objective
must not exceed the previous sanctuary's by >~5 s without a shortcut.

### QC-04 — MEDIUM — Boss arena: exit is open pre-kill, entry aggros instantly
Clearing (16×12, band 2, boss at (0,30), slam r3.4, sweep reach 3.6/130°,
≤3 telegraphs, phase pools r1.8) is generously sized vs telegraphs —
validator combat checks pass (70% safe floor vs largest telegraph).
Two path issues: (1) the north drop gap (-2..2 at y=34) is physically
open before the kill, so a player can leave mid-fight north, find the
vista checkpoint sealed, and must loop ~13 s back via Veywatch/banner
road while the boss full-resets (`BossRemnant` arena-exit reset). Legal
escape valve, but it reads as progression and costs a full reset with no
telegraphing that the drop is one-way. (2) Stair entry top ~(1,22) is
8.06 u from the boss, inside `AggroRange` 10 — the fight engages the
moment the player crests the stairs (intro dialogue pause aside), with
the 2.4 u stair mouth as the only south escape lane.
Fix: signpost/banner the north gap as a drop before commitment (already
banners+signpost outside; add the read from inside), or seal it until
`remnant_broken` if the drop is meant as post-boss payoff only — decide
explicitly. Move boss home north or shrink first-engage aggro so entry
gives a 1–2 s read of the arena; keep `_wasEngaged` corner rule.

### QC-05 — MEDIUM — Streaming seams: residency proven, hitch unproven
Geometry side is sound: 32 u cells, load ring 1 (3×3, Chebyshev incl.
diagonals), unload ring 2 hysteresis, min residency 5 s, predict 2 s,
overlap margin 14.5 ≥ camera half-width ~13 + lookahead 1.2; validator
proves every prop/terrace/stair owner cell is inside the load ring of
every cell it intersects (26 props cross a seam, incl. long fences and
region-edge segments authored per-cell for exactly this). Collision is
global, so a late cell can never remove floor. The gap is activation
cost: Addressables proof covers only the 2×2 spine subset; the other 12
cells use the fallback loader that builds ~1024 ground tiles
synchronously per cell (`Docs/ADDRESSABLES-PROOF.md` known risk,
`CellBuildScheduler` not yet wired), and no POCO residency/frame trace
exists. Seam crossings on the Alba leg (clearing→Briarford crosses
multiple borders at run+dash) are the worst case.
Fix: wire `CellBuildScheduler` into `WestCellLoader` or generate all 16
cell scenes; then POCO seam sweep (walk/dash/diagonal/border-stand on
every border, residency trace, frame p95/max) before calling streaming
seamless. Until then, do not claim invisible streaming.

### QC-06 — LOW — Alba first-meal: reachable and correctly gated (verified, keep)
`marker_alba` (44.75,-27.25) inside Briarford's fences; north gate gap
x40–44 and west gap y-40..-36 are both 4 u. Probe: spawn→Alba ~14.2 s
pre-boss (visit allowed, fires nothing — naming+remnant gate in
`AlbaInteraction`, with world-state proofs so quitting mid-naming/outro
cannot soft-lock the meal), clearing→Alba ~19.0 s post-boss, banner
shrine→Alba ~5.4 s. Interact radius 1.4 u around a non-blocking marker
in open plaza — no furniture trap. Only nit: early-visit silence (no
placeholder lines by design) may read as a broken NPC in playtest; watch
for it in the uncoached probe rather than adding lines.

### QC-07 — LOW — Zone-rect overlaps make `ZoneAt` order load-bearing
`LevelDef.ZoneAt` is first-match. `banner_road` (x22–52, y-20–24) is
authored before `veywatch` (x34–56, y20–42), so Veywatch's south strip
(y20–24, incl. its gate approach) reports `banner_road`; `crater`
similarly shadows `approach` in x2–8/y-4–6, delaying the LeftCrater
objective event until the player is fully out. Harmless today (no
trigger keys off those strips; Alba/boss/sanctuary zones are clean),
but any future zone-keyed trigger in an overlap will silently misfire.
Fix: shrink `banner_road` rect to the road corridor, or make `ZoneAt`
smallest-area-wins, and add an overlap report to `validate_west_map.py`.

### QC-08 — LOW — Map density vs open-world feel (known open decision, restated)
128 u crossing ≈24.6 s at run; every named-place leg is 6–19 s. That is
dense-settlement pacing, not the seamless-region feel in the direction,
and corner cells (NW/NE/SE wilds) are walkable-but-empty (dead-time max
~13 s to nearest POI is all boundary wilds). Already logged as open
decision 1 in `Docs/WEST-MAP.md`; QC agrees it must be decided before
production art, because stretching coordinates invalidates every leg
budget above. If 128 stays, declare the West a dense chapter region and
fill corners with authored beats or natural boundary (coast/cliff/
corruption), not more signposts.

### QC-09 — LOW — Validator suite has a red file and a coverage hole
`validate_gate1a_geometry.py` exits 1 on C# brace-balance for
`SaveSerializer.cs` and third-party `SimpleJson.cs` (almost certainly
braces inside strings/comments — geometry checks all pass), and
`run_validators.py` runs only 4 of the 9 validators (west map, dialogue,
difficulty, placeholder, gate1a geometry excluded). A permanently red
validator trains agents to ignore it.
Fix: make the balance check string/comment-aware or allowlist those two
files with a reason; add the other validators to `run_validators.py` so
one command is the gate.

## Checked and clean (no action)

- **Soft-locks / flag order:** resonance gate is the only crater→clearing
  entry (SW breach, banner road, north drop give no alternate entry —
  validator BFS, gate closed); Dawnbrand grant (sanctuary zone) is not
  behind its own gate; `remnant_broken` granted on boss defeat only,
  never zone entry; vista precinct sealed pre-boss from every approach
  (Veywatch + corruption roads included), open post-boss; locked city
  gate line pylon-to-wall, unbypassable pre- and post-boss.
- **One-way drops:** clearing north drop (band 2→0) cannot be re-ascended;
  landing returns to sanctuary in ~13 s via Veywatch/banner road;
  clearing→sanctuary back via causeway ~6 s. Sanctuary east stairs
  (band 1↔0, 4 u wide, side walls) are two-way. Crater SW breach is a
  corner gap flanked by rubble/banners, two-way. No landing is a trap.
- **POI reachability:** all 17 POIs walkable-cell + reachable post-boss;
  pre-boss everything except the vista is reachable (intended). Secrets
  (graves, corruption front) reachable pre-boss — optional, breadcrumbed
  by signposts/crystal glint.
- **Sanctuary respawn loops:** first sanctuary respawn (16,11) and banner
  respawn (38.15,-6.2, outside shrine footprint, west touch within 3 u
  rest radius) are walkable with clear exits; death never regresses the
  Chapter 1 chain; unknown/legacy `LastSanctuaryId` falls back to spawn,
  never stuck; sanctuary no-aggro + pack/boss reset on respawn prevents
  respawn camping. (Regression distance is QC-03, not a loop.)
- **Boss arena entry/exit:** entry only via causeway stairs behind the
  resonance gate; exits south (causeway) and north (drop) both exist —
  two escape routes, no arena lock-in. Telegraph space ample (QC-04 is
  about engage timing/exit read, not size).
- **Dead time (geometric):** p90 ~8 s / max ~13 s to nearest POI vs
  ≤45 s p90 target — passes; content dead time is QC-02.
- **Enemy telegraph space:** crater pack telegraphs are token-capped
  (1 token Ch.1) and windups pass fairness validators; the problem is
  placement/aggro (QC-01), not telegraph geometry. Leash 16 u +
  sanctuary no-aggro means the pack cannot follow into the sanctuary.

## Recommended order

1. QC-01 teach-pack split + spawn/respawn aggro validator check.
2. QC-02 encounter cards for approach/banner/graves/corruption (or honest
   relabel + space cut); dead-time re-run excluding road POIs.
3. QC-03 respawn-regression fix (hint or shortcut) before playtest.
4. QC-04 decide north-drop intent; boss first-engage read time.
5. QC-09 validator suite green + single-command gate.
6. QC-05 POCO seam sweep when device evidence is authorised; QC-07/QC-08
   with the next map pass. Then one uncoached playtest probe (hesitation/
   wrong-turn/death log) — static BFS cannot substitute for it.


## Resolution (level agent A, 2026-12-26 — greybox/data only)

- **QC-01 fixed:** spine pack re-homed (`WestEncounterPlacement.cs`):
  Swarm crater east (9.5u from spawn, aggro 7), Swarm + 2 FrontLine in
  approach, Shield at stairs foot. Validator + EnemySelfTests prove no
  home within aggro+1.5u of spawn/banner respawn.
- **QC-02 fixed (placement):** banner-road ambush (on the shrine
  shortcut desire line), graves secret guard, corruption-front guard
  (Caster/Shield/Swarm), Aldenmere-approach guard (Bruiser pocket).
  All standard threat 8–9, ≤5 live, pack separation > combined aggro
  (one token pool engages). Causeway stays empty by design (build
  beat); west_wilds relabelled 0.25 connective traversal. Dead-time
  re-run excluding road POIs: p90 ~8 s, max ~15 s.
- **QC-03 fixed (option c):** banner-shrine rest before
  `remnant_broken` heals/discovers but holds respawn at the first
  sanctuary (`SanctuaryService.Rest(moveRespawn:)`, Bootstrap wiring,
  SanctuarySelfTests). Shortcut desire line also bannered + road-ribbon.
- **QC-04 fixed:** boss home (0,30.5), first-engage aggro 10→7.5u
  (stair crest 8.6u out — arena read before engage; engaged-corner
  rule unchanged), north drop signposted from inside, south return
  banner pair + signpost. Drop stays physically open (escape valve,
  full reset) but now reads as one-way before commitment.
- **QC-07 fixed:** approach/veywatch rects shrunk to rim/fence lines,
  `ZoneAt` smallest-area-wins, validator overlap check.
- Not addressed here: QC-05 (streaming/POCO), QC-08 (map size
  decision), QC-09 (validator suite). Evidence: validate_west_map.py
  ALL PASS, run_self_tests.sh 20/20, placeholder/dialogue/difficulty
  validators PASS. Static/BFS only — uncoached playtest still owed.
