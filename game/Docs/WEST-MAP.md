# West region map — Burgess master list (greybox placeholder)

Status: **planning/greybox only. Everything in this document is placeholder,
not production art, not a Unity screenshot, not playtested, not published.**
No dialogue is drafted here. Canon anchors are from the ticket-C brief and
`gdd-canon.md` §7.3.1 / story-world reference; layout numbers are working
proposals, never canon.

**Authored-data state (integrator, 2026-12-26):** `Assets/Data/WestMapLevel.cs`
**has landed** — 128x128 bounds, 13 zones, 17 POIs, 323 props, validated by
`Tools/validate_west_map.py` (ALL PASS: Ch.1 spine + sanctuary spokes with
travel budgets, POI cadence/dead-time coverage, one-way drop + return loop,
resonance gate closed = clearing unreachable, Aldenmere vista precinct
sealed pre-boss behind the remnant_broken checkpoint gate and open
post-boss with the locked city gate never bypassable, streaming-seam
residency for every prop/terrace/stair) and wired into GreyboxBootstrap
with 16 streaming cells
(CellPartition + WestCellLoader, residency-driven activation; Addressables
memory streaming still later). Preview re-rendered in AUTHORED mode.
Authored POI IDs are bare (`briarford`, `sanctuary_banner_road`, ...) not
`west_*`; tables below remain the planning master list — where a table
coordinate/ID differs from WestMapLevel.cs, the code wins. Sanctuaries
authored: 2/3 (first + Banner Road Shrine, both rest-wired); settlements
3 authored + Aldenmere approach = cap. Final map size still open (128u
crossing ~25s at run — dense; decide before production art).

