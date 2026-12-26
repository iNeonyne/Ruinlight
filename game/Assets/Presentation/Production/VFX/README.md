# Eclipsia Chapter 1 VFX — final-or-fail QC fix pass (NOT claimed final)

Aligned to `~/workspace/ruinlight-design/chapter1-assets/SPEC.md` §4:
**4 VFX sets only** (V-01…V-04, sub-cap 4 — sheets below are contents of
those sets, not extra sets). **Dual Blades + Dawnbrand Arc only** in Ch.1:
no Sword/Scythe/ultimate/Twinfall Cross/Radiant Waltz art. No characters.
Label honestly: **not claimed final/production** until whole-set re-QC +
in-engine slice + drawn-vs-true in game + 3-telegraph overlap screenshot +
cast side-by-side + POCO thermal/FPS + Neonyne verdict; not in Final Assets
Space yet. No placeholders, no characters.

**Final-or-fail fix pass (2026-12-26, against `QC-VFX.md` final-or-fail
section):** blades re-authored as 4 discrete pointed crystal shards with
real transparent gaps (axis-sampled), cracked state = offset segment +
missing chip + dim facet + detached chip (570 px diff vs bright, was 16);
dash/death/block plum- and grey-blue-backed so they read on white; boss
pivot `[0.5,0.5]` = shape centre; weakness = single cross-star (no
wagon-wheel ring), stagger = large orbiting stars + chevron, pickup =
large round motes; level-up ring plum-backed dark-gold; lane seam
off-palette `#D64034` removed (declared dark-coral `#B0201C`); V-03
`world_extra` **split** into per-item sheets (shrine glow / safe boundary /
corruption wisps / resonance gate **overlay only** — doors are environment);
boss defeat re-authored at boss scale 192×160 (wisp burst → fragments fall
→ pool contracts, readable tail); heal loop real mote/shard/ring motion
(adjacent diffs ~2000 px, was 135–344); unlock shards + plum-backed ring
persist through tail; V-04 steam = shaded puff columns, hearth = flame
tongues over crossed logs, leaves = veined leaves with stems, grass =
bent tapered blades, dust shade-stepped for white; shadows/cast blob =
soft radial alpha falloff (10–14 steps); night pool = quantised light
falloff, no solid plate. Arc outline order verified: plum outermost,
gold inside it, white core (both edges).

**QC fix pass (2026-12-26, against `QC-VFX.md` FAILs):** Dawnbrand
unclipped 160×160 with two genuinely crossing arcs and no ring; **all
effects normal-alpha** (additive removed — opaque plum/dark-coral edge
carries white/gold/coral on white, marble and dark, so the preview
composite is the in-game composite); telegraph/boss fill+outline
classified per-pixel in ground space through the IsoMath 2:1 projection
so **drawn == true shape, spill impossible** (safety); boss impact
black-violet/magenta only, ground-projected inside its telegraph shape;
analysis outline plum-backed cyan-white iso footprint; tapered blades
with blade silhouette in every state and four distinct basic-hit
silhouettes; V-03 gate seam white-gold, tapered wisps, 12f defeat
dispersal, 8f soft glow, safe-boundary diamond ticks; V-04 split into
one-item-per-sheet sliceable sprites, single static dark-plum shadows,
grey-blue steam, desaturated hearth, leaf shapes, and **fade-mask art
removed** (occluder fade = per-occluder material alpha 0.35 from the
prop's own silhouette, never applied to telegraphs/Elyra — see JSON
`occluder_fade`).

Recipe: `make_vfx.py` (PIL validator/packer route, seed 20261226,
palette-snapped, authored 1×). Registry/spec per effect: `ch1-vfx.json`
(frames, cell, pivot, fps, blend, pool, worst-case copies, FSE, wiring,
reduced-flash variant, direction policy, telegraph `true_geometry`).
Preview: `ch1-vfx-preview.png` — contact sheet, every frame split
white|marble|dark, normal-alpha composite, nearest-neighbour.

## Global rules
- PPU 48 game-wide, point filtering, no compression, integer scale,
  hard pixel edges, alpha quantised to steps (no blur/AA/gradients;
  glow/shadow sprites excepted per SPEC). Every frame ≥2 px cell margin
  (generator asserts; no clipped frames).
