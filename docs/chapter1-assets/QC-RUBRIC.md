# Eclipsia Chapter 1 — Asset QC Rubric

Status: QC criteria for Chapter 1 (Western Awakening Battlefield / Gate 1A).
Sources: `eclipsia_game_dev` skill + `custom-skills/INDEX.md` routing
(character-design / pixel-design / model-pixel / vfx merges), gdd-canon
§26–§27 as summarised in the skill. This rubric judges execution only; it
does not overturn Neonyne-approved identity designs. No art was made for
this document — existing sheets were inspected visually and measured.

**HD-tier amendment (Neonyne approved, 2026-12-26):** the approved HD
detailed-pixel look is kept. For HD props only (PPU 128, §2.1) the
colour-count cap and no-gradients rule no longer hard-fail an asset;
they are replaced by the measured checks in §2.1/§6/§7/§9.3. Palette
semantics (§3) stay hard for every tier. This amendment does **not**
make any asset final by itself. **Promotion rule (Neonyne, 2026-12-26;
verdict gate removed):** final = independent QC pass (checker ≠ maker)
covering Consistency side-by-side + this rubric measured + in-engine
Playtest (sorting/collision/readability in context, real screenshots),
plus device proof where applicable (touch/HUD, audio mix/speaker,
VFX/combat perf/telegraphs, animation feel, streaming/thermal).
Static props/tiles with editor playtest at phone resolution + sorting
walk-test owe no per-asset device proof; POCO remains the
scene/Gate 1A-Production gate. Neonyne is informed, may reject/reopen,
but no verdict is awaited. Publish/APK/spend/delete/canon-identity
remain Neonyne gates. Regrade: §13. **Strictly-final = 10** (HD-10).

Inspected 2026-12-26:

- Production candidate: `your_files/elyra-uploaded-improved/`
  (sheet 576×1024 = 8 directions × 6 frames of 96×128 cells, preview,
  `elyra-improved-sprite.json`, 48 frame PNGs).
- Production candidate: `your_files/sanctuary-shrine-production/`
  (`sanctuary-shrine-v2-preview.png`, sprite 384×512, 192×256 downscale,
  `sanctuary-shrine-v2.json`).
- Placeholder (greybox only): `your_files/placeholder-art/cast-sheet.png`,
  `enemy-boss-sheet.png`, `environment-sheet.png`.

## 1. Verdict scale

Every asset gets exactly one verdict, recorded with reasons:

| Verdict | Meaning |
|---|---|
| **PASS (final/production)** | May enter the game and the Final Assets Space. Zero hard fails (§9), Consistency + measured QC + Playtest pass by an independent checker, device proof where applicable (header rule). No Neonyne verdict required. |
| **PASS (placeholder)** | Greybox use only. Readable role/scale, labelled placeholder, in the placeholder inventory, never in Final Assets. Palette/style hard fails are tolerated only if listed as known placeholder debt. |
| **FAIL** | Do not integrate as the claimed class. Rework list required; re-QC from §2, not just the fixed item. |

A concept/preview image can PASS as *concept* while the sprite derived
from it FAILs as *production*. Always state which class is being graded,
and label every image shown: concept / contact sheet / in-game
screenshot, placeholder or production.

## 2. Style family consistency (cast-wide gate)

One sprite style family across Elyra, Nia, Maren, enemies, boss, props
and environment. Before any set is called production, view the whole
cast side by side at the same scale (§5 backgrounds, actual size and
enlarged) and check:

- [ ] Same pixel density **within its tier** (two locked standards,
      2026-12-26 HD approval): characters/tiles/UI/VFX authored 1× at
      PPU 48; HD detailed-pixel props at PPU 128 with one declared
      world height per kind (scale = declared ÷ (pxAbovePivot ÷ 128),
      never per-instance). No third density, no arbitrary shrink.
      Known open gap: Elyra PPU 48 vs HD props PPU 128 density
      mismatch (QC proposed Elyra ≈192 px; not done/approved).
- [ ] Same proportion system: hero body 48×72 px in a 96×128 cell
      (128×160 wide skill/ult poses); NPCs 44–56×68–80; small enemies
      32–48 tall; bosses scale by silhouette. Head size, eye height and
      foot row agree across the cast within ±2 px at the same class.
- [ ] Same outline language (§6), same face/eye language, same locked
      light (above / front-left) that never flips on mirror.