**Placeholder props/tiles pass (2026-12-26):** every authored prop kind now
renders a PLACEHOLDER sprite by zone/kind (`Assets/Data/PlaceholderVisualMap.cs`,
pure + `PlaceholderVisualSelfTests`; builder `GreyboxLevelBuilder` +
`PlaceholderArt` west sheet). Houses differ Briarford/Millow/Veywatch,
trees are dead in graves/corruption, corruption crystals are purple
(white stays Elyra's), walls/fences repeat segment sprites along their
footprints, stalls/signposts/gates/markers have sprites, and ground tiles
are chosen by authored zone (field/plaza/road/graves/corruption/marble…)
instead of the old hard-coded Gate 1A rects. Depth rules unchanged: cliff
faces, cast + contact shadows, foot-Y sorting, foot-box collision.
New placeholder set: `Assets/Presentation/Placeholder/Environment/`
(`generate_west_placeholder.py`, `west_placeholder.json`, sheet
`Resources/Placeholder/west_placeholder_sheet.png`); proof
`Tools/validate_west_placeholder.py`. Contact sheet (PIL replica, NOT a
Unity screenshot): `~/workspace/your_files/west-placeholder/`.
Still placeholder only — no production art, no POCO verdict.

**Level polish + QC pass (2026-12-26, agent A; `Docs/CH1-LEVEL-QC.md`
QC-01..04/07):** encounter placement authored in
`Assets/Gameplay/Enemies/WestEncounterPlacement.cs` — teach-safe spine
pack (Swarm crater → Swarm/FrontLine approach → Shield stairs foot; no
home aggros spawn), banner-road ambush on the shrine shortcut desire
line, graves/corruption secret guards, Aldenmere-approach Bruiser
pocket; every pack standard threat 8–9, packs separated beyond combined
aggro so one attack-token pool engages at a time, validator + self-test
proved. Roads now read as a tile ribbon on authored centrelines
(`PlaceholderVisualMap.RoadSegments`, banner pairs flank it) instead of
zone-rect checker / invisible wilds lines; spine banner cadence filled
(y=-4 pair), shortcut pair added. Zone rects no longer overlap
(approach starts at crater rim x=8, veywatch at south fence y=24;
`ZoneAt` smallest-area-wins, aligned with tile zone). Banner-shrine
rest before `remnant_broken` heals/discovers but holds respawn at the
first sanctuary (no silent runback regression). Boss home (0,30.5) +
first-engage aggro 7.5u gives a stair-crest arena read; north drop and
south return are signposted from inside the arena. Meaningful-POI
cadence (road micro-pulls excluded): longest nearest leg ~10 s,
dead-time p90 ~8 s / max ~15 s — inside the ~30 s / p90 ≤45 s targets;
the map is dense, not dead (final size still open decision 1).

## Conventions

- World units (u); hero run speed **5.2 u/s** (`ElyraMetrics.RunSpeed`),
  walk 3.2 u/s, dash 3.6 u. Travel estimates use run speed and a ×1.2
  route factor over straight-line distance (paths bend around footprints);
  they are estimates for density judgement, not measured traversal.
- Streaming cell grid: **32 u cells**, 4×4 over the 128×128 bounds.
  Cell `C<col>,<row>`, col = ⌊(x+64)/32⌋ (0 west → 3 east),
  row = ⌊(y+64)/32⌋ (0 south → 3 north). One cell crossing at run ≈ 6.2 s.
- Intensity 0–1 is the pacing sawtooth value (teach/rest low, climax high),
  same scale as Gate 1A zone data.
- Stable IDs are `west_*` for POIs/locations, bare zone IDs matching the
  authoring files. Renaming an ID after saves/deltas exist is a migration,
  not an edit — freeze IDs at authoring.
- Signal colours (one meaning per hue, level_design registry): gold =
  sanctuary/safe, purple = corruption/danger (never Elyra's white crystals),
  navy/red-cross banners = church/route guidance, green = settlement/safe
  ground in the preview only. Colour never carries meaning alone — shape,
  label and silhouette back it up.

## Canon anchors (confirmed, not invented here)

- **Aldenmere** — ruined post-exodus capital, no king; scavengers/church
  villages in outer districts, remnants/corruption inside. Not a functioning
  hub in Chapter 1. **Gate-Widow of Aldenmere is the Chapter 2 boss**;
  Chapter 1 scope is the approach only.
- **Briarford** — Sister Alba's village; Elyra's first meal; Nia's home.
- **Millow** — farming village feeding Briarford; Tomas Reed trades here
  (demoted to one-scene local trade function, §24.10 — name/lore retained).
- **Veywatch Post** — church scout waystation, Captain Vey; linked to the
  later hunt, not evil — orders and doubt.
- **Western Awakening Battlefield** — first sanctuary (Dawnbrand resonance)
  and the corrupted battlefield remnant boss (Chapter 1).
- West biome/palette: coast/plains/marble ruins, warm cracked stone, white
  marble, gold sanctuary light, navy banners with red cross, reclaiming
  green, purple corruption pools distinct from Elyra's white crystals.
  Species concentrations never exclusive.

## Subregion table

| Subregion (zone ID) | Rect x,y,w,h (u) | Cells | Density class | Intensity | Natural boundary / edge | Status |
|---|---|---|---|---|---|---|
| Awakening crater (`crater`) | −8,−8,16,14 † | C1–2,1 | battlefield, teach | 0.15 | crater rim walls, NE gap exit | greybox placeholder (authored) |
| Battlefield approach (`approach`) | 8,−4,8,11 † | C2,1 | battlefield | 0.35 | rubble/columns funnel east→north | greybox placeholder (authored) |
| First sanctuary terrace (`sanctuary`) | 10,8,12,10 † | C2,2 | rest | 0.10 | terrace band 1, retaining walls | greybox placeholder (authored) |
| Causeway (`causeway`) | 0,14,10,4 † | C2,2 | battlefield corridor | 0.50 | resonance gate at east mouth | greybox placeholder (authored) |
| Remnant clearing (`clearing`) | −8,22,16,12 † | C1–2,2 | arena, climax | 0.90 | terrace band 2, retaining walls | greybox placeholder (authored) |
| Banner Road (`banner_road`) | 14,−26,12,34 ‡ | C2,1 | route corridor | 0.30 | banner line, ford crossing | greybox placeholder (schematic) |
| Briarford (`briarford`) | 24,−42,24,22 ‡ | C2–3,0–1 | settlement, dense | 0.05 | river/ford, orchard edge | greybox placeholder (schematic) |
| Millow (`millow`) | −12,−56,26,20 ‡ | C1–2,0 | settlement, dense | 0.10 | fields, mill race | greybox placeholder (schematic) |
| Veywatch Post (`veywatch`) | 34,24,22,18 | C3,1–2 | settlement/outpost | 0.20 | palisade, watch hill | greybox placeholder (schematic) |
| Aldenmere approach (`aldenmere_approach`) | −18,36,34,24 ‡ | C1–2,3 | ruin approach | 0.65 | marble gate, corruption pools | greybox placeholder (schematic) |
| Graves (`graves`) | −46,20,26,22 ‡ | C0–1,2 | quiet memorial | 0.35 | grave terraces, dead trees | greybox placeholder (schematic) |
| Corruption front (`corruption_front`) | −64,−22,22,46 ‡ | C0,1–2 | danger edge | 0.75 | purple pool front (diegetic wall) | greybox placeholder (schematic) |
| West wilds (`west_wilds`) | −64,−64,128,128 (fallback) | all | wilds, sparse | 0.25 | coast/plains edge (TBD) | greybox placeholder (schematic) |

† Real authored rect from `Gate1ALevel.cs`. ‡ Schematic rect from the
preview script, pending `WestMapLevel.cs` authoring; integrator reconciles
and updates this table + re-renders the preview in the same change.

## Location master list

| Stable ID | Name | Cell (32 u) | Type | Footprint zone | Difficulty / intensity | Story link | Orienting landmark | Status |
|---|---|---|---|---|---|---|---|---|
| `west_spawn_crater` | Awakening crater (spawn −3,−3 †) | C1,1 | spawn / teach | `crater` | teach 0.15 | Ch.1 opening; Elyra wakes | crater heart crystal, banner pair | greybox placeholder |
| `west_sanctuary_01` | First sanctuary (shrine 17,14 †) | C2,2 | sanctuary 1/3 | `sanctuary` | rest 0.10 | Dawnbrand resonance unlock | golden shrine (region landmark) | greybox placeholder |
| `west_remnant_boss` | Corrupted battlefield remnant | C2,2 | boss arena | `clearing` | climax 0.90 | Ch.1 boss | four clearing pillars | greybox placeholder |
| `west_banner_road_mid` | Banner Road milestone | C2,1 | route landmark | `banner_road` | route 0.30 | road to Briarford/Veywatch | navy banner line | greybox placeholder |
| `west_sanctuary_02` | Roadside sanctuary (planned) | C2,1 | sanctuary 2/3 | `banner_road` | rest 0.10 | village-loop breather (proposal) | small gold shrine | greybox placeholder |
| `west_briarford` | Briarford | C3,1 | settlement | `briarford` | safe 0.05 | Sister Alba, first meal, Nia's home | ford + orchard, village shrine | greybox placeholder |
| `west_millow` | Millow | C2,0 | settlement | `millow` | safe 0.10 | Tomas Reed local trade; herb run origin | mill wheel / grain silos | greybox placeholder |
| `west_veywatch` | Veywatch Post | C3,2 | settlement / outpost | `veywatch` | guarded 0.20 | Captain Vey, church scouts | watch tower | greybox placeholder |
| `west_graves_memorial` | Graves memorial | C0,2 | quiet POI | `graves` | quiet 0.35 | battlefield dead; later grave beats nearby (Ch.9 return is Briarford) | memorial terrace | greybox placeholder |
| `west_corruption_front` | Corruption front | C0,1 | danger edge | `corruption_front` | danger 0.75 | corruption pressure on the West | purple pool line | greybox placeholder |
| `west_wilds_ruin` | Wilds ruin (optional) | C0,0 | secret / optional | `west_wilds` | optional 0.30 | environmental beat only, no quest UI | broken marble arch | greybox placeholder |
| `west_sanctuary_03` | Aldenmere-approach sanctuary (planned) | C2,3 | sanctuary 3/3 | `aldenmere_approach` | rest 0.10 | pre-Gate-Widow breather, Ch.2 (proposal) | gold shrine vs marble ruin | greybox placeholder |
| `west_gate_widow_arena` | Gate-Widow arena | C2,3 | boss arena | `aldenmere_approach` | boss, Ch.2 | Gate-Widow of Aldenmere (Ch.2 boss) | Aldenmere gate | greybox placeholder |
| `west_aldenmere_gate` | Aldenmere gate | C2,3 | gate / transition | `aldenmere_approach` | gated | Ch.2 entry; approach only in Ch.1 | marble gate + banners | greybox placeholder |

Aldenmere city interior is **not** a location row yet: it is beyond the gate,
Chapter 2 scope, and gets its own master-list rows when authored. Counting
it now would silently spend settlement/asset budget (see ledger).

## Routes

Story spine is fixed; the layout hides linearity with forks that rejoin,
visible lures and diegetic barriers (level_design), never invisible walls.

| Route | Path (zones) | Gate / barrier | Est. travel at run 5.2 u/s |
|---|---|---|---|
| Ch.1 spine | `crater` → `approach` → `sanctuary` → `causeway` → `clearing` (remnant boss) | resonance gate (`gate_resonance`) blocks causeway until Dawnbrand resonance; seen blocked before it opens | spawn→sanctuary ≈6 s; sanctuary→boss ≈6 s (route est.) |
| Sanctuary → village | `sanctuary` → `banner_road` (sanctuary 02) → `briarford` | none; banner line + ford are the lure | ≈11 s |
| Village loop | `briarford` → `millow` | none; fields/road | ≈8 s |
| Village → outpost | `briarford` → `veywatch` | palisade gate, open in Ch.1 (proposal) | ≈9 s |
| Boss → Briarford/Alba | `clearing` → causeway (south banner pair) → `sanctuary` breather → east stairs → banner spine south (shrine) → `briarford` north gate → Alba marker | none post-boss; north drop is the optional Aldenmere vista lure, signposted as one-way from inside | clearing→Alba ≈19 s BFS probe; banner rest holds respawn at first sanctuary until `remnant_broken` |
| Shrine shortcut | `sanctuary_banner_road` → diagonal desire line (banner pair, road ribbon) → sanctuary east stairs | guarded by banner-road ambush pocket (risk route vs spine) | ≈6 s vs ≈8 s spine leg |
| Boss → Aldenmere | `clearing` → one-way drop → `aldenmere_approach` road → vista precinct checkpoint → locked city gate | approach road explorable pre-boss; vista precinct sealed until `remnant_broken` (checkpoint gate, BFS-proved — Veywatch/corruption roads no longer bypass the boss to the vista); city gate closed in Ch.1, gate line pylon-to-wall so it cannot be walked around; opens Ch.2 | boss→vista ≈8 s BFS; drop landing→sanctuary return loop ≈13 s BFS |
| Optional west loop | `clearing` → `graves` → `corruption_front` edge; `millow` → `west_wilds` ruin | corruption front is the barrier (lethal-readable, not invisible) | sanctuary→graves ≈13 s; Millow→wilds ruin ≈10 s |

Attractor check (to verify in greybox, not yet done): from each POI arrival,
one next pull must be visible — shrine gold from crater exit, banner line
from sanctuary, watch tower from Briarford, Aldenmere gate from clearing,
pool-line glow from graves. Any arrival with no onward pull is a dead node;
fix the sightline, not the HUD. Map markers discovered-only (icon-vomit test).

## POI density / travel-time estimates

- Whole-map straight crossing: 128 u / 5.2 = **24.6 s**; diagonal ≈34.8 s.
  One 32 u cell ≈ **6.2 s**. Settlement-to-settlement route estimates:
  Briarford↔Millow ≈8 s, Briarford↔Veywatch ≈9 s, Millow↔Veywatch ≈16 s,
  Briarford↔Aldenmere gate ≈21 s.
- Against the level_design rule of a POI/landmark/beat roughly every ~30 s
  of travel, this map is **dense, arguably too small**: no leg between named
  places exceeds ~21 s, and the Ch.1 spine legs are ~6 s. Density is
  declared per subregion (settlement dense, wilds sparse, battlefield
  between), so short village legs are acceptable **if** the spaces between
  carry encounters/beats rather than empty walking — but the open-world feel
  Neonyne asked for (seamless regions, not felt chunks) is not proven by a
  25-second-wide region. This is the top open decision below; do not
  silently stretch coordinates in a later ticket without re-running density,
  streaming-cell and camera-clamp checks.
- Meaningful POIs (17 minus 6 road micro-pulls = 11): longest
  nearest-POI leg ~10 s (Millow), dead-time p90 ~8 s, max ~15 s
  (validator, road excluded) — cadence target met with margin; content
  cadence now backed by encounter pockets in every combat zone
  ≥0.30 except the causeway build beat.
- 14 POIs over 16 cells ≈ 0.9 POI/cell, clustered centre-east; cells
  C3,3 / C1,3 / C0,3 (north) and C3,0 (south-east) are empty in the
  schematic — either intentional boundary/wilds or dead zones to fill/cut
  at authoring. Scatter-plot review (preview image) shows no checklist
  cluster; the risk is emptiness at the north edge, not over-density.

## Scope ledger vs caps

Caps (eclipsia_game_dev scope budget): ≤4 named settlements/region,
3 sanctuaries/region, 10 side quests total (2/region).

| Category | Cap | Planned (this list) | Used (authored) | Remaining | Note |
|---|---|---|---|---|---|
| West settlements | ≤4 / region | 4 (Aldenmere, Briarford, Millow, Veywatch) | 0 authored as settlements (Gate 1A battlefield only) | **0** | Full. Any new named West settlement needs a cut/merge or explicit budget decision. Aldenmere counts even though ruined/not a Ch.1 hub. |
| West sanctuaries | 3 / region | 3 (battlefield, roadside, Aldenmere-approach) | 1 (`west_sanctuary_01`, Gate 1A) | 0 planned; 2 unauthored | Sanctuaries 02/03 are proposals in this list, not canon; see open decision. Ch.1 new-sanctuary cap is 1, so 02/03 must unlock in later chapters or merge. |
| Side quests | 10 total, 2 West | 2 West (`sq_west_names_tomas_sold`, `sq_west_veywatch_register` per canon §24.10 list) | 0 | 8 total / 0 West | No new West side quest without cutting one; environmental micro-beats (wilds ruin, graves) get no quest UI/rewards. |
| West bosses | ≤1 main/chapter + 1 optional/region | Ch.1 remnant, Ch.2 Gate-Widow | remnant placeholder only | optional West boss unassigned | Do not assign the optional slot in a map ticket. |
| Regions | 5, no 6th | West = 1 of 5 | — | 4 | This list covers West only. |

Forecast warning: settlements and West side quests are at 100% of cap —
freeze new starts in those categories for the West until a cut plan exists.

## Placeholder vs production

**Everything is placeholder.** Authored Gate 1A geometry is greybox
primitives with placeholder visuals; the eight new zones and all West POIs
are schematic rects/points pending `WestMapLevel.cs`; the preview PNG is a
PIL planning diagram. Nothing here is production art, a Unity screenshot, a
POCO/device result, or publishable. Production requires, per gate: proven
greybox layout → identity/palette-approved art batches → in-game screenshot
at phone size → POCO FPS/thermal verdict (1A-Production). Placeholder
inventory must reach zero before any production claim.

## Open decisions

1. **Final map size** — is 128×128 u (≈25 s crossing) the West, or a
   greybox subset of a larger region? If larger: re-derive cell size from
   measured POCO load latency, re-run density/attractor audits, keep stable
   IDs. Coordinator/Neonyne decision; blocks production art batching.
2. **Sanctuary count/placement** — confirm 3 (battlefield + roadside +
   Aldenmere-approach) vs fewer; which chapters unlock 02/03 under the
   ≤2-new-per-chapter (Ch.1: 1) cap; is 03 corrupted/optional?
3. **Aldenmere gate wiring** — vista precinct checkpoint
   (`gate_aldenmere_checkpoint`) is authored and BFS-proved sealed
   pre-boss / open on `remnant_broken`; wired 2026-12-26: boss defeat
   grants `remnant_broken` (never zone entry) and disables the
   checkpoint movement + sight blockers. Still open: what flag
   opens the city gate in Ch.2, how it reads in Ch.1, and whether the
   Gate-Widow arena is before or beyond it.
4. **Addressables streaming loader (later)** — persistent base scene +
   additive 32 u cell scenes, overlap seams ≥ camera half-view + lookahead,
   predictive load ~2 s at run/dash, unload hysteresis, delta persistence by
   stable ID. Greybox streaming proof before art; no loader work in this
   ticket. Cell size is provisional until POCO residency is measured.
5. **North-edge dead zones** (C0–1,3, C3,3) and coast placement — boundary,
   wilds, or cut from bounds? Natural boundaries (cliff/water/corruption)
   preferred over artificial walls.
6. **Veywatch access in Ch.1** — open outpost vs guarded/foreshadow-only,
   given Captain Vey's Ch.3 hunt role.

## Directory (one paragraph per location)

- **`crater` — Awakening crater.** Purpose: teach movement/dash in a sealed
  bowl with one NE exit; intended experience is waking, orienting by the
  crater heart and banner pair, and seeing the shrine framed on exit.
  Known issues: authored greybox only, placeholder visuals. To-do: uncoached
  teach probe; confirm exit sightline to shrine at phone size.
- **`approach` — Battlefield approach.** Purpose: first low-stakes combat
  corridor funnelling east then north to the sanctuary stairs. Intended:
  readable open-plains combat, rubble/column cover rhythm. Issues: encounter
  composition not yet priced against telegraph budget. To-do: encounter card
  (≤6 live enemies, ≤3 telegraphs), flank-lane check.
- **`sanctuary` — First sanctuary terrace.** Purpose: breather, save/death
  loop anchor, Dawnbrand resonance. Intended: gold shrine as the region
  landmark, calm after teach/combat, gate seen blocked beyond. Issues:
  Nia/Maren are marker placeholders; no dialogue (by rule). To-do: sanctuary
  service wiring proof, respawn hard-cut camera check.
- **`causeway` — Causeway.** Purpose: resonance-gated build beat between
  rest and climax. Intended: narrow band-1 corridor, intensity 0.50.
  Issues: single-lane soft-lock risk if gate flag ordering breaks. To-do:
  graph validator flag-order test stays green; one-way return check.
- **`clearing` — Remnant clearing.** Purpose: Chapter 1 climax arena for the
  corrupted battlefield remnant. Intended: band-2 terrace, four pillars,
  corruption pools as readable hazard language. Issues: boss is a placeholder
  block; arena reach/escape lanes unproven. To-do: boss answer-sentence,
  reach-sized arena + two escape routes, replay matrix.
- **`banner_road` — Banner Road.** Purpose: route corridor linking
  sanctuary, Briarford and Veywatch; home of planned sanctuary 02.
  Intended: banner-line guidance without waypoint arrows, ford crossing as
  a micro-choice fork. Issues: schematic rect only; ford/river not authored.
  To-do: author in WestMapLevel, attractor audit at each milestone.
- **`briarford` — Briarford.** Purpose: home village; Sister Alba, first
  meal, Nia's ordinary life. Intended: warm/safe wonder-gradient anchor,
  dense settlement POIs, grief-and-home theme. Issues: no layout authored;
  first-meal staging is story scope, not this ticket. To-do: settlement
  greybox (dense class), shrine/ford/orchard landmark triangle.
- **`millow` — Millow.** Purpose: farming village feeding Briarford; Tomas
  Reed local trade; herb-run origin. Intended: working-village contrast to
  Briarford's shrine calm. Issues: Tomas is one-scene local (§24.10), no
  recurring-merchant systems. To-do: fields/mill greybox, trade function
  scope check against side-quest cap.
- **`veywatch` — Veywatch Post.** Purpose: church scout outpost, Captain
  Vey; foreshadows the Ch.3 hunt. Intended: guarded-but-not-evil order,
  watch tower as east landmark. Issues: Ch.1 access undecided (open
  decision 6). To-do: palisade/tower greybox, sightline from Briarford.
- **`aldenmere_approach` — Aldenmere approach.** Purpose: Chapter 2 runway —
  sanctuary 03 (planned), Gate-Widow arena, sealed marble gate; approach
  only in Ch.1. Intended: wonder→fear gradient peak, ruined-capital
  silhouette as lure. Issues: gate wiring and arena side-of-gate undecided.
  To-do: Ch.2 ticket owns authoring; Ch.1 only needs the sealed-gate read.
- **`graves` — Graves.** Purpose: quiet memorial POI west of the clearing;
  battlefield dead made visible. Intended: low-intensity reflection beat,
  optional loop reward is knowledge/view, no quest UI. Issues: schematic;
  must not duplicate Briarford grave beats. To-do: environmental-beat spec,
  corruption-front sightline.
- **`corruption_front` — Corruption front.** Purpose: diegetic western
  boundary and danger gradient. Intended: purple pool line readable before
  lethal, distinct from Elyra's white crystals. Issues: hazard rules
  (damage/blocking) undefined. To-do: hazard contract + telegraph fairness,
  never an invisible wall.
- **`west_wilds` — West wilds.** Purpose: sparse optional exploration,
  wilds-ruin secret. Intended: curiosity-contract payoff (content/view),
  coast/plains identity. Issues: largest empty area; coast unplaced.
  To-do: density declaration check — sparse is a choice, empty is a bug;
  breadcrumb the ruin, loop back forward.

## Reconciliation checklist (integrator, when WestMapLevel.cs lands)

- [ ] Replace ‡ schematic rects/POI coordinates with authored values; keep IDs.
- [ ] Re-run `Tools/render_west_map_preview.py`; confirm mode=AUTHORED and
      no SCHEMATIC label; replace preview PNG.
- [ ] Recompute travel/density estimates from authored coordinates.
- [ ] Zone-graph reachability + flag-order validation incl. Aldenmere gate.
- [ ] Apply roadmap/STATE lines from `Docs/WEST-MAP-ROADMAP-DRAFT.md`
      (doc 06 first, then mirror).
