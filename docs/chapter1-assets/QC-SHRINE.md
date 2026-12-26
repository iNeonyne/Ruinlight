# Sanctuary shrine — current runtime QC status

> **Current asset authority (2026-12-26):** runtime now loads
> `sanctuary_shrine_hd.png` (354×512 @ 128 PPU) from
> `Assets/Resources/Production/sanctuary_shrine_hd.png`. The 192×256
> v3 state/flicker set below is historical/replaced and is not used by
> runtime. Do not treat its old PASS as evidence for the HD asset.

## Current HD contract

- Source: `game/Assets/Presentation/Production/SanctuaryShrine/sanctuary_shrine_hd.png`.
- Runtime copy: `game/Assets/Resources/Production/sanctuary_shrine_hd.png`;
  both copies must remain byte-identical.
- Import: Sprite (Single), 128 PPU, point filter, no mipmaps,
  no compression, pivot (0.5, 0.02), alpha transparency enabled.
- Authored dimensions: 354×512; visible content above pivot is
  approximately 497 px (3.8828 world units at 128 PPU).
  Loader scales uniformly to the authored prop `HeightUnits`.
- Collision footprint remains 2.4×1.6 units; interaction radius is
  2.5 units in front. Visual scaling must not change collision.
- Runtime states `idle`, `resonance`, and `secured` load HD state
  variants `sanctuary_shrine_hd_{idle,resonance,secured}.png`
  (354×512 @ 128 PPU, same pivot; final-candidates delivered
  2026-12-26, strictly-final = 0). Candle flicker is a scale/alpha
  pulse in `ShrineStateView`, not per-frame files.
- Do not reintroduce v3 frames as overlays on the HD shrine; they are a
  different scale/art set and are retained only as history.

## Current validation

Run from `game/`:

```bash
python3 Tools/validate_shrine.py
```

The validator checks source/runtime byte identity, image dimensions,
both Unity importer metadata files, manifest values, runtime resource
path, static-state behavior, and the E-04 specification. A passing
asset validator is not an in-game sorting/occlusion verdict and does
not pass Gate 1A.

## Remaining acceptance

- Independent visual re-QC of the HD image on white, light marble, dark,
  and battlefield backgrounds at actual and enlarged size.
- In-game sorting/occlusion walk-test at the 2.5-unit interaction point.
- POCO readability/performance check.
- If state-specific visuals are required, author a complete HD state
  set (idle/resonance/secured plus a consistent flicker policy), then
  update the loader, manifest, validator, and previews together.
- Cast-wide comparison and Neonyne's verdict remain separate gates.

**Current status:** HD art is integrated in the runtime path, but this
document does not claim independent re-QC, state-specific animation,
POCO proof, Final Assets approval, or Gate 1A passage.

## Historical v3 review (superseded)
## Sanctuary shrine v3 — QC 2026-12-26

**Verdict: FAIL (production / complete SPEC E-04).** The idle sprite is a
near-pass and clearly supersedes v2 as art, but it must not enter Final
Assets or integration as finished E-04 until the fixes below land and the
whole asset is re-QC'd (QC-RUBRIC §9–§11). No characters were graded.

Graded: `your_files/sanctuary-shrine-production/sanctuary-shrine-v3-preview.png`
(white + dark panels, enlarged), `sanctuary-shrine-sprite-v3.png`, and
`sanctuary-shrine-v3.json`, against QC-RUBRIC §2–§9 and SPEC E-04.

### Measured

- Sprite 192×256 @ PPU 48 (SPEC §1 / E-04 option b) — v2's 384×512 @
  PPU 96 density break is fixed. 33 opaque colours (large-prop budget
  ≲64), 0 semi-alpha pixels, alpha bbox (8,1)–(185,252), one connected
  opaque component, no baked shadow/ground ellipse.
- Metadata present: pivot (0.5, 0.2266), pivot px (96,198) from top —
  the widest base row (x 8–184 at y 198), consistent with footprint-
  centre pivot for the isometric step diamond.
- Palette scan: central + side crystals white/pale (`#FFFFFF`,
  `#EEF0F7`, `#D3D9E8` shade); red confined to the two banner crosses
  (`#C1273A`/`#8E1B2A`) on navy banners; gold fittings/trim; cream
  marble steps with 3-value ramp; `#1A0F24` dark-plum outline present.

### Passes

