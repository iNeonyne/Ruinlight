# Eclipsia — Chapter 1 Needed-Assets Spec (finish the playable slice)

**Chapter:** 1, *Ashes of the West* · **Date:** 2026-12-26 · **Status:** asset
specification only. No art is made by this file, no dialogue is drafted or
changed here, and nothing here is a build/publish go-ahead.
**Scope change (Neonyne, 2026-12-26): DON'T make characters — assets/level
only.** All character/cast/enemy/boss character art is DEFERRED (§2);
existing character placeholders stay and stay labelled placeholder.
**Gate served:** the environment/VFX/UI/audio/level portion of
Gate 1A-Production on top of Gate 1A-Greybox. Placeholder inventory
reaches zero only after the later character pass. Greybox layout is proven first; assets fit the proven
greybox, never the reverse (`level_design` rule zero).

**Sources read for this spec** (in authority order): Neonyne's latest
decisions as recorded in `~/workspace/custom-skills/eclipsia_game_dev/SKILL.md`;
`~/workspace/ruinlight-design/gdd-canon.md` §26 (Elyra v2 + white crystals),
§27 (crystal forms), §28 (story polish); `story-asset-list.md`;
`content/dialogue/chapter1-dialogue.md` + `GAME-FORMAT.md` (9 knots, 103 box
lines, speakers Elyra/Nia/Maren/Alba/stage); `~/workspace/Eclipsia/Docs/WEST-MAP.md`
(128×128 u, 13 zones, 17 POIs, 313 props, 16 streaming cells);
`crystal-forms/DESIGN.md`; current production Elyra v3 colder/less-gold
(`Assets/Presentation/Production/Elyra/`, Neonyne-approved) and
sanctuary shrine v2 (`Assets/Presentation/Production/SanctuaryShrine/`).

**Supersessions this spec applies (older files disagree — these win):**

1. Elyra's current identity is **production v3 colder/less-gold**: short white bob, half-lidded red eyes, flat mouth, pale porcelain skin, muted antique-gold halo/ear/belt accents only, black segmented armour dress with gunmetal/silver trim, **purple lining only**, red eyes/gems only, mechanical gloves/legs, **WHITE crystals only** on a separate layer. The A3 porcelain-mourner/twin-tail and Cloak Wanderer designs are superseded history. Do not build them.
2. Chapter 1 dialogue **is** authorised and written; dialogue UI/portrait
   assets are in scope. No voice acting, ever.
3. Crystal forms: Gate 1A / Chapter 1 = **Dual Blades + Dawnbrand Arc
   only** as granted kit. Sword (Ch.2), Scythe (Ch.4), ultimates (Ch.8)
   appear in Chapter 1 only as locked HUD states with reasons.
4. All pre-restart asset collections were deleted and must not be restored
   or counted. "Placeholder" below means the current Framework V2
   placeholders in `~/workspace/Eclipsia/Assets/Presentation/Placeholder/`.

**Labels:** [Canon] settled · [Derived] implied by canon/dialogue/map ·
[Proposal] this spec's working suggestion, needs concept approval before
batching · [Open] undecided, do not build as decided.

---

## 0. Scope: what "finish Chapter 1" means

**Must** = every non-character asset the authored Chapter 1 spine needs
to play start to finish at production quality (character placeholders
remain, §2):

`ch1_wake` (crater) → `ch1_first_fight` (approach) → `ch1_found`
(Nia/Maren) → `ch1_sanctuary` (resonance, Dual Blades assemble) →
`ch1_naming` → `ch1_boss_intro` → Remnant boss (`clearing`) →
`ch1_boss_outro` → Banner Road → `ch1_briarford` (Alba, first meal,
register) → `ch1_close` (night, roof/bed) → chapter-complete card.
Plus the systems the spine touches: movement/dash, Dual Blades basics,
Dawnbrand, sanctuary heal/repair/save, death→last sanctuary, HUD,
dialogue box, pause/settings, title/continue.

**Should** = completes the already-authored explorable West loop around
that spine (Millow, Veywatch exterior, graves, corruption-front edge,
Aldenmere approach vista + sealed gate, wilds ruin) at production quality,
with **no new story, speaking characters, quests, or bosses**. Should items
may ship after the Must gate only if the placeholder inventory for the
*shipped* area is still zero — i.e. either finish them or fence them out
of the Chapter 1 build; never ship them as placeholders labelled final.

**Out of scope for Chapter 1** (do not author): Sword/Scythe/ultimate art
beyond locked HUD icons; Gate-Widow of Aldenmere (Ch.2 boss) and Aldenmere
interior; Captain Vey as speaking character; Selene/Corvin; side quests;
dungeons; rare-variant hunting systems beyond the visual overlay (C-06);
minimap and difficulty presets [Open in story-asset-list]; weather/
time-of-day system (one authored night state for `ch1_close` only);
side-camera/profile art (parked).

### 0.1 Scope-budget ledger (eclipsia_game_dev caps)

1 manifest entry = 1 authored production deliverable; frames/directions
inside a set do not multiply it; a palette/material variant is 1 entry.

| Category | Cap | Must | Must+Should | Note |
|---|---|---|---|---|
| New production entries, this pass (env/VFX/UI/audio/level only) | ≤100 | 41 | 45 | Characters deferred, not counted in this pass |
| Environment prop/tile families | ≤12 | 12 | 14 | ⚠ Should env (E-13/E-14) exceeds sub-cap: reuse village kit as material variants and get a coordinator budget decision, or defer Millow/Veywatch dressing. See §11 |
| VFX sets | ≤4 | 4 | 4 | Boss/ambient folded into V-02/V-03/V-04 |
| Music tracks | ≤1 | 1 adaptive track w/ stems | 1 | Sanctuary/Briarford/boss are stem arrangements of the one track, not new tracks (§8) |
| SFX sets | ≤12 | 12 | 12 | Ambience beds counted inside SFX sets (§8) |
| New speaking characters | ≤2/chapter | Nia, Maren, Alba debut speaking in Ch.1 dialogue | — | ⚠ 3 debuts vs ≤2 cap: all three are canon Ch.1 cast (dialogue authorised); flag for coordinator ledger, cut nothing canon. See §11 |
| New enemy families | ≤2/chapter | 4 roles already placeholder-authored (swarm/frontline/rusher/shield) | — | ⚠ Roles ≠ families: spec treats them as 1 remnant-soldier family in 4 role silhouettes (§3). If counted as 4 families, needs budget decision |
| Bosses | ≤1 main | 1 (Remnant) | 1 | OK |
| Sanctuaries | Ch.1: 1 | 1 (first sanctuary) | 1 | Banner Road / Aldenmere-approach shrines are [Proposal] for later chapters; Ch.1 gets at most a non-functional mile-shrine prop (E-09), no second sanctuary service |

---

## 1. Global production standards (apply to every row below)