- [ ] Same rendering language **within tier**: PPU-48 tier
      (characters/tiles/UI/VFX) = 3–4-value hue-shifted ramps per
      material, clustered pixels, no gradients, blur, pillow shading or
      internal anti-aliasing; colour-count sanity roughly ≤32 colours
      for a character/enemy set and ≤64 for a large PPU-48 prop —
      thousands of colours there = a downscaled painting, not a sprite.
      HD tier (PPU 128 props) = §2.1 exception below; colour count is
      reported for information only and is **not** a hard fail.
- [ ] Backgrounds/tiles narrower in value and saturation than
      characters; props have 3D-like volume inside the isometric sprite
      (not flat cut-outs, not real 3D in game).
- [ ] Per-character identity is one construction: same face, hair,
      outfit, colours and proportions across directions, expressions,
      animations, concept, sprite and UI portrait. Parts/cels are
      reused; poses are never generated independently and hoped to match.
- [ ] Identity sheet exists before batching: silhouette dimensions,
      grid/cell/foot row, palette hex ramps, face-module coordinates,
      1–3 signature details, mirror policy, do-not-change vs
      allowed-variation lists. Cardinal turnaround (S/E/N/W) approved
      before diagonals; back view has no face.

### 2.1 HD-tier exception (Neonyne approved, 2026-12-26)

Applies **only** to declared HD detailed-pixel props at PPU 128
(foot pivot 0.5/0.02). It does not extend to characters, tiles, UI,
VFX, or any undeclared/third density.

- Painterly detailed-pixel rendering is allowed: gradients, many
  colours (the current 10 HD props measure roughly 15k–45k unique
  colours), soft material transitions and fine detail inside the
  silhouette. No colour-count cap, no 3–4-value-ramp requirement.
- The colour-count/gradient hard fail is replaced by **all** of:
  1. **Clean alpha:** semi-transparent pixel count = 0 (binary alpha,
     no AA fringe/halo) — measured, not eyeballed.
  2. **Import:** point (nearest-neighbour) filter, compression None,
     1× PNG, no JPEG/bilinear/arbitrary bitmap rotation.
  3. **Declared world height:** one declared world height (units) per
     prop kind in metadata; scale = declared ÷ (pxAbovePivot ÷ 128);
     never per-instance scaling.
  4. **Effective density in band:** effective density =
     pxAbovePivot ÷ declaredWorldHeight must lie in
     **110–240 px/unit** (see justification below), recorded in the
     QC report for every HD asset.
  5. All other gates still apply unchanged: §3 palette semantics
     (hard), §4 readability at game size, §5 white/dark backgrounds,
     §7 pivot/sorting/footprint, locked light above/front-left,
     strong contrast / no blending, cast/prop side-by-side.
- **Density band justification:** the 10 current HD props measure an
  effective-density spread of 124–232 px/unit. The 110–240 band
  contains that approved-look spread with modest headroom (≈11% below
  the measured minimum, ≈3% above the measured maximum) so the
  amendment does not retro-fail the approved set on density alone,
  while still excluding the PPU-48 tier (≈48 px/unit, a different
  style family) and unbounded upscaling. It is a declared band, not
  per-asset freedom: density is computed from the declared height,
  recorded, and compared side by side (§2); variants of one kind
  share the declared height, and a density outlier within a kind is a
  Consistency send-back even inside the band. Tightening the band is
  a future decision once more HD kinds exist — do not silently narrow
  or widen it in a ticket.
- Detail that only reads zoomed is still noise (§4): gradients do not
  excuse sub-pixel filigree shimmering at POCO size.

## 3. Palette semantics (hard rules)

Colour meaning is gameplay information. No new colour for one pose,
skill or enemy without palette approval; colour never carries critical
information alone (pair shape / icon / motion / label); gameplay-critical
shapes keep ≥3:1 local value contrast; elements keep strong contrast and
must not blend together.

