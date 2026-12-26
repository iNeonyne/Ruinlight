# Vegetation / foliage pixel merge

Gaps only beyond pixel-design-deep (clump value clusters, tileset
audit) and atmosphere weather. Own wording, no install/scripts.
Open before tree/bush/grass/foliage tickets.

## Contents
- Species as numbers, scale first
- Trees
- Bushes and grass
- Foliage clusters and canopy volume
- Wind sway
- Seasons and region variants
- Corruption variants
- Placement, sorting, collision
- Budgets and QA

## Species as numbers, scale first
- A species is a small parameter table, not a drawing: height
  range, trunk girth/taper, fork height/count, crown spread and
  squash, leaf-clump size, palette ramp, sway stiffness, season
  behaviour. New species = new row + 1-2 selling traits (white
  bark, hanging twigs, level needle tiers), not new code or botany.
- Scale from Elyra (1.5u, 48x72): grass tuft knee-height, bush
  waist-to-head, tree crown well above head or it reads furniture.
  Never shrink a tree to fit a clearing; crop crown by camera or
  pick a smaller species. Record real height in metadata.
- Deterministic seed per instance: same seed+species+age paints
  identical pixels anywhere; texture hashed from plant-local
  coordinates, never scene position, so placed copies don't crawl.
- Age/state read from the seed plan (sapling, mature, dead,
  stump, fallen log) — one source, variants are reads, not
  separate drawings. Cache few states; unbounded state cache is
  a memory leak in streaming cells.

## Trees
- Trunk first as tapered, slightly wandering form with root flare
  at the foot; branches fork upward, thinner and shorter each
  generation, tips carry clumps. Straight pole + ball canopy is
  the failure shape.
- Bark: long value bands along trunk, dark marks/furrows sparse,
  moss only on shaded/base side. Dead tree: no clumps, stub
  branches, pale grey ramp — silhouette must say dead in greyscale.
- Crown: 3-7 overlapping clumps of unequal size, gaps showing
  sky/background between some; solid disc reads lollipop. Lower
  clumps darker (self-shadow), top clumps catch light.
- Iso: crown offset slightly toward back axis so foot/trunk base
  and contact shadow stay visible; occluder trees get fade/cutaway
  contract, never hide Elyra or telegraphs.

## Bushes and grass
- Bush = cloud of clumps lit as one rounded mass: darkest
  interior/base, mid shell, light tips toward front-left light.
  Outline bumpy by clumps, not smooth ellipse, not speckle.
- Grass tuft: blades only at silhouette edge, interior is value
  mass; arching blades from a dark base knot. Comb/aloe look =
  blades too even, too upright, too separated — vary length,
  lean and grouping (3-5 blade fans).
- Ground cover is a tile/decal job, not thousands of tuft
  sprites: value-noise budget per tile, tufts as accents at
  edges, paths and ruin bases. Density declares where feet go.
- Flowers/fruit: few saturated accent clusters max, never signal
  colours (interact/sanctuary/corruption purple/Elyra red);
  accent count scales down with distance tier.

## Foliage clusters and canopy volume
- Light the cluster volume, not each leaf: shade by position in
  the mass (top/front light, bottom/interior dark) so canopy
  reads 3D-pixel volume. Per-leaf random light = static noise.
- Four-stop ramp per species (deep shade, shade, mid, warm tip);
  shade leans cool, tips lean warm. Shared region ramps, species
  differ by hue shift + trait, not whole new palettes.
- Leaf detail only at silhouette and light edge; interior stays
  chunky clusters >=2x2 at native size. Isolated pixels = fail
  (existing pixel-forge gate).
- Underside/turned leaves: pale desaturated version of ramp,
  shown sparingly in sway; whole clump flipping reads as blink —
  stagger by per-clump phase.

## Wind sway
- One shared wind field (time + world position + seed phase):
  neighbours sway together in gusts, never each plant on its own
  clock. Gust travels across a field visibly.
