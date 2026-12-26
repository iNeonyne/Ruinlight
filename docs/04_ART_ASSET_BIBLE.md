# Eclipsia — Art & Asset Bible

> **Authority:** Neonyne's latest decisions, then
> `~/workspace/ruinlight-design/gdd-canon.md` (§26 Elyra identity, §27
> crystal forms), then this doc. Canon wins on any conflict; this doc
> never changes identity or canon. Labels: **Confirmed** = canon /
> Neonyne decision; **Working-canon proposal** = authorised, revisable;
> **Unresolved** = do not invent. Live asset status is recorded in
> `~/workspace/ruinlight-design/PROGRESS.md` and the Chapter 1 QC docs
> (`~/workspace/ruinlight-design/chapter1-assets/`); §9 below is a
> snapshot pointing there, not a second ledger.
>
> **Production context:** Unity + C#, Framework V2 project
> `~/workspace/Eclipsia` (repo `iNeonyne/Eclipsia`), isometric dimetric
> camera for now (side camera parked: no side/profile art or
> transitions in current scope). Godot material is reference only.
> Framework V2 building is authorised under coordinator tickets;
> publishing/sending an APK needs Neonyne's explicit go each time.
> Gate 1A is split: **1A-Greybox** (playable proof) then
> **1A-Production** (production art/audio, placeholder inventory zero,
> POCO verdict). Gate 1A is **not passed**.

## 1. Status words — candidate vs final honesty

Never blur these, in docs, filenames, screenshots, or chat:

- **Placeholder:** test-only, labelled wherever shown, inventory-tracked.
  **No new placeholders** (Neonyne, 2026-12-26) except explicitly
  authorised greybox/form tests. Placeholders never ship in or define
  1A-Production and never enter the Final Assets Space.
- **Candidate / production candidate / final-candidate:** integrated or
  QC-passed at asset level, but independent-QC promotion (below) not
  yet complete. A candidate is not final, however good it looks.
- **Production:** approved direction, integrated.
- **Final (strictly-final):** independent QC pass — checker ≠ maker —
  covering Consistency side-by-side + measured QC rubric + in-engine
  Playtest (sorting/collision/readability in context), plus device
  proof **where applicable** (touch/HUD, audio mix/speaker, VFX/combat
  perf/telegraphs, animation feel, streaming/thermal). Static
  props/tiles with editor playtest at phone resolution + sorting
  walk-test owe no per-asset device proof; POCO remains the
  scene/Gate 1A-Production gate. **No Neonyne verdict is awaited**
  (gate removed 2026-12-26); Neonyne is informed and may reject/reopen.
  Publish/APK, spend, delete, canon/identity remain Neonyne gates.
  Only strictly-final assets enter the Eclipsia Final Assets Space
  (`ruinlight-final-assets`, dark theme); placeholders, replaced sets,
  and source/tool files stay out.
  **Strictly-final count is currently 10** (2026-12-26 regrade, §9:
  the HD-10 props); the old
  pre-restart Final Assets catalog is frozen history, not current.
  All pre-restart asset collections were deleted by Neonyne
  (recoverable trash) — never restore, reuse, or present them as
  current.
- Every image shown to Neonyne is labelled concept / mock / contact
  sheet / in-game screenshot, placeholder or candidate/production,
  local or published (builds).

## 2. Art direction

2D isometric dimetric pixel art (2:1 ground-diamond logic). All final visual assets are authored directly as 2D pixel artwork. No 3D runtime assets, 3D renders, 3D bakes, or 3D-to-sprite production workflow. Blender is optional spatial-reference/planning only; any render is reference-only and must never become a production sprite. Sculta is not part of the art pipeline.

- **Painted volume (2D-only direction, 2026-12-26):** props/ruins/landmarks/nature/corruption should feel dimensional through authored top/front/side planes, thickness, folds, bevels, stepped pixel shading, overlap, and separate contact shadows. This is a 2D pixel-cluster treatment, not 3D geometry or a 3D-render source.
- Follow **docs/PIXEL_ART_PRODUCTION_BIBLE.md** for composition, materials, pixel craft, VFX, and visual acceptance; follow **game/Docs/PIXEL-ART-UNITY-PIPELINE.md** for Unity import/rendering.
- Silhouettes read at actual gameplay scale on the POCO X6 Pro 5G with
  HUD and touch controls present. Strong contrast; elements must not
  blend together. Backgrounds sit in a narrower value/saturation range
  than characters. Colour never carries critical information alone
  (pair shape/icon/motion/label); gameplay-critical shapes keep
  ≥3:1 local value contrast.