| Colour | Allowed meaning | Forbidden |
|---|---|---|
| **White** (with pale lavender/grey shade steps) | **All crystals**: Elyra's core, floating shards, crystal weapons/effects, sanctuary crystal, crystal clusters. White is the *only* crystal colour. | Red/coral/purple crystals anywhere, including enemy chest diamonds that read as crystals. |
| **Purple** | (a) **Corruption**: violet-magenta with near-black core, cracks, pools, glow — visibly *wrong*, never cloth-flat. (b) **Elyra's dress lining only**: flat, deep, matte cloth inside the skirt/dress, no glow, no cracks. | Purple crystals, purple telegraphs, purple as a general accent/curtain/cape colour (reads as corruption), lining so large it becomes the garment's main colour or a back emblem. |
| **Red** | Elyra's **eyes and gems** (forehead, chest); **enemy telegraphs** (fill + edge, §8); the approved heraldic red cross on navy banners. Muted brick/terracotta **roof material only**, within the §3.1 limits. | Red crystals/cores (superseded design), red lining on Elyra, red capes/cloth/walls as decoration (dilutes telegraph meaning), saturated/coral red masses, red UI danger signals that clash with telegraph red without shape difference. |
| **Gold** | Elyra's halo circlet, ear units, trim; sanctuary/shrine fittings. Trim and fittings, not a substitute outline. | Gold outline replacing the dark-plum outline (§6); gold crystal shards (shards are white; a thin gold *edge* on a shard is tolerable only if the shard still reads white on both backgrounds). |
| **Black / dark plum** | Elyra's segmented armour dress, outlines, corruption cores. | Pure-black masses with no value step against dark backgrounds (enemies must keep a rim/value step, §5). |
| **Navy** | Banners with red cross (approved style reference) and route/church signage, within the §3.1 area limits. | Blue/teal on Elyra herself; navy roofs, awnings, walls or other decorative masses that spend the guidance signal. |

Corruption is not an element and must stay visually distinct from both
white crystals and Void. Enemy "cores" are corruption, not crystals:
give them a non-crystal silhouette (cracked, organic, black-violet)
so the white-crystal rule is never ambiguous.

### 3.1 Quantified palette limits for HD props (hard, measured)

Percentages are of the sprite's **opaque** pixels; hue/saturation/value
are HSV. Thresholds are calibrated to *signal* colours (2026-12-26
re-QC measurement): brown wood, terracotta and blue-grey stone shading
must not count as red/navy signal, so each definition requires the
saturation/value a player would actually read as that signal. QC
reports the measured percentages; visual read (§4/§5) still applies —
passing a percentage does not pass a confusing shape.

- **Crystals — white only:** any shape that reads as a crystal is
  white/pale grey-lavender shaded; saturated coloured crystal pixels
  = 0. No red/coral/purple/gold crystal masses.
- **Purple — corruption or Elyra lining only:** HD props contain no
  Elyra lining, so vivid purple (hue 255–330°, saturation ≥45%,
  value >25%) is allowed **only** as corruption (near-black core,
  cracks/pool/glow, visibly wrong) and is otherwise **≤0.1%**
  (antialiasing residue) — purple curtains, cloth, roofs or
  decoration fail and are recoloured (e.g. black/gold-trim).
  Desaturated plum shadow is shading, not purple signal, and must
  not form a purple-reading mass.
- **Red — eyes/gems/telegraph/heraldic only, plus muted roofs:**
  bright saturated red (hue 345–12°, saturation >55%, value >40% —
  telegraph/heraldic read; brown wood excluded by value/hue) on an
  HD prop is allowed only as the heraldic cross on a navy banner
  (small food/produce accents count against the same budget),
  ≤2% of opaque pixels; any other bright-red mass fails. Muted
  brick/terracotta roof material (hue 8–28°, saturation ≤50%, never
  coral/telegraph red) is allowed on the roof plane only, ≤35% of
  opaque pixels; red walls, doors, awnings or cloth fail.
- **Navy — banners/signage only:** vivid navy (hue 210–255°,
  saturation ≥45%, value ≤55%; blue-grey stone shading excluded by
  saturation) ≤10% of opaque pixels per HD prop, only as a
  banner (with red cross) or route/church sign; ≤1 navy banner per
  village prop (scene rule: one navy banner max in Briarford,
  SPEC E-09/E-10). A navy roof/awning/wall mass, or any single
  contiguous navy region >5% that is not a banner/sign, fails.
- Gold, black/dark-plum and background-value rules in the table above
  are unchanged for HD props.

## 4. Silhouette and readability at game size

Judge at actual POCO size with HUD, not zoomed. Required passes:

- [ ] 0.7 s glance: who/what is it, which way does it face, friend or
      enemy, what is it about to do?