- Palette semantics (SPEC §1 hexes): white `#FFFFFF/#F4F1EA/#D8DCE8` =
  crystals only; warm gold `#FFD98A/#F2C14E/#D9A441` = Radiance/sanctuary;
  coral/red = enemy telegraph only (fill `#FF5A4E`, opaque dark-coral
  edge step `#B0201C` ≥3:1 on marble, pale lock band inside the true
  boundary); purple/black-violet + magenta edge = corruption only.
  Automated check: V-01 sheets 0 coral/0 purple exact hexes; telegraph
  sheet 0 purple/gold/white; boss impact 0 white/gold/coral; gate row
  0 purple; corruption pool 0 coral; ambient 0 coral/purple/signal-gold.
- Telegraph safety: one ground-space classification draws fill AND
  outline (IsoMath `render=(gx−gy, −(gx+gy)/2)`, 48 ground px = 1 unit),
  so no pixel can land outside the true circle/sector/lane/ring.
  Cone authored facing ground SE (screen-east), lane ground E (iso parallelogram); other facings are
  re-authored parametrically from the recipe in ground space — **never
  bitmap-rotated** (SPEC §1). Scale uniformly in ground space to the
  true radius (`true_geometry` in JSON). Fill = time-to-impact, lock =
  pale inner band + ticks on the boundary. ≥0.45 s floor, ≤3
  simultaneous, never culled or hidden under player VFX.
- Colour never alone: telegraph shape vocabulary, hit-result spark
  shapes, stagger stars vs pickup discs, safe-boundary diamond ticks.
- Sorting: telegraphs/corruption/sanctuary ring in GroundDecals band
  (above floor, below actors, telegraph edge above decorative VFX);
  contact/skill VFX above actors, below HUD.
- Particle budget: flipbook carries the shape, particles are breakup.
  Per-emitter ≤100; estimated normal combat ≈24, absolute-peak upper
  bound ≈96 — inside ≤300 normal / ≤500 peak caps. FSE per effect in
  JSON. Reduced-flash variant per effect in JSON (half alpha, same
  shape; telegraphs keep shape at every quality tier); ambient (V-04)
  culls first. Atlas plan: per-set ≤2048×2048, ≥4 px padding (JSON).
- Facing: arcs authored facing screen-east as reference; direction
  variants re-authored parametrically, never bitmap-rotated/mirrored.

## Sets & sheets
### V-01 CrystalDualBlades → `Production/VFX/CrystalDualBlades/`
| Sheet | Grid × cell | Contents |
|---|---|---|
| vfx_dawnbrand_arc | 8×1, 160×160, 14 fps | Two crossing Radiance crescents + straight rays, white core/gold edge/plum outline; peak f3–4 = damage tick (startup 12t/recovery 18t) |
| vfx_dual_blade_slash | 6×4, 128×128, 16 fps | 4-hit chain: down-arc / reverse-arc / thrust-cross X / finisher crossing crescents, synced 0.92 s |
| vfx_shard_blades_states | 6×3, 64×96, 14 fps | Assembly morph (21 ticks), bright/cracked/dim/core-glow/repair/low-HP (blade silhouette every state), idle orbit layout reference (orbit procedural in engine) |
| vfx_dash_trail | 5×1, 96×64, 18 fps | Ground-hugging streaks + shard afterimages, ≤6 ghosts |
| vfx_death_respawn | 10×1, 96×128, 10 fps | Shard dissolve → beat → reform at sanctuary; no respawn explanation |

### V-02 CombatFeedback → `Production/VFX/CombatFeedback/`
| Sheet | Grid × cell | Contents |
|---|---|---|
| vfx_enemy_telegraph | 4×5, 96×48, GroundDecals | Circle/cone/lane/ring/targeted × fill 25/55/85/100%+lock; drawn == true ground shape |
| vfx_boss_sweep_slam | 8×2, 192×96, 10 fps | Sweep sector + slam circle: cols0–4 red telegraph+lock, cols5–7 black-violet/magenta impact inside same shape |
| vfx_hit_spark | 5×4, 64×64, 18 fps | Normal / weakness-crit cross-star+ring / block fan / resist grey thud |
| vfx_feedback_extra | 6×3, 64×64, 12 fps | Stagger stars+chevron, plum-backed analysis footprint sweep, pickup/XP round motes |
| vfx_levelup_shard_orbit | 12×1, 128×128, 12 fps | 6 white shards orbit iso ellipse + gold ring/motes; loop |

