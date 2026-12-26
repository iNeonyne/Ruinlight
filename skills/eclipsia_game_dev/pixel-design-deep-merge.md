# Eclipsia production authority: `../../docs/PIXEL_ART_PRODUCTION_BIBLE.md` defines the current pure 2D art direction. This file is the supplemental pixel-craft technique reference and must not be used to reintroduce 3D workflows, new PPU tiers, or palette changes.

# 2D pixel design — deep selective merge (2026-12-26)

> **Two PPU tiers (2026-12-26, supersedes any single-tier PPU48 statement below):** 48 characters/tiles/UI/VFX; 128 HD detailed props with declared height. See `pixel-rig-spec.md`.

Own wording, gaps only. Already held elsewhere and not repeated:
PPU48/foot pivot, 48x72 hero, locked light, plum outline, 3-4 step
hue-shifted ramps, no pillow/gradient/AA, palette audit, isolated-pixel
and touching-tone checks, feature-scale lock, cast lineup, 47-tile
autotile, seamless proof, frame budgets, procedural cycle generator,
UI-as-UI audit, POCO readability gates. Sources/licences: THIRD_PARTY.md.

## Contents
- [Cluster craft: jaggies, banding, doublies](#cluster-craft-jaggies-banding-doublies)
- [Selective AA and selout](#selective-aa-and-selout)
- [Palette architecture](#palette-architecture)
- [Material shading recipes](#material-shading-recipes)
- [Dithering taxonomy](#dithering-taxonomy)
- [Tilesets: repetition and value noise](#tilesets-repetition-and-value-noise)
- [Sprites and mobile readability](#sprites-and-mobile-readability)
- [UI pixel specifics](#ui-pixel-specifics)
- [Animation principles, pixel-adapted](#animation-principles-pixel-adapted)
- [Rejected](#rejected)

## Cluster craft: jaggies, banding, doublies

- Think in clusters, not pixels: every mark is a shape of 2+ pixels
  with a job (form turn, material break, identity cue). A 1px detail
  that is not a declared exception (eye glint, core spark, shard tip)
  is noise at POCO size — grow it into a cluster or delete it.
- Jaggies: a diagonal/curve reads clean when its step runs follow a
  deliberate rhythm (e.g. 3-2-3-2 or 2-1-2-1), not random 1-3-1-2.
  Fix the longest/shortest run first; one irregular step in an
  otherwise even stair is the one the eye catches. Curves tighten
  their runs toward the ends, straight diagonals keep one ratio.
- Banding: parallel 1px bands that hug the outline or each other
  read as contour lines, not form. Cure by breaking the band —
  vary its width, merge it into the neighbouring mass, or drop the
  intermediate tone. Shading bands must describe a plane change,
  never trace the silhouette.
- Doublies: two parallel lines of the same tone 1px apart (often
  outline + shadow) double the visual weight and look like a
  printing error. Merge, offset by a full cluster, or recolour one
  to its material shadow.
- Value grouping before detail: squint/greyscale check — the sprite
  is 3-5 value masses first (hair, face, torso, skirt/cape, accent).
  Detail inside a mass stays within that mass's value band or it
  punches holes in the read. If the greyscale masses merge with the
  background mass, fix values, not saturation.
- Negative space is drawn too: gaps between arm/torso, legs, shards
  and hair must survive at native size; a 1px gap that closes in
  some frames flickers — widen to a stable cluster or close it
  deliberately in every frame.

## Selective AA and selout

- Default remains no AA inside sprites. The one exception: a long
  diagonal edge against a *known, fixed* background (UI panel edge,
  portrait frame, sanctuary floor diamond) may take one intermediate
  tone from the existing ramp on the inside of the edge. Never AA
  against transparency — the halo returns on the other background.
- Selout (selective outline): outline tone may lighten where the
  form turns toward the locked light and stay darkest at contact/
  underside, using ramp shadow tones, never a new colour and never
  lighter than the adjacent fill. Elyra's plum outline stays the
  darkest entry on her silhouette; selout applies to props/enemies
  first, cast only by identity-sheet amendment.
- Anti-aliased *concept* art is reference only; production pixels
  are placed, not sampled. A downscaled concept that needs AA to
  read has failed the cluster test — redraw at native size.

## Palette architecture

- Ramps are shared infrastructure: one ramp per material family
  (stone, wood, cloth navy, marble, corruption purple) reused
  across region assets; a new ramp needs palette approval like a
  new colour. Shared ramps are how a region reads as one place.
- Ramp construction order: pick base at the value the material
  occupies in the scene hierarchy (ground < props < cast), then
  shadow by hue-rotating toward the ambient (cool plum/violet for
  Eclipsia) and dropping saturation slightly, highlight toward the
  warm light and raising saturation only for glossy materials.
  Equal value steps look mechanical; compress steps near the base,
  widen toward the extremes.
- Saturation budget: the most saturated pixels on screen belong to
  gameplay signals (core, telegraph, corruption, sanctuary accent).
  Background ramps cap saturation below cast ramps; a saturated
  ground tile steals the accent role. Audit by saturation-sorted
  swatch strip per region, not by eyeballing one sprite.
- Colour-role registry per region: each hue family owns one job
  (navy = West cloth/banner, purple = corruption, white crystal
  = Elyra only (red lining is dress accent, not identity)). A new asset borrowing another job's hue needs a
  recorded reason or a recolour. Element hues stay fixed game-wide.
- Palette file is versioned with the assets: swatch strip PNG +
  ramp table in metadata; tools import it, nobody eyedrops from a
  screenshot. Off-palette pixel = failed audit, not a style choice.

## Material shading recipes

One locked light (above/front-left) for all; material = how the
ramp is distributed, not a new light.

- Matte cloth/skin: wide base plane, shadow cluster under
  overhangs and on the far side, highlight as a broad lighter
  plane, never a dot. Folds are 2-3 large shadow shapes following
  gravity, not many thin lines.
- Metal/gold trim: high contrast, small near-white highlight
  cluster, dark reflected band beside it, mid-tone kept narrow.
  Gold reads by the dark-light adjacency, not by yellow area.
- Stone/marble: low saturation, large flat planes per face
  (top lightest, front mid, side dark in iso), cracks as single
  dark clusters that stop at face edges; veins sparse and broken,
  never a continuous web. Chips catch light on their lower edge.
- Wood: plank direction shown by long value bands along the grain,
  end grain darker with ring clusters; knots are one dark cluster
  with a light crescent under it, used sparingly or they become
  pattern noise.
- Foliage/grass: value clusters by clump, darkest at the base/
  interior, lightest tips toward light; individual blades only at
  silhouette edges. A uniform speckle field reads as static.
- Water/pools: darkest value mass with a few horizontal highlight
  dashes aligned to the iso axes; corruption pools add slow
  purple rim clusters, never blue sparkle (blue is not corruption).
- Crystal/shards: faceted planes, one bright facet, one deep
  facet, hard edge between; glow is a separate overlay sprite,
  never baked halo pixels around the shard.
- Hair: one mass with a single shadow shape and a light band
  following the head form; strand lines only where they separate
  locks at the silhouette. Elyra's white bob must keep a shadow
  mass or it vanishes on light screens (existing gate).

## Dithering taxonomy

Existing rule stands: fixed pattern, ramp-adjacent tones, named
region only. Depth beyond that:

- Pattern choice by job: 50% checker = strongest blend, large
  flat areas only (sky/wall gradients in backgrounds); 25%/75%
  sparse = subtle value nudge; ordered Bayer = even mechanical
  texture, suits stone/metal floors; organic/contour dither =
  rough natural material (dirt, thatch, corrupted ground), pattern
  follows the form, never a screen-space grid over a curved form.
- Error-diffusion (Floyd-Steinberg) is banned in production
  sprites/tiles: its irregular speckle breaks cluster craft,
  shimmers in animation and cannot be hand-repaired. Concept
  conversion only, then redrawn.
- Never dither: characters that move (shimmer), faces, UI text/
  panels, telegraphs, anything under ~16px, or across a material
  boundary. Dither density must survive the 50% shrink test or it
  is just noise with extra steps.
- Animated dither (pattern phase shifting per frame) only for
  water/corruption surfaces, phase-locked to the surface's own
  cycle, checked in motion at POCO size; if it crawls, cut it.
- Dither is not a missing ramp step: if a form needs a mid-tone
  everywhere, add the ramp step by palette approval instead of
  checkerboarding the whole sprite.

## Tilesets: repetition and value noise

Autotile counts, seamless proof and variant weighting already held.
Gaps:

- Repetition audit: tile the ground 8x8+ at native size and look
  for the eye catching a repeating landmark (bright cluster, dark
  blob, diagonal). Any feature visible in the repeat gets dimmed,
  moved to a decoration layer, or split across variants. The
  ground's job is to disappear under gameplay.
- Value noise budget: ground tiles live in a narrow value band;
  contrast inside a tile (cracks, pebbles, grass tufts) stays
  below the contrast between ground and any actor/prop standing on
  it. One high-contrast ground detail per tile maximum, and never
  in signal hues.
- Edge honesty: transition tiles carry the material change, not a
  drawn border. A dark outline baked around every terrain region
  reads as a board game; use value step + scattered edge clusters
  (tufts, rubble) straddling the boundary instead.
- Macro variation over micro detail: large soft value patches
  spanning many tiles (worn path centre, damp hollow, ash drift)
  via overlay decals beat per-tile detail for breaking monotony,
  and they survive streaming-cell seams if placed in world space.
- Animated tiles (water, corruption, grass sway): 2-4 frames,
  phase offset by deterministic cell hash so neighbours do not
  pulse in unison; amplitude small enough that a telegraph drawn
  over it stays exact.

## Sprites and mobile readability

Existing POCO gates stand. Additions:

- Read order at a glance: silhouette -> accent -> face/core ->
  detail. If detail is noticed before the accent in the 0.7s
  glance, detail contrast comes down. Enemies invert this on
  purpose during telegraphs: the attacking limb/weapon cluster
  becomes the accent.
- Minimum identity cluster: each cast/enemy identity cue (twin-tails (superseded A3/porcelain design, not v3),
  core, banner cross, horn mass) is at least a 2x2
  cluster at native size in every direction it must read; a cue
  that is 1px in some facing gets redrawn for that facing, not
  excused.
- Busy-background test set is fixed: West battlefield, sanctuary
  marble, corruption pool, dark interior, white/light screen.
  A sprite passes all five or the failing background gets a
  recorded value/saturation adjustment — no per-scene recolour.
- Sunlight/brightness: check at low screen brightness and with a
  warm colour filter; dark-plum outline on dark armour must not
  merge into one blob — the armour shadow ramp keeps one step of
  separation from outline at all times.
- Touch-target honesty: tappable UI/icons are sized by finger
  (existing UI rules), but their *art* must still read when the
  visible glyph is smaller than the target — pad with transparent
  or panel, never stretch the glyph.

## UI pixel specifics

UI-as-UI audit, typography, icons and nine-slice already held.

- Pixel UI uses the same cluster craft as sprites: panel corners
  are drawn clusters, bevels are 3 tones (light top-left, base,
  dark bottom-right) matching the locked light; pressed state
  inverts bevel and shifts content 1px down-right, disabled state
  desaturates toward the panel value, never just transparency.
- Bars (HP/repair/ultimate): fill is a flat ramp colour with a
  1px lighter top row; segment ticks are darker clusters *inside*
  the fill; empty portion is a distinct dark mass, not the panel
  showing through. Ultimate-ready state adds shape change (notch/
  glow cluster), not colour alone.
- Pixel font discipline: glyphs on a fixed grid, one weight,
  counters (a/e/o interiors) at least 2px open at native size;
  if a string needs smaller text, shorten the string — never
  scale the font non-integer. Dialogue/body text may use a clean
  non-pixel face (existing typography rule); pixel face is for
  numbers, labels, titles.
- Icon state set per icon: normal, pressed, disabled, locked,
  new/attention — drawn as cluster deltas on one construction,
  same grid/keyline (existing icon spec), checked as a strip.

## Animation principles, pixel-adapted

Frame budgets, key-poses-first, tick timing and loop-pop already
held. The classic principles, translated:

- Timing/spacing chart per clip: record per-frame durations and
  spacing intent (ease-in cluster, snap, settle) in metadata;
  even spacing everywhere reads robotic. Attacks: slow
  anticipation, 1-2 frame strike, longer recover (existing
  numbers win); idle: spacing so slow it is mostly holds.
- Arcs: limbs, shards, cloth tips travel on arcs, not straight
  lines between keys; in pixel terms the intermediate cluster
  positions curve — check by overlaying frame centroids, a
  straight centroid line on a swing is a defect.
- Secondary action: hair/cloth/shard follow-through lags the body
  by 1-2 frames and settles in shrinking steps (existing shard
  rule, now general); secondary never starts before the primary
  and never outlasts the recover into the next action.
- Squash/stretch with mass conserved: widen as you shorten,
  total opaque pixel count per frame stays within a small band
  (loop-pop/mass checks); stretch only along the motion axis,
  1-2px at hero scale, never on the face module.
- Smear frames: one frame may stretch a fast limb/weapon cluster
  along its arc to cover the path, held 30-60ms, palette from the
  limb ramp lightened one step; smear is a pose, not transparency
  blur, and never carries the hitbox read (telegraph rules win).
- Sub-pixel illusion by value shift: for slow tiny motions (eye
  glance, breathing, floating shard bob under 1px), shift cluster
  values instead of positions — darken the trailing pixel,
  lighten the leading one. Positions stay integer; the eye reads
  half-pixel motion. Never for foot placement or combat poses.
- Staging: one clear action per beat; in a multi-enemy frame the
  telegraphing enemy owns the largest silhouette change. Appeal =
  the identity cues stay readable in every key pose (existing
  silhouette test), exaggeration goes into pose spacing, not
  proportions.
- Straight-ahead vs pose-to-pose: pose-to-pose for gameplay
  actions (keys tied to ticks); straight-ahead only for organic
  cycles (fire, water, corruption) where no tick contract exists.
- Onion-skin review: check adjacent frames overlaid for swimming
  outline (edge pixels wandering without form change), volume
  drift and foot-row stability before the animated preview gate.

## Rejected

- Retro hardware palettes (NES/Game Boy/PICO-8 presets), era
  conversion pipelines, photo-to-pixel quantize-and-ship.
- Error-diffusion dithering in production, AA against
  transparency, gradient/blur tools inside sprites.
- Installing any pixel toolkit/scripts/MCP; Aseprite/LibreSprite
  stay optional editors under existing tool rules, recipes and
  palette files remain the source of truth.
- 16x16/32x32 tiny-sprite contracts, side-view/platformer
  assumptions, RPG Maker/Godot sheet formats (already rejected).
- Named-artist/game imitation as a style target.