- [ ] Silhouette test (filled black): character/enemy role still
      identifiable; Elyra's halo + bob + dress, Nia's braid, Maren's
      staff/satchel, shield enemy's shield, boss's mass.
- [ ] 50% and 25% shrink, grayscale, busy battlefield background,
      colour-vision simulation, low and bright light.
- [ ] Signature details survive at 1×: if a detail needs zoom to see
      (filigree, candle flames, vine leaves, glove fingers), it is
      noise at game size — simplify or enlarge the shape.
- [ ] Arms/hands/weapons read as separate shapes from the torso;
      legs read as legs in walk frames (stride, not whole-body bob).
- [ ] Facing is unambiguous in every direction, including E/W profile
      and diagonals; SE/SW are not copies of S, NE/NW are not copies
      of N. Elyra and major bosses: all 16 directions drawn, never
      mirrored. Minor enemies/NPCs may use 8 (data still supports 16);
      mirror 9→16 only after an asymmetry audit.

## 5. White and dark background test

Sprites must present well on white/light screens, not only the
battlefield. Every production candidate is shown, at actual size and
enlarged, on: white, light marble, dark, and the battlefield.

- [ ] White hair / white crystals / pale stone keep a visible edge on
      white (dark-plum outline or a deliberate shade step — an
      outline-only shard whose interior vanishes on white fails).
- [ ] Black armour / dark enemies keep a visible edge and internal
      value steps on dark (no floating eyes/gems on an invisible body).
- [ ] No baked drop shadows or grey ground ellipses in the sprite;
      shadow is a separate layer (§7).

## 6. Outline and pixel craft

- [ ] Selective **1 px dark-plum outline** on the outer silhouette and
      key internal separations (hair/face, arm/torso, leg/leg) at
      PPU 48. HD props (§2.1) instead need a deliberate dark edge /
      value separation that holds the silhouette on white, light,
      dark and battlefield (§5) — a literal 1 px outline is not
      required at PPU 128, but a vanishing edge still fails.
      Coloured trim (gold) may sit *inside* the outline/edge, never
      replace it.
- [ ] No anti-aliased or semi-transparent edge pixels in body/prop
      sprites (VFX and shadow layers excepted). Measured check:
      semi-alpha pixel count = 0.
- [ ] Author/export 1× PNG, integer scale only, nearest-neighbour, no
      bilinear, no arbitrary bitmap rotation, no JPEG.
- [ ] Clean clusters: no single stray pixels, no dither used to fake a
      gradient, no pillow shading. Ramps hue-shift (shadow cooler/
      deeper, highlight warmer/paler), 3–4 values per material at
      PPU 48. HD props (§2.1) may use painterly gradients/many colours
      inside the silhouette instead of ramps/clusters; locked light,
      form readability and binary alpha (0 semi-transparent pixels)
      still apply, and blur/AA fringe still fails.
- [ ] Flat single-value fills across a whole garment/body = unfinished,
      even if the palette is correct. Form needs its value steps.

## 7. Foot pivot, sorting, metadata

- [ ] Pivot = foot centre, stored in metadata, never eyeballed.
      Characters: foot row fixed in the 96×128 cell (Elyra pivot
      (0.5, 0.125), foot row y=112 from top); alpha bounding-box bottom
      agrees with the pivot in every frame (±1 px bob excepted, and
      bob must not move the feet).
- [ ] Props: pivot at the footprint centre of the isometric base;
      footprint declared in world units and matching the 2:1 ground
      diamond; collision is the foot-box, not the sprite rectangle.
- [ ] Sorting by foot Y; tall props occlude correctly when Elyra walks
      behind them and never when she is in front. Telegraphs in the
      GroundDecals band: above floor, below actors, boundary edge
      above decorative VFX.
- [ ] Floating shards, core glow, cloth follow-through and shadow are
      separate layers/rig parts, never baked into body frames; shards
      never cover face or core. Sockets declared (foot_center, core,
      hand_near/far, shard_orbit_center, head_top, face_center,
      hit_center).
- [ ] Naming + metadata JSON per set: `char_elyra_walk_se_03_*.png`
      style names; cell, PPU, pivot, palette, direction/mirror policy,
      parts, layer order, sockets, timings, identity version.