- Rooted motion: base fixed, displacement grows with height;
  trunk bends, clumps move as blocks, grass tips move most.
  Row-by-row shifting tears trunks — move parts, not scanlines.
- Whole-pixel offsets only at native size; sub-pixel sway via
  value-shift on edge clusters. Amplitude 1-2px bush/grass,
  crown 2-3px tree, period slow (seconds), ease in/out, pause
  between gusts. Reduced-motion setting freezes sway, keeps
  silhouette.
- Sway never moves collision, foot pivot, sorting point or
  contact shadow. Shadow may breathe 1px, never detach.
- Weather coupling: storm = larger amplitude + leaf particles
  (ambient budget, suppressed first); calm sanctuary = near
  still. Sway must not mask telegraphs or enemy tells.

## Seasons and region variants
- Season is a look read from same plan: spring pale tips/blossom
  accents, summer full ramp, autumn hue shift + thinner clumps,
  winter bare branches + snow caps on upward faces only.
  Cross-fade by palette/clump swap, never per-pixel dissolve.
- Eclipsia regions own the season feel, no global calendar sim
  unless ticketed: West reclaiming green, South dry amber-green,
  East alpine sparse, North pine/snow, Center dead/blackened.
  Same species across regions = ramp + density change, trait kept.
- Post-cleansing/god-death change is authored state swap (grass/
  flowers return, thaw growth, dead forest seeds) with scars
  remaining — vegetation tells the story beat, not a timer.

## Corruption variants
- Corruption = wrong growth, not purple recolour: tendrils
  against gravity/light, eye-like knots, clumps fused into
  smooth masses, leaves pointing inward, residue at base.
  Purple is accent/rim, plant ramp stays recognisably plant.
- Distinct from Void (clean geometric collapse) and from healthy
  Verdance green; greyscale test: corrupted silhouette is
  lopsided/fused vs healthy clumped.
- Cleansed variant returns to normal clumps with scar: pale bark
  patch, missing clump, new shoots at base. Never instant
  perfect tree.
- Corrupted vegetation never uses Elyra's white-crystal identity, never hides
  corruption pools/telegraph boundaries; thorn/corruption
  blockers declare collision like props.

## Placement, sorting, collision
- Placement by habitat rules, not uniform scatter: moisture near
  water/ruins shade, dry on exposed stone, clusters with gaps,
  clear of paths/doorways/combat lanes unless authored blocker.
  Scatter-plot audit for clumping/dead zones (level skill).
- Footprint first: trunk/bush base tile = collision foot-box,
  crown overhang is visual only. Grass tufts no collision,
  walk-through with 1px parting or fade if tall.
- Sort by foot-Y of base; crown drawn with trunk as one sprite
  (or back/front split only for authored occluders). Foreground
  foliage occluders: fade when Elyra behind, never over HUD.
- Variants per species: flip allowed for vegetation (not Elyra),
  plus seed variants 3-5 per species per region; identical
  neighbours side by side = fail.

## Budgets and QA
- One sprite per plant, atlas-packed, no per-leaf draw calls;
  sway by shader vertex offset or 2-4 frame flipbook, pooled.
  Fill budget: canopy alpha overdraw counted in VFX FSE tiers;
  dense forest = fewer, larger clumps, not more sprites.
- Distance tiers: near full clumps+sway, mid static sprite,
  far silhouette decal merged into ground/backdrop. Streaming
  cells unload vegetation with cell, seed restores identical.
- QA sheet per species: white/dark/battlefield/greyscale,
  Elyra scale, season + corruption + cleansed states, sway
  loop-pop check, neighbour-variant check, green-on-green tile
  blending check (bush on grass tile must still read by value).
- Reject: 3D leaf cards/GPU grass in game, real-time growth sim,
  botany accuracy over readability, speckle foliage, blue-green
  shade that fights signal colours, paid vegetation packs.
