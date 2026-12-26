# Ruinlight — First Area Asset Checklist

**Area:** Western Region — Awakening Battlefield (Chapter 1, *Ashes of the West*, first playable slice)
**Source brief:** `~/workspace/user/files/Ruinlight_First_Area_Art_Asset_Brief_0_6nnk.md`
**Companion:** [tickets.md](tickets.md) — production tickets in dependency order
**Status:** planning only. No code, no publish, no art batch authorised by this document.

> **Priority rule (overrides everything below): playable greybox first.**
> Nothing art-complete starts until the greybox slice is playable end-to-end:
> Elyra moves/dashes/attacks in 16 directions, one enemy can be fought,
> Dawnbrand Arc fires, the boss placeholder can be fought, and the player can
> walk awakening spot → route marker → sanctuary → boss arena. Dressing,
> distant ruins, Nia/Maren, and polish are all *after* that gate.

---

## 0. Reconciliation with locked canon (read first)

The source brief deliberately left camera/scale open. Those are **no longer open**
in Ruinlight canon, so this checklist applies the locked decisions instead of
re-opening them:

| Topic | Brief said | Locked canon applied here |
|---|---|---|
| Camera | undecided (side / top-down / iso) | **Fixed isometric dimetric for now**, landscape. **Side camera parked** (future option only, 2026-12-26): no side segments, transitions, profile sprite sets, or tickets in the first area/demo |
| Character art | sprite sheets implied | **Directional pixel sprite parts on a hidden rig, 16 directions** — not frame-by-frame sheets, not a 3D pixel shader for characters |
| Protagonist name | Elyra (replaces Mira) | **Elyra** everywhere. Original name Aurelith. The name Mira must not appear in new asset names, tickets, or UI |
| Pixel scale | undecided | Pixel style guide scale (§2 below); the style guide wins over older size estimates |
| Simulation / render | not covered | **120 FPS render + 60 Hz combat simulation** (decision 2026-12-26, supersedes 120 Hz tick) |
| Environment | 2D sprites/tiles | Sprites/tiles for this slice; 3D pixel-shaded props only if they pass the same chunk/palette/sorting test — not required for greybox or first art-complete pass |
| Jump/fall | "only if movement needs them" | **Excluded** — isometric ground combat, dash is the evade. No jump/fall sprites |

Still genuinely open (do not lock while producing): exact map layout/dimensions,
sanctuary final appearance, boss final design/attack set, Dawnbrand Arc unlock
presentation, weather/time-of-day/final region palette, basic-enemy identity,
whether dialogue uses portraits. Each has a decision gate in tickets.md.

---

## 1. Scope of the first playable slice

One small, reusable battlefield area containing exactly five beats:

1. **Awakening spot** — clear patch, player gains control.
2. **First combat space** — readable open ground, one basic enemy type.
3. **Route marker** — broken road/banner/stone guiding onward.
4. **First sanctuary** — safety landmark (heal / repair / save / skill management).
5. **Boss arena** — distinct landmark, corrupted battlefield remnant placeholder.

Plus: Dawnbrand Arc unlock staging point (presentation TBD), Nia + Maren
introduction (art-complete pass), distant ruined kingdom as backdrop only.
**Not in scope:** side-camera segments/transitions/profile art (parked,
future option only — every beat above, incl. dialogue, sanctuary,
Dawnbrand unlock, and boss, is isometric), the ruined capital as a
playable space, villages, other
elements/skills/ultimate art, other regions, gear/weapon art (none exists in
canon), jump/fall, swimming/climbing, day-night cycle.

---

## 2. Isometric pixel scale specs (locked)

Source: `../art-audio-ui/pixel-style-guide.md` (wins on pixel scale) and
`../art-audio-ui/pipeline-plan.md` (atlases, sorting, VFX caps).