- [ ] Declared PPU tier: 48 (characters/tiles/UI/VFX, 72 px = 1.5 u) or 128 (HD props, one declared world height per kind, effective
      density 110–240 px/unit per §2.1), centralised pixel import
      policy (point filter, no compression). HD metadata records
      declared height, pxAbovePivot, computed density and scale.

## 8. Animation consistency

- [ ] Frame budgets per direction: idle 4–6, walk 6 (100–140 ms/f),
      run 6–8, dash 3–5, basic melee 4–6/hit, skill 6–10, ult
      transform 10–16, hit react 2–4, death 6–10, interact 4–8.
      Held pose ≥80 ms. (A 2-frame idle / 4-frame walk set is a
      placeholder budget, not production.)
- [ ] Identity holds across frames: same head size, hair shape, gem
      position, palette; volume does not breathe between frames.
- [ ] Walk/run show leg stride and arm counter-swing; idle is breath/
      cloth/shard motion, not whole-sprite translation. Frame-to-frame
      pixel diffs concentrated in limbs/cloth, not spread over the
      whole body (whole-body diff = bob-only animation).
- [ ] Player anticipation tiny; enemy anticipation long and clear.
      Every damaging attack telegraphed in pose, shape, colour and
      sound: fixed shape vocabulary (circle = radial, cone = sweep,
      line = lane, ring = safe centre, converging = targeted),
      **red** fill/edge (§3), fill pattern encodes time-to-impact,
      lock moment has its own beat. At most 6 live normal enemies and
      3 simultaneous telegraphs in a room.
- [ ] Expressions are face-module swaps only; shards/cloth/core pulse
      procedural and pixel-snapped, follow-through lag 1–2 frames
      settling 3→2→1→0 px.
- [ ] 16-direction turn test: no popping of hair, gems, staff side,
      satchel side or shard orbit between adjacent facings.

## 9. Rejection criteria (any one = FAIL for the claimed class)

1. Wrong crystal colour, or a non-white shape that reads as a crystal.
2. Purple used outside corruption / Elyra lining; red used outside
   eyes/gems/telegraph/heraldic cross.
3. Pixel-density break: third/undeclared density or per-instance
   scaling. At PPU 48: downscaled painting (thousands of colours,
   gradients, AA edges, semi-alpha). At HD PPU 128 (§2.1): colour
   count/gradients alone never fail, but any of semi-alpha >0,
   non-point/compressed import, missing declared world height, or
   effective density outside 110–240 px/unit fails.
4. Missing/non-dark-plum outline where the silhouette needs it;
   white-on-white or black-on-black disappearance (§5).
5. Identity drift within a set or against the approved design;
   mirrored Elyra/boss; back view with a face; facing ambiguous.
6. Silhouette/role unreadable at game size, 50% shrink, or in
   grayscale; signature detail only visible zoomed.
7. Pivot/foot row wrong or inconsistent between frames; baked shadow;
   sorting/occlusion failure; shards baked into body frames.
8. Animation below budget or bob-only; telegraph missing, wrong
   colour, or wrong shape vocabulary.
9. Placeholder presented as production, or production set integrated
   before the cast-wide side-by-side (§2) — process fail, asset held.
10. Style-family break against the approved cast (proportions, head
    size, rendering language) even if the asset is good alone.

Fixes are re-QC'd as a whole set. "Good alone, wrong family" is the
most common Chapter 1 failure mode and is still a FAIL.

---

## 10. Grades of existing assets (2026-12-26)

### 10.1 Elyra, improved uploaded design — **FAIL (production)**, identity PASS

Files: `your_files/elyra-uploaded-improved/` — 8 directions ×
(idle×2 + walk×4), 96×128 cells, pivot (0.5, 0.125), 13 opaque colours,
0 semi-alpha pixels. The *design* (white bob, gold halo circlet + red
forehead gem, round gold ear units, black/gold armour dress, purple
lining, red chest gem, white shards separate layer) is Neonyne-approved
and is not in question; the *sprite execution* is not production yet.

Passes:

- Cell/body/PPU/pivot metadata correct; foot row consistent
  (bbox bottom y=113 in all sampled frames).
- Palette semantics correct: white shards (separate layer, not baked),
  red confined to eyes + forehead/chest gems, purple confined to
  lining, no blue/teal on the character.
- Clean pixel craft in the narrow sense: no AA, no semi-alpha, tidy
  clusters; reads instantly on dark background; halo/bob/gems give a
  strong S-facing silhouette.

