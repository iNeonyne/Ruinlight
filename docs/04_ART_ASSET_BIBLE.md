# Eclipsia — Art & Asset Bible

> **Canon import (2026-12-26):** imported from
> `~/workspace/ruinlight-design/gdd-canon.md` (locked appearance §2.2,
> first-area integration, corruption/visual rules) plus the completed
> production asset sets. Labels: **Confirmed** = canon / Neonyne decision;
> **Working-canon proposal** = §22 user-authorised, revisable;
> **Unresolved** = do not invent. `gdd-canon.md` wins on any conflict.

**Status (2026-12-26):** Production first-area assets are **done** — this is
not a placeholder-first plan. Unity integration/demo assembly was in progress when **building was
stopped (Neonyne, 2026-12-26; resume only on Neonyne's word)** and is
**not yet POCO-proven**; integration, sorting, readability, and
performance on device still have to be verified (see
`06_ROADMAP_AND_ACCEPTANCE.md`). Publishing requires Neonyne's explicit go.

**Production context:** Unity + C#, project `~/workspace/ruinlight-demo`,
repo `iNeonyne/Eclipsia`. Camera is **isometric dimetric for now**; the side
camera is parked as a later authored option, outside demo/first-area scope —
do not produce side/profile art or transitions for the current slice.
Godot material is reference/reusable-assets only, never the production stack.

## Art direction

2D pixel art, isometric dimetric (2:1 ground-diamond logic). No 3D models or
3D environment assets for production. **All props 3D-pixel style
(Neonyne, 2026-12-26): every prop/ruin/landmark/nature/corruption sprite
must have 3D-like volume inside the isometric pixel sprite — top/side
faces, thickness, folds, bevels, stepped shading, contact shadow — so
nothing feels flat; isometric pixel art stays, no real 3D in game, 3D
only behind scenes as reference/render source. Current flat prop set is
to be batch-redone per `~/workspace/ruinlight-design/props-3d-pixel/PLAN.md`
(pilot 6 → consistency gate → Neonyne verdict → family batches); sample
concept sheet there is not production/final and stays out of the Final
Assets Space until the gate passes. Building stopped: art prep only.** Silhouettes must read at actual
gameplay scale on the POCO X6 Pro 5G, with HUD and touch controls present.
Strong contrast; elements must not blend together. Backgrounds sit in a
narrower value/saturation range than characters; colour never carries
critical information alone (pair shape/icon/motion/label).

Locked first-area style reference:
`~/workspace/ruinlight-design/first-area-style-reference.webp` — warm cracked
stone battlefield, white marble ruins/columns with vines, golden sanctuary
shrine, navy banners with red cross, helmets/shields/swords among the
remains, green reclaiming grass, purple corruption pools. Implement
consistently to this reference; per-character consistency still governs.

## Exodus ring and scattered gods — visual rules (Neonyne, 2026-12-26)

Canon in docs 00/01/02 and doc 07 (Settled); this section is only how it
must read visually. No new art is authorised by this section — building is
stopped, existing production sets below are unchanged, and future batches
stay concept-first with Neonyne approval.

- **One shared root, then divergence:** Threnos/Center is the common origin
  — shared marble/gold/pantheon-shrine motifs and common road, bridge, and
  sanctuary forms recur across all regions as the old shared order's
  remains, then each ring capital diverges for its founding reason:
  **Aldenmere** (West) a classical echo of Threnos, now corruption-ruined
  with no king; **Kharum Gathering** (South) a seasonal gathering of
  communal pots, story fires, and hunt-law — **no throne, no permanent
  capital architecture**; **Karadun** (East) terraced forge-city of guilds
  and lifts, dragons on hidden peaks above and negotiated with at the high
  gate, never ruled from the city; **Lirathen** (North) frozen-lake
  archive-city of memory-keepers; **Threnos** (Center) unclaimed ruin whose
  ending state is memorial and garden (Garden Rows), never a restored
  divine empire. Region biome/palette/culture detail is the settled table
  in docs 00/07 — author from it, do not re-derive palettes per batch.
- **Mixed populations, always:** concentrations (West humans, South
  beastfolk, East dwarves, North elves, Center mixed) are Exodus
  settlement patterns, never exclusive homelands. Crowds, settlements, and
  background figures in every region include rooted minorities and mixed
  families with exchanged clothing/craft/food cues — never a
  species-uniform region, and never visual coding of a blame myth as a
  species trait or stereotype (myths are believed, never true).
  Artificial beings read as ordinary free people/families, visually
  distinct from Elyra (not her siblings/predecessors). Dragons' hidden
  Eastern mountain concentration is the confirmed exception.
- **Gods: shared order, individual divergence:** the eight lesser gods once
  worked under Aevon in one order centred on Threnos, so god/divine-ruin
  design shares a recognisable divine design language; since Aevon's
  sacrifice they have gone their separate ways, so each god diverges by
  domain, philosophy, and association. **No Protector-vs-Purist team
  colours, uniforms, or bloc iconography** — the labels are philosophies,
  not armies or chains of command (Q29), and association with a
  region/species is never ownership. Seraphine protects Elyra secretly:
  clues only, no open-presence design locked (form/motive/reveal timing
  open, Q31). Exact duties under Aevon and departure order/timing are
  open — do not depict them as settled history.
- **Church and sanctuaries:** pantheon iconography covers all gods (the
  church preserves the old shared order and the Exodus sanctuary/waystation
  network; it does not imply the gods still act as one). Sanctuary and
  waystation forms are the shared road-keeper forms above; the
  protect/hunt/use split (Q30) must not be drawn as three uniformed armies
  or as pantheon doctrine.
- **Western slice:** the existing battlefield set already fits this frame
  (marble ruins, golden sanctuary shrine, banners, corruption pools).
  Do not read or extend it as an original humans-only homeland, and do not
  add Aldenmere/ring content to the first slice.

## Production assets — done

The following production sets are complete and are the assets
1A-Production must use. Placeholder art is allowed only in 1A-Greybox
(playable proof; labelled wherever shown, listed in the placeholder
inventory) and must never define, ship in, or be presented as the
1A-Production build.

Source folders under `~/workspace/ruinlight-godot/assets_final/` (folder
name historical; assets are Unity inputs). Unity `FinalArt` held 742 PNGs
at last count; Final Assets Space shows 826 assets incl. audio.

- **Elyra (current integrated base: `game/Assets/Presentation/Production/Elyra/`, 48 frames):**
  8 authored directions × (idle 2 + walk 4), 96×128 cell, 48×72 body,
  48 PPU, foot pivot (0.5, 0.125), point filtering. Current identity is
  production v3 colder/less-gold: short white bob, half-lidded red eyes,
  flat mouth, pale porcelain skin, muted antique-gold halo/ear/belt
  accents only, black segmented armour dress with gunmetal/silver trim,
  purple lining only, red eyes/gems only, mechanical gloves/legs.
  White crystal shards are a separate rig/VFX layer, never baked into
  body frames. Runtime sheet is 576×1024 and its Resources copy is
  hash-identical. This is a **base movement set**, not a complete
  production character.
  **Deferred completion target (109-frame plan):** 16-direction authored
  idle/turnaround, run, dash, melee/finisher, Dawnbrand charge/release/
  recovery, hit/heavy hit, low-health/damage, death, interaction and
  remaining portraits/actions. The 109-frame target is planned scope,
  not delivered content. Do not mark the complete character production
  set done until these frames, identity/turnaround checks, crystal rig,
  and cast-wide QA are complete.
- **Supporting cast, unified set (`supporting_unified/` — use this; old
  `supporting/` is replaced/excluded):** Nia + Maren (8-dir idle/walk,
  portraits; Nia brown braid/red cloak/cream dress/flower, Maren teal
  hair/white scarf/teal coat/book, no first-area corruption; **Maren is a man (he/him) (Neonyne correction, 2026-12-26) — existing Maren sprite/portrait assets may need a visual redo to read male; flagged only, do NOT regenerate (building stopped). Future variant needed: post-corruption Maren with corrupted arm/hand (Neonyne, 2026-12-26; he also loses healing magic and learns plant/herbal healing) — sprite/portrait variant flagged only, no art/build now**), enemy
  (128 frames, idle/telegraph/attack/stagger/defeat), boss remnant
  (176 frames, 16-dir idle + 8-dir actions; navy/red-cross battlefield
  identity, black-violet corruption distinct from Elyra's white crystals), VFX
  (19 sheets / 160 frames: crystal, Dawnbrand, hits, dodge, sanctuary,
  corruption, boss telegraphs/impact, dust/leaves/debris). Produced in
  Elyra's style module after the cross-cast mismatch was flagged; white/
  light/dark/checker/battlefield QA passed (binary alpha, no fringe).
  Limits: NPC walk arms/book/flower don't counter-swing, no enemy walk
  cycle, boss actions 8-dir; still needs in-scene POCO verdict.
- **Environment (`environment/`, 60 PNGs + atlas/metadata):** dimetric
  tiles/transitions, marble ruins, golden sanctuary shrine/relic/route
  marker, navy/red-cross banners, war/soldier remains, nature, corruption
  pools/spikes, ruined-kingdom backdrop layers, foreground occluders,
  mock/QA scenes. Tile edges are variant-compatible, not mathematically
  seamless — avoid large single-tile fields.
- **UI kit (`ui/`, 56 production PNGs + atlas/QA):** HUD bars/frames,
  combat buttons (normal/pressed/disabled/cooldown), icons, boss bar,
  dialogue, **ECLIPSIA** title logo, app icon. Dark navy/gold/purple,
  point-crisp; no baked HUD/dialogue text (runtime font); needs POCO
  safe-area/readability check.
- **Audio (`audio/`, 28 assets, ~3.4 MiB):** 4 seamless OGG loops
  (battlefield, sanctuary, combat, boss) + 24 WAV SFX, original
  procedural synthesis, QA no clipping/clean loop seams. Final balance
  at POCO playtest.
- **Presentation QA (`presentation_qa/`):** white/light/dark/battlefield
  sheets + Unity import settings (below).

Known remaining art gaps are listed as open decisions in
`07_DECISIONS_NEEDED.md` (roots, rooftops, weather). Do not silently invent
final designs for those; everything else above is production, not to be
re-done as placeholder.

## Asset manifest and QA fields

(Adapted in original wording from `gamedev-skills-review/repo` commit `2edd54a` (Apache-2.0): `create-game-assets`.) Every production batch
carries a manifest (one record per asset or coherent sheet) beside its
metadata; the manifest is the record of what the asset is, where it came
from, and what was actually checked — the Final Assets Space showcase
does not replace it. Required fields:

| Field group | Fields |
|---|---|
| Identity | stable asset ID, role/gameplay use, path, status (`planned` / `in production` / `production` / `replaced`), production vs placeholder label |
| Technical | dimensions/cell, frame/direction count, anchor (foot-centre pivot), declared PPU tier (48 / HD 128 + declared world height), alpha mode (binary for sprites), filtering/compression/mipmap policy, palette/style-reference version, sorting role, collision footprint if any |
| Visual locks | identity-sheet reference, silhouette/proportions, palette hex ramps, light direction, outline treatment, mirror policy, do-not-change list |
| Source/provenance | kind (authored / generated / licensed / CC0-reworked), creator or tool+version, source URL/order where applicable, date, licence name/version + terms location, attribution text/placement, restrictions (commercial use, modification, redistribution of raw source), edits/derivatives and by whom, prompt/reference record for generated work |
| Verification | technical checks passed (exact size/frames, alpha present and not fully opaque, colour count within palette (HD props: informational only, QC-RUBRIC §2.1 painterly exception), no fake checkerboard/fringe), native-scale review, in-engine review, white/light/dark/battlefield presentation, contact-sheet review, approved by + date |

Rules that follow from the fields:

- **No manifest record, no production status.** An asset with unknown
  origin, licence, or checks is not shippable however good it looks;
  "free" or "generated" is not a licence.
- **Attribution and provenance survive packing:** atlas packing,
  renaming, and derivative edits carry the licence/attribution record
  with them; proof-of-purchase or account data stays out of the public
  repo while the licence record itself is kept.
- **QA is measured, not eyeballed:** size/alpha/colour-count checks run
  as a repeatable report over the batch (fail = investigate before
  marking `technical_checks_passed`), plus a nearest-neighbour contact
  sheet reviewed beside a native-size in-game capture. Generated
  "pixel art" is normalized to the true grid/palette first — blended
  pseudo-pixels and off-grid clusters are defects.
- **Drift returns to the seed:** if height/head ratio, outline, palette,
  light direction, ground contact, or camera angle drifts between
  frames/batches, re-derive from the approved identity seed; do not
  keep editing a drifted derivative into the new reference.
- **Tiles/UI specifics:** tile families pass a 3×3 repeat at game scale
  (seams, bleeding, repetition) before approval; UI art carries no
  baked functional text (runtime font), and interactive states
  (normal/pressed/disabled/cooldown) are separate manifest entries.
- 3D pipelines, model/LOD/topology gates, and store-disclosure
  workflows from the source skill are **not adopted**: Eclipsia is 2D
  pixel art with no 3D production assets (see Art direction).

## Final Assets Space

The Eclipsia Final Assets Space (slug `ruinlight-final-assets`) is the
showcase of record for finished production assets. Keep it organized and add
any new final/production assets there when they finish. Exclude placeholders,
old/replaced sets, and source/tool files from the Space.

## Elyra — visual identity (Confirmed; production v3 colder/less-gold, Neonyne approved 2026-12-26)

**Production design v3 — colder, less gold (Neonyne approved
2026-12-26; v2 improved-uploaded design retained as replaced set):**
short white bob, half-lidded sharp red eyes, flat mouth, thin gold
halo circlet + red forehead gem, round gold ear units, black
segmented armour dress with matte gunmetal/silver trim (gold only as
muted antique accents: halo/ears/belt clasp), purple lining, red
chest gem, mechanical gloves/legs, **white** floating crystal shards
(separate rig/VFX layer, never baked into body frames). Purple =
lining only, red = eyes/gems only; crystals stay white so corruption
stays distinct (gdd-canon §26). Production sprite v3 integrated
(`Assets/Presentation/Production/Elyra/elyra_production_sheet.png`,
48 frames, 8 dirs idle×2+walk×4, 96x128 cell, 48 PPU, foot pivot
0.5/0.125; runtime copy hash-identical, md5 `9c3e6865…`).
Human-look/low-health robot-reveal = concept candidate only, not
integrated, not canon. Final-Assets entry still gated on cast-wide
consistency + Neonyne verdict — v3 is a production candidate, and
strictly-final asset count is currently 0.

**Integrated base asset:** `game/Assets/Presentation/Production/Elyra/elyra_production_sheet.png`,
48 frames (8 directions × idle 2 + walk 4), 576×1024 sheet, 96×128
cell, 48×72 body, 48 PPU, foot pivot (0.5,0.125). This does not satisfy
the complete 109-frame character target above. Run, dash, combat, hit,
low-health/damage, death, interaction and full 16-direction turnaround
remain deferred. The old A3 Cloak Wanderer / porcelain-mourner
twin-tail design and v2 are replaced history, not current identity.

- Do not redesign without Neonyne's approval. The identity itself is
  locked to v3; any future refinement still requires concept/identity
  sheet review before a production batch.
- **Crystal forms (gdd §27, Neonyne 2026-12-26) — placeholder art only
  for now** (labelled placeholder, never Final Assets/production):
  shards visibly assemble into the weapon. **Dual Blades:** two short
  white blades of 3–4 separated shard segments with gaps at her hands,
  warm white-gold Radiance edge. **Sword:** one long white segmented
  blade, shard crossguard, floating telekinetic grip (never a physical
  hilt); Ember-orange edge glow on skills/ult only, idle blade white.
  **Scythe:** crescent of overlapping white shard segments on a segmented
  shard shaft, Void indigo-black edge with white rim — never corruption
  purple. Morph (0.35 s): shards break apart, orbit Elyra, reassemble;
  shards stay a separate rig/VFX element, never baked into body frames,
  never covering face/core. Production form art follows the
  identity-sheet/turnaround gate like Elyra herself.

## Consistency rules (per-character and cross-character)

Consistent art **per character** is a hard rule: same face, hair, outfit,
colours, and proportions across all 16 directions, expressions, animations,
concept, sprite, and UI portrait. A character is one construction, not a new
drawing per pose — reuse parts/cels; never generate poses independently and
hope identity survives.

**Cross-character** consistency applies just as strongly: Elyra, Nia, Maren,
enemies, and boss share one scale system, outline treatment, light direction,
palette discipline, and pixel density, so no character looks imported from a
different game. The unified supporting set exists for exactly this reason;
new characters/enemies must be checked against it, not only against
themselves.

Before any new batch: identity sheet per major character (compact sheet per
enemy family) with five exact anchors — silhouette dimensions, grid/cell/foot
row, palette hex ramps, face-module coordinates, 1–3 signature details plus
side/mirror policy — and do-not-change vs allowed-variation lists. Approve
the cardinal turnaround (S/E/N/W: height, shoulders, head, feet row, palette,
handedness) before diagonals. Back view has no face. Elyra and major bosses
are drawn in all 16 directions (asymmetry makes mirroring risky); mirror
9→16 only after an asymmetry audit. Minor enemies/NPCs may use 8 directions;
the data format still supports 16.

## Sprite and import specs (locked)

- Hero body **~48×72 px in a 96×128 px cell** (128×160 for wide
  skill/ultimate poses); NPCs ~44–56×68–80; small enemies 32–48 px tall;
  bosses scale by silhouette.
- **Two locked PPU tiers (2026-12-26 HD detailed-pixel approval):**
  characters/tiles/UI/VFX **48 PPU** (72 px = 1.5 world units);
  HD props **128 PPU**, foot pivot (0.5, 0.02), one declared world
  height per prop kind, scale = declared ÷ (heightAbovePivotPx ÷
  128), never per-instance. Pivot is **foot centre**, stored in
  metadata, never eyeballed. Known gap: Elyra (48) vs HD props
  (128) pixel-density mismatch; Elyra ≈192 px re-author proposed by
  QC, not done/approved — decide before next character batch.
- Author/export 1× PNG, integer scale only, **point (nearest-neighbour)
  filtering, no compression** on pixel sprites. No bilinear smoothing, no
  arbitrary bitmap rotation, no JPEG, no gradients/blur/anti-aliasing inside
  sprites, no pillow shading.
- One locked light (above/front-left); painted light must not flip on mirror.
  Selective 1 px dark-plum outline on outer silhouette/major overlaps; inner
  seams use material shadow, not pure black. Ramps run
  shadow→base→highlight, 3–4 hue-shifted values per material. Lock hexes on
  the identity sheet; no new colour for one pose/skill/enemy without palette
  approval.
- Directional pixel sprite parts on a rig: cape/cloth back, far/near
  leg/boot, torso, skirt panels, belt, far/near arm/glove, head, hair
  back/front, face, ear units, halo, hanging crystal, core glow overlay,
  shards, per-form weapon (Dual Blades/Sword/Scythe, gdd §27), damage overlay. Expressions are face-module
  swaps only. Shards/halo/cloth/core pulse procedurally, pixel-snapped, with
  1–2 frame follow-through lag.
- Naming/metadata: e.g. `char_elyra_walk_se_03_cape_back.png` plus metadata
  (cell, PPU, pivot, palette version, direction order, mirror policy, parts,
  layer order, sockets, timings, identity version).

## Presentation and readability gates

Every character/asset batch must pass presentation checks before approval —
not just on a transparent checkerboard:

- **White background**, **light background**, and **dark background**
  presentation, plus **in the battlefield** at real gameplay scale with HUD
  and touch controls. An asset that only reads on one background is not done.
- **Contact shadows** under every actor/prop that stands on the ground, kept
  as a separate element (never baked into body frames), so feet ground
  correctly in isometric space.
- **Binary alpha** for sprites: hard pixel edges, no semi-transparent fringe
  halos; transparency is reserved for deliberate VFX/telegraph fills within
  their budgets.
- Silhouette test, 50%/25% shrink, grayscale, busy background, 0.7 s glance,
  colour-vision simulation, low/bright light, and a 16-direction turn check
  (no bob, no face on back view, no side-swap, no light flip).
- Gameplay-critical shapes need ≥3:1 local value contrast. Telegraphs use
  coral/red fill with a bright pulsing edge plus shape/pattern redundancy,
  drawn radius equal to true hit radius, and must never be hidden under
  player VFX or touch zones.
- **Presentation findings (2026-12-26 QA):** source sprites have binary
  alpha, no white fringe/halo — any in-engine halo is a filter/compression/
  mipmap import issue. Pure white is readable only via dark outlines
  (Elyra white hair, Nia cream dress, Maren white scarf wash at edges):
  never bare #FFFFFF behind sprites/portraits in game UI. Best light
  presentation is warm marble/off-white; best overall is dark navy panel
  + thin gold border. On dark navy/black, Maren's teal and enemy/boss
  navy merge — use faint warm rim/backing glow (stronger for boss). On
  battlefield, contact shadow is essential, selective ≤1-texel outline
  helps separation.
- **Unity import settings:** Sprite (2D/UI), declared tier PPU
  (48 characters/tiles/UI/VFX, 128 HD props), foot pivots, Full
  Rect, Alpha Is Transparency, sRGB on, Point filter, Compression None
  (ASTC only if forced + re-QA), mipmaps off for cast/portraits, atlas
  padding ≥4–8 px, shadow sprite below body, Y-sort by foot, Pixel
  Perfect integer scaling/snap.

## Western battlefield asset categories (production set)

- **Terrain:** cracked earth, trampled dirt, mud, dead grass, weeds, stones,
  gravel, rubble, shallow puddles, craters, battlefield edges, reclaimed
  grassland transitions.
- **War remains:** broken swords/spears, rusted fragments, damaged shields,
  faded banners, wagon pieces, armour, helmets, buried weapons, battlefield
  stakes/markers.
- **Soldier remains:** reusable skeleton/body/armour poses, partially buried
  remains, small bone/armour clusters, distant silhouette clusters. Reuse,
  palette variation, and placement imply thousands; avoid graphic detail.
- **Ruined kingdom:** broken castle towers, ruined walls, collapsed
  rooftops, marble columns, damaged gates/arches, overgrown stonework,
  distant village silhouettes. Most distant structures stay background for
  the first slice; do not build the entire capital. (Rooftop treatment is a
  known gap — see decisions doc.)
- **Nature reclaiming ruins:** grass tufts, shrubs, roots, vines, moss,
  small/dead trees, sparse flowers. (Root treatment is a known gap — see
  decisions doc.)
- **Corruption:** darkened ground, unnatural growth/distortion, subtle
  particles, corrupted props, purple corruption pools, stronger boss-area
  corruption. Corruption is **not an element** and must stay visually
  distinct from Elyra's white crystal core/shards and crystal effects, and from Void.
- **Landmarks:** awakening spot, first sanctuary (golden shrine), route
  marker, optional relic/skill-unlock focal point, boss arena landmark.
  Exact sanctuary flow/placement and unlock presentation remain open
  decisions; the asset set itself is production.
- **Characters and enemies:** Elyra, Nia, Maren, basic enemy, corrupted
  battlefield remnant boss (unified set, above). Boss phases/attacks remain
  an open decision; do not lock them from the sprite alone.
- **VFX:** as listed under production assets. Fixed colour language, never
  reassign: enemy telegraph coral/red; player shards white crystal (not red/purple);
  Radiance gold/white; Ember orange/red; Void violet/black with white-violet
  core; ultimate white crystal flare over black/dark-red dress tones; heal/repair/sanctuary
  soft gold motes; corruption black/violet rifts. Basic attacks never
  outshine the ultimate; replace weak effects, don't layer them.
- **Background layers:** distant atmosphere/sky, ruined castle silhouette,
  battlefield silhouettes, midground walls/banners, foreground grass/debris.
  Weather/particles are a known gap (see decisions doc), not yet locked.

## Asset and scene hygiene

- **Preserve `.meta` files and GUIDs.** Moving/renaming an asset moves its
  `.meta` with it; never delete or regenerate `.meta` files to "fix" a
  reference, and never hand-edit GUIDs. A changed GUID silently breaks
  every scene/prefab/data reference to that asset — check the diff.
- **Unintended scene/prefab diffs:** before accepting any scene/prefab
  edit, review its diff for unrelated changes (moved objects, reset
  values, re-serialised noise, missing scripts/references). One ticket,
  one intended change; unrelated churn is reverted or split out, not
  committed along for the ride. Generated folders (`Library/`, `Temp/`,
  `Obj/`, `Logs/`, build outputs) are never committed.
- **Source art vs exports stay separate.** Editable sources (identity
  sheets, layered/part sources, palette/metadata) live apart from
  exported runtime PNGs/atlases; exports are regenerated from source, not
  hand-edited, and each export records source file, preset, dimensions,
  48 PPU, foot-centre pivot, filter/compression/mipmap policy, palette/
  style reference, sorting role, and collision shape if any. The Final
  Assets Space shows finished production assets only — no sources, tool
  files, placeholders, or replaced sets.
- Follow existing naming/folder conventions (see naming/metadata above);
  reusable gameplay/environment objects are prefabs, not copy-pasted
  scene objects. Do not introduce Addressables, additive-scene splits, or
  new serialisation/tooling without a demonstrated need and approval —
  external level/art tools are not approved by being mentioned anywhere.
- **Production, not placeholder:** first-area sets above are production
  assets; placeholder art belongs only to 1A-Greybox, must be labelled as
  such wherever it appears, and is never presented or shipped as final
  or in the 1A-Production build. New cast
  members join the **one shared sprite style family** (same scale system,
  outline, light, palette discipline, pixel density as Elyra and the
  unified supporting set) and pass the presentation gates above.
- **Open art flags (do not act while building is stopped):** Maren is a
  man (he/him) — existing Maren sprite/portrait may need a visual redo to
  read male; a future post-corruption Maren variant (corrupted arm/hand,
  lost healing magic, plant/herbal healing) will be needed. Both are
  flagged only; no regeneration until Neonyne resumes building.
- **Sorting test references:** art acceptance includes the sorting/
  occlusion cases in `05_TECHNICAL_DESIGN_UNITY.md` (behind/in-front/
  crossing a tall prop's footprint, multi-part actor grouping, foreground
  occluder fade, telegraph/VFX banding, foot-row tie stability) checked
  at gameplay scale on the POCO X6 Pro 5G — an asset that sorts correctly
  only in a flat sheet is not done.

## Asset sourcing, licences, provenance

- **Free assets only.** CC0 material only if it fits the theme, recoloured/
  reworked to match; anything that does not fit the locked style is not used
  however convenient.
- Every third-party asset/package carries recorded **licence and provenance**
  (source, licence, version/date, modifications) in the project's
  third-party/asset records. No asset of unknown origin ships.
- **Asset Store restricted files stay out of the repo** (and any public
  mirror): download under the account licence, keep the files local/
  gitignored, and record provenance without redistributing restricted
  content.
- Approved packages and DOTween are implementation/presentation help only
  (see `05_TECHNICAL_DESIGN_UNITY.md`); no package owns art direction,
  identity, or canon.

## What is not open

Engine (Unity + C#), isometric dimetric camera for now, hero scale/cell/PPU/
pivot, point filtering with no compression, Elyra's locked identity, the
production status of the sets above, and the Exodus-ring / scattered-gods
visual rules above (shared Threnos root, mixed populations, no
Protector/Purist bloc iconography, Kharum with no permanent capital,
Threnos ending as memorial/garden) are settled. Genuinely open art items are
only those in `07_DECISIONS_NEEDED.md`.

## Rework applied (Neonyne approved 2026-12-26)

Proposal `~/workspace/ruinlight-design/rework-proposal/PROPOSAL.md` is now
applied direction. Keep game/canon/story/Elyra locked; re-sequence build:
R0 resume audit -> R1 Gate 1A-Greybox -> 1A-Production -> R2 thin streaming slice -> C1-C12 chapter
gates (not arc gates), region packs just-in-time, dialogue one arc ahead
(undrafted until Neonyne says), APK proof every gate, greybox/camera/
collision/sorting contracts before art, validators before APK. Framework:
3 layers (pure-C# rules/presentation/validated data), persistent base +
Addressables cells cut from authored greybox, dedicated camera rig,
foot-box collision + foot-Y sorting. Apps one-per-job (detail/versions/
licences/paths: `~/workspace/tools/APPS.md`): LibreSprite sprites,
Sculta-first props (Blender fallback), Tiled maps (LDtk cut), Inkscape
icons, LMMS music, Audacity clean, ffmpeg capture, PIL validator/packer,
oxipng lossless PNG shrink, Git LFS large binaries. Added 2026-12-26 and
wired into the workflow (Neonyne): inklecate Ink compile gate before Unity
import (compiler readiness only — no dialogue drafting until Neonyne says),
gitleaks secret audit before every GitHub push, scrcpy POCO mirror/record
for playtest evidence (separate from FPS/thermal verdict runs), spright
QA/web/external atlas sheets only (Unity SpriteAtlas stays in-engine),
astcenc ASTC encode/QA for non-pixel textures only unless a ticket proves
otherwise on device, jsfxr deterministic SFX synth (record seed+params,
clean in Audacity/ffmpeg), uv/uvx agent Python scripts on demand.
Cut/park: scatter-as-design, invisible walls, URP/DOTS/DI/NavMesh/FMOD
(ticket+go), multiplayer/live-ops, Play/press spend until channel chosen,
optional content cap 1/arc until C8. Building authorisation is as in
the STATE digest (Framework V2 building authorised under coordinator
tickets; the pre-V2 "building stopped" is superseded history);
publish/APK
explicit go each time. Outline decision: selective 1px dark-plum outline
wins (2px chunk grid rejected for outline; chunky clusters still allowed).
No-parry: Stoneheart/Frostveil are modifiers, not parry/perfect-dodge verbs.