| Spec | Value |
|---|---|
| Game unit | **1 u = 64 authoring px** |
| Chunk (visible HD-pixel cell) | **2×2 authoring px**; 32 chunks per u. No 1 px detail, no half-chunk offsets, no anti-aliased silhouettes (glow/shadow sprites excepted) |
| Iso floor tile | **1 u diamond = 64×32 authoring px (2:1)**, chunk-aligned, **no per-tile outline** |
| Wall/cliff module | 1 u wide, height in whole 0.5 u steps; 1-chunk top highlight, contact-shadow strip at base |
| Prop footprint | 0.5 u module |
| Reference display | POCO X6 Pro 5G, **2400×1080 landscape**; camera ≈18.75 u across → 1 u ≈128 screen px, 1 chunk ≈4 screen px (exact 2× integer upscale) |
| Filtering | Point/nearest on all pixel sprites/UI; no bilinear, no mip-blur on characters/UI (mips allowed on environment) |
| Outline | Characters/enemies/NPCs/boss/interactive props: continuous **1-chunk dark plum `#1A0F24`**. Floor: none. Decorative background props: shadow-tone edges only |
| Shading | 2–3 hard tones per material, no gradients/dithering (rare cape checker excepted); **one light: upper-left, screen-space, every direction** |
| Palette | ≤32 colours per character incl. outline; combat floors mid-dark/desaturated, hero highest contrast, telegraphs/VFX highest saturation |
| Sorting bands | floor decals → ground telegraphs → shadows → characters/enemies (Y-sorted by feet) → crystal shards/projectiles → foreground VFX → damage numbers → UI |
| Contact shadow | Soft ellipse under every character/enemy/prop; direction-independent; never baked into the sprite |

### 2.1 Character / entity scale table

Heights are feet-to-crown, excluding halo/shards/weapons/VFX. Canvas is the
shared per-direction authoring canvas; parts export trimmed with pivot/offset
preserved. **Never scale non-uniformly or off-grid to fake a size class.**

| Entity | Height | Canvas (authoring px) | Footprint radius | Directions |
|---|---|---|---|---|
| **Elyra** | 1.4–1.5 u (halo top ≈1.65 u) | **96×128** (1.5×2 u), feet pivot centred horizontally, ~0.25 u below feet | feet inside footprint; cape may overhang | **16 authored, never mirrored** |
| Nia (named NPC) | per approved concept; child class 1.0–1.2 u *only if* concept says child, else named-adult 1.5–1.7 u | 96×128 | 0.22–0.28 u | **16 authored** (story-critical) |
| Maren (named NPC) | 1.5–1.7 u | 96×128 | 0.28 u | **16 authored** (story-critical) |
| Basic enemy (standard class) | 1.1–1.6 u; telegraph pose enlarges silhouette ≥15% | 128×128 | 0.30 u | 8 + mirror **only if** proven symmetric at greybox check, else 16 |
| Boss: corrupted battlefield remnant | 3.5–5.5 u class; first pass target ≈4 u so it never occludes telegraphs/hero | 256×320 | 0.80–1.10 u | **16 authored, never mirrored** |
| Sanctuary / interact prop | 1.2–2.2 u | 128×160 | 0.35–0.60 u | single iso view (+ state variants) |
| Distant ruin silhouettes | backdrop scale, not gameplay scale | ≤512×256 per piece | none (non-interactive) | single view, layered |

Direction set (22.5° apart, clockwise from north):
`n nne ne ene e ese se sse s ssw sw wsw w wnw nw nnw`.
Diagonals are drawn as diagonals (foreshortened shoulders, offset feet), never
rotated front sprites. Same height/head/core/eye size and palette in all 16;
feet pivot identical; back views still read as Elyra (white bob, halo arc,
purple panels, red back-star).

> **Superseded numbers:** pipeline-plan §2.1 lists 256×320 hero / 256×128 tile
> canvases from an earlier 2×-source estimate. The pixel style guide states it
> wins on pixel scale, so this checklist uses **96×128 hero / 64×32 tile**
> authoring sizes. If the team later chooses 2× source export, it must be an
> exact integer upscale of these canvases with chunk alignment preserved —
> never a redraw at a different grid.

### 2.2 Elyra identity lock (every direction, every state)

Short white/silver bob · red eyes (1×2 chunks each) · gold halo/crescent ·
black segmented armour-cloth dominant (≈55–65%) · purple lining/panels
(≈15–20%) · gold trim (≈5–8%, trim never a filled field) · red/coral core
(≈0.18 u diamond, red ≤3% of area) · visible mechanical joints · cape/cloth
panels readable at sprite size · floating crystal shards as **rig/VFX objects
on sockets, never baked into body sprites** · **zero blue/teal-dominant pixels
on the character** (automated check). Tiny gold filigree/micro-detail from the
tall reference figure is simplified or dropped; minimum detail = 1 chunk.
Reference: `../main-character-locked.png` + approved HD pixel sheet (chibi
directional figures for proportion, tall figure for costume reading only).