- Locked first-area style reference:
  `~/workspace/ruinlight-design/first-area-style-reference.webp` —
  warm cracked stone battlefield, white marble ruins/columns with
  vines, golden sanctuary shrine, navy banners with red cross,
  helmets/shields/swords among the remains, green reclaiming grass,
  purple corruption pools. Implement consistently to this reference;
  per-character consistency (§5) still governs.
- Concept picture/example first, Consistency/QC approval, then batch (Neonyne approval only for new canon/identity direction).
  Greybox first for maps: assets fit the proven greybox (layout,
  collision, sorting, camera), never before it; no random prop scatter.

## 3. Elyra — visual identity (Confirmed; production v3, do not redesign)

**Production v3 — colder, less gold (Neonyne approved 2026-12-26;
gdd-canon §26). This is the single identity definition; other docs
point here and to §26, they do not restate variants.**

- Short white bob, half-lidded sharp red eyes, flat closed mouth,
  pale porcelain skin, icy hair shading. Same face and hair silhouette
  in every direction, expression, animation, concept, sprite, portrait.
- Thin muted antique-gold halo circlet with red forehead gem; round
  antique-gold ear units; gold limited to halo, ear units, and belt
  clasp. All other trim matte gunmetal/silver-grey; no gold trails.
  Halo/ear units **are** part of this design.
- Black segmented armour dress, **purple lining only**; red reserved
  for eyes and gems (forehead, chest), never the crystal/core colour.
  No blue/teal on Elyra herself.
- Mechanical gloves and legs, consistent proportions, readable joints
  at cell scale.
- **White crystal core and white floating crystal shards** — never
  red, coral, or purple. Shards are a separate rig/VFX layer, never
  baked into body frames, never covering face or core.
- Superseded history, never for new art: A3 Cloak Wanderer,
  porcelain-mourner/twin-tail, v2 (more gold), and the original
  red-core design. Existing assets that do not match v3 are replaced
  sets, not final assets.
- **Human-look / low-health robot reveal:** concept candidate only,
  not integrated, not canon, awaiting a Neonyne canon/identity decision.
- Any future refinement still requires concept + identity-sheet
  review (§5) before a production batch; the identity itself is locked.

**Integrated legacy base (candidate, not complete):** 48 frames
(8 directions × idle 2 + walk 4), 96×128 cell, 48×72 body, PPU 48,
foot pivot (0.5, 0.125), point filtering, in
`~/workspace/Eclipsia/Assets/Presentation/Production/Elyra/`
(runtime copy hash-identical). **Deferred completion target
(109-frame plan):** 16-direction authored idle/turnaround, run, dash,
melee/finisher, Dawnbrand charge/release/recovery, hit/heavy hit,
low-health/damage, death, interaction, remaining portraits/actions.
The 109-frame target is planned scope, not delivered content; do not
call the complete character set production/final until those frames,
identity/turnaround checks, crystal rig, and cast-wide QA pass.

**Crystal forms (gdd §27, Neonyne 2026-12-26) — placeholder art only
for now** (labelled placeholder, never Final Assets/production;
production form art follows the §5 gate like Elyra herself). Shards
visibly assemble into the weapon; morph 0.35 s (shards break apart,
orbit Elyra, reassemble); shards stay a separate rig/VFX element.

- **Dual Blades** (Radiance, Ch.1): two short white blades of 3–4
  separated shard segments with gaps at her hands, warm white-gold
  Radiance edge.
- **Sword** (Ember, Ch.2): one long white segmented blade, shard
  crossguard, floating telekinetic grip (never a physical hilt);
  Ember-orange edge glow on skills/ult only, idle blade white.
- **Scythe** (Void, Ch.4): crescent of overlapping white shard
  segments on a segmented shard shaft, Void indigo-black edge with
  white rim — never corruption purple.

## 4. Palette semantics (hard rules across all art)

Colour meaning is gameplay information. No new colour for one pose,
skill, or enemy without palette approval. Quantified HD-prop limits
(measured percentages, HSV definitions) live in
`chapter1-assets/QC-RUBRIC.md` §3/§3.1 and are binding there.