### V-03 SanctuaryCorruption → `Production/VFX/SanctuaryCorruption/`
| Sheet | Grid × cell | Contents |
|---|---|---|
| vfx_sanctuary_heal | 8×1, 96×128, 10 fps | Heal/repair/save: gold motes, white shards, slow ground ring; loop |
| vfx_shrine_unlock_burst | 10×1, 192×192, 12 fps | Resonance/Dawnbrand unlock burst, expanding ring + rays + 6 shards |
| vfx_corruption_pool | 4×1, 128×64, 8 fps, GroundDecals | Pool pulse: black core, violet rim, cracks, eyes; irregular edge ≠ telegraph |
| vfx_shrine_glow | 8×1, 128×128, 10 fps | Shrine idle glow 8f soft breathe (own sheet/pivot) |
| vfx_safe_boundary | 4×1, 160×80, 6 fps | Safe-boundary plum-backed gold ring + diamond ticks, scales independently |
| vfx_corruption_wisps | 8×1, 128×128, 10 fps | Tapered corruption wisps rising, no pool baked in |
| vfx_resonance_gate_overlay | 8×1, 128×128, 10 fps | Resonance seam/lock/opening-light OVERLAY only (doors = environment E-06/L-02), zero purple |
| vfx_boss_defeat_dispersal | 12×1, 192×160, 10 fps | Boss defeat at boss scale: large wisp cluster bursts → fragments fall+shrink → pool contracts, readable tail (SPEC 10+ f) |

### V-04 AmbientStaging → `Production/VFX/AmbientStaging/`
One item per sheet, own pivot, independently placeable/culled. First
cull layer. No fade-mask art (material alpha, see above).
| Sheet | Grid × cell | Contents |
|---|---|---|
| vfx_shadow_small | 1×1, 64×32 | Static dark-plum contact shadow, alpha 115 |
| vfx_shadow_large | 1×1, 128×64 | Static dark-plum contact shadow, alpha 100 |
| vfx_cast_shadow_blob | 1×1, 120×50 | Tall-prop cast blob, alpha 80, offset SE at placement (locked light) |
| vfx_ambient_dust | 6×1, 64×64 | Dust motes loop |
| vfx_ambient_leaves | 6×1, 64×64 | Falling leaf shapes loop |
| vfx_ambient_steam | 3×1, 64×96 | Grey-blue shaded soup steam, reads on white+dark |
| vfx_ambient_hearth | 3×1, 64×64 | Desaturated amber flame + logs + low glow |
| vfx_ambient_ford_shimmer | 4×1, 96×48 | Ford water iso shimmer decal |
| vfx_ambient_splash | 4×1, 64×48 | Ford step splash + ripple |
| vfx_ambient_grass_sway | 4×1, 64×64 | Grass sway support (banner sway = E-09 prop frames; title backdrop = UI F-05) |
| vfx_ambient_night_pool | 1×1, 128×64 | Night window/hearth light pool, low alpha |

## Wiring points (no scene wiring done — integrator ticket)
Slice each sheet by JSON grid/pivot (Unity importer: Sprite, Multiple,
grid by cell size, PPU 48, point, no compression — `.meta` installed as
texture with PPU 48/point/no-compression; slicing not baked into meta).
Spawn: Dawnbrand/basics at Elyra foot_center (pivot 0.30/0.5), dash
stamps behind Elyra, hit sparks at contact point, telegraphs
ground-projected scaled uniformly to true radius, sanctuary at shrine
crystal socket, death dissolve at death point / reform at sanctuary,
shadows under actors/props (never baked), steam at pot, splash at ford
foot point. Pools per JSON; prewarm at load/sanctuary.

## Validation done
Generator asserts: frame count = grid, cell size exact, no empty
frames, **min frame margin ≥2 px on every sheet** (no clipping).
Independent validation: sheet size = JSON grid; palette-semantics exact
-hex scans above; **every telegraph + boss pixel inverse-projects inside
its true ground shape (0 px outside)**; Dawnbrand peak spans both
crossing arcs; basic-hit rows pairwise distinct; dark-coral edge vs
marble ≥3:1, plum vs white, analysis cyan vs dark, steam shade vs
white; installed Unity copies md5-identical to source sheets.
White|marble|dark preview inspected. **Not done:** whole-set re-QC verdict,
in-engine import/slice, drawn-vs-true in-game measurement, 3-telegraph
overlap screenshot, POCO FPS/thermal, cast side-by-side, Neonyne verdict.