---

## 3. POCO 120 FPS budgets (art-facing)

Reference device: **POCO X6 Pro 5G**, landscape 2400×1080, 120 Hz panel.
Target: **120 FPS render (8.33 ms frame) + 60 Hz combat simulation**,
judged after a **15–20 min thermal soak** in representative combat — never
from burst numbers or agent estimates. Menus/sanctuary/dialogue may cap at 60.

| Budget | Limit | Notes for art |
|---|---|---|
| Frame time | **8.33 ms** total; aim **6–7 ms cold** for thermal headroom | Art must leave headroom; greybox proves the budget before dressing is added |
| Combat tick (60 Hz) | ≤2.5 ms typical, ≤3.5 ms p95; tick frame still fits 8.33 ms | Presentation reads sim state, never decides hits; input buffered ~120 ms |
| Draw calls (combat) | **≤ ~150** | Batch by atlas + sorting band. Proposed split: environment ≤40, characters/enemies ≤50, VFX ≤30, UI ≤20, reserve 10 |
| Resident texture memory (combat) | **≤96 MB** hard cap (ASTC size); first-area target ≤32 MB | Per-region/encounter atlases resident only; portraits/map load outside combat |
| Atlas page | ≤2048×2048, padding ≥4 px, Read/Write off | Elyra all 16 directions + states in **one** atlas (split by state if needed, never by direction). ASTC 6×6 characters/VFX, 8×8 environment |
| Live particles | **≤400** combat-wide | Pooled, hard per-effect cap + lifetime recorded per effect |
| Simultaneous pooled effects | **≤24** instances | Oldest non-telegraph recycles first; **telegraphs never recycled/culled** |
| Dash afterimages | ≤6 ghosts | Pooled |
| Transparent overdraw | No full-screen flash >0.1 s; large soft glows are the expensive part, not small hard sparks | Keep glow sprites small; photosensitivity + reduce-motion variants required |
| Allocations | No per-frame allocations in tick/presentation hot path | Pooled VFX/damage numbers; art swaps must not allocate per direction change |

**Thermal/quality ladder (in order, art must survive every step):**
1. Dynamic resolution / render scale (first lever).
2. Cosmetic VFX + particle caps, damage-number frequency.
3. Shadow/ambient detail.
4. Background/foreground dressing density (dressing must be cullable in layers).
5. FPS cap 120 → 90 → 60 only as last-resort thermal protection / battery mode.

If 120 FPS cannot sustain after soak, that is a **gate failure to report**, not
a number to quietly redefine. Dressing tickets (Phase 4+) each re-run the soak
spot-check; a dressing batch that breaks the budget is reverted to greybox
density, not shipped.

---

## 4. Folder structure

Source art (layered) and Unity exports share basenames; only exports enter the
project. Placeholder art lives apart so it can be retired batch-by-batch and
can never leak into a final slice.

```text
art/
  characters/
    elyra/
      parts/            elyra_<part>_<dir16>_<state>.png
      portraits/        (only if dialogue uses portraits)
    nia/
      parts/            nia_<part>_<dir16>_<state>.png
      portraits/
    maren/
      parts/            maren_<part>_<dir16>_<state>.png
      portraits/
  enemies/
    common/             enemy_<id>_<part>_<dir>_<state>.png   (basic enemy)
    battlefield_remnant/ boss_remnant_<part>_<dir16>_<state>.png
  environment/
    western_battlefield/
      tiles/            env_west_tile_<piece>_<variant>.png
      props/            env_west_prop_<piece>_<variant>.png
      ruins/            env_west_ruin_<piece>_<variant>.png
      nature/           env_west_nature_<piece>_<variant>.png
      corruption/       env_west_corrupt_<piece>_<variant>.png
      landmarks/        env_west_landmark_<piece>_<state>.png
  effects/
    crystals/           vfx_crystal_<effect>_<phase>.png
    radiance/           vfx_radiance_<effect>_<phase>.png
    corruption/         vfx_corrupt_<effect>_<phase>.png
    combat/             vfx_combat_<effect>_<phase>.png
    sanctuary/          vfx_sanctuary_<effect>_<phase>.png
  backgrounds/
    western_battlefield/ bg_west_<layer>_<piece>.png
  ui/                   ui_<screen>_<element>[_state].png
  placeholder/          ph_<slot>.png        (greybox only; retired per batch)
  _source/              layered .aseprite/.psd/.blend, same basenames
  _atlases/             atlas_elyra_core, atlas_enemies_west, atlas_boss_remnant,
                        atlas_world_west, atlas_vfx_combat, atlas_ui_core,
                        atlas_portraits
```