| Colour | Allowed meaning | Forbidden |
|---|---|---|
| **White** (pale lavender/grey shade steps) | All crystals: Elyra's core, floating shards, crystal weapons/effects, sanctuary crystal, crystal clusters. White is the only crystal colour. | Red/coral/purple/gold crystal masses anywhere, incl. enemy chest diamonds that read as crystals. A thin gold *edge* is tolerable only if the shard still reads white on light and dark. |
| **Purple** | (a) Corruption: black-violet, near-black core, cracks, pools, glow — visibly wrong, never cloth-flat. (b) Elyra's dress lining only: flat, deep, matte cloth, no glow/cracks. | Purple crystals, purple telegraphs, purple as general accent/curtain/cape/roof colour (reads as corruption); lining so large it becomes the garment's main colour. HD props (no Elyra lining): vivid purple only as corruption, otherwise ≤0.1% of opaque pixels. |
| **Red** | Elyra's eyes and gems; enemy telegraphs (coral/red fill + bright pulsing edge + shape redundancy); heraldic red cross on navy banners. Muted brick/terracotta roof material only, within QC-RUBRIC §3.1 limits (roof plane only, ≤35% opaque, never coral/telegraph red). | Red crystals/cores, red lining on Elyra, red capes/cloth/walls/awnings as decoration (dilutes telegraph meaning). Bright saturated red on an HD prop only as heraldic cross, ≤2% opaque. |
| **Gold** | Elyra's halo/ear units/belt clasp (muted antique, §3); sanctuary/shrine fittings; Radiance warm white-gold edge; heal/repair/sanctuary soft gold motes. | Gold outline replacing the dark-plum outline; gold crystal shards; gold trails on Elyra. |
| **Black / dark plum** | Elyra's segmented armour dress, selective outlines, corruption cores. | Pure-black masses with no value step against dark backgrounds (enemies keep a rim/value step). |
| **Navy** | Banners with red cross and route/church signage, within QC-RUBRIC §3.1 limits (vivid navy ≤10% opaque per HD prop, ≤1 navy banner per village prop/scene rule). | Blue/teal on Elyra; navy roofs/awnings/walls or other decorative masses that spend the guidance signal. |

Corruption is **not an element** and stays visually distinct from
Elyra's white crystals and from Void. Enemy "cores" are corruption,
not crystals: non-crystal silhouette (cracked, organic, black-violet).
Fixed VFX colour language, never reassign: enemy telegraph coral/red;
player shards white; Radiance gold/white; Ember orange/red; Void
violet/black with white-violet core; ultimate white crystal flare
over black/dark-red dress tones; corruption black/violet rifts.
Basic attacks never outshine the ultimate; replace weak effects,
don't layer them.

## 5. Consistency — per-character and cast-wide (hard gates)

- **Per character:** same face, hair, outfit, colours, proportions
  across directions, expressions, animations, concept, sprite, and UI
  portrait. A character is one construction, not a new drawing per
  pose — reuse parts/cels; never generate poses independently and hope
  identity survives. Expressions are face-module swaps only.
- **Cast-wide:** Elyra, Nia, Maren, enemies, boss, props, and
  environment share one sprite style family — scale system, outline
  treatment, light direction, palette discipline, pixel density
  *within tier* (§6) — so nothing looks imported from another game.
  Before any cast set is called production, integrated as production,
  or added to Final Assets, compare the whole cast side by side at the
  same scale (proportions, head size, pixel density, outline, face/eye
  language, palette, light) on white, light marble, dark, and
  battlefield backgrounds, at actual size and enlarged. Sprites must
  present well on white/light screens, not only the battlefield.
- **Identity sheet before any batch:** per major character (compact
  sheet per enemy family), five exact anchors — silhouette dimensions,
  grid/cell/foot row, palette hex ramps, face-module coordinates,
  1–3 signature details + side/mirror policy — plus do-not-change vs
  allowed-variation lists. Approve the cardinal turnaround
  (S/E/N/W: height, shoulders, head, feet row, palette, handedness)
  before diagonals. Back view has no face.
- Elyra and major bosses are drawn in all 16 directions and never
  mirrored (asymmetry); mirror 9→16 only after an asymmetry audit.
  Minor enemies/NPCs may use 8 directions; the data format still
  supports 16. Painted light must not flip on mirror.