- Landmark read (QC §4–§5, white panel): black/gold arch, white crystal
  on pedestal, navy/red-cross banners and iso steps read in a 0.7 s
  glance; crystal holds on white because the dark arch backs it, and
  the cream steps keep an outline edge on white.
- Palette semantics for crystal/red/navy/gold (§3): white crystal only,
  no red/purple crystal, red = heraldic crosses only, gold = sanctuary
  fittings. V2's large purple curtains are gone.
- Pixel craft (§6): authored limited-palette sprite, not a downscale
  (v2: 43,913 colours); no gradients/AA/semi-alpha; clustered shapes,
  hue-shifted stone/gold/navy ramps; signature shapes (crystal,
  banners, candles, steps) survive shrink better than v2's filigree.

### Fails / required fixes

1. **Purple outside its allowed meaning [§9.2].** 163 purple px
   (`#5A3470` ×137, `#3E2450` ×26, x 69–124, y 88–138) form the hanging
   tassel strips beside the side crystals. That is neither corruption
   nor Elyra lining (rubric §3), nor E-04's "purple curtains only" —
   there are no curtains in v3, so no purple is licensed here. Recolour
   tassels navy/black with gold tips; target 0 purple px.
2. **Black-on-black silhouette loss [§9.4, §5].** On the dark panel the
   arch side walls (`#130F1C`/`#10182E`) merge into the near-black
   background; only the gold arch trim and banners hold the outline.
   Add a deliberate value step/rim on the outer side walls (lighter
   navy-plum face or thin gold/navy edge strip inside the dark-plum
   outline) so the full arch silhouette reads on dark/battlefield.
3. **E-04 states missing.** Only the idle sprite exists. E-04 also
   requires resonance-lit and secured states (readable without colour
   alone: crystal brightness + candle count) and a 2–3-frame candle
   flicker loop. Deliver those (V-03 glow may carry part of the lit
   read, but the sprite states/candle frames are still owed).
4. **Footprint conflict unresolved [§7].** JSON declares footprint
   2.4×1.6 u ("matches authored Gate1A/banner-road shrine props"),
   SPEC E-04 declares blocking footprint 3×2 u. One must win on the
   record: either update SPEC/metadata to the authored footprint with
   coordinator sign-off, or re-author collision to 3×2. Do not ship
   with sprite, metadata and spec disagreeing; verify interact radius
   in front and that the shrine never occludes the player/telegraphs
   at the interact position (QC-SORT walk test still owed).
5. **Preview evidence incomplete [§5, §11].** Preview shows enlarged
   white + dark only. Re-QC needs actual size + enlarged on white,
   light marble, dark and battlefield, plus 50%/25% shrink and
   greyscale. (Cast-wide side-by-side not assessed here per task
   scope; production call still needs it per §2/§9.9.)

### Minor (fix in same pass)

- Vines read as sparse, detached-looking leaf specks, heavily
  left-weighted; cluster them into connected masses hugging the arch
  or cut them — at game size they are noise (§4).
- White candles on cream steps are low-contrast on white; darken the
  candle shade step or strengthen their outline. Flames merging with
  gold trim at small size is acceptable if the lit/secured candle-count
  read (fix 3) stays clear.
- Arch interior is large near-flat dark; acceptable as crystal backing,
  but one subtle inner value step would help fix 2 without competing
  with the crystal.
- File naming uses hyphens vs the `sanctuary_shrine_v3` metadata name /
  snake_case convention (§7); align on export to
  `Production/SanctuaryShrine/`.

### Disposition

Keep v3 as the production-candidate idle sprite (v2 remains concept
only). After fixes 1–5: re-QC the whole set from §2, then it may pass
as production E-04 and enter Final Assets. Until then: **FAIL —
do not integrate as finished, do not add to Final Assets.**

### Fix pass landed 2026-12-26 (awaiting re-QC, not self-passed)

1. Tassels navy/black + gold tips/beads — **0 purple px** all frames
   (validator hue scan), 33–34 colours, 0 semi-alpha, 192×256 @48.
2. Slate-navy rim/value step (`#52608C`/`#384266`, 339 rim px/frame)
   inside the outline on crown + both outer walls, lightened right
   side face, navy interior value-step band — silhouette reads on
   dark/battlefield panels.
3. States delivered: idle 2/6 candles lit / resonance-lit 6/6 +
   bright crystal + gold rays / secured 6/6 steady + bright crystal
   + gold halo ring; 3-frame candle flicker per state (f2 canonical,
   idle f2 = `sanctuary_shrine_v3.png`). `ProductionArt.
   SanctuaryShrine(state, frame)` loader added.
