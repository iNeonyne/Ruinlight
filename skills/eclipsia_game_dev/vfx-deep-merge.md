# VFX deep merge (2026-12-26) — pixel/elemental/corruption/boss/weather

> **Current art density (2026-12-26):** new world-space VFX sprites use 256 PPU; UI overlays use independent screen-space scaling. Existing 48/128 PPU effects are legacy migration inputs only. See `pixel-rig-spec.md` and `docs/PIXEL_ART_PRODUCTION_BIBLE.md`.

Own wording, gaps only beyond `design-specs.md` VFX section and
`batch1-tech-merge.md` (timing/layers/shader contract). Sources/licences
in `THIRD_PARTY.md`. Built-in RP, 256 PPU for new world-space sprite art, 120 FPS render / 60 Hz sim.
No building, no canon change. Colour language already fixed in
design-specs is not repeated; this file adds identity, production and
budget discipline per effect family.

## Contents
- [Effect registry](#effect-registry)
- [Pixel flipbook production](#pixel-flipbook-production)
- [Element identity beyond colour](#element-identity-beyond-colour)
- [Corruption vs Void](#corruption-vs-void)
- [Hit sparks and contact variants](#hit-sparks-and-contact-variants)
- [Trails](#trails)
- [Dissolve](#dissolve)
- [Telegraphs deep](#telegraphs-deep)
- [Weather and ambient particles](#weather-and-ambient-particles)
- [Boss VFX](#boss-vfx)
- [Performance budgets, Built-in RP](#performance-budgets-built-in-rp)
- [Verification](#verification)

## Effect registry

One row per effect in a checked-in sheet (data, not prose): stable ID,
owner (Elyra/enemy/boss/world/UI), role (telegraph/contact/status/
ambient/decorative), element or none, anticipation/impact/dissipation
ticks, colour key, worst-case copies on screen, peak full-screen-
equivalent fill (below), pool size, reduced-flash/motion variant,
cleanup rule. CI/headless check fails on: telegraph without
anticipation phase, decorative effect using a gameplay colour key,
worst-case copies × fill over budget, missing reduced variant for
flashing effects. An effect not in the registry does not ship.

## Pixel flipbook production

- Author new world-space VFX sprites at 256 PPU; UI overlays use independent screen-space rules. One canvas/pivot per
  effect family, foot/ground pivot for ground effects, contact pivot
  for hit effects. Frames in reading order, power-of-two atlas,
  2–4 px gutter, point filtering, no compression, integer scale only.
- Shape first in flat silhouette at native size on white/dark/
  battlefield; ramp second; detail last. If the silhouette does not
  read in greyscale at POCO size, more particles will not fix it.
- Expand → peak → disperse: brightest/largest frame is the impact
  tick, never mid-dissipation. Hold peak 1–2 ticks; dissipation
  shrinks and desaturates, it does not just fade (fade-only reads as
  a sticker dimming).
- Procedural generation (parameterised spark/ring/shard cycles) is
  fine as source if recipe + seed + palette are checked in and output
  is palette-snapped, outline-checked and previewed animated at
  native size before packing. No smooth gradients, blur or AA inside
  pixel effects; soft glow is a separate additive halo sprite with
  its own fill budget, never baked into the pixel frames.
- Loop-pop check on looping effects (sanctuary ring, corruption pool,
  status aura): first/last frame diff and a 3-loop watch; a visible
  restart pulse is a defect unless authored as a heartbeat.

## Element identity beyond colour

Colour alone never identifies an element (colour-vision, bright
floors, weather grade). Each element owns a shape + motion + edge
signature, consistent across Elyra skills, enemy attacks, environment
and UI icons. Starting signatures to playtest (art direction, not
canon; element assignment per skill stays as canon docs state):

- **Radiance:** straight rays / halo arcs, outward radial motion,
  hard bright edge, gold-white. Clean geometry, no wobble.
- **Verdance:** leaf/petal shapes, curling growth motion, soft
  organic edge, green-amber. Grows, never explodes.
- **Tide:** crescent waves, lateral sweeping motion, foam-dot edge,
  river-teal (never on Elyra's body; effects only). Flows around.
- **Stone:** angular shards/blocks, rising-then-settling motion,
  chipped edge, slate/ochre. Heavy: slow start, hard stop, dust.
- **Ember:** flame tongues/sparks, upward flicker, ragged edge,
  orange over dark-red. Consumes upward, leaves ash motes.
- **Storm:** jagged branching lines, instant strike + after-ring,
  electric edge, pale yellow-violet. No travel time illusion.
- **Frost:** crystal needles/snowflake facets, crystallising spread
  from contact point, faceted edge, pale mint-white. Freezes in
  place, cracks on break.
- **Void:** inverted shapes (dark core, bright rim), inward
  collapsing motion, eaten edge, violet-black. Pulls in, never
  bursts out — that inversion is the tell vs Ember/Radiance.

Test: greyscale contact sheet of all eight at native size; a tester
names element by shape/motion alone. Two elements confusable in
greyscale = redesign one silhouette, not recolour.

## Corruption vs Void

Highest confusion risk in the game: both violet/black. Keep them
separable without colour:

- Corruption is **wrong growth**: rifts, eyes, tendrils, pooling,
  irregular asymmetric shapes, slow pulsing, attached to places/
  bodies, leaves residue. It spreads and lingers.
- Void is **clean absence**: geometric, symmetric, brief, centred on
  a caster/skill, collapses and is gone. No eyes, no tendrils, no
  residue.
- Corruption never uses Elyra's white-crystal identity, never forms halo/arc/lance
  skill silhouettes, and its telegraphs still obey enemy-telegraph
  colour/shape rules (danger reads first, flavour second).
- Cleansing/severance VFX: corruption breaks into dull fragments
  that fall and fade (not sparkle), then ordinary light/grass colour
  returns — the reward is normality, not a bigger explosion.

## Hit sparks and contact variants

- Spark shape encodes result: hit = radial burst along impact
  normal; crit/weakness = larger cross-star + ring; block/shield =
  flat fan deflected sideways; whiff = thin arc only, no sparks;
  kill = burst + body dissolve start; player hurt = inward red-edge
  shards at Elyra, never enemy-telegraph fill on her body.
- Sparks are hard pixel shapes (2–6 px), gravity-lite arcs, 6–14
  tick life, count from design-specs tiers. Direction matters: a
  leftward strike throws sparks rightward — symmetric bursts read
  as UI, not contact.
- Contact point is the confirmed hit position (distance-bridge rule),
  sparks spawn there on the damage tick, staggered damage numbers
  never merge into the spark cluster.

## Trails

- Trail = sampled ribbon of pixel quads or fading afterimage stamps
  at fixed sim-tick intervals (never render-rate; density must match
  at 60/120 Hz). Width tapers tail-ward, alpha quantised in steps
  (pixel look), colour from element ramp, hard edge — no smooth
  gradient ribbon.
- Dash trail: short, low, ground-hugging, gone before it could be
  mistaken for a second Elyra. Skill trails follow the shard/weapon
  silhouette. Projectile trails encode element + speed (longer =
  faster) and stop dead on impact/cancel.
- Cap total trail quads per effect in the registry; crowd
  suppression shortens decorative trails before touching telegraphs.

## Dissolve

- Pixel dissolve = thresholded noise in sprite-local space with a
  hard 1 px burning/freezing/corroding edge in element colour;
  no smooth alpha fade for deaths/teleports (fade reads as ghost,
  dissolve reads as destruction). Edge colour tells cause: ember
  orange, frost mint, corruption violet-black, sanctuary gold.
- Directional dissolve (bottom-up death, top-down spawn) beats
  uniform noise for readability; keep foot shadow until body is
  mostly gone, then fade shadow last.
- Dissolve progress is presentation state reset on pool reuse;
  gameplay death/removal timing never waits for dissolve end.
  Reduced-motion variant: short fade + fragment drop.

## Telegraphs deep

Beyond batch1 ground-shader contract:

- Shape vocabulary is fixed game-wide: circle = radial AoE, cone =
  facing sweep, line/rectangle = dash/beam lane, ring/donut = safe
  centre or edge, converging markers = targeted strike. A new shape
  needs a teaching beat; never reuse a shape with opposite meaning.
- Fill pattern encodes time-to-impact class (solid edge pulse =
  imminent; shrinking inner shape = charging; dotted boundary =
  tracking still moving). Lock moment gets its own visual beat
  (edge snap + sound), because "when do I move" is the fairness
  question.
- Overlapping telegraphs: boundaries stay individually readable
  (edge drawn above fills, fills alpha-capped so overlaps do not
  white-out); if three overlaps hide the safe lane, stagger the
  attacks, do not shrink warnings.
- Telegraphs sit in the canonical GroundDecals band
  (`isometric-merge.md` sorting list): above floor, below actors,
  but their boundary edge renders above decorative VFX and weather;
  nothing decorative may cover a boundary.

## Weather and ambient particles

- Weather is authored states (atmosphere merge), particles are its
  cheapest layer: rain = short diagonal streak stamps, snow = slow
  drifting dots with sway, ash/embers = rising motes near corruption/
  Ember sites, pollen/spores = Verdance drift, mist = large soft
  quads (the fill-rate danger — few, slow, low alpha, never stacked
  over combat centre).
- Ambient budget is separate and first to be suppressed: weather
  density scales down in combat, at low quality tier, and whenever
  telegraphs are active; it never scales up over a boss arena.
- Particles spawn in a camera-relative box, wrap/recycle, no
  per-particle C# update; one ParticleSystem (Shuriken) per weather
  type, pooled across areas. VFX Graph is not adopted (Built-in RP,
  compute variance on Android) without a migration ticket.
- Weather never changes telegraph contrast below the checked floor:
  verify worst-weather screenshot per region before shipping a state.

## Boss VFX

- Boss effects scale by silhouette and arena coverage, not particle
  count: bigger telegraph shapes, phase-change transformation
  (dissolve/reform, corruption flare, element shift) as a readable
  state change with a safe beat, signature attack gets the largest
  anticipation in the fight and a unique shape/sound pair.
- Phase transitions clear or convert active decorative VFX so the
  new phase reads clean; lingering danger shapes from the old phase
  either finish honestly or are visibly cancelled — never silently
  removed while still damaging.
- Boss hit feedback stays proportional (flash/sparks) without
  hitstop-scale freezes that break boss rhythm; kill sequence is
  the one place spectacle may exceed the ultimate, once.
- Arena-wide effects (ring walls, corruption pools, falling debris
  markers) are telegraphs with boss timing rules, budgeted at
  worst-case overlap with adds.

## Performance budgets, Built-in RP

Measure fill, not counts. Full-screen equivalent (FSE) = transparent
area drawn ÷ screen area at peak frame, counted with overlap.

- Starting budgets to verify on POCO (playtest numbers, not canon):
  basic hit ≤0.05 FSE peak; skill ≤0.25; ultimate ≤0.8 brief;
  boss signature ≤0.6; weather/ambient ≤0.3 sustained; whole-frame
  transparent total ≤1.5 FSE sustained, ≤2.5 for <0.5 s peaks.
  One textured quad/ring/flipbook beats a particle cloud for the
  main shape; particles are breakup/fluff under the canonical cap
  in `performance-and-packages.md` (≤300 normal, ≤500 absolute
  worst case incl. ult/boss, ≤~100/emitter — ambient inside cap).
- Shuriken ParticleSystem only; no VFX Graph, no compute, no
  per-particle managed callbacks, no collision modules by default.
  Custom vertex streams / one shared uber material with per-particle
  data only if profiling demands it.
- Alpha-test/cutout for hard pixel shapes where possible (cheaper
  than blended overdraw and keeps pixel edges); additive reserved
  for cores/halos with area caps. Sort VFX layers deliberately;
  transparent sorting artefacts are readability bugs.
- Prewarm pools at load/sanctuary (textures, materials, variants
  resident); first ultimate/boss signature must not compile or
  allocate. Quality ladder cuts ambient → debris → halo → minor
  sparks; telegraph boundaries, lock pulses, player marker and boss
  active edges are never cut at any tier.
- Profile worst case, not hero case: max enemies + 3 telegraphs +
  weather + ultimate on POCO after thermal soak; editor GPU time is
  not evidence.

## Verification

Per effect: registry row complete; greyscale element test; native-
size contact sheet white/dark/battlefield/worst-weather; per-tick
sheet anticipation→dissipation with hitbox overlay for damaging
effects; one copy and worst-case crowd; reduced flash/motion and
muted still read; FSE measured and within budget; POCO soak profile
for skill/ult/boss/weather tiers. Screenshot or it is not done.