- **Maren Holt is a man (he/him)** (Neonyne correction, 2026-12-26);
  any Maren art must read male. A future post-corruption Maren variant
  (corrupted arm/hand, lost healing magic, plant/herbal healing) will
  be needed — flagged, scheduled by ticket, not silently assumed done.

## 6. Two-tier PPU and sprite/import specs (locked)

All new world-space art uses the 256 PPU authoring standard in `docs/PIXEL_ART_PRODUCTION_BIBLE.md`. Existing 48/128 PPU artwork is legacy migration input; it remains in use only while explicitly tracked and must not be used as the specification for new production work. UI layout and scaling use independent screen-space rules. All tiers and legacy assets are **2D raster artwork**; no 3D production exception exists.

**Two locked PPU tiers (Neonyne HD detailed-pixel approval,
2026-12-26). Never claim one PPU game-wide; every asset declares its
tier in metadata (§8).**

| | PPU 48 tier | HD detailed-pixel tier |
|---|---|---|
| Applies to | Characters, tiles, UI, VFX | Declared HD props only — the exception does not extend to characters, tiles, UI, VFX, or any undeclared/third density |
| Scale | Hero 48×72 px in 96×128 cell (128×160 wide skill/ult poses) = 1.5 world units; NPCs ~44–56×68–80; small enemies 32–48 px tall; bosses scale by silhouette | PPU 128, foot pivot (0.5, 0.02), one declared world height per prop kind; scale = declared ÷ (heightAbovePivotPx ÷ 128), never per-instance |
| Rendering | 3–4-value hue-shifted ramps per material (shadow→base→highlight); selective 1 px dark-plum outline on outer silhouette/major overlaps, inner seams material shadow not pure black; no gradients/blur/anti-aliasing/pillow shading inside sprites | Painterly detailed-pixel gradients/many colours allowed, no colour-count cap (QC-RUBRIC §2.1), **only if all of:** binary alpha (0 semi-transparent px), point/no-compression import, declared world height, effective density (pxAbovePivot ÷ declared height) in **110–240 px/unit**, deliberate dark edge/value separation, §4 palette semantics, readability and side-by-side gates |
| Pivot | Foot centre, stored in metadata, never eyeballed (Elyra v3: 0.5/0.125) | Foot centre (0.5, 0.02), stored in metadata, never eyeballed |

- **Known open gap:** Elyra/cast at PPU 48 vs HD props at PPU 128 is a
  visible pixel-density mismatch. Re-authoring Elyra ≈192 px was
  proposed by QC — **not done, not approved**. Decide before the next
  character batch; do not silently change either tier in a ticket.
  HD cast/enemy/boss candidates (§9) do not by themselves approve a
  character-density change.
- Author/export 1× PNG, integer scale only, **point (nearest-neighbour)
  filtering, no compression** on pixel sprites. No bilinear smoothing,
  no arbitrary bitmap rotation, no JPEG.
- One locked light (above/front-left), both tiers. Lock hexes on the
  identity sheet.
- Directional pixel sprite parts on a rig: cape/cloth back, far/near
  leg/boot, torso, skirt panels, belt, far/near arm/glove, head, hair
  back/front, face, ear units, halo, hanging crystal, core glow
  overlay, shards, per-form weapon, damage overlay. Shards/halo/cloth/
  core pulse procedurally, pixel-snapped, with 1–2 frame follow-through
  lag. Contact shadows are a separate element, never baked into body
  frames.
- Naming/metadata: e.g. `char_elyra_walk_se_03_cape_back.png` plus
  metadata (cell, declared PPU tier, pivot, declared world height for
  HD, palette version, direction order, mirror policy, parts, layer
  order, sockets, timings, identity version).
- **Unity import:** Sprite (2D/UI), declared tier PPU, foot pivots,
  Full Rect, Alpha Is Transparency, sRGB on, Point filter, Compression
  None (ASTC only if forced + re-QA), mipmaps off for cast/portraits,
  atlas padding ≥4–8 px, shadow sprite below body, Y-sort by foot,
  Pixel Perfect integer scaling/snap.

## 7. Presentation and readability gates

Every character/asset batch passes these before approval — not just on
a transparent checkerboard:

- **White, light (warm marble/off-white), and dark backgrounds, plus
  in the battlefield** at real gameplay scale with HUD and touch
  controls, actual size and enlarged. An asset that only reads on one
  background is not done. Never bare #FFFFFF behind sprites/portraits
  in game UI (white hair/crystals/cream wash out); best light
  presentation is warm marble, best overall dark navy panel + thin
  gold border. On dark, navy/teal subjects need a faint warm rim/
  backing glow (stronger for boss).
- **Binary alpha** for sprites: hard pixel edges, no semi-transparent
  fringe halos; transparency is reserved for deliberate VFX/telegraph
  fills within their budgets. Source sprites passing binary-alpha QA
  means any in-engine halo is a filter/compression/mipmap import issue.
- Silhouette test, 50%/25% shrink, grayscale, busy background, 0.7 s
  glance, colour-vision simulation, low/bright light, 16-direction
  turn check (no bob, no face on back view, no side-swap, no light
  flip).
- Telegraphs: coral/red fill with bright pulsing edge plus
  shape/pattern redundancy, drawn radius equal to true hit radius,
  never hidden under player VFX or touch zones.
- Sorting/occlusion acceptance (doc 05): behind/in-front/crossing a
  tall prop's footprint, multi-part actor grouping, foreground
  occluder fade, telegraph/VFX banding, foot-row tie stability —
  checked at gameplay scale on the POCO. An asset that sorts correctly
  only in a flat sheet is not done.

## 8. Manifest, provenance, and hygiene

Every production batch carries a manifest (one record per asset or
coherent sheet) beside its metadata; the Final Assets showcase does
not replace it. (Adapted in original wording from
`gamedev-skills-review/repo` commit `2edd54a`, Apache-2.0.)

| Field group | Fields |
|---|---|
| Identity | Stable asset ID, role/gameplay use, path, status (`planned` / `in production` / `candidate` / `production` / `final` / `replaced`), placeholder-vs-candidate-vs-final label |
| Technical | Dimensions/cell, frame/direction count, anchor (foot-centre pivot), declared PPU tier (48 / HD 128 + declared world height), alpha mode (binary for sprites), filtering/compression/mipmap policy, palette/style-reference version, sorting role, collision footprint if any |
| Visual locks | Identity-sheet reference, silhouette/proportions, palette hex ramps, light direction, outline treatment, mirror policy, do-not-change list |
| Source/provenance | Kind (authored / generated / licensed / CC0-reworked), creator or tool+version, source URL/order where applicable, date, licence name/version + terms location, attribution text/placement, restrictions, edits/derivatives and by whom, prompt/reference record for generated work |
| Verification | Technical checks passed (exact size/frames, alpha present and not fully opaque, colour count within palette — HD props informational only per §6, no fake checkerboard/fringe), native-scale review, in-engine review, white/light/dark/battlefield presentation, contact-sheet review, approved by + date |

- **No manifest record, no production status.** Unknown origin,
  licence, or checks = not shippable however good it looks; "free" or
  "generated" is not a licence. Attribution/provenance survive atlas
  packing, renaming, and derivative edits; proof-of-purchase/account
  data stays out of the public repo.
- **QA is measured, not eyeballed:** repeatable size/alpha/colour
  report over the batch, plus nearest-neighbour contact sheet beside a
  native-size in-game capture. Generated "pixel art" is normalized to
  the true grid/palette first — blended pseudo-pixels and off-grid
  clusters are defects. Tile families pass a 3×3 repeat at game scale;
  UI art carries no baked functional text (runtime font); interactive
  states are separate manifest entries.
- **Drift returns to the seed:** if height/head ratio, outline,
  palette, light, ground contact, or camera angle drifts, re-derive
  from the approved identity seed; never edit a drifted derivative
  into the new reference.
- **Free assets only.** CC0 only if it fits the theme, recoloured/
  reworked; anything off-style is not used however convenient. Asset
  Store restricted files stay out of the repo (local/gitignored,
  provenance recorded). No package owns art direction, identity, or
  canon. App pipeline (one job each; paths/versions/licences in
  `tools/APPS.md`): LibreSprite for directly authored 2D sprites,
  Tiled for 2D maps, Inkscape icons, LMMS music, Audacity clean,
  ffmpeg capture, PIL validator/packer only. Blender is optional
  spatial reference only and must not render production assets; Sculta
  is not part of the art pipeline.