Naming rules: lowercase snake_case; `dir16` tokens exactly as §2.1; IDs neutral
and permanent (display-name changes never rename files — the Mira→Elyra rename
is the cautionary example; new files use `elyra_` from day one). Every export
reproducible from a recorded source + settings.

---

## 5. Greybox essential — playable slice (Phase 0–2)

**Definition:** the minimum art that makes the slice *playable and testable*.
Flat shapes, limited palette, correct scale/pivot/sorting — readability and
budgets proven here, beauty later. Every item is `ph_*` or clearly-placeholder
quality and must be swappable slot-for-slot with final art.

### 5.1 Ground, navigation, landmarks
- [ ] Iso floor tiles: dry cracked earth (base), trampled dirt/path, battlefield edge → grassland transition, wall/rubble blocker tile. (4 tile types, 1 variant each)
- [ ] Combat-space floor variant (quiet, mid-dark) + lightest/darkest floor test pair for readability QA
- [ ] Awakening spot marker (clear patch, distinct value)
- [ ] Route marker placeholder (broken road/banner/stone silhouette)
- [ ] Sanctuary placeholder (1.2–2.2 u silhouette, interact accent, idle cue)
- [ ] Dawnbrand unlock staging placeholder (simple plinth/marker; presentation TBD)
- [ ] Boss arena landmark placeholder + arena boundary read (edge tiles/props, no invisible walls look)
- [ ] Collision/blocker readability: every blocker visibly blocks; every walkable tile visibly walkable

### 5.2 Elyra greybox (rig spike)
- [ ] 16-direction part set (block-quality parts, correct canvas/pivot/sorting): cape_back, leg_l/r, skirt_panels, torso, core, arm_upper_l/r, arm_fore_l/r, hand_l/r, head, hair, halo, cape_front, shadow
- [ ] Poses: idle, walk/run, dash (+afterimage), basic attack (crystal slash), hurt, death/defeat, interact
- [ ] Crystal shards: 3 shard shape variants on orbit socket, idle bob + attack motion, trail placeholder
- [ ] Sockets defined: core, halo, shard orbit, hand_l/r, feet, head_top
- [ ] Turn-in-place: zero vertical bob, no mirrored directions, feet pivot identical ×16

### 5.3 Combat greybox
- [ ] One basic enemy placeholder: idle/move, telegraph wind-up (silhouette +≥15%), attack, hurt, death; level-display anchor; contact shadow
- [ ] Enemy telegraph ground shape (filled + 1-chunk bright edge + pulse)
- [ ] Dawnbrand Arc placeholder: activation flash, greatblade crystal form, sword-arc slash, Radiance impact — readable at final sprite scale
- [ ] Hit spark, damage flash (enemy + Elyra), dodge trail
- [ ] Boss placeholder: ≈4 u silhouette, idle / telegraph / main attack / recovery-stagger / hurt / defeat; boss telegraph + impact placeholder; corruption pulse placeholder (distinct from Elyra red/coral)

### 5.4 Greybox exit gate (all must pass before Phase 3)
- [ ] Playable end-to-end: awakening → combat → route marker → sanctuary → Dawnbrand unlock → boss placeholder fight → death returns to sanctuary
- [ ] Elyra + enemy + telegraphs readable on lightest **and** darkest floor at 2400×1080 and at 50% downscale (1200×540)
- [ ] Sorting correct in all bands; no foreground occlusion of Elyra/telegraphs
- [ ] **POCO soak:** 15–20 min representative combat, 120 FPS render target held (frame ≤8.33 ms, tick ≤2.5 ms typ / ≤3.5 ms p95), draw calls ≤150, particles ≤400 — numbers logged, not estimated
- [ ] Placeholder swap test: one final-quality asset swapped onto a greybox slot with no pivot/scale/sorting change