| Standard | Value |
|---|---|
| Camera | Fixed isometric dimetric, 2:1 ground diamond. No side/profile art |
| PPU | **Two locked standards (2026-12-26 HD approval):** characters/tiles/UI/VFX **PPU 48** (72 px = 1.5 u); HD detailed-pixel props **PPU 128**, foot pivot (0.5, 0.02), one declared world height per prop kind, scale = declared ÷ (heightAbovePivotPx ÷ 128), never per-instance; effective density = heightAbovePivotPx ÷ declared height must be **110–240 px/unit** (HD amendment, Neonyne approved 2026-12-26; measured spread of the 10 HD props 124–232 — see QC-RUBRIC §2.1). Point/nearest, no compression, 1× PNG, no JPEG/bilinear. **Known gap:** Elyra (PPU 48) vs HD props (PPU 128) pixel-density mismatch — QC proposed Elyra ≈192 px tall; not done/approved, decide before next character batch. Never claim one PPU game-wide |
| Hero body / cell | Elyra body **48×72 px in 96×128 px cell**; wide skill poses 128×160 cell. Foot-centre pivot stored in metadata (Elyra v3: pivot 0.5 / 0.125), never eyeballed |
| NPC body / cell | 44–56 × 68–80 px body in 96×128 cell, foot-centre pivot (0.5 / 0.125) |
| Small enemies | 32–48 px tall body in 96×128 cell (matches current placeholders), foot-centre pivot |
| Boss | Silhouette-scaled; Remnant cell 192×256 (matches placeholder), foot-centre pivot, footprint radius 0.8–1.1 u |
| Ground tile | **96×48 px diamond** (matches current placeholder tiles), pivot centre (0.5 / 0.5), no per-tile outline, seamless edges, identical diamond shape before surface detail |
| Props | Footprint declared in tiles + anchor + collision role (walkable / blocking / occluder) **before** art; foot-box collision only, foot-Y sorting, multi-tile props sort by front-most occupied tile; 3D-like volume/depth inside the iso sprite ("doesn't feel flat"); Sculta-first for props, Blender fallback only if Sculta blocked; pilot 3 props for review before batching |
| Directions | 16-dir facing, fixed order `E,ESE,SE,SSE,S,SSW,SW,WSW,W,WNW,NW,NNW,N,NNE,NE,ENE` (22.5°). Elyra + Remnant boss: **16 authored, never mirrored**. Nia/Maren/Alba + enemies: 8 authored (data format still supports 16); mirror 5→8 only after asymmetry audit, light must not flip. Back view has no face |
| Frame budgets /direction | idle 4–6, walk 6 (100–140 ms/f), run 6–8, dash 3–5, basic melee 4–6/hit, skill 6–10, hit react 2–4, death 6–10, interact 4–8; held pose ≥80 ms. Player anticipation tiny; enemy anticipation long/clear |
| Outline / shading | PPU 48: selective 1 px dark-plum outline (`#1A0F24` [Proposal hex, from first-area checklist]); no pillow shading, gradients, blur or AA inside sprites; 3–4-value hue-shifted ramp per material. **HD props (PPU 128) exception (Neonyne approved 2026-12-26, QC-RUBRIC §2.1):** painterly detailed-pixel gradients/many colours allowed, no colour-count cap; instead binary alpha (0 semi-transparent px), point/no-compression import, declared world height, effective density 110–240 px/unit, deliberate dark edge/value separation. One locked light above/front-left, never flips on mirror, both tiers |
| Palette discipline | Backgrounds narrower in value/saturation than characters; no new colour for one pose/skill/enemy without palette approval; elements strong contrast, must not blend; colour never carries critical info alone (pair shape/icon/motion/label); gameplay-critical shapes ≥3:1 local value contrast; UI text ≥4.5:1 (dialogue body target ≥7:1) |
| Signal colours (one meaning per hue) | Gold = sanctuary/safe · purple/black-violet = corruption (Elyra dress lining only, never decoration/curtains) · navy + red cross = church/route guidance · coral/red pulsing edge = enemy telegraph · white = Elyra's crystals · warm white-gold = Radiance. Audited in greyscale + colour-vision simulation |
| Identity process | Concept picture first → Neonyne approval → identity sheet (5 anchors: silhouette dimensions, grid/cell/foot row, palette hex ramps, face-module coordinates, 1–3 signature details + mirror policy; do-not-change vs allowed-variation) → cardinal turnaround (S/E/N/W) approved → diagonals → batch. One construction per character: reuse parts/cels, expressions are face-module swaps only, never generate poses independently |
| Cast consistency gate | Whole cast side by side at same scale (proportions, head size, pixel density, outline, face/eye language, palette, light) on **white, light marble, dark, and battlefield** backgrounds, actual size + enlarged, before any set is called production or enters the Final Assets Space. Sprites must present well on white/light, not only in scene |
| Performance | 120 FPS render + 60 Hz combat sim on POCO X6 Pro 5G after 15–20 min thermal soak; ≤6 live normal enemies, ≤3 simultaneous telegraphs; pooled VFX, per-effect particle cap + lifetime recorded; telegraphs never recycled/culled or hidden under player VFX/touch zones; atlases ≤2048×2048, padding ≥4 px |
| Naming / metadata | `char_elyra_walk_se_03_<part>.png` pattern + metadata JSON per set (cell, PPU, pivot, palette, direction, mirror policy, parts, layer order, sockets, timings, identity version). Lowercase snake_case, stable IDs |
| Source / licence | Layered source kept beside export, same basename; free assets/tools/fonts only, licence recorded; CC0 only if theme-fitting and recoloured/reworked. App pipeline: LibreSprite sprites, Sculta-first props, Tiled maps, Inkscape icons, LMMS music, Audacity clean, ffmpeg capture, PIL validator/packer only |
| Labelling | Every image shown to Neonyne labelled concept / mock / contact sheet / in-game screenshot, placeholder or production, local or published |

**QC codes used in every row** (row QC = these codes + the row-specific
check in the last column):

- **QC-ID** identity sheet anchors hold in every direction/frame/state;
  per-character + cast-wide side-by-side on white/light-marble/dark/
  battlefield at actual size and enlarged.
- **QC-DIR** full direction set, constant height/pivot/palette, turn-in-place
  zero bob, no forbidden mirroring, back view faceless and still readable.
- **QC-READ** silhouette + value read at POCO actual size with HUD, 50%/25%
  shrink, greyscale, busy background, 0.7 s glance, colour-vision sim,
  low/bright light; wins over environment, loses to telegraphs.
- **QC-PAL** on-ramp colours only (HD props: QC-RUBRIC §2.1 painterly
  exception, colour count informational), locked light, outline/edge
  rule, signal-colour registry + QC-RUBRIC §3.1 quantified limits
  respected (white crystals only; purple corruption/Elyra-lining only;
  red eyes/gems/telegraph/heraldic + muted roof ≤35%; navy
  banners/signage only ≤10%), automated check: Elyra zero
  blue/teal-dominant pixels, zero red/purple crystal pixels.
- **QC-SORT** foot-Y sorting walk-tested behind/in front of tall props,
  stairs, terraces; foot-box collision hugged on every prop type; no
  clipping, no invisible walls, foreground occluders fade and never hide
  Elyra/telegraphs.
- **QC-PERF** draw calls / particles / atlas residency within budget;
  POCO thermal-soak spot-check for combat-affecting batches, numbers logged.
- **QC-A11Y** touch targets ≥64 dp (primary combat larger), safe-area /
  punch-hole / gesture-bar clear, text contrast, reduced shake/flash/VFX
  and text-scale variants, shape+label backup for every colour cue.
- **QC-AUD** every gameplay sound has a visual counterpart; loudness-matched,
  loop-seamless where looping, no voice, licence/seed+params recorded.
- **QC-INT** swaps onto the greybox slot with no pivot/scale/sorting change;
  placeholder retired only after independent-QC final promotion (device where applicable); placeholder inventory
  decremented; metadata JSON validates; in-game screenshot at phone size.

**Target path convention:** production exports under
`~/workspace/Eclipsia/Assets/Presentation/Production/<Category>/…`
(audio: `~/workspace/Eclipsia/Assets/Audio/…`, UI: `…/Production/UI/…`);
layered sources + identity sheets + contact sheets under
`~/workspace/ruinlight-design/chapter1-assets/source/<Category>/…`.
Paths below give the Unity export target; source mirrors it.

**Working palette hexes** are [Proposal] — sampled by eye from production
Elyra v2 / shrine v2 previews, to be locked by sampling the actual PNGs at
identity-sheet approval. They are not canon until locked there:
black armour `#17131F`–`#2A2438`, gold trim `#D9A441` / highlight `#F2C14E`,
purple lining `#5B21B6`–`#7C3AED` (Elyra lining only, never curtains/decoration), red gem/eyes
`#D7263D`, white hair/crystal `#F4F1EA`–`#FFFFFF` with pale grey-blue
shadow ramp (shadow only, never a blue field), skin `#F6D7C3` ramp,
corruption black-violet `#1E1033`–`#6D28D9` with sickly magenta edge,
telegraph coral `#FF5A4E`, sanctuary gold light `#FFD98A`, navy banner
`#1E2A5A` + red cross `#C1272D`, warm cracked stone `#B08968` ramp,
white marble `#E8E2D4` ramp, reclaim green `#5A7D3C` ramp.

---


## 2. DEFERRED — all character art (not in this pass)

**Scope change (Neonyne, 2026-12-26): don't make characters. Assets/level
only.** Every character/cast/enemy/boss character-art item below is
**DEFERRED / not in this pass**. Existing character placeholders stay as
they are and must remain labelled placeholder — this pass does not make
them production, and the Chapter 1 placeholder inventory therefore does
**not** reach zero until a later character pass. Do not batch, concept, or
"quickly finish" any of these under this spec.

| Deferred item | What stays for now | Identity lock retained for the later pass |
|---|---|---|
| Elyra completion (16-dir, run/dash/combat/hit/death/interact/sit/sleep/wake, damaged overlay) | Production **v3 colder/less-gold** 8-dir idle×2 + walk×4 (Neonyne approved; v2 replaced) + placeholder combat presentation | §26 v3: short white bob, half-lidded red eyes, flat mouth, thin gold halo circlet + red forehead gem, round gold ear units, black segmented armour dress, **matte gunmetal/silver trim, gold only as muted antique accents (halo/ears/belt clasp)**, purple lining only, red chest gem, mechanical gloves/legs, **WHITE crystals only**. Human-look/low-health robot reveal = candidate only, not integrated/canon, shards separate layer never baked/covering face/core, 48×72 body in 96×128 cell, PPU 48, pivot 0.5/0.125, 16 authored never mirrored. Full 109-frame plan (16-dir idle/turnaround, run, dash, combat, hit, low-health, death, interaction) remains deferred |
| Nia (sprite, follower, basket, sit/eat) | Placeholder 8-dir idle/walk | Young Briarford girl, herb-run gear, clearly smaller/younger than Elyra/Maren; concept-first later |
| Maren Holt (sprite, follower, healer kit) | Placeholder 8-dir idle/walk | Man, travelling healer, pre-corruption only in Ch.1; concept-first later |
| Sister Alba (sprite, serve/register) | No sprite; dialogue marker only | Briarford priestess, first meal/register; concept-first later |
| Portraits + expressions (Elyra/Nia/Maren/Alba) | None; dialogue box reserves the zone | Same construction as sprites; face-module swaps only |
| Ambient Briarford villagers | None | Shared-parts kit, lower contrast than named cast |
| Enemies: swarm / front-line / rusher / shield remnants | Placeholder 4-dir idle/attack each, 96×128 cell | One remnant-soldier family, 4 role silhouettes; telegraph shapes circle/cone/line/cone; corruption black-violet, no white crystal/gold |
| Corrupted battlefield remnant boss | Placeholder S-dir idle/telegraph/attack, 192×256 cell | Banner shroud, dragging left side, corruption weak point; 16-dir never mirrored later |
| Rare-variant overlay | None | Subtle glow/shape only; no marker/nameplate/outline/sting |