- **Preserve `.meta` files and GUIDs** (move/rename together, never
  hand-edit GUIDs). Review scene/prefab diffs for unrelated churn.
  Generated folders (`Library/`, `Temp/`, `Obj/`, `Logs/`, build
  outputs) are never committed. Source art (identity sheets, layered/
  part sources, palette/metadata) lives apart from exported runtime
  PNGs/atlases; exports are regenerated from source, not hand-edited.
  Reusable objects are prefabs, not copy-pasted scene objects. No
  Addressables/scene-split/tooling change without demonstrated need
  and approval.

## 9. Current asset status snapshot (2026-12-26 — verify in PROGRESS/QC docs)

Honest state; detail and newer entries win over this snapshot
(`PROGRESS.md`, `chapter1-assets/QC-*.md`, `~/workspace/Eclipsia/Docs/CH1-*.md`).
**Strictly-final = 10 (HD-10 props, regraded 2026-12-26 under the
independent-QC promotion rule, §1; QC-RUBRIC §13). Gate 1A not
passed (POCO scene gate still owed — no device proof is claimed).
Only the HD-10 below are Final Assets-eligible; adding them to the
Space is a coordinator action, not yet done in that ticket.**

| Set | Status |
|---|---|
| Elyra v3 base (48 frames, §3) | Production candidate, **FAIL final**: incomplete set (48 of 109-frame target; no attack/dash/hit/death), cast-wide consistency + Elyra-vs-HD density gap open; completion frames deferred |
| HD props (10, incl. sanctuary shrine HD 354×512 @128 idle/resonance/secured) | **FINAL (10 kinds)**: 10/10 measured re-QC PASS (§6 HD amendment, §3.1 palette), consistency contact/in-game side-by-side, playtest sorting walk-test + Unity screenshots; device not per-asset applicable (static props), POCO scene gate still owed for Gate 1A |
| HD environment/tiles/cast/enemies/boss/forms (no-placeholders + art-sweep passes) | Candidates, **FAIL final**: independent re-QC still owed, placement/wiring + variant tails open; cast/enemies/boss single south-facing pose sets (idle breath + attack lean), no 8-direction sheets or cast walk cycles; missing candidate = loud magenta + LogError, no placeholder fallback |
| PPU-48 environment set | Rejected-but-retained replaced set where unreachable; never present as final |
| UI (113 sprites) + audio | Production candidates, **FAIL final**: device-applicable proof owed (POCO touch/readability screenshot; audio speaker/headphone mix playtest) — not faked |
| VFX (all 4 sets: crystal/Dual Blades, combat/telegraphs, sanctuary/corruption, ambient) | **FAIL final grading** (re-QC #2); fix list + whole-set independent re-QC, in-engine telegraph measurement, cast side-by-side, POCO FPS/thermal owed before any set is final |
| Crystal forms | Placeholder art only (§3); HD form candidates above do not change the placeholder-only production rule until the §5 gate passes |
| Human-look Elyra | Concept candidate only, not integrated, not canon |

Known remaining art gaps are open decisions in
`07_DECISIONS_NEEDED.md` (roots, rooftops, weather) — do not silently
invent final designs for those.

## 10. World visual rules — Exodus ring and scattered gods (Confirmed)

Canon in docs 00/01/02 and doc 07 (Settled); this section is only how
it must read visually. No new art is authorised by this section alone;
future batches stay concept-first with Consistency/QC approval (Neonyne for new canon/identity).

- **One shared root, then divergence:** Threnos/Center is the common
  origin — shared marble/gold/pantheon-shrine motifs and common road,
  bridge, and sanctuary forms recur across all regions, then each ring
  capital diverges: **Aldenmere** (West) classical echo of Threnos,
  now corruption-ruined, no king; **Kharum Gathering** (South)
  seasonal gathering of communal pots, story fires, hunt-law — **no
  throne, no permanent capital architecture**; **Karadun** (East)
  terraced forge-city of guilds and lifts, dragons on hidden peaks
  negotiated with at the high gate, never ruled from the city;
  **Lirathen** (North) frozen-lake archive-city of memory-keepers;
  **Threnos** (Center) unclaimed ruin whose ending state is memorial
  and garden (Garden Rows), never a restored divine empire. Region
  biome/palette/culture detail is the settled table in docs 00/07 —
  author from it, do not re-derive palettes per batch.
- **Mixed populations, always:** concentrations (West humans, South
  beastfolk, East dwarves, North elves, Center mixed) are Exodus
  settlement patterns, never exclusive homelands. Crowds, settlements,
  and background figures in every region include rooted minorities and
  mixed families — never a species-uniform region, never visual coding
  of a blame myth as a species trait (myths are believed, never true).
  Artificial beings read as ordinary free people/families, visually
  distinct from Elyra (not her siblings/predecessors). Dragons' hidden
  Eastern mountain concentration is the confirmed exception.
- **Gods: shared order, individual divergence:** one recognisable
  divine design language from the order under Aevon, each god then
  diverging by domain/philosophy/association. **No Protector-vs-Purist
  team colours, uniforms, or bloc iconography** — philosophies, not
  armies; region/species association is never ownership. Seraphine
  protects Elyra secretly: clues only, no open-presence design locked
  (form/motive/reveal open, Q31). Exact duties under Aevon and
  departure order/timing are open — do not depict as settled history.
- **Church and sanctuaries:** pantheon iconography covers all gods;
  sanctuary/waystation forms are the shared road-keeper forms; the
  protect/hunt/use split (Q30) is not drawn as three uniformed armies
  or as pantheon doctrine.
- **Western slice:** the battlefield set fits this frame (marble
  ruins, golden shrine, banners, corruption pools). Do not read or
  extend it as an original humans-only homeland, and do not add
  Aldenmere/ring content to the first slice.

## 11. Western battlefield asset categories

- **Terrain:** cracked earth, trampled dirt, mud, dead grass, weeds,
  stones, gravel, rubble, shallow puddles, craters, battlefield edges,
  reclaimed grassland transitions.
- **War remains:** broken swords/spears, rusted fragments, damaged
  shields, faded banners, wagon pieces, armour, helmets, buried
  weapons, battlefield stakes/markers.
- **Soldier remains:** reusable skeleton/body/armour poses, partially
  buried remains, small bone/armour clusters, distant silhouette
  clusters. Reuse, palette variation, and placement imply thousands;
  avoid graphic detail.
- **Ruined kingdom:** broken castle towers, ruined walls, collapsed
  rooftops, marble columns, damaged gates/arches, overgrown stonework,
  distant village silhouettes. Most distant structures stay background
  for the first slice; do not build the entire capital. (Rooftop
  treatment is a known gap — doc 07.)
- **Nature reclaiming ruins:** grass tufts, shrubs, roots, vines, moss,
  small/dead trees, sparse flowers. (Root treatment is a known gap.)
- **Corruption:** darkened ground, unnatural growth/distortion, subtle
  particles, corrupted props, purple corruption pools, stronger
  boss-area corruption — §4 semantics, distinct from white crystals
  and Void.
- **Landmarks:** awakening spot, first sanctuary (golden shrine),
  route marker, optional relic/skill-unlock focal point, boss arena
  landmark. Exact sanctuary flow/placement and unlock presentation
  remain open decisions.
- **Characters and enemies:** Elyra, Nia, Maren, basic enemy,
  corrupted battlefield remnant boss (§§3, 5, 9 for identity/status).
  Boss phases/attacks remain an open decision; do not lock them from
  the sprite alone.
- **VFX:** crystal, Dawnbrand, hits, dodge, sanctuary, corruption,
  boss telegraphs/impact, dust/leaves/debris — §4 colour language,
  §9 status (all sets FAIL final grading until re-QC passes).
- **Background layers:** distant atmosphere/sky, ruined castle
  silhouette, battlefield silhouettes, midground walls/banners,
  foreground grass/debris. Weather/particles are a known gap
  (doc 07), not yet locked.

## 12. What is not open

Engine (Unity + C#), pure 2D isometric dimetric pixel-art production,
no 3D-rendered or hybrid assets, camera for now, Elyra v3 identity (§3),
two-tier PPU with declared tier per asset (§6),
point filtering with no compression, palette semantics (§4),
per-character + cast-wide consistency gates (§5), no new placeholders
and candidate-vs-final honesty (§1), and the Exodus-ring /
scattered-gods visual rules (§10) are settled. Genuinely open art
items are only those in `07_DECISIONS_NEEDED.md` plus the §6
Elyra-vs-HD density decision. Build sequencing, apps, and gates live
in doc 06 (canonical roadmap) and `~/workspace/tools/APPS.md` — this
doc does not duplicate them.