---

## 6. Art-complete pass (Phase 3–6, after greybox gate)

Counts are **production caps for this slice** (proposals to keep the area small
and reusable), not canon. Variants reuse palette/flip/placement before new art.

### 6.1 Battlefield ground & terrain (`tiles/`)
- [ ] Dry cracked earth ×3 variants; trampled dirt/mud ×2; dead grass/sparse weeds overlay ×3
- [ ] Small stones/gravel/rubble scatter ×4; shallow puddle/damp patch ×2 (dark, low contrast — never reads as telegraph)
- [ ] Broken earth ridge + shallow crater ×2 (edge + centre pieces)
- [ ] Battlefield→grassland edge set (straight/corner/inner) + nature-reclaiming patches ×3
- [ ] Broken road pieces ×3 (route readability)

### 6.2 War remains (`props/`) — environmental storytelling, paths/combat space left clear
- [ ] Broken swords/spear shafts ×4; rusted weapon fragments ×3; damaged shields ×3
- [ ] Torn faded banners ×3 (1 animated sway variant max); broken wagon pieces ×2
- [ ] Scattered armour pieces ×4; fallen helmets ×3; large partially-buried weapons ×2 (landmark-grade)
- [ ] Weathered battlefield markers/stakes ×3

### 6.3 Soldier remains (`props/`) — reusable, non-graphic, tone-consistent
- [ ] Skeleton/body remains ×3 poses; armour-covered remains ×2; partially buried ×2
- [ ] Small bone/armour clusters ×4; distant silhouette clusters ×3 (background density)
- [ ] Palette variants ×2; flip/rotation-safe check (no asymmetric detail breaks)

### 6.4 Nature reclaiming (`nature/`)
- [ ] Grass tufts through cracks ×4; small shrubs ×3; roots around stone ×2
- [ ] Vines for walls ×2; moss patches ×3; small/dead trees ×2 (foreground trees must fade/cut away)
- [ ] Flowers/signs of life ×2, used sparingly (accent budget — must not out-contrast Elyra)

### 6.5 Ruined kingdom — backdrop only (`ruins/` + `backgrounds/`)
- [ ] Broken castle towers ×2; distant ruined walls ×2; collapsed rooftops ×2
- [ ] Marble columns ×3 (1 foreground-capable, rest backdrop); damaged gate/arch ×1
- [ ] Overgrown stonework variants ×3; distant village rooftops/silhouettes ×2
- [ ] Layered background: far sky/atmosphere, distant castle silhouette, distant battlefield silhouettes, midground broken walls/banners, foreground grass/stone/debris occluders, optional particle overlay (dust/leaves)
- [ ] Classical-fantasy read: elegant marble/castle/plaza language, nature-reclaimed; **do not build the capital**

### 6.6 Corruption traces (`corruption/` + `effects/corruption/`)
- [ ] Darkened ground patches ×3; unnatural growth/distortion around selected remains ×2
- [ ] Visibly corrupted object/patch ×1–2; subtle environmental particles (capped, pooled)
- [ ] Boss-strength corruption effect (reserved, stronger than ambient)
- [ ] Corruption reads as *outside influence*, not an element; visually distinct from Elyra red/coral and from every element hue; palette break, not style break (chunk/outline/tone rules still apply)

### 6.7 Landmarks final (`landmarks/`)
- [ ] Awakening spot final dressing (clear patch, story read without clutter)
- [ ] Sanctuary final art + activation/safe-area effect; clean/corrupted/cleansing states share one icon+VFX+prop family, state readable without colour alone
- [ ] Route marker final; Dawnbrand unlock focal point final (after presentation decision)
- [ ] Boss arena landmark final (encounter reads distinct before the boss appears)