4. Footprint: **2.4×1.6 u wins on record** — SPEC E-04 + metadata
   updated from 3×2; matches authored Gate1A/banner-road props;
   interact radius 2.5 u in front; resonance-radius geometry check
   PASS. QC-SORT walk test still owed at re-QC/integration.
5. Previews: actual-size 1× + enlarged 2× on white/light-marble/
   dark/battlefield, 50%/25% shrink + greyscale, states+flicker
   sheet (`your_files/sanctuary-shrine-production/`).
Minors: vines clustered/connected both sides, candle shade
darkened, snake_case filenames. Installed Production +
Resources byte-identical (9 PNGs + metas); `Tools/
validate_shrine.py` ALL PASS; Sanctuary/WestMap self-tests PASS,
all assemblies compile. **Still FAIL until independent re-QC** —
do not add to Final Assets yet.

### Independent re-QC 2026-12-26 — PASS (production candidate, E-04 asset-level)

Graded independently (not the fix author's numbers): states sheet,
actual-size 1× sheet, enlarged preview, shrink/greyscale sheet, all
9 frame PNGs measured directly, SPEC E-04 + v3 JSON. No characters.

**Verdict: PASS as production candidate.** All five prior fails are
fixed; no §9 hard fail remains in the asset itself. Two external
gates still owed before Final Assets / finished integration, neither
an asset defect: cast-wide side-by-side (§2/§9.9, out of scope here)
and QC-SORT walk test (occlusion at interact position).

Measured (own scan, all 9 frames): 192×256 @ PPU 48, 33–34 opaque
colours, 0 semi-alpha, identical bbox (8,1)–(185,252) every frame
(no bob/pivot drift). Saturated purple (hue 255–335°, sat>0.2,
value>0.25) = **0 px** every frame; old tassel hexes `#5A3470`/
`#3E2450` absent — remaining plum hues are the dark outline/interior
values only. Red 440 px confined to banner crosses (x47–145,
y112–143). Slate rim `#52608C`/`#384266` = 684 px/frame. Flame px
idle 82–86 vs resonance 250 vs secured 254; near-white crystal px
935 idle vs 1,389 lit states. Installed Production + Resources
copies byte-identical to source (md5 match, 9/9, snake_case).

Fix-by-fix:
1. Purple — PASS. Tassels read navy/black with gold bead/tip at
   enlarged size; nothing purple at actual size.
2. Dark silhouette — PASS. On dark + battlefield-brown actual-size
   panels the slate rim + gold arch trim hold the full crown and
   both side walls; no black-on-black merge. White/marble panels:
   cream steps keep outline edge, white crystal held by dark arch,
   shaded candles now visible on cream.
3. States — PASS, readable without colour alone. Idle: 2 tall
   flames, dimmer crystal facets, no rays. Resonance: 6 flames,
   brighter/larger-reading crystal, gold rays + sparkles. Secured:
   6 steady flames + gold halo ring (shape cue) around crystal.
   Idle→lit is unmistakable at 1×; resonance→secured rests on the
   halo ring and is clear at 1×. Flicker diffs confined to candle
   zone (78–260 px, y160–182), bbox/pivot stable — no whole-sprite
   motion.
4. Footprint — PASS on record. SPEC E-04 and JSON agree: 2.4×1.6 u,
   pivot (0.5, 0.2266), interact radius 2.5 u. (Walk/occlusion
   proof = QC-SORT gate above.)
5. Evidence — PASS. Actual 1× + enlarged on white/light-marble/
   dark/battlefield, 50%/25% shrink, greyscale, states+flicker
   sheet all present and legible: greyscale keeps crystal brightest
   against dark arch, crosses as dark banner shapes, light steps;
   50% fully readable, 25% keeps arch/crystal/steps landmark read
   (crosses/candles merge at 25% — acceptable, not signature).

Minors (non-blocking, no rework required): vines still left-heavier
than right but now connected clustered masses both sides, not
specks; outer resonance/secured flames partly merge with gold trim
at 1× but lit-count read vs idle stays clear; secured halo slightly
overlaps side crystals/banners — reads as intentional ring, does
not obscure the central crystal.

Disposition: v3 supersedes v2 (concept only) and pre-fix v3.
Candidate may proceed to cast side-by-side + QC-SORT; on those
passing it is PASS (production) for Final Assets. Until then do
not label it finished E-04 in Final Assets.