Fails (rejection criteria in brackets):

- **Only 8 directions, idle×2 / walk×4** — below the 16-direction,
  idle 4–6 / walk 6 production budget for Elyra [8]. Acceptable as a
  greybox/placeholder set, not production.
- **Gold outline instead of 1 px dark-plum** [4]: the dress, hair and
  legs are edged in gold trim; on white, the white/lavender hair
  (#EEE8F5) and the white shard interiors nearly vanish, leaving
  floating gold outlines. Fails the white-background test (§5).
- **Flat rendering** [10, §6]: 13 colours total, single-value black
  dress box, no 3–4-value ramps, no locked light, no segmented
  armour read. Beside Nia/Maren placeholders (shaded, ramped) she is
  from a different, flatter style family.
- **Proportions/anatomy** [6, 10]: head dominates, torso is a black
  rectangle, arms are tiny side loops with no mechanical gloves,
  legs are stub rectangles with no segmentation. At game size she
  reads as a cute doll, not an android hero; hands/weapons sockets
  have nothing to attach to.
- **Walk is whole-body bob** [8]: frame diffs spread across every
  16-row band (head to feet) with bbox oscillating y=17/18; no leg
  stride, no arm swing.
- **Back view purple diamond** [2]: the large purple diamond on the
  back (N/NE/NW rows) is no longer "lining" — it reads as a purple
  crystal emblem, exactly the ambiguity §3 forbids. Lining must stay
  inside the skirt/dress opening.
- Chest gem is oversized and heart-shaped; forehead gem + chest gem +
  red eyes compete at 1×. Gems should shrink and differentiate
  (forehead diamond, chest core) so the eye lands once.

Rework path: keep identity and palette; re-author at production budget
(16 directions, ramped shading, dark-plum outline, real arms/gloves/
segmented legs, stride walk, lining contained, gems reduced), then
cast-wide side-by-side before calling it production. Until then:
**PASS (placeholder)** for greybox, labelled as such.

### 10.2 Sanctuary shrine v2 — **FAIL (production sprite)**, PASS (concept)

Files: `your_files/sanctuary-shrine-production/` — sprite 384×512,
192×256 downscale, pivot (0.5, 0.078), footprint 3×2 u declared.

Passes:

- Composition and landmark read are strong on both white and dark:
  black/gold arch, white crystal on pedestal, navy banners with red
  cross, stone steps with a clear isometric footprint diamond.
- Crystal is white; red confined to banner crosses; pivot agrees with
  the alpha bbox bottom; footprint/pivot metadata present.
- As a *concept reference* for the production shrine, it is approved
  material to re-author from.

Fails:

- **Downscaled painting, not an authored sprite** [3]: 43,913 unique
  colours at 384×512 (20,201 in the 192×256 version, plus 1,481
  semi-alpha pixels). Gradients, AA and painterly detail throughout;
  no 1 px dark-plum outline; no limited ramps.
- **Pixel-density / PPU break** [3, 10]: the JSON's "PPU 96 keeps same
  world size" is an exception to one-PPU-48 and makes the shrine's
  pixels half the size of every character's — a different style
  family standing next to Elyra. At PPU 48 it would be a double-size
  landmark (512 px ≈ 10.7 u tall vs Elyra's 1.5 u).
- **Detail noise at game size** [6]: vines, candle clusters, gold
  filigree and stone cracks are sub-pixel at the size it will be seen;
  they shimmer rather than read.
- **Large purple curtains** [2]: flat purple cloth at this scale reads
  as corruption (or as Elyra's lining colour used as decoration).
  Sanctuary cloth should move to navy/black/gold, reserving purple
  for corruption and Elyra's lining.

Rework path: re-author as a true sprite at 192×256 @ PPU 48 (or the
agreed footprint) with a limited palette, dark-plum outline, ramped
stone/gold, simplified vines/candles, curtains recoloured; keep v2 as
the concept reference only. Do not add v2 to Final Assets as production.

*Amendment note (2026-12-26, §2.1):* the colour-count/gradient and
PPU-density fails above are superseded **only** for a declared HD
(PPU 128) shrine judged under §2.1/§3.1/§9.3. The purple-curtain
fail (§3.1: 0% non-corruption saturated purple on HD props), detail-
noise/readability checks, and playtest/device-where-applicable gates are **not**
superseded. This note does not pass the shrine; re-QC is owed (§12).

### 10.3 Placeholder cast sheet (Nia + Maren) — **PASS (placeholder)**

Readable roles and silhouettes on split white/dark cells, correct
48×72-in-96×128 scale claim, braid/scarf and staff/satchel/beard read
at 1×, back views faceless. Known placeholder debt: walk rows are
near-identical to idle (no stride), SE≈S and E still front-leaning
(facing ambiguity), and the "ELYRA ref" row is the superseded long-hair
A design with red lining — **do not use that row for scale or style**
against the improved Elyra; replace the reference row before any
cast-wide production comparison.

### 10.4 Placeholder enemy/boss sheet — **PASS (placeholder)**, palette debt

Roles distinguishable by silhouette (frontline, rusher claws, small
swarm, shield, large remnant boss), windup/strike poses present,
white/dark rows both shown. Debt that must not carry into production:
telegraph arcs are **purple, not red** [2/8]; purple diamond chest
pieces read as purple crystals [1] — recolour/re-shape as black-violet
corruption cores; red capes dilute telegraph red [2]; black bodies
nearly vanish on the dark row (floating purple eyes) [4].

### 10.5 Placeholder environment sheet — **PASS (placeholder)**, style debt

Tiles use correct 2:1 diamonds; banner (navy/red cross), corruption
pool (purple, black core) and sanctuary floor match palette semantics.
Debt: grass/tree/bush saturation far above character values (background
must be narrower, §2); baked grey ground ellipses under props [7];
props flat/front-facing rather than isometric volume; white crystal
cluster reads beige-grey, not white [1-adjacent]; placeholder shrine
design differs from shrine v2 concept — production environment must
be re-authored against the approved style reference, not this sheet.

---

## 11. QC procedure for each new Chapter 1 asset

1. State claimed class (concept / placeholder / production) and ticket.
2. Identity sheet + palette hexes present? (§2)
3. Measure: cell, bbox/foot row per frame, colour count (hard cap at
   PPU 48; informational only for HD §2.1), semi-alpha count (= 0),
   PPU/pivot metadata; for HD also declared world height,
   pxAbovePivot, effective density vs 110–240 px/unit, import
   filter/compression, and §3.1 palette percentages. (§2.1, §3.1, §6–§7)
4. View at actual size + enlarged on white, light marble, dark,
   battlefield; silhouette, grayscale, 50%/25% shrink, 0.7 s glance. (§4–§5)
5. Palette-semantics scan (§3) — crystals white, purple contained,
   red contained.
6. Animation flip-through all directions; walk stride, telegraph
   colour/shape/timing. (§8)
7. Cast-wide side-by-side at same scale before any production call. (§2)
8. Record verdict + reasons + rework list; placeholders enter the
   placeholder inventory, production enters Final Assets, fails enter
   neither.

## 12. HD re-QC fix list (decision record, 2026-12-26)

Decision: Neonyne approved (2026-12-26) amending this rubric for the
HD tier and keeping the approved HD detailed-pixel look, rather than
re-authoring the HD props down to the PPU-48 colour/gradient caps.
§2.1, §3.1, §6, §7, §9.3 and §11 above are that amendment.

Assets in scope (candidates at decision time; promoted in §13):
`ancient_tree`, `briar_bush`, `briarford_house`,
`briarford_market_stall`, `briarford_signpost`, `briarford_well`,
`dead_tree_grave`, `sanctuary_shrine`, `war_wagon`,
`white_crystal_cluster`. They previously failed QC solely/mostly on
the old §2/§9.3 colour/gradient caps (measured ≈15k–45k colours,
effective density 124–232 px/unit); that reason is removed by §2.1,
which is not itself a pass.

Fix / re-QC list — every item owed before any of the 10 is final:

1. Re-QC each asset from §2 under the amended rubric (independent QC,
   maker ≠ checker, `game_making_workflow` §7): record semi-alpha
   count (= 0), import filter/compression (point / None), declared
   world height per kind, pxAbovePivot, effective density
   (110–240 px/unit), colour count (informational), §3.1 palette
   percentages.
2. Fix any §3.1 palette breach found — in particular verify and, if
   present, recolour: purple curtains/cloth on `sanctuary_shrine`
   (→ black/gold-trim; 0% non-corruption saturated purple), any
   saturated-red or over-limit red roof/wall mass on
   `briarford_house`/`briarford_market_stall` (muted roof ≤35%,
   saturated red heraldic-only ≤2%), any navy awning/roof/wall mass
   on `briarford_market_stall`/`briarford_house` (navy banner/sign
   only, ≤10%, contiguous non-banner navy ≤5%), and confirm
   `white_crystal_cluster` crystals are white only. Do not assume a
   breach or a pass without the measured percentages.
3. Consistency side-by-side of the 10 at declared world scale on
   white/light/dark/battlefield, actual size + enlarged (§2/§5),
   including the open Elyra PPU-48 vs HD density gap.
4. Integrator + Playtest gates (sorting/occlusion/clipping walk-test,
   phone-size readability). No Neonyne verdict (gate removed
   2026-12-26); device proof only where applicable (header rule).
5. Only after 1–4 pass may an asset enter the Final Assets Space as
   final. **Update 2026-12-26: 1–4 are now evidenced for the 10 —
   see §13 regrade; strictly-final = 10.**

## 13. Regrade under independent-QC promotion (2026-12-26)

Neonyne verdict gate removed (header rule). Regraded from existing
independent evidence only — no new device proof, none claimed.
Checker ≠ maker throughout: HD-10 integrator re-QC of maker fixes
(`your_files/hd-10-fix/RE-QC.md`), shrine independent re-QC
(`QC-SHRINE.md`), level walk-test audit (`Eclipsia/Docs/CH1-LEVEL-QC.md`).

### FINAL — promoted (10 kinds)

`ancient_tree`, `briar_bush`, `briarford_house`,
`briarford_market_stall`, `briarford_signpost`, `briarford_well`,
`dead_tree_grave`, `sanctuary_shrine` (idle/resonance/secured),
`war_wagon`, `white_crystal_cluster`.

- **QC (measured):** 10/10 PASS under §2.1/§3.1 — semi-alpha 0,
  density 124–231 px/unit (band 110–240), bright-red ≤0.76%,
  vivid-purple ≤0.03%, vivid-navy ≤9.76%, white crystals only,
  declared heights/footprints wired, point/no-compression.
- **Consistency:** before/after + shrine-variant contact sheets and
  in-game side-by-side at declared scale (`hd-10-fix/contact_sheet_*.png`,
  `hdprops-after-ingame.png` 2400×1080); one HD style family.
  Elyra PPU-48-vs-HD density gap remains open for the character set
  (below) — it does not fail these props' own tier consistency.
- **Playtest:** sorting/collision walk-test on authored West data
  (`validate_level_walk.py` 10/10; face probe passes all 197 tall
  props after footprint-centre sorting fix), real Unity screenshots
  (house front sorting, shrine, Briarford, graves), self-tests 20/20,
  `validate_west_map` ALL PASS.
- **Device:** not per-asset applicable (static props; no touch, audio,
  telegraph, animation-feel or perf claim per asset). **No POCO proof
  exists or is claimed** — POCO FPS/thermal/touch remains the
  scene/Gate 1A-Production gate, which is **not passed**.
- Final Assets-eligible; adding to the Space is a coordinator action.

### FAIL final — remain candidates (honest list)

| Set | Why not final |
|---|---|
| Elyra v3 base (48 frames) | Incomplete: 48 of 109-frame target, no attack/dash/hit/death body frames; cast-wide consistency + Elyra-vs-HD density decision open |
| HD tiles/env sweep (72) + cast/enemies/boss/forms | Independent re-QC still owed (maker QC only), placement/wiring + variant tails open; cast/enemies/boss single south pose, no 8-dir/walk; forms placeholder-rule still applies |
| UI (113 sprites) | Device-applicable: POCO touch/readability/safe-area screenshot owed |
| Audio (music + SFX sets) | Device-applicable: speaker/headphone mix + in-game ducking playtest owed |
| VFX V-01..V-04 | FAIL final grading (re-QC #2) + telegraph measurement + POCO FPS/thermal owed |
| PPU-48 environment set | Rejected-but-retained replaced set; never final |
| Human-look Elyra | Concept only, not integrated/canon; Neonyne identity decision, not QC |
| Environment families E-01..E-14 as sets | Variant/completeness tails open (QC-ENVIRONMENT/CH1-ART-SWEEP); individual HD-10 kinds above are final, families are not |

**Strictly-final = 10. Gate 1A not passed. No publish/APK.**