### 6.8 Characters final
- [ ] **Elyra final part set ×16 directions**: idle, walk/run, dash, basic attack, hurt (light/heavy), skill cast + recovery, damaged/low-health state (cracked panels, dimmed core, missing shard), critical-health pose/pulse, death/defeat, sanctuary rest, interact/memory-absorb; crystal idle shimmer + attack forms
- [ ] **Nia** overworld sprite ×16 + idle/move (+ hurt/flee only if scene needs it); portrait set **only if** dialogue uses portraits (neutral + 2–3 expressions, HD pixel, same ramps)
- [ ] **Maren** overworld sprite ×16 + idle/move; portrait set under same condition
- [ ] **Basic enemy final** (identity approved first): full state set + telegraph poses; rare variant = palette/part swap only, no marker, no second directional set
- [ ] **Boss final** (concept approved first): ×16, idle/telegraph/main attack/recovery-stagger/hurt/defeat + phase/part swaps if designed; corruption VFX bound to boss

### 6.9 VFX final (`effects/`)
- [ ] Crystals: idle shimmer, shard movement/trail, form-assembly (greatblade)
- [ ] Radiance: Dawnbrand Arc activation, sword-arc slash, hit flash/impact (rays/dawn-arc shape language, greyscale-distinguishable)
- [ ] Combat: enemy hit spark, damage flash, dodge trail/afterimages, weakness vs resisted hit feedback (shape/weight, not colour alone)
- [ ] Sanctuary: activation, heal/cleanse, safe-area boundary read
- [ ] Corruption: pulse, environmental distortion, boss warning + impact
- [ ] Ambient: dust, falling leaves, small debris (first cull layer under thermal ladder)
- [ ] Every effect: pooled, per-effect particle cap + lifetime recorded, telegraphs exempt from recycling

### 6.10 UI (minimum for slice)
- [ ] HUD greybox→final: health, repair energy, ultimate gauge (three distinct shapes/positions), skill button + Dawnbrand icon (32×32-chunk master), sanctuary prompt, boss health bar
- [ ] 9-slice pixel frames (1-chunk gold inner line, dark-plum outer, purple corner accents); chunk-segmented bars; ≥56 dp touch targets (72 dp primary combat), safe areas respected

---

## 7. QA gates (apply per ticket in tickets.md)

| Code | Gate | Pass condition |
|---|---|---|
| QA-SCALE | Grid/scale | Chunk-aligned, correct canvas/pivot/footprint, integer upscale, point filtering; no shimmer/crawl while camera moves |
| QA-READ | Readability | Silhouette + value read at 2400×1080 **and** 50% downscale, on lightest + darkest floor, and in greyscale; hero/enemy/telegraph win over environment |
| QA-DIR | Directions | Full required set (16 Elyra/Nia/Maren/boss; enemy per symmetry proof); constant height/pivot/palette; turn-in-place zero bob; no mirroring where forbidden |
| QA-PAL | Palette | On-ramp colours only, ≤32/character, upper-left light, 1-chunk plum outline; **Elyra zero blue/teal-dominant pixels** (automated) |
| QA-SORT | Sorting/occlusion | Correct band; Y-sort by feet; foreground fades/cuts away; boss never occludes telegraphs/hero in worst-case overlap |
| QA-PERF | POCO budget | Draw calls/particles/atlas within §3; 15–20 min soak spot-check for combat-affecting batches; numbers logged |
| QA-SWAP | Placeholder retirement | Final asset swaps onto greybox slot with no pivot/scale/sorting change; placeholder retired only after device verdict |
| QA-FINAL | Final-slice rule | No `ph_*`, concept crops, un-redrawn stock/CC0, smooth vector UI, or mixed chunk sizes in any build shown as representative |

Concept-first rule: show a concept picture before modelling/building a batch
where practical; strong contrast, elements must not blend together. Free
assets only, CC0 only if theme-fitting and recoloured/redrawn to chunk rules.

---

## 8. Production order summary

```text
Phase 0  Spec lock + greybox tiles/landmarks          (playable ground)
Phase 1  Elyra rig spike + basic enemy + Dawnbrand    (playable combat)
Phase 2  Boss placeholder + sanctuary loop            (playable slice)  ← GREYBOX GATE
Phase 3  Elyra final + enemy final + combat VFX       (art-complete combat)
Phase 4  Battlefield dressing + nature + remains      (art-complete place)
Phase 5  Distant ruins/background + corruption        (art-complete mood)
Phase 6  Nia/Maren + boss final + sanctuary final + UI polish
         └─ every phase re-runs QA-PERF soak; final slice passes QA-FINAL
```

Full ticket list, dependencies, and per-ticket acceptance: [tickets.md](tickets.md).