**Consequence for this pass:** environment/VFX/UI/audio must be readable
*around* placeholder characters — value/saturation hierarchy (§1) still
applies, and no environment batch may bake in character silhouettes,
shadows shaped like a specific character, or portrait art. Contact
shadows, telegraphs, shard/weapon VFX, and HUD/dialogue frames **are** in
scope (they are level/VFX/UI assets, not character art).

---

## 3. Environment — tiles & props (14 families: 12 Must, 2 Should)

West identity [Canon]: warm cracked stone, white marble ruins with vines,
golden shrine, navy banners with red cross, green reclaiming grass,
purple corruption pools. Style reference:
`~/workspace/ruinlight-design/first-area-style-reference.webp`.
Every prop: footprint (tiles) + anchor + collision role declared before
art, foot-box collision, foot-Y sorting (multi-tile = front-most tile),
contact shadow separate (never baked), 3D-like volume in iso sprite,
Sculta-first (pilot 3 props for review before batching), one locked
light above/front-left. Tiles: 96×48 diamond, pivot centre, seamless,
no per-tile outline, 3+ terrains panned together without seams,
autotile transitions counted before painting (47-tile scheme default
where corners need it; interior variants seeded by cell hash, never
re-rolled on reload).

| ID / asset family | Purpose / scene (West-map zone) | Dims / cell / PPU / pivot | Variants / states / frames | Palette / identity locks | Contrast (light / dark) | Status | Pri | Target path | QC + row check |
|---|---|---|---|---|---|---|---|---|---|
| **E-01 Battlefield ground tiles** — cracked earth, dirt/mud, dead grass, crater floor/rim edge, gravel/rubble scatter decals | `crater` wake + teach, `approach` first combat, `clearing` arena floor. Combat floor quiet/mid-dark so telegraphs win | Tile 96×48, PPU 48, pivot centre. Decals 48×24–96×48, pivot centre | Cracked earth ×3, dirt/mud ×2, dead-grass overlay ×3, crater centre/edge ×2, scatter decals ×4. Autotile edge set to E-02/E-08 | Warm cracked stone ramp, desaturated; crater slightly darker/cooler centre. No purple (corruption is E-05), no gold (sanctuary), no coral (telegraph) | Mid-dark value band: placeholder characters + coral telegraphs read on it; lightest/darkest floor test pair included for QC-READ. On white/light screens tiles keep warm mid-value, never blow out | Placeholder tiles exist (`tile_crater*`, `tile_cracked_stone*`, `tile_dirt_path`) | Must | `Production/Environment/TilesBattlefield/` | QC-READ/PAL/SORT/PERF/INT + seamless pan test, no tiling repeat visible at phone size, combat floor passes telegraph-over-floor contrast |
| **E-02 Road / causeway / ford tiles** — Exodus roadbed, Banner Road, causeway band, ford stones + shallow water edge, broken-road pieces | Route guidance without arrows: `causeway` resonance corridor, `banner_road` to Briarford, ford crossing fork | Tile 96×48, PPU 48, pivot centre. Ford stones prop 96×64, foot pivot 0.5/0.125, blocking/walkable per stone declared | Road straight/corner/worn ×3, causeway edge ×2, ford water edge ×2 + stones ×3, broken pieces ×3. Water: 2-frame shimmer max, pooled | Pale worn stone, lighter than E-01 (path = brightest ground, guidance by value); water muted blue-grey — region water only, never on Elyra, never signal colour | Path value step above surrounding ground in greyscale (guidance survives colour-vision sim); water darker than ford stones so stepping route reads; no telegraph-coral or sanctuary-gold accents | Placeholder (`tile_road`, `tile_field`) | Must | `Production/Environment/TilesRoad/` | QC-READ/PAL/SORT/INT + uncoached route test: path legible at every fork, ford walkable stones vs blocking water unambiguous |
| **E-03 Sanctuary terrace kit** — marble plaza tiles, retaining walls, stairs, terrace edges, balustrade fragments | `sanctuary` terrace (band 1), `clearing` terrace (band 2), stairs between bands; breather + boss arena structure | Tile 96×48; wall module 96×96 (1 tile wide, height in 0.5 u steps); stairs 96×96; PPU 48; tiles pivot centre, walls/stairs foot pivot 0.5/0.125, blocking except stair walkable lane | Marble plaza ×2 + worn ×1, retaining wall straight/corner/end, stairs up-left/up-right, terrace edge lip, broken balustrade ×2. Height-band lift matches `IsoMath`/`HeightBandLift` | White marble ramp + warm stone trim, vines (E-08) as separate overlay, gold only as thin inlay line (sanctuary signal, sparing). No purple (shrine v3 has none either, E-04) | Lightest ground in chapter — placeholder Elyra black dress + enemies must still read on it (dark outline does the work); wall faces mid-value so terrace height reads in greyscale; stair lane lightest | Placeholder (`tile_sanctuary_marble*`, `prop_stairs_terrace`, `prop_terrace_edge`) | Must | `Production/Environment/SanctuaryTerrace/` | QC-READ/PAL/SORT/INT + walk behind/in front of every wall/stair, no clipping, height band unambiguous at 50% shrink |
| **E-04 Sanctuary shrine (landmark prop)** | First sanctuary: Dawnbrand resonance, heal/repair/save anchor, region landmark visible from crater exit. Gold = safe | **Superseded (2026-12-26 HD approval):** HD shrine 354×512 @ **PPU 128**, foot pivot (0.5, 0.02), declared world height 4.0 u main (scale 1.03). The 192×256 @ PPU 48 v3 set is a replaced set. **Blocking footprint 2.4×1.6 u on record** (wins over earlier 3×2: matches authored Gate1A + banner-road shrine props and the 176px base diamond, pivot 0.5/0.2266); interact/rest radius 2.5 u in front (SanctuaryService.Radius) | **Delivered (2026-12-26 HD fix pass; FINAL by independent QC regrade):** state-specific HD visuals — `sanctuary_shrine_hd_idle/resonance/secured.png` (354×512 @ 128 PPU, same canvas/pivot as canonical) loaded by `ProductionArt.SanctuaryShrine(state, frame)`; candle flicker is a subtle scale/alpha pulse in `ShrineStateView`, not per-frame files. Canonical fallback if a variant is missing; replaced v3 frames never swapped back in. No corrupted state in Ch.1 | [HD FINAL by independent QC 2026-12-26, QC-RUBRIC §13] black/antique-gold arch, navy/black curtains (purple removed in HD fix pass; purple = corruption/Elyra lining only), **white crystal**, navy banners red cross, white marble steps, vines, candles | Highest-value landmark: white crystal + gold vs dark battlefield and vs white sky/light screens (dark arch holds silhouette on white; crystal glow + candles hold it on dark). Must be findable in 0.7 s glance from crater exit | **HD FINAL** integrated (Production/SanctuaryShrine/sanctuary_shrine_hd.png + Resources copy byte-identical); state variants final with the kind; sorting walk-test evidenced, per-asset device n/a (static prop), POCO scene gate owed; Final Assets-eligible (Space add = coordinator) | Must | `Production/SanctuaryShrine/` (extend existing) | QC-READ/PAL/SORT/PERF/INT + PPU decision recorded in metadata; shrine never occludes Elyra/telegraphs at interact position; states readable without colour alone (crystal brightness + candle count) |
| **E-05 Corruption ground & pools** — darkened ground, pools, spikes/crystals, corrupted props, front edge | Danger language: pools in `approach`/`clearing`, corruption front western boundary (diegetic wall, never invisible), boss arena hazards | Tile 96×48 (darkened ground); pool decal 96×48–192×96 pivot centre; spike/crystal prop 96×128 foot pivot, blocking; PPU 48 | Darkened ground ×3, pool small/large ×2 (slow pulse 4 f), spikes ×3, corruption crystal ×2, front-edge wall segment ×2, cleansed/scarred variant (grass through stone, scar remains) for post-boss sanctuary area | Black-violet `#1E1033`–`#6D28D9` + sickly magenta edge. **Never** Elyra white, never Radiance gold, never telegraph coral, never Void indigo-black-with-white-rim (later form). Corruption is not an element — no element icon language | Darkest ground + saturated violet edge: danger reads on pale marble and warm stone; on dark ground the magenta edge + pulse carries it. Pool edge must never read as telegraph shape (irregular organic edge vs geometric telegraph) | Placeholder (`tile_corruption_ground`, `prop_corruption_pool`, `prop_crystal_corruption`) | Must | `Production/Environment/Corruption/` | QC-READ/PAL/SORT/PERF/INT + greyscale: pools still darkest shapes; hazard contract (damage/blocking) matches visuals exactly, tested hugging every pool |
| **E-06 Marble ruins kit** — columns (whole/broken), walls, arches, gate pylons, plaza fragments, clearing pillars | `approach` cover rhythm, `clearing` 4 pillars (boss arena landmark), Aldenmere approach vista + sealed gate read (Ch.1: approach only, gate closed) | Column 96×192–200, broken 96×120; wall 96×128; arch/gate pylon 192×256; PPU 48, foot pivot 0.5/0.125, blocking, occluder-fade capable | Column whole ×2, broken ×2, fallen column segments ×2, wall straight/corner/broken, arch ×1, gate pylons ×2 + sealed gate doors (closed state only in Ch.1), clearing pillar ×1 (×4 placed, 1–2 damage variants) | White marble ramp, warm stone trim, vine overlays (E-08), navy banners (E-09) hung separately. No throne/crown language (Aldenmere has no king) | Pale marble vs mid ground: columns are vertical value accents; shadow side mid-grey so they read on white/light and don't blow out; foreground columns fade (V-04) rather than hide combat | Placeholder (`prop_column*`) + authored greybox gate/pylons | Must | `Production/Environment/MarbleRuins/` | QC-READ/PAL/SORT/INT + four-side + diagonal-corner sorting walk-test; sealed gate reads closed/locked without UI text; gate line cannot be walked around visually or physically |
| **E-07 War remains props** — helmets, shields, broken weapons, wagon, armour pieces, soldier remains clusters, stakes/markers | Environmental storytelling: wake scene ("grass grows through it", helmet set down), battlefield density without blocking combat lanes | Small props 48×48–96×96, wagon 192×128, remains cluster 96×64; PPU 48, foot pivot, mostly non-blocking decals, wagon/large pieces blocking declared | Helmets ×3 (1 hero helmet for wake staging, L-01), shields ×3, weapon fragments ×4, wagon whole/broken ×2, armour pieces ×4, remains clusters ×3 (non-graphic, armour-covered), stakes ×3. Flip-safe check per piece | Rusted steel, dull bone, faded cloth, weathered wood ramps; faded navy/red-cross only torn/dirty. No gore, no fresh blood red (red is Elyra gems/telegraph family — keep remains desaturated) | Low saturation, mid-dark: dressing never out-contrasts characters/telegraphs; hero helmet slightly lighter + grass accent so the wake beat reads. On white, outline + rust value hold shape | Placeholder partial (`prop_wagon`, `prop_rubble`, `prop_grave`) | Must | `Production/Environment/WarRemains/` | QC-READ/PAL/SORT/INT + combat lanes left clear in placement audit; remains tone check (non-graphic) at actual size |
| **E-08 Vegetation reclaim kit** — grass tufts, shrubs, vines, moss, trees (living/dead), orchard trees, herb bundles, flowers | Nature reclaiming ruins/battlefield; Briarford orchard/green safe ground; dead trees in graves/corruption; herb-run story prop | Tuft 48×48, shrub 96×96, vine overlay 96×128, tree 128×192–256, PPU 48, foot pivot; trees occluder-fade, tufts non-blocking | Tufts ×4, shrubs ×3, vines ×2, moss ×3, living tree ×2, dead tree ×2, orchard tree ×1 (+fruit variant), herb bundle ×2 (carried/placed), flowers ×2 sparing. Wind sway 2 f max on trees/banners only, pooled, first cull layer | Reclaim green ramp, desaturated vs characters; dead trees grey-brown; flowers one restrained accent (never telegraph coral, never sanctuary gold). Herb bundle readable green+twine | Green mid-value vs warm stone (hue + value step); trees dark canopy vs pale marble, pale trunk highlights vs dark ground; foreground trees fade, never hide telegraphs | Placeholder (`prop_tree`, `prop_bush`, `prop_grass_tuft`, `tile_grass*`) | Must | `Production/Environment/Vegetation/` | QC-READ/PAL/SORT/PERF/INT + placement: no random scatter, every cluster serves guidance/cover/story; sway culled first under thermal ladder |
| **E-09 Route guidance kit** — navy banners (standing/hung), signposts, mile shrines, road markers, ford markers | Guidance without arrows: banner line sanctuary→Briarford→Veywatch, decision-point framing, landmark sightlines | Banner 96×184 (matches placeholder), signpost 64×96, mile shrine 96×128; PPU 48, foot pivot, blocking (banner pole) / non-blocking declared per piece | Standing banner ×2 (1 sway 3 f), hung banner ×1, torn banner ×1, signpost ×2 (blank/carved marks — no readable text texture), mile shrine ×1 (non-functional in Ch.1, no sanctuary service), marker stones ×2 | Navy `#1E2A5A` + red cross = church/route guidance, used **only** for guidance/church, never decoration elsewhere. Gold trim minimal. Torn variant for battlefield, intact for road/village | Navy is darkest saturated shape vs pale road/marble and green; red cross is the accent but shape (banner silhouette) carries guidance in greyscale | Placeholder (`prop_banner_navy`, `prop_banner`) | Must | `Production/Environment/RouteGuidance/` | QC-READ/PAL/SORT/INT + attractor audit: from each POI arrival one next pull visible (banner line/shrine gold/tower/gate); reserved-accent audit — no navy/red-cross decor off-route |
| **E-10 Briarford village kit** — houses, village shrine (small), fences, stalls, well, orchard props, plaza tiles, ford bank | `briarford` settlement (dense): Alba's home exterior, first-meal arrival, Nia's ordinary life. Safe/warm wonder-gradient anchor | House 256×256–384×320 (footprint declared in tiles), fence segment 96×64 repeatable, stall 128×128, well 96×96, plaza tile 96×48; PPU 48, foot pivot, houses blocking + roof occluder-fade | House ×3 variants (Alba's distinct: warm light window, herb garden), village shrine small ×1 (not a sanctuary service), fence straight/corner/gate, stall ×2, well ×1, crates/barrels/sacks ×3, plaza tile ×2, dirt yard tile ×1. Rooftops: iso roof included in house sprite [Open in story list — Ch.1 needs exterior read only] | Warm wood/plaster/thatch ramps, green accents, one navy banner max (E-09). Alba's house warmest window light (gold, but small — sanctuary gold stays the shrine's signal) | Warm mid-values vs green/plaza; roofs darker than walls so settlement reads as shapes from distance; windows lightest accents at dusk/close. On white, roof outline holds | Placeholder west sheet houses (Briarford/Millow/Veywatch variants) | Must | `Production/Environment/Briarford/` | QC-READ/PAL/SORT/INT + dense-settlement greybox fit: doors/paths/interact points match authored footprints, no house occludes Alba marker/ford route |
| **E-11 Alba's house interior / first-meal set** — table, benches, soup pot/bowls, bread, register book + desk, bed, door, hearth, shelves | `ch1_briarford` meal + register, `ch1_close` roof/bed/door-that-closes. Staging: exterior cutaway vs interior scene is [Open] — assets serve either; do not author a second house | Table 192×96, bench 128×64, pot/bowls/bread 32×32–64×48 tabletop props, register 64×48, bed 128×96, door 96×160, hearth 128×160; PPU 48, foot/tabletop pivot declared per piece, table/bed/hearth blocking | Table set ×1, soup pot (steam 3 f, V-04) + bowls ×4 + bread ×2, register open/closed ×2, bed made ×1, door open/closed ×2, hearth lit ×1 (flame 3 f), shelves/jars ×2, rug tile 96×48 ×1, floorboards tile 96×48 ×2 | Warm interior wood, cream cloth, soup warm amber (food, not sanctuary gold signal — keep saturation food-like), register pale pages + dark cover. Ordinary, not magical: no crystal/gold-glow language | Interior darkest warm ground in chapter; tabletop props lightest accents so meal reads; register pages pale vs dark desk. Night state (L-04) dims all but hearth/window | Missing (meal staged on markers) | Must | `Production/Environment/AlbaInterior/` | QC-READ/PAL/SORT/INT + sit positions at table match dialogue staging; soup/register readable at actual size; door closed state reads "closes from inside" |
| **E-12 Graves & memorial kit** — grave stones, memorial terrace pieces, grave flowers, dead-tree pairing, corruption-front boundary dressing | `graves` quiet POI (optional loop, knowledge/view reward, no quest UI), battlefield dead made visible; corruption-front edge dressing | Grave 48×64–96×96, memorial slab 128×96, terrace pieces reuse E-03; PPU 48, foot pivot, blocking declared | Grave stones ×4 variants, memorial slab ×1, grave flowers ×2 (reuse E-08 flowers, variant), broken marker ×2, front-boundary corrupted stakes ×2. **No Nia grave** (Ch.3+, do not author), no Briarford grave layer in Ch.1 | Weathered pale stone, moss, desaturated; names not readable texture (carved marks only). Quiet palette — lowest saturation in chapter | Pale stones vs dark graves ground (`tile_graves_ground` placeholder); memorial is the one vertical accent. Must not read as sanctuary (no gold) or telegraph (no coral) | Placeholder (`prop_grave`, `tile_graves_ground`) | Should (Must if graves zone ships in Ch.1 build) | `Production/Environment/Graves/` | QC-READ/PAL/SORT/INT + curiosity contract: arrival pays off (view/lore prop/sightline to pool line), no empty lure |
| **E-13 Millow variant kit** — mill wheel, silos, tally board, fields/farm props | `millow` village loop, herb-run origin. Reuse E-10 houses/fences as material variants | Mill 256×320, silo 128×256, tally board 96×96, field tile 96×48; PPU 48, foot pivot, blocking | Mill ×1 (wheel slow rotate 4 f or static [Proposal static + sway cull]), silo ×1, tally board ×1, crop rows tile ×2, hay bales ×2, cart ×1 (reuse E-07 wagon variant) | Same village family, cooler/rougher material swap; fields green-gold crop (food/field, not sanctuary signal — keep matte) | Mill silhouette is Millow landmark vs fields; silos pale verticals. Distinct from Briarford by silhouette, not just palette | Placeholder west sheet variant | Should ⚠ env sub-cap (see §0.1) | `Production/Environment/Millow/` | QC-READ/PAL/SORT/INT + budget decision recorded before batch; no Tomas Reed character/quest assets (one-scene local, later) |
| **E-14 Veywatch / Aldenmere-approach dressing** — palisade, watch tower, register post, approach rubble/pools dressing, vista framing | `veywatch` exterior foreshadow (access in Ch.1 [Open]), Aldenmere vista precinct post-boss, sealed gate approach | Palisade segment 96×128 repeatable + gate 192×160, tower 192×384, PPU 48, foot pivot, blocking, tower occluder-fade | Palisade straight/corner/gate, tower ×1, register/notice post ×1 (no readable text), approach rubble ×3 (reuse E-07), vista framing columns reuse E-06. No Captain Vey, no scout characters (deferred), no Gate-Widow anything | Church-order palette: navy banners (E-09) + pale stone + dark wood; guarded-but-not-evil read — orderly, maintained, not corrupted. Aldenmere approach: marble + corruption pools contrast | Tower darkest vertical vs sky/marble — east landmark from Briarford; palisade mid-dark line vs grass. Vista: gate + pools read as wonder→fear peak | Placeholder west sheet + greybox | Should ⚠ env sub-cap; Aldenmere gate/pylons themselves are Must inside E-06 | `Production/Environment/VeywatchApproach/` | QC-READ/PAL/SORT/INT + Ch.1 access decision (open vs foreshadow-only) recorded; no invisible-wall fencing — palisade/gate are the diegetic barrier |

---

## 4. VFX (4 sets, all Must — sub-cap is 4, nothing may spill into a 5th)

Colour language [Canon]: Elyra shards **white**; Radiance warm
white-gold; telegraph coral/red + pulsing edge; heal/repair/sanctuary
soft gold; corruption black/violet ≠ Void ≠ white crystals. Player VFX
never obscure enemy telegraphs. Every effect: pooled, per-effect particle
cap + lifetime recorded, reduced-flash/VFX variant, shape/motion backup
for colour. Flipbooks at PPU 48, pivot centre unless socket-anchored;
no gradients/blur except glow/shadow sprites; integer-pixel motion.

| ID / set | Contents (purpose / scene) | Dims / cell / PPU / pivot | Frames / timing | Palette / identity locks | Contrast (light / dark) | Status | Pri | Target | QC + row check |
|---|---|---|---|---|---|---|---|---|---|
| **V-01 Elyra crystal & Dual Blades** | Shard orbit/idle bob (separate rig layer over placeholder body), cracked/dim shard state (wake/found), resonance brighten edge-first + divide into two blade lines (`ch1_sanctuary`), Dual Blades weapon (2 segmented white blades, 3–4 segments each, gaps visible), basic 4-hit arcs + finisher cross, **Dawnbrand Arc** two crossing Radiance arcs, dash trail/afterimages (≤6 ghosts), core-glow overlay, repair regen motes, hit/low-HP crystal dim, death dissolve-to-sanctuary transition | Shard 16×24–24×36; blade 64×96; arc flipbooks 128×128 (wide 160×128); PPU 48, socket pivots (shard_orbit_center, hand_near/far, core) | Orbit procedural pixel-snapped, follow-through lag 1–2 f settling 3→2→1→0 px; assembly/morph 0.35 s (21 ticks) break-apart→orbit→reassemble; basic arcs 4–6 f/hit synced to chain 0.92 s; Dawnbrand 6–10 f (startup 12 / recovery 18 ticks); dash 3–5 f. Twinfall Cross / Radiant Waltz flipbooks: **Should** (Skill 2/3 are crystal-upgrade unlocks; author only if reachable in Ch.1, else locked icon only F-07) | **White crystal** with pale grey-blue shadow ramp + dark-plum outline; Radiance edge warm white-gold only on arcs/skill, idle blades white. Never red/purple crystal, never corruption violet, never Ember orange/Void indigo in Ch.1 | White shards/arcs need outline + shadow ramp to survive white marble/light screens; on dark ground white is the brightest player element but telegraph coral still outranks it (saturation + pulse). Arcs translucent core, opaque edge | Placeholder crystal-form sheet only (labelled placeholder, not Final Assets) | Must (Twinfall/Waltz Should) | `Production/VFX/CrystalDualBlades/` | QC-READ/PAL/PERF/INT + automated zero red/purple in shard/blade pixels; shards never cover face/core in any facing; arcs never hide telegraph under them (overlap test) |
| **V-02 Combat feedback & telegraphs** | Telegraph shapes circle/cone/line/ring/targeted marker (drawn radius = true radius), hit sparks (normal/weakness/resist — shape+weight differ, not colour alone), enemy hit flash, stagger stars/break, shield block spark + guard-break, analysis highlight, damage-number font/atlas (F-07), boss telegraph set (larger shapes, same language), pickup/XP/material motes, level-up burst | Telegraph decals scalable vector-shape sprites 96×48 base diamond-true, PPU 48, pivot centre, ground-projected; sparks 48×48–96×96 | Telegraph pulse edge ≥0.45 s floor, ≤3 simultaneous, never recycled/culled; hit spark 3–5 f; weakness = larger starburst + ring, resist = small dull thud shape; analysis = outline sweep 6 f | Telegraph coral `#FF5A4E` fill translucent + opaque pulsing edge; weakness warm gold-white, resist grey; analysis pale cyan-white outline [Proposal — must not become a signal colour elsewhere]. No corruption violet for player feedback | Telegraph is highest saturation on any floor (E-01 dark, E-03 pale marble, E-05 violet pools — coral vs violet must separate by hue+shape+pulse, tested colour-vision sim). Hit feedback readable on white and dark | Placeholder shapes in greybox code | Must | `Production/VFX/CombatFeedback/` | QC-READ/PAL/PERF/A11Y/INT + drawn-vs-true radius measured in game; 3-telegraph + full player VFX overlap screenshot at phone size; reduced-flash variant still telegraphed by shape |
| **V-03 Sanctuary & corruption world** | Shrine idle glow + candle glow, resonance light answer (before touch), heal/repair/save/cleanse pulses, safe-area boundary read, sanctuary-secured steady light, corruption pool pulse/bubbles, corruption particles/rift wisps, boss corruption surge + defeat dispersal, resonance gate open/closed read (L-02), death→sanctuary fade (no respawn explanation in UI/art) | Glow sprites 96×96–256×256 soft (glow exception), pool pulse decals match E-05 sizes, PPU 48, pivot centre/shrine crystal socket | Idle glow slow breathe 8 f loop; resonance build 10–16 f synced to dialogue stage beats; heal/save pulse 6–10 f; pool pulse 4 f loop; defeat dispersal 10+ f. All pooled, caps recorded | Sanctuary soft gold `#FFD98A`; corruption black-violet + magenta edge; gate resonance white-gold (Radiance family). Gold never used for corruption, violet never for sanctuary — the two must never swap or blend | Gold glow on white marble: warm halo + darker shrine arch behind it; on dark battlefield gold is the safe landmark. Violet pools on pale stone darkest shapes; magenta edge on dark ground | Missing production; placeholder shrine/pool sprites | Must | `Production/VFX/SanctuaryCorruption/` | QC-READ/PAL/PERF/INT + safe boundary readable without colour (ring shape + icon F-06); resonance timing matches dialogue triggers, fires once, skip-safe |
| **V-04 Ambient & staging** | Dust motes, falling leaves, grass/banners sway support particles, soup steam, hearth flame/glow, ford water shimmer/splash, foreground occluder fade masks, contact shadows (small/large, every actor/prop), cast-shadow blobs for tall props, night-close window/hearth light pools (L-04), chapter title-card backdrop treatment (F-05) | Shadow ellipse 64×32 / 128×64 soft, pivot centre; particles 8×8–24×24; fade mask per occluder class; PPU 48 | Ambient loops pooled, **first cull layer** under thermal ladder; steam/flame 3 f; shadow static (direction-independent, never baked into sprite) | Ambient desaturated warm/green; shadows neutral dark-plum translucent; hearth warm amber. Nothing ambient may use telegraph coral, sanctuary gold at signal strength, or corruption violet | Ambient lowest contrast in scene — mood only, never guidance; contact shadows ground every placeholder character/prop on pale marble and dark earth alike | Placeholder shadows exist; rest missing | Must (ambient particles Should if thermal budget tight) | `Production/VFX/AmbientStaging/` | QC-READ/PAL/PERF/SORT/INT + thermal soak with full ambient on; occluder fade never hides Elyra/telegraphs; shadows present under every placed prop in screenshot audit |

---

## 5. UI / HUD / dialogue (9 entries: 8 Must, 1 Should)

Reference canvas 2400×1080 landscape POCO, safe-area insets (L/R 64,
bottom 40, top 48, punch-hole side larger), centre third clear, targets
≥64 dp. Current HUD/dialogue are IMGUI greybox (1920×1080 match-0.5) —
layout/state rules survive, visuals are replaced. Pixel UI: 9-slice
frames, 1 px gold inner line, dark-plum outer, point filtering, integer
motion. Colour never carries state alone — labels everywhere.

| ID / asset | Purpose / scene | Dims / format | States / frames | Palette / identity locks | Contrast | Status | Pri | Target | QC + row check |
|---|---|---|---|---|---|---|---|---|---|
| **F-01 HUD kit** — HP bar (+shield overlay, LOW ≤30% pulse), repair-energy bar (cost tick at 25, READY), ultimate gauge (locked/Ch.8 reason in Ch.1), floating joystick base/knob, buttons Basic/Dash/Skill1–3/Ult/Interact/Repair, objective line, sanctuary-safe indicator | All gameplay; Form button **hidden** in Ch.1 (one form, no invisible tap target); Skill2/3 + Ult shown locked with reasons (CRYSTAL UPGRADE / CH.8) | Bars 9-slice, button faces 128×128 master @2× UI scale, joystick 192×192; ref-canvas layout per HudLayout | Per button: normal/pressed/disabled/locked/cooldown veil+seconds/ready-pop ring/denied toast with reason. Basic sublabel = Dual Blades; Skill1 = Dawnbrand. Repair denied at full HP / <25 energy with reason | Dark-plum + gold frame family; HP pale/green-white [Proposal], repair gold, ult white-violet locked-grey in Ch.1 (never corruption violet as resource colour); skill face white crystal + Radiance edge | ≥4.5:1 labels on translucent dark backing over brightest marble and darkest pool; cooldown/locked readable in greyscale (veil + text, not colour) | IMGUI greybox, self-tested layout/state | Must | `Production/UI/HUD/` | QC-READ/A11Y/PERF/INT + POCO touch test: stick+buttons multitouch, slide-off cancels, mirrored layout, centre third clear, telegraphs never under touch zones |
| **F-02 Dialogue kit** — box 9-slice, speaker plates (Elyra/Nia/Maren/Alba; stage = no plate, italic), advance chevron, choice buttons (max 3, `[Accept the name]`), skip/auto/backlog buttons + backlog panel | 9 knots, 103 lines; combat pauses, HUD hidden, sim frozen | Box 80% canvas width (1920 ref), height 272 ref, text column capped 1420 ref, body 44 ref/line-height 56, max 3 lines; choice buttons min(760, 42% safe) × 76 ref, gap 16 | Typewriter ≈45 cps + instant option, tap1 complete / tap2 advance, debounce 150 ms, advance prompt only when complete; skip applies authored default once; text-scale grows box, 3-line cap holds; +30% localisation expansion fits | Dark translucent fill ≈88%, white body text ≥7:1 target, gold speaker plate edge + per-character accent (name text always present). Stage italic muted, no plate, no quotes | Text holds on bright marble behind box (fill opacity does the work); plate names readable at arm's length phone size | IMGUI placeholder (1240×232 ref implementation; reconcile to design ref at uGUI pass) | Must | `Production/UI/Dialogue/` | QC-READ/A11Y/INT + validator PASS (`validate_dialogue.py`), pseudolocalisation +30% fits, skip/choice never soft-locks a flag, input buffer clears on segment end |
| **F-03 Title / menu / save / settings** — ECLIPSIA logo, title backdrop (West vista treatment, no character art), main menu, continue/new/load slots, settings + accessibility (remap, mirrored touch, hold/toggle, text scale, subtitles/speaker ID, reduced shake/flash/VFX, aim assist), credits | First screen, pause entry, chapter restart | Logo vector/Inkscape master + PNG exports; menu 9-slice family shared with F-01/F-02; app icon 1024×1024 master (shrine/white crystal motif, no character) | Button states as F-01; save slot empty/occupied/corrupt-safe states; settings toggles/sliders with labels | Logo white crystal + gold on dark plum; navy/red-cross sparing if used. No Elyra portrait/logo character (deferred) | Logo/menu ≥4.5:1 on title backdrop light and dark areas; icon readable at launcher size, on light/dark wallpapers | Missing production (greybox menus) | Must | `Production/UI/Menus/` | QC-READ/A11Y/INT + free/OFL font licence recorded (F-09); no paid asset; save-slot states never imply respawn lore |
| **F-04 Sanctuary menu** — heal/repair/save/skills/reset/fast-travel panel (fast travel: one sanctuary in Ch.1, shown locked/single-node honestly), corrupted-state frame variant (not used in Ch.1, frame only if free) | First sanctuary service loop; death returns here | Panel 9-slice, service icons 64×64 master (F-07 family) | Service available/denied-with-reason/confirm states; save confirmation; skill/reset entry points (tree itself F-08 Should) | Soft gold sanctuary family + dark plum; safe indicator matches F-01 | Panel text ≥4.5:1 over shrine glow/marble; denied reasons are text, not grey alone | Greybox wiring only | Must | `Production/UI/SanctuaryMenu/` | QC-READ/A11Y/INT + heal/repair/save loop playtested fresh-save; no second-sanctuary promise in Ch.1 UI |
| **F-05 Cards & transitions** — chapter title card (*Ashes of the West*), Dawnbrand/Dual Blades unlock card, naming card treatment, boss nameplate intro, chapter-complete card, death→sanctuary transition, loading screen (West motif) | Story beats; `ch1_close` currently has no chapter-complete card — this closes that gap | Full-canvas overlays, card 9-slice + icon slot; loading motif tileable E-01/E-09 treatment | Card enter/hold/exit, skip-safe; unlock card shows white Dual Blades icon (F-07), never red/purple crystal; death transition fade only, **no respawn text/explanation** | Dark plum + gold + white crystal; boss nameplate corruption-violet edge (boss identity) but text white | Card text ≥7:1 on dark overlay; readable over brightest scene frame | Missing (HUD objective text only) | Must | `Production/UI/Cards/` | QC-READ/A11Y/INT + cards fire once behind seen-flags, skip still applies effects; chapter-complete + save at close verified |
| **F-06 Boss & objective kit** — boss HP bar + phase ticks (ticks only if phases exist), enemy HP/analysis indicator, status icons (burn/shield/mark/slow/freeze shapes — Ch.1 uses shield/analysis; others icon-only), objective/threat markers, interact prompt | Remnant fight, first fight, sanctuary/meal interact points | Boss bar wide 9-slice top-centre safe area; enemy indicator 64×16; icons 48×48 master | Boss bar fill/damage-lag/empty; analysis suspected→confirmed→exact states; interact prompt appear/pulse; marker discovered-only (no icon vomit) | Boss bar corruption-violet fill + white text; analysis pale outline; status icons shape+label, never colour alone. **No rare-variant icon/marker** | Boss bar readable over pale clearing + dark pools; enemy indicator never covers telegraph origin | Greybox HUD state exists | Must | `Production/UI/BossObjective/` | QC-READ/A11Y/INT + bestiary closed in combat (F-08); markers only for discovered/told objectives |
| **F-07 Icon set** — Dual Blades form, Dawnbrand Arc, Twinfall/Radiant Waltz (locked), ult locked, Radiance element, corruption (not an element), repair, sanctuary, save, map markers (settlement/sanctuary/boss/ford), materials (Shards, Resonant Cores, Divine Filaments), system icons, damage-number glyphs | HUD, menus, cards, sanctuary, pickups | 64×64 master, 32×32 readable minimum, Inkscape source + PNG; damage numbers bitmap font atlas | Normal/locked/cooldown-ready variants per skill icon; locked = desaturated + lock glyph + reason text in UI (icon alone never explains) | White crystal weapon icons, Radiance gold edge; corruption icon black-violet rift, explicitly not in element row; Sword/Scythe icons **not** authored in Ch.1 (locked text reasons only) | Icons readable at 32 px on dark button and light card; shape-distinct in greyscale (blades vs arc vs halo silhouettes) | Missing production (text labels DAWN/TWIN/WALTZ greybox) | Must | `Production/UI/Icons/` | QC-READ/PAL/A11Y/INT + icon-only blind test at actual size; no 4th skill button anywhere |
| **F-08 Status / crystal upgrade / bestiary / map screens** — status (level), crystal upgrade + skill trees (Offensive/Defensive/Mobility, sanctuary-only free respec), materials, bestiary index/entry (sprite slot uses placeholder enemy until character pass — labelled), illustrated West map fragment (reveal by exploration) | Progression systems the Ch.1 slice touches; map/bestiary may be minimal West-only in Ch.1 | Panel family F-03; map illustrated 2048×2048 master West fragment; bestiary entry template | Tree node locked/available/owned, combo-link lines; bestiary unknown/suspected/confirmed/exact, combat lockout screen; map markers discovered-only, blocked/open route states (Aldenmere gate closed) | Parchment/marble map treatment, navy route lines, gold sanctuary, violet corruption front; tree nodes white-crystal family. No defeat counts in bestiary, no rare-variant entry marker | Screen text ≥4.5:1; map readable at phone size, markers shape+label | Missing production | Should (Must only the screens Ch.1 progression actually opens) | `Production/UI/Screens/` | QC-READ/A11Y/INT + tree node never changes element/adds button/gates story; map reveals only explored/landmarks |
| **F-09 Font** — one body face + display treatment for logo/cards | Dialogue, HUD, menus, cards, damage numbers (bitmap variant F-07) | Free/OFL only, licence file beside export; glyph coverage checked; SDF/atlas exports | Regular/italic (stage lines)/bold; text-scale steps | Neutral readable face; display treatment via weight/spacing/gold, not a second paid font | Body ≥7:1 dialogue, ≥4.5:1 UI; 44 ref px dialogue measure holds 55–60 chars/line | Placeholder system font | Must | `Production/UI/Font/` | QC-A11Y/INT + licence recorded, pseudolocalisation fits, no tofu in speaker names |

---

## 6. Audio — music, ambience, SFX (13 entries: 1 music + 12 SFX sets, all Must)

No voices. LMMS music, jsfxr-seeded SFX (seed+params recorded),
Audacity/ffmpeg clean. Every gameplay sound has a visual counterpart;
every telegraph has a sound. Cap: 1 new music track/chapter, 12 SFX sets.

| ID / asset | Purpose / scene | Format / length | Variants / layers | Identity locks | Mix / contrast | Status | Pri | Target | QC + row check |
|---|---|---|---|---|---|---|---|---|---|
| **G-01 West adaptive track** (1 track, stems) | Title, crater/approach exploration, sanctuary/Briarford warmth, combat, Remnant boss, close. One track, stem arrangements — not separate tracks (cap) | OGG loopable stems, seamless loop points, 48 kHz | Stems: sparse piano/strings explore; +percussion combat; +choir/bell boss; sanctuary/Briarford warm arrangement (same motif, softer); title = explore stem full; close = motif solo. Crossfade rules documented | One West motif (grief/ordinary life); sanctuary gold = warm major lift; corruption = detuned low layer under boss/combat, never a jump-scare sting. No vocal/voice samples | Dialogue ducks music; telegraph SFX cut through combat stem; loudness-matched stems, no clipping on POCO speaker + headphones check | Missing (no production audio) | Must | `Assets/Audio/Music/West/` | QC-AUD/INT + loop seams inaudible, stem transitions tested in game, licence/tool record, thermal/file-size budget |
| **H-01 UI SFX set** | Menu move/confirm/cancel, dialogue advance/choice/skip, unlock card, save confirm, denied press | WAV/OGG short, <1 s each | Confirm/cancel/denied distinct shapes; dialogue blip optional, off-able, never voice-like | Soft crystal/marble clicks; denied = dull thud + reason text (visual) | Quietest set; never masks telegraphs | Missing | Must | `Assets/Audio/SFX/UI/` | QC-AUD/A11Y/INT + denied always paired with toast reason |
| **H-02 Movement set** | Footsteps by surface (cracked stone, marble, grass, dirt road, wood interior, ford splash), dash whoosh, landing/skid (rusher recovery is enemy set) | Short loops/one-shots, surface-tagged | 6 surfaces × 3 variants, dash 2 variants | Material-true, desaturated; dash white-crystal airy, not fire/wind magic | Footsteps under music, dash readable in combat mix | Missing | Must | `Assets/Audio/SFX/Movement/` | QC-AUD/INT + surface tags match tile families E-01/E-02/E-03/E-08/E-11 |
| **H-03 Dual Blades basic set** | 4-hit chain swings + finisher cross, step-in, whiff vs hit layers | One-shots synced to 0.92 s chain | Swing ×4, hit ×4, finisher ring | White-crystal glass/metal, Radiance warmth on finisher only | Hit layer cuts through combat stem; whiff quieter (audio tells hit/miss) | Missing | Must | `Assets/Audio/SFX/DualBlades/` | QC-AUD/INT + sync to V-01 arcs frame-accurate at 60 Hz sim |
| **H-04 Dawnbrand Arc set** | Skill1 activation, two crossing arcs, Radiance impact, cooldown-ready chime (soft, optional) | One-shots, CD 5 s | Cast/arc/impact/ready | Warm white-gold Radiance: bell + glass, distinct from corruption and from sanctuary save chime | Impact is loudest player sound except boss telegraphs | Missing | Must | `Assets/Audio/SFX/Dawnbrand/` | QC-AUD/INT + ready chime never confused with sanctuary/save |
| **H-05 Combat feedback set** | Player hit/heavy hit, low-HP warning, weakness/resist hits, stagger/guard-break, shield block, analysis complete, repair start/complete/denied, death transition | One-shots | Weakness bright ring vs resist dull thud (shape in sound); low-HP pulse restrained, off-able | Feedback family distinct from enemy telegraphs (player = glass/gold, enemy = corrupted) | Low-HP never loops annoyingly; death fade quiet, no respawn sting/text | Missing | Must | `Assets/Audio/SFX/Feedback/` | QC-AUD/A11Y/INT + each paired visual (V-02/F-01) verified |
| **H-06 Enemy role set** | Alert, telegraph, attack, hit, defeat per role (swarm/front-line/rusher/shield). Placeholder bodies, production sound | One-shots per role | 4 roles × 5, telegraph pitch/shape distinct per role (circle/cone/line/cone) | Corrupted armour/cloth, violet-dark timbre; shield block metallic; rusher lunge whoosh committed | Telegraph sounds cut through music+VFX; ≤3 simultaneous telegraphs remain distinguishable | Missing | Must | `Assets/Audio/SFX/Enemies/` | QC-AUD/READ/INT + blind listen test: role + telegraph identifiable without screen |
| **H-07 Remnant boss set** | Rise/intro, telegraphs, attacks, weak-point stagger, defeat dispersal, banner-shroud cloth | One-shots + intro swell (stem duck) | Per attack + intro/defeat | Largest corrupted timbre, banner cloth + masonry; defeat = dispersal quiet, shrine light steadies (G-01 stem) | Boss telegraph loudest in chapter; intro never jump-scare | Missing | Must | `Assets/Audio/SFX/BossRemnant/` | QC-AUD/INT + sync to B-05 placeholder telegraph poses/V-02 shapes |
| **H-08 Sanctuary set** | Shrine idle hum/candles, resonance build + Dual Blades assembly, heal/repair/save/cleanse, secured steady tone, menu open/close | Loops + one-shots | Idle loop, resonance sequence, service confirmations | Soft gold bell/glass; resonance edge-first brightening in sound; assembly = shards dividing into two lines (stereo split [Proposal]) | Sanctuary is quietest safe space; hum under dialogue | Missing | Must | `Assets/Audio/SFX/Sanctuary/` | QC-AUD/INT + resonance sync to dialogue stage beats, fires once, skip-safe |
| **H-09 Corruption/world set** | Pool bubble/pulse, corruption ambient layer, gate resonance open/denied, pickup/material, level-up, interact prompt/confirm | Loops + one-shots | Pool loop proximity-layered; gate open vs denied distinct | Black-violet wet/detuned; pickup crystal-bright (white family) | Corruption layer rises near front/pools, never masks telegraphs | Missing | Must | `Assets/Audio/SFX/World/` | QC-AUD/INT + proximity layers tested walking front edge |
| **H-10 Battlefield ambience bed** | Crater/approach/clearing: wind, distant banner cloth, grass, occasional stone settle. Banners that do not move (`ch1_wake`) — stillness is the point | Seamless loop 60–120 s | Day bed; boss-arena variant (wind drops, corruption layer H-09) | Sparse, grief-quiet; no birdsong wrongness (that is later chapters), no voices | Under dialogue/music; wake scene near-silence intentional | Missing | Must | `Assets/Audio/Ambience/Battlefield/` | QC-AUD/INT + loop seam, wake stillness check |
| **H-11 Briarford / interior ambience bed** | Village: ford water, orchard leaves, distant ordinary life (no voices), interior hearth, soup pot, register page, night close crickets/hearth | Seamless loops | Village day, interior meal, interior night | Warm ordinary life; hearth/soup domestic, never magical | Meal dialogue clear over bed; night bed quietest | Missing | Must | `Assets/Audio/Ambience/Briarford/` | QC-AUD/INT + close scene mix check |
| **H-12 Road / ruins ambience bed** | Banner Road wind + banner sway, marble ruins echo, graves quiet, Aldenmere approach dread layer | Seamless loops | Road, ruins/graves, approach | Guidance banners audible at decision points [Proposal]; graves near-silent | Approach layer warns before pools visible, never telegraph-like | Missing | Must | `Assets/Audio/Ambience/RoadRuins/` | QC-AUD/INT + attractor audit includes sound pull |
| **H-13 Weather/transition set** | Night-close transition, chapter title/complete stingers (motif), loading ambience, wind gusts for vista | One-shots + short loops | Title/complete motif stingers count as G-01 variants, not new tracks | West motif only; no new theme | Stingers under card text readability (no startle) | Missing | Must | `Assets/Audio/SFX/Transitions/` | QC-AUD/INT + cap audit: still 1 music track |

*Count note:* H-01…H-13 is 13 rows against a 12-SFX-set cap — H-13
stingers fold into G-01 (music variants) and its wind into H-12, giving
**12 SFX sets** (H-01…H-12). Do not author H-13 as a separate set.

---

## 7. Level / staging assets (5 entries: 4 Must, 1 Should)

These dress the proven West greybox (13 zones, 17 POIs, 313 props,
16 streaming cells of 32 u). No layout changes in this pass: if dressing
reveals a layout bug (flat/clipping/camera/lost), it goes back to
greybox, not into art. POI cadence ~30 s route travel (p90 dead time
≤45 s), attractor loop at every arrival, signal-colour registry (§1),
streaming seams overlapped ≥ camera half-view + lookahead, border props
single-owner with stable IDs, delta persistence by stable ID.

| ID / asset | Purpose / scene | Dims / format | States / variants | Palette / identity | Contrast | Status | Pri | Target | QC + row check |
|---|---|---|---|---|---|---|---|---|---|
| **L-01 Wake staging kit** — crater heart crystal (white, cracked), banner pair framing exit, hero helmet placement, clear awakening patch dressing | `ch1_wake` teach bowl, NE exit sightline to shrine gold | Heart crystal 128×192 foot pivot blocking; banners reuse E-09; patch decals E-01 | Crystal cracked/dim (wake) — **not** Elyra's shards, not corruption: pale white battlefield crystal [Derived from crater POI]; no lit state in Ch.1 | White/pale crystal + warm crater stone; banner navy/red-cross still (no sway in wake) | Crystal lightest shape in crater vs dark rim; exit + shrine framed at decision point | Greybox authored, placeholder visuals | Must | `Production/Environment/StagingWake/` | QC-READ/PAL/SORT/INT + uncoached teach probe: movement/dash learned, exit found, shrine sightline at phone size |
| **L-02 Resonance gate kit** — causeway gate frame, closed/open states, resonance lock read | Blocks causeway until Dawnbrand resonance; seen blocked before it opens; soft-lock-critical | Gate 192×256, PPU 48, foot pivot, blocking both states declared; V-03 glow socket | Closed (dim white-gold lock motif), opening (V-03 + H-09), open (frame only, lane clear). Flag-order: `gate_resonance` | Marble + white-gold resonance (Radiance family), never corruption violet lock, never sanctuary-gold service read | Closed gate reads locked by shape (bars/motif) in greyscale; open lane lightest path value | Greybox authored + validator BFS proof | Must | `Production/Environment/StagingGate/` | QC-READ/PAL/SORT/INT + graph validator flag-order test green, one-way return loop walk-tested, skip-dialogue still opens once |
| **L-03 Arena & vista dressing kit** — clearing boundary read (pillars E-06 + pools E-05 + terrace E-03 composition), Aldenmere vista precinct dressing, one-way drop + return-loop dressing, backdrop distant ruins silhouette | Boss arena reads distinct before boss appears; post-boss vista reward; sealed city gate (E-06) | Backdrop pieces ≤512×256 layered, non-interactive, lower contrast; drop edge/landing dressing E-03/E-01 reuse | Arena pre-boss (pools active) / post-boss (scarred/cleansed E-05 variant, graves stay); vista sealed pre-boss (`remnant_broken` checkpoint) / open post-boss, city gate closed always in Ch.1 | Backdrop desaturated marble silhouettes, atmospheric perspective; arena pale stone vs violet pools | Backdrop lowest contrast layer; arena boundary legible without invisible walls; vista gate is the north landmark | Greybox authored, BFS-proved gating | Must | `Production/Environment/StagingArenaVista/` | QC-READ/PAL/SORT/PERF/INT + arena reach + two escape routes vs boss reach; checkpoint cannot be bypassed via Veywatch/corruption roads (re-validate after dressing) |
| **L-04 Night-close lighting kit** — dusk/night grade overlay, window/hearth light pools, sanctuary light still lit (exterior), interior night state | `ch1_close`: roof, bed, door; outside, sanctuary light still lit. One authored night state, not a day/night system | Full-screen grade (shader/overlay, reduced-flash safe), light-pool decals 128×64, PPU 48 | Interior night (E-11 dimmed + hearth), exterior night glimpse (shrine gold point), transition fade (F-05/H-13) | Deep blue-plum night grade — environment only, never on Elyra; warm hearth/window amber; shrine gold single point | Dialogue text contrast holds over night grade; placeholder characters still readable (rim/value step); no telegraph colours at night | Missing | Must | `Production/Environment/StagingNight/` | QC-READ/PAL/A11Y/INT + close scene screenshot at phone size; grade never hides interact prompt/door |
| **L-05 Streaming/seam dressing kit** — cell-border overlap props, occluder-fade set, foreground framing pieces, wilds-ruin secret dressing | Seamless open-world feel across 16 cells; `west_wilds` ruin curiosity payoff; foreground depth without hiding gameplay | Border props single-owner stable IDs; foreground pieces 128×192–256×256 fade-capable | Seam pairs authored once, placed both sides by owner cell; wilds ruin broken arch + payoff prop (view/lore, no quest UI) | Same West families (E-06/E-08 reuse, variants only) | Foreground darkest/desaturated, fades on overlap; seam dressing identical value both sides (no pop) | Greybox streaming proof exists; production dressing missing | Should | `Production/Environment/StagingStreaming/` | QC-SORT/PERF/INT + seam walk-test every border both ways/diagonal/dash/stand-on-border; POCO residency trace, no pop-in/hitch |

---

## 8. Technical deliverables (not manifest entries, all Must)

| ID | Deliverable | Acceptance |
|---|---|---|
| T-01 | Atlases: `atlas_world_west`, `atlas_vfx_combat`, `atlas_ui_core` (≤2048×2048, padding ≥4 px, ASTC 6×6 VFX/UI, 8×8 environment [Proposal from first-area budgets]) | Draw calls ≤~150 combat, resident texture ≤96 MB hard / ≤32 MB first-area target, no per-frame allocation on asset swap |
| T-02 | Metadata JSON per set (cell, PPU, pivot, footprint, collision role, palette, direction/mirror, layer order, sockets, timings, identity version, licence) + placeholder-inventory ledger | Validator fails build on missing refs; inventory lists every remaining placeholder (all character art §2 + any unfinished row) with owner |
| T-03 | Contact sheets per family + cast-placeholder side-by-side (environment value hierarchy proof) on white/light-marble/dark/battlefield | QC-ID/READ evidence attached to each batch ticket; labelled concept/contact/in-game, placeholder/production |
| T-04 | In-game screenshot set at POCO size: wake, first fight, sanctuary resonance, naming, boss intro/fight, Briarford meal, close, plus Should zones if shipped | Fixed cameras before/after; frame time + draw counts recorded; no screenshot presented as device verdict |
| T-05 | POCO evidence: 15–20 min thermal soak representative combat, FPS/frame-time, touch test | 120 FPS render + 60 Hz sim judged after soak; internal checks alone never called "ready" |
| T-06 | Licence/provenance record per asset (tool, source, licence) | Free only; CC0 recoloured/reworked + recorded; Sculta GPL tool only, code never vendored |

---

## 9. Production order (this pass)

**Art team (Neonyne, 2026-12-26):** every batch in this pass runs
Descriptor → Concept → Makers → Consistency → QC → Integrator →
Playtest (`game_making_workflow` SKILL.md §7). This SPEC is the
Descriptor output; Concept gets Consistency/QC sign-off before batching (Neonyne only for new canon/identity)
(HD detailed-pixel style approved 2026-12-26 from the tree
screenshot); Consistency owns the one style family + declared PPU
tier across makers; QC grades against `QC-RUBRIC.md` (HD-tier amendment §2.1/§3.1,
Neonyne approved 2026-12-26 — HD colour count/gradients no longer
hard-fail; palette semantics stay hard; the 10 HD props still owe
independent-QC promotion — consistency+QC+playtest, device where
applicable, no Neonyne verdict; strictly-final = 10 HD props,
QC-RUBRIC §13); Integrator wires only QC-passed assets as final;
Playtest verifies in game at phone size with real screenshots.
Makers never consistency-check, QC or playtest their own batch.

1. **Decisions first** (§10): shrine PPU, Briarford interior staging,
   Veywatch access, map-size confirmation. No batching past pilot until
   these land.
2. **Pilot 3 props** (Sculta-first): one E-06 column, one E-09 banner,
   one E-10 house — review volume/palette/sorting at phone size.
3. **Must spine dressing:** E-01/E-02/E-03/E-05 + L-01/L-02/L-03
   (crater→sanctuary→clearing), V-01/V-02/V-03, F-01/F-02/F-07/F-09,
   G-01 stems + H-03/H-04/H-06/H-07/H-08. Screenshot gate per zone.
4. **Briarford + close:** E-10/E-11/L-04, F-05/F-06, H-11, remaining SFX.
5. **Menus/sanctuary/cards:** F-03/F-04, T-01…T-06, POCO soak.
6. **Should loop** (only with budget decision §0.1): E-12/E-13/E-14,
   F-08, L-05 — or fence out of the Ch.1 build. Never ship as
   placeholder-labelled-final.
7. Character pass is a **separate later spec** (§2). This pass ends with
   environment/VFX/UI/audio production + character placeholders honestly
   inventoried.

## 10. Open decisions — do not invent

1. ~~Shrine v2 PPU exception~~ **Resolved 2026-12-26:** redrawn v3
   192×256 @48, footprint 2.4×1.6 u on record (E-04). Re-QC pending.
2. **Final West map size** — 128×128 u (~25 s crossing, dense) is the
   authored greybox; confirm before production dressing density locks.
3. **Briarford meal staging** — interior scene vs exterior cutaway
   (E-11 serves either; camera/occluder work differs).
4. **Veywatch access in Ch.1** — open outpost vs guarded/foreshadow-only
   (E-14 scope).
5. **Sanctuary 02/03** — Banner Road / Aldenmere-approach shrines are
   proposals for later chapters; Ch.1 authors no second sanctuary service.
6. **Portraits** — approved or not (A-05 deferred with characters either
   way; F-02 reserves the zone).
7. **Twinfall Cross / Radiant Waltz reachability in Ch.1** — if crystal
   upgrades can grant them in Ch.1, V-01 Should flipbooks become Must.
8. **Budget ledger flags** (§0.1): env sub-cap with Should, 3 speaking
   debuts, 4 enemy roles vs family counting — coordinator decision,
   canon content is not cut to fit.
9. Weather/time-of-day system, rooftops/roots detail, minimap, difficulty
   presets — remain [Open], not authored here.

## 11. Counts summary (this pass, characters deferred)

| Category | Must | Should | Total |
|---|---|---|---|
| Environment families (E-01…E-14) | 12 | 2 | 14 |
| VFX sets (V-01…V-04) | 4 | 0 (Twinfall/Waltz inside V-01) | 4 |
| UI entries (F-01…F-09) | 8 | 1 (F-08) | 9 |
| Music tracks (G-01) | 1 | 0 | 1 |
| SFX/ambience sets (H-01…H-12) | 12 | 0 | 12 |
| Level/staging kits (L-01…L-05) | 4 | 1 | 5 |
| **Manifest entries this pass** | **41** | **4** | **45** |
| Deferred character entries (§2) | — | — | 9 items, placeholders stay |

Within the ≤100 region-debut cap; env sub-cap (12) met by Must alone,
exceeded only if Should env ships without a budget decision. VFX (4/4),
music (1/1), and SFX (12/12) sub-caps are exactly met — any addition
needs a cut/merge first.
