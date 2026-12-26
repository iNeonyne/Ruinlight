# Eclipsia Chapter 1 — VFX QC Review (V-01…V-04)

**Date:** 2026-12-26 · **Reviewer:** QC reviewer agent · **Class graded:**
production-candidate (as claimed in `~/workspace/your_files/ch1-vfx/README.md`),
against `SPEC.md` §4 (+ §1 global standards) and `QC-RUBRIC.md`.
**Method:** visually inspected `ch1-vfx-preview.png` (2600×6224 contact
sheet, white|dark split) plus enlarged white/dark composites of the
dawnbrand, dual-blade, shard/blade, telegraph, boss, feedback, world and
ambient sheets; independently measured all 15 sheets with PIL (size vs
JSON grid, RGB colour count, alpha steps, empty frames, edge-touching
frames, adjacent-frame diffs, exact forbidden-hex scan, contrast ratios).
No character art reviewed (deferred per SPEC §2). Nothing here is a
production pass: per rubric §1/§9.9, production additionally requires
in-engine slice, cast side-by-side, POCO thermal/FPS and Neonyne verdict —
none done, as the README honestly states.

## Verdicts

| Set | Verdict (as production-candidate) | One-line reason |
|---|---|---|
| **V-01** Crystal & Dual Blades | **FAIL** — PASS (placeholder) | Dawnbrand clipped by its cell, additive blend makes the plum hairline / white-on-marble read impossible as authored, blades read as stacked boxes, basic rows near-identical |
| **V-02** Combat feedback & telegraphs | **FAIL** — PASS (placeholder) | Telegraph fill spills outside its outline (drawn ≠ true radius, safety-critical), boss corruption impact uses white/gold Radiance colours and is clipped, analysis outline invisible on white |
| **V-03** Sanctuary & corruption world | **PASS (production-candidate)**, conditional | Pool/heal/unlock are candidate-quality; gate purple seam, grape-like wisps and glow banding must be fixed before production |
| **V-04** Ambient & staging | **FAIL** — PASS (placeholder) | Unrelated items packed into single cells (unusable as sliced sprites), shadow row is 6 identical frames, fade mask is a solid square |

FAIL here means "do not integrate as production-candidate" (rubric §1);
all four sets are readable, correctly labelled greybox/placeholder VFX.
No set enters the Final Assets Space yet.

## Measured facts (all 15 sheets)

- Every sheet's pixel size exactly equals JSON `cols×rows × cell`; no
  empty frames; PPU 48 declared throughout; 3–10 RGB colours per sheet
  (matches JSON) — genuinely palette-snapped 1× art, not downscaled
  paintings (rubric §2/§9.3 pass). Alpha is quantised to 3–11 steps per
  sheet (VFX semi-alpha is allowed, rubric §6).
- Exact-hex palette scan confirms README claims: V-01 sheets contain
  **zero** coral (`#FF5A4E/#FF7A5C/#FFD1C2`) and zero purple hexes;
  telegraph sheet zero purple; corruption pool zero coral. Crystals are
  white `#FFFFFF/#F4F1EA/#D8DCE8` everywhere (rubric §3 hard rule pass).
  Exceptions are *semantic*, not hex-scan, failures — see V-02 boss
  impact and V-03 gate below.
- Edge-touching (clipped) frames: dawnbrand 6/8 frames touch cell
  top/bottom; boss sweep/slam 9/16; enemy telegraph cone row touches
  bottom in all 4 columns; ambient dust frame (0,0) touches left edge.
  All other sheets have clean margins.
- Contrast (WCAG ratio): white crystal vs white 1.0 / vs marble
  `#E8E2D4` 1.29 — survives only via plum outline + grey-blue facet
  (present on shards, largely absent on arcs); gold `#FFD98A` vs marble
  1.05; coral `#FF5A4E` vs marble 2.38 (below SPEC §1 ≥3:1 for
  gameplay-critical shapes — the opaque edge + pulse must carry it);
  analysis `#DCF5FF` vs white 1.13 (invisible, see V-02); corruption
  violet `#6D28D9` vs dark 2.6, magenta edge `#D946EF` vs dark 5.34
  (edge carries it on dark, as SPEC intends).

## V-01 Elyra crystal & Dual Blades — FAIL (candidate) / PASS (placeholder)

Sheets: dawnbrand_arc 8×1 160×128 · dual_blade_slash 6×4 128×128 ·
shard_blades_states 6×3 64×96 · dash_trail 5×1 96×64 ·
death_respawn 10×1 96×128.

Passes: white-only crystals, zero red/purple (measured); shards keep
plum outline + facet on white and read on dark (rubric §5); dash trail
is ground-hugging streaks, not a second Elyra; death dissolve has no
body silhouette and no respawn explanation; frame budgets in SPEC range
(Dawnbrand 8f, basics 6f/hit, dash 5f, assembly 6f/0.35 s at 14 fps ≈
0.43 s — close, retime in engine to 21 ticks).

Fails:
1. **Dawnbrand is clipped and is not two crossing arcs** [rubric §9.6].
   Frames 2–5 touch both cell edges (bbox y 0…128) — the crescent is
   cut off top and bottom, visible in preview. Visually it is one
   crescent + a gold ring, not SPEC's "two crossing Radiance arcs";
   the ring also duplicates the finisher/level-up ring language.
   Fix: enlarge cell (e.g. 160×160) or shrink arc with ≥4 px margin;
   author the second crossing arc or get SPEC amended.
2. **Additive blend contradicts the art** [§9.4/6]. JSON specifies
   additive for arcs/basics, but the sheets rely on a dark-plum
   hairline and translucent gold-brown wedge fills. Additive cannot
   darken: on dark ground the wedge becomes muddy brown (preview's
   normal composite already shows this; additive will differ again),
   and on white marble additive white/gold (contrast 1.0–1.3) washes
   out exactly where SPEC demands arcs survive light screens.
   Fix: either normal-alpha arcs with opaque plum edge (preferred,
   matches shard language) or re-author additive-only (no dark pixels,
   brighter core) and re-preview with true additive compositing —
   current preview does not show what the game will show.
3. **Blades read as stacked boxes, not segmented blades** [§9.6].
   Square segments with no taper/point; at 1× they read as a spine or
   ladder. Cracked state is an oversized black zigzag that swallows
   the blade; core-glow and low-HP states switch to a single large
   shard, breaking identity continuity with the blade states.
   Fix: tapered shard-segments with visible gaps and a point; crack as
   hairline + dimming; keep blade silhouette in every state.
4. **Basic chain rows 0–2 are near-identical** (adjacent-row diffs
   mirror each other; same crescent, slight offset) — the 4-hit chain
   will read as one repeated swing; only the finisher differs. Arcs
   also sit far right/top in a mostly empty 128×128 cell, so pivot
   (0.3, 0.5) placement must be verified against Elyra's hand/foot
   sockets in engine or swings will detach from the body.
   Fix: distinct arc angles per hit (down / reverse / thrust-cross /
   finisher), tighten cell or document socket offset.
5. **Arbitrary rotation to aim facing** (README/JSON) conflicts with
   SPEC §1 "no arbitrary bitmap rotation". Flagged honestly by the
   author; resolution (8-direction variants vs accepted rotation
   shimmer) is a coordinator decision, not a silent assumption.
6. Idle orbit row diffs are tiny (90–360 px): shards barely move.
   Acceptable if orbit is procedural in engine (SPEC), but then this
   row is a layout reference, not the animation — label it so.

## V-02 Combat feedback & telegraphs — FAIL (candidate) / PASS (placeholder)

Sheets: enemy_telegraph 4×5 96×48 · hit_spark 5×4 64×64 ·
boss_sweep_slam 8×2 192×96 · feedback_extra 6×3 64×64 ·
levelup_shard_orbit 12×1 128×128.

Passes: telegraphs are coral/red only, zero purple (measured) — fixes
the placeholder sheet's purple-telegraph debt (rubric §10.4); fixed
shape vocabulary circle/cone/lane/ring/targeted present; fill =
time-to-impact with a pale-edge lock column; hit results differ by
shape (fan / cross-star+ring / deflect / grey thud), not colour alone;
level-up orbit is clean white shards + gold ring; ≤3 simultaneous
telegraphs and ≥0.45 s floor documented.

Fails:
1. **Telegraph fill spills outside the outline — drawn ≠ true**
   [SPEC V-02 row check, rubric §8]. Cone row: the translucent sector
   fill extends beyond the triangle outline on both sides; boss sweep
   columns 0–4 spill far outside the triangle and clip at cell
   top/bottom. A player standing in the spill-but-outside-outline zone
   cannot tell if they are hit. This alone fails the set as candidate.
   Fix: one geometry — sector outline matching sector fill (iso-projected),
   clipped to the true hit shape, ≥2 px cell margin; verify drawn vs
   true radius in engine.
2. **Boss corruption impact uses Radiance colours** [rubric §3/§9.2].
   Sweep impact frames 5–7 are a white `#F4F1EA` + gold `#FFD98A`
   crescent with a violet stripe — Elyra's arc language, clipped at
   the cell bottom. Danger must read corruption black-violet after the
   red telegraph. Fix: recolour impact to black-violet/magenta only,
   ground-project it like the slam ring, unclip.
3. **Analysis outline invisible on white/marble** (`#DCF5FF`, contrast
   1.13) and is a plain rectangle, not an actor/iso silhouette
   [rubric §5]. Fix: plum-backed or darker cyan-white outline following
   the target footprint; keep it from becoming a signal colour.
4. Lane telegraph is a screen-axis rectangle, not an iso lane; when
   rotated/scaled to a diagonal lane it will not match the 2:1 ground
   diamond. Cone likewise points screen-left with a vertical back edge.
   Fix: author in iso space or document the ground-projection transform
   and test at 45°.
5. Coral vs pale marble contrast is 2.38:1 (SPEC ≥3:1). The opaque
   edge helps; consider a darker coral edge step for marble floors and
   prove it in the 3-telegraph + player-VFX overlap screenshot (still
   owed). Lock-column corner ticks render as sparkles outside the
   shape — keep ticks on the boundary so they don't read as pickups.
6. Stagger stars and pickup motes are both small gold sparkles —
   confusable at 1×. Differentiate (stagger = orbiting stars + break
   chevron already present; make pickups white/gold motes rising).

## V-03 Sanctuary & corruption world — PASS (production-candidate), conditional

Sheets: sanctuary_heal 8×1 96×128 · shrine_unlock_burst 10×1 192×192 ·
corruption_pool 4×1 128×64 · world_extra 6×3 128×128.

Passes: corruption pool is the strongest sheet in the pack — black
core, violet rim, magenta edge, irregular organic outline that cannot
be mistaken for geometric telegraphs, zero coral, 4f pulse, near-opaque
(8 semi-alpha px). Heal loop (gold motes, white shards, ground ring)
and unlock burst (expanding ring, rays, 6 shards, 10f) read on both
white and dark; gold/violet never swap in these sheets; reduced-flash
variant specified. This set may proceed to in-engine integration as
candidate once the fixes below are made; it is not production until
engine/POCO/Neonyne gates pass.

Conditional fixes:
1. **Resonance gate row has a purple dashed seam** between gold bars.
   SPEC: gate resonance is white-gold; purple = corruption. If the
   seam is meant as a corruption seal that breaks on opening, document
   it and make the open frame clearly seal-free; otherwise recolour
   white-gold. As-is it reads as corruption inside sanctuary language
   [rubric §9.2 risk].
2. **Corruption wisps read as purple grape clusters / eggs** — solid
   ovals in diagonal rows, then abrupt cut to tiny dots for defeat
   dispersal. Fix: tapered, irregular wisp shapes with magenta edge,
   gradual dispersal; boss defeat deserves 10+ frames (SPEC), currently
   ~3 dot frames inside a shared row.
3. Shrine idle glow is hard concentric alpha rings (banding), 6 frames
   vs SPEC 8f breathe, adjacent diffs near-zero in places — reads as
   target rings, not soft glow. Fix: softer alpha falloff (glow
   exception allows it), 8f loop, secured = steady state documented.
4. Safe-area boundary is a gold ellipse only; SPEC QC asks shape+icon
   backup so it reads without colour. Add tick/icon marks on the ring.
5. Resonance build timing (SPEC 10–16f synced to dialogue) is only
   covered by the 10f unlock burst; confirm dialogue-trigger wiring
   and skip-safety in engine.

## V-04 Ambient & staging — FAIL (candidate) / PASS (placeholder)

Sheet: ambient_staging 6×4 128×64 (only sheet in set).

Passes: lowest contrast in scene, no coral/violet/gold-signal colours
(measured zero coral/purple); shadows are a separate sheet, never baked
into sprites (rubric §7); first-cull-layer status documented; hearth
amber and ford blue-grey stay in ambient register.

Fails:
1. **Unrelated items packed into single cells** [structural]. Each
   frame contains two/three separate props side by side (small+large
   shadow; steam+hearth+ford; fade-mask square+night pool). Sliced by
   the JSON grid, every "sprite" is a composite that cannot be placed,
   pivoted or culled independently. Fix: one item per cell/row with its
   own pivot (shadow 64×32 and 128×64 per SPEC), or split into
   per-item sheets inside the same V-04 set (set count unchanged).
2. **Shadow row is 6 identical frames** (adjacent diff 0) and shadows
   are light grey ellipses that vanish on dark and look like grey
   plates on white; SPEC wants neutral dark-plum translucent.
   Fix: single static shadow sprites (small/large), plum alpha ~90–120.
3. **Occluder fade mask is a solid stepped square** — not a per-occluder
   mask and unusable as authored. Fix: define fade as material alpha
   in engine; remove mask art or author silhouette masks per prop class.
4. Steam is white-on-white invisible; dust/leaves read as green plus
   sparkles (confusable with feedback sparkles); hearth flames are
   saturated orange `#C85A28/#E8963C` at signal strength for ambient.
   Fix: grey-blue steam shade step, leaf shapes not crosses, desaturate
   hearth toward amber.
5. Missing from SPEC V-04: grass/banner sway support, splash, title-card
   backdrop (README assigns backdrop to UI F-05 — acceptable if SPEC
   ledger is updated), cast-shadow direction. Ambient particles are
   "Should if thermal tight", so absence is a scope note, not a fail —
   record it in the placeholder inventory.

## Cross-cutting

- **Preview honesty:** contact sheet composites normally, but several
  sheets are specified additive — preview ≠ in-game look for V-01/V-02
  sparks/level-up/unlock. Re-issue preview with per-sheet blend applied
  before Neonyne verdict.
- **Metadata:** JSON is thorough (grid, pivot, fps, blend, pool, FSE,
  wiring) and measurements match it. Missing: per-effect reduced-flash
  variant except unlock; atlas packing plan (sheets individually
  ≤2048, total residency unproven); direction/mirror policy for arcs.
- **Budgets:** particle estimates (≈24 normal / ≈96 peak vs 300/500
  caps) are plausible on paper; unproven until POCO thermal soak.
- **Scope:** exactly 4 sets, Dual Blades + Dawnbrand only, no
  Sword/Scythe/ult/Twinfall/Waltz art, no characters — SPEC §4 scope
  respected. Damage-number atlas correctly left to UI F-07.

## Re-QC gate

Fix V-01 (1–4), V-02 (1–3) and V-04 (1–3) and re-QC those sets whole
(rubric §9: fixes re-QC'd as a set); apply V-03 conditional fixes.
Then: in-engine slice + drawn-vs-true telegraph measurement +
3-telegraph overlap screenshot at phone size, cast side-by-side on
white/marble/dark/battlefield, POCO FPS/thermal, Neonyne verdict —
only then may any set be called production or enter Final Assets.

---

# Re-QC of QC fix pass (2026-12-26) — FINAL-OR-FAIL grading

**Instruction applied:** Neonyne — stop placeholders, final only. Each set
is graded **PASS (final/production)** or **FAIL**; there is no placeholder
pass and no production-candidate pass in this section. **Result: all four
sets FAIL as final.** The fix pass genuinely closed the structural/safety
fails of the first review (measured below), but the art is still procedural
shape-language, not final pixel art at cast standard, and the production
gates (in-engine slice, drawn-vs-true in game, 3-telegraph overlap
screenshot at phone size, cast side-by-side, POCO FPS/thermal, Neonyne
verdict — rubric §1/§9.9) have not been done. No set enters the Final
Assets Space. No character art reviewed.

## Independently measured (26 sheets, PIL, not README claims)

- All 26 sheets: pixel size exactly = JSON `cols×rows × cell`; 0 empty
  frames; minimum frame margin ≥2 px on every sheet (dawnbrand 10 px,
  dual-blade 9 px — clipping fixed); 1–12 RGB colours/sheet.
- All effects normal-alpha in JSON (0 additive) — preview composite now
  equals in-game composite.
- Exact-hex: V-01 sheets 0 coral / 0 purple; telegraph sheet 0 purple /
  0 gold / 0 white; boss sheet 0 white / 0 gold (impact recolour fixed);
  world_extra gate row 0 purple (seam fixed); corruption pool 0 coral;
  ambient 0 coral / 0 purple / 0 signal-gold.
- Telegraph safety re-derived: inverse-projecting every pixel of all
  20 telegraph frames + 16 boss frames through
  `render=(gx−gy, −(gx+gy)/2)` (screen y down), **0 px outside** the
  declared true circle/sector/lane/ring/targeted/sweep/slam shapes
  (+1 px tolerance); max ground radius = declared radius. Fill
  progression present (alpha-180 fraction circle 0.06→0.30→0.72).
  Dark-coral edge `#B0201C` vs marble `#E8E2D4` = 5.3:1 (≥3:1 fixed;
  coral fill alone is still 2.38:1 and must never be the only edge).
- Dual-blade peak frames pairwise diff 3,163–4,695 px (four distinct
  silhouettes — fixed). Dawnbrand peak shows two crossing crescents, no
  ring, plum outline present (4,023 opaque plum px).
- Analysis outline now plum-backed cyan `#8CDCF5` iso footprint, visible
  on white and dark (fixed).

## V-01 Crystal & Dual Blades — FAIL (final)

Fixed since first QC: unclipped two-arc Dawnbrand, normal-alpha,
distinct basic rows, parametric facing policy documented.
Exact fixes still required:
1. **Blades read as striped cones/ladders, not segmented crystal
   blades.** Solid tapered silhouette with ~6 horizontal bands; SPEC
   wants 3–4 separated shard segments with visible gaps. Re-author:
   3–4 discrete tapered shards per blade, real transparent gaps,
   facet value steps, point tip; silhouette must read "blade" filled
   black at 1×.
2. **Cracked state is indistinguishable:** bright vs cracked frames
   differ by **16 px total**. Crack must read at 1× (offset segment,
   missing chip, dimmed facet) without the old oversized zigzag.
3. **Dash trail disappears on white** (rubric §5/§9.4): white streaks
   at alpha 110–200 on white, only 38 opaque plum px in peak frame;
   on white it is a gold ground line + shard outlines. Give streaks
   plum/grey-blue shade steps so the trail reads on white/marble.
4. Death-dissolve early frames are near-invisible on white; same
   outline/shade fix. Low-HP crossed grey blades + ring and core-glow
   gold ring borrow finisher/level-up ring language — keep blade
   silhouette upright, signal state by dimming/fracture, not rings.
5. Arcs are thin crescents with gold on the outer edge; rubric §3/§6:
   gold sits inside the plum outline, never replaces it — verify
   outline order on both arc edges at 1× after re-authoring.

## V-02 Combat feedback & telegraphs — FAIL (final)

Fixed: drawn == true geometry (measured 0 px spill), boss impact
black-violet/magenta only inside its shape, analysis visible,
iso cone/lane, dark-coral edge ≥3:1 on marble.
Exact fixes still required:
1. **Boss pivot metadata contradicts geometry:** JSON pivot
   `[0.5, 0.46]` vs shape centre at cell centre (0.5, 0.5) — placing
   by pivot shifts drawn vs true by ~3.8 px. Set pivot `[0.5, 0.5]`
   (SPEC: telegraph pivot centre) or document the offset in
   `true_geometry`; re-verify in engine.
2. **Block/deflect fan is white-on-white** (§9.4): 433 white/pale px
   in peak frame vanish on white/marble, leaving a gold bar. Plum-back
   or grey-blue shade the fan like the analysis outline.
3. Weakness "cross-star + ring" reads as a wagon wheel/target;
   stagger stars vs pickup motes are still both tiny gold marks at
   1×. Enlarge/differentiate silhouettes (stagger = orbiting stars +
   chevron at readable size; pickup = rising round motes, white core).
4. Level-up orbit ring is thin gold, faint on white (gold vs marble
   1.05:1); plum-back the ring or thicken with a darker gold step.
   Remove off-palette lane seam colour `#D64034` or add it to the
   declared palette.

## V-03 Sanctuary & corruption world — FAIL (final)

Fixed: gate seam white-gold (0 purple in gate row), tapered wisps,
12f defeat sheet, 8f soft glow, safe-boundary diamond ticks, pool
remains the strongest sheet.
Exact fixes still required:
1. **Coupled items in single cells (world_extra):** row 0 bakes shrine
   glow + safe-boundary ring into one frame (boundary cannot scale
   independently of the shrine socket); row 1 bakes wisps + pool
   ellipse. Split into per-item sheets/rows with own pivots, as V-04
   was split.
2. **Gate row is a prop, not VFX:** brown doors + gold portal oval
   with a shard reads as a teleport portal, not an open lane; it also
   duplicates the E-06/L-02 gate kit. Keep only the resonance
   lock/seam/opening-light overlay; doors/frame belong to environment.
3. **Boss defeat dispersal is still weak:** tiny cluster for 4 frames
   then fading dots (2,559 → 487 px), last frames near-empty.
   Author a real dispersal: wisp burst at boss scale, fragments fall
   and shrink, pool contracts — readable at phone size.
4. Heal loop adjacent-frame diffs are 135–344 px (near-static ring +
   shard); unlock burst decays into a thin wagon-wheel, faint on
   white in final frames. Add mote motion/value change; keep shards
   and a plum/dark-gold edge through the burst tail.

## V-04 Ambient & staging — FAIL (final)

Fixed: one item per sheet, single static dark-plum shadows
(alpha 115/150 small), fade-mask art removed (material-alpha policy
documented), steam/hearth/leaves recoloured, grass/splash present.
Exact fixes still required:
1. **Silhouettes unreadable at 1× (§9.6):** steam = solid grey-blue
   cloud/grape clusters; hearth flames = candles/bottles; leaves =
   green dashes; grass = vertical fence spikes; dust invisible on
   white. Re-author as final pixel art: wispy shaded steam columns,
   flame shapes over logs, leaf shapes with vein at readable size,
   bent grass blades, dust with a shade step visible on white.
2. Shadows are hard two-step ellipses — grey plates on white,
   invisible on dark. Soften alpha falloff (shadow exception),
   verify grounding on marble and dark earth in a placed screenshot;
   cast-shadow blob likewise.
3. Night pool is a flat brown/cream ellipse; author as light pool
   with falloff that does not read as a solid rug/plate.

## Gate to final (all sets)

Art fixes above, then whole-set re-QC, then: in-engine import/slice at
PPU 48, drawn-vs-true telegraph measurement in game (incl. boss pivot
fix), 3-telegraph + player-VFX overlap screenshot at phone size,
cast side-by-side on white/marble/dark/battlefield, POCO FPS/thermal
soak with full ambient on, Neonyne verdict. Only then may a set be
called final/production or enter the Final Assets Space. Until then
these sheets are not final and, per instruction, are not passed as
placeholders either — they are failed final candidates with the fix
lists above.

---

# Re-QC #2 of final-or-fail fix pass (2026-12-26) — FINAL-OR-FAIL grading

**Scope:** the fix pass landed after the section above
(`~/workspace/your_files/ch1-vfx/`, 29 sheets, README "final-or-fail QC
fix pass (NOT claimed final)"). Graded **PASS (final/production)** or
**FAIL** per set; no placeholder/candidate grade. No character art
reviewed. **Result: V-01 FAIL, V-02 FAIL, V-03 FAIL, V-04 FAIL as
final.** The previous section's structural/safety fix list is mostly
genuinely closed (measured below) — credit where due — but (a) each set
still has readable art defects at 1×, and (b) none of the production
gates in rubric §1/§9.9 has been done, which alone bars a final pass
for every set. No set enters the Final Assets Space.

## Independently measured (29 sheets, PIL, not README claims)

- All 29 sheets: pixel size exactly = JSON `cols×rows × cell`; 0 empty
  frames; min frame margin ≥2 px everywhere (no clipping); 1–11 RGB
  colours/sheet; PPU 48 and normal-alpha throughout JSON.
- Exact-hex: V-01 sheets 0 coral / 0 purple; telegraph 0 purple (only
  `#FF5A4E/#B0201C/#FFD1C2` present — off-palette `#D64034` gone);
  gate overlay 0 purple; pool/wisps/defeat 0 coral; ambient 0 coral /
  0 purple.
- Previous fixes verified closed: boss pivot now `[0.5, 0.5]` = shape
  centre; cracked-vs-bright blade diff **570 px** (was 16); heal
  adjacent diffs **1,921–2,162 px** (was 135–344); defeat opaque px
  6,471→2,600 over 12f (readable tail, was near-empty); shadows are
  soft radial falloff (12–14 alpha steps, single plum colour);
  `world_extra` split into per-item sheets (shrine glow / safe
  boundary / wisps / gate overlay / defeat, own pivots).
- Unity sync is **partial**: `Assets/Presentation/Production/VFX/…`
  copies are md5-identical to source for all 29 sheets, but
  `Assets/Resources/Production/VFX/` still holds **stale** copies of
  dawnbrand, dual-blade, telegraph, hit-spark, heal and unlock burst
  (only boss sweep/slam matches). Anything loading from Resources
  shows pre-fix art. Exact remaining: re-sync or delete those 7.

## V-01 Crystal & Dual Blades — FAIL (final)

Closed: unclipped two-crescent Dawnbrand, distinct basic rows,
discrete gapped blade segments, cracked state now differs, dash/death
plum-backed and visible on white.
Exact remaining:
1. **Blades read as two columns of grey arrowheads/rockets, not white
   crystal blades** [§9.6/§3]. Segments grow toward the base with the
   point at top and a white diamond hanging below the largest segment;
   grey-blue shade steps (~4,700 px) outweigh white, so at 1× the
   weapon is grey, not white-crystal. Re-author: white-dominant
   facets (shade = one narrow step), taper to a single point, no
   pendant diamond, silhouette reads "blade" filled black at 1×.
2. **State language still breaks identity:** cracked middle segments
   are swallowed by black diagonal bands and vanish on dark; core-glow
   replaces facets with solid gold slabs; low-HP is a black X mass.
   Signal state by chip/offset/dimming on the same white blade.
3. **Dash trail reads as barcode/speed-lines** with a solid ground
   bar under it; plum streaks vanish on dark leaving disconnected
   white lines. Taper streaks, drop the solid bar (or make it a soft
   ground smear), keep a shade step visible on both backgrounds.
4. Dawnbrand second crescent is a truncated stub in peak frame f3 and
   gold sits outside the plum line on the concave edge — both arcs
   must be complete at the damage tick, plum outermost on both edges.

## V-02 Combat feedback & telegraphs — FAIL (final)

Closed: drawn == true geometry (unchanged, previously measured 0 px
spill), boss pivot, block fan visible on white, weakness single
cross-star, stagger vs pickup silhouettes now distinct, lane seam
colour removed. This is the closest set to final on art alone.
Exact remaining:
1. **Analysis marker reads as a cyan table/cage**, not an outline
   sweep: saturated cyan iso frame + white vertical bar. It also
   introduces cyan as a de-facto signal colour. Re-author as a thin
   plum-backed pale outline following the target footprint, sweeping.
2. **Stagger chevron is an oversized gold zigzag** that dominates the
   stars and reads as a moustache/terrain icon at 1×. Shrink to a
   break-mark under smaller orbiting stars.
3. **Boss impact reads as citrus slice / spiderweb:** regular radial
   magenta spokes + thick magenta rim inside the shape. Corruption
   impact should be irregular black-violet mass with magenta edge,
   like the pool, not a geometric web. (Shape containment itself is
   correct and must be kept.)
4. Level-up ring is still a thin gold ellipse, faint on white/marble
   (gold vs marble 1.05:1); plum backing is not visible on the ring
   itself. Thicken with dark-gold + plum edge like safe boundary.

## V-03 Sanctuary & corruption world — FAIL (final)

Closed: per-item split, gate doors removed (overlay only), 12f defeat
at boss scale with contracting pool, heal motion, gate 0 purple,
pool remains the strongest sheet in the pack.
Exact remaining:
1. **Gate overlay reads as a gold cross/antenna, then a cage:**
   vertical seam with horizontal ticks + diamond lock; final frame is
   three vertical lines over a gold ring. It does not read as a
   resonance seal on a gate opening. Re-author in iso gate-plane
   space: seam across the opening, lock at centre, opening light
   spilling through the lane; shards must not be outline-only on
   white (they currently vanish there).
2. **Boss defeat fragments are uniform purple triangles (confetti)**
   over a perfect geometric ellipse pool — the ellipse contradicts
   the pool sheet's organic edge and reads as a telegraph. Fragments
   should be irregular wisp shards that fall/shrink; pool contracts
   with the same irregular outline as `vfx_corruption_pool`.
3. **Unlock burst is still a thin wagon-wheel** in the tail: gold
   ring with small shards, faint on white; heal's central white
   diamond is oversized and static-looking against the ring. Keep
   shard scale + plum/dark-gold ring edge through the tail; shrink
   heal diamond or replace with rising motes + shard orbit.
4. Shrine glow still shows concentric banding rings on white and
   dark despite more alpha steps; safe-boundary ring reads as a gold
   chain. Soften glow falloff curve; boundary = continuous ring +
   diamond ticks (ticks already correct).

## V-04 Ambient & staging — FAIL (final)

Closed: one item per sheet, soft shadows/cast blob, fade-mask removed,
grass/splash present, no signal colours.
Exact remaining:
1. **Silhouettes still unreadable/wrong at 1×** [§9.6]: steam = stack
   of solid grey-blue bubbles/plates; leaves = green flags/kites on
   thick brown stems; grass = tall spikes on a baked solid ground
   bar; dust = sparse dots. Re-author: wispy broken steam columns
   (lower alpha, no solid ovals), small veined leaves with thin stem,
   bent tapered grass blades with **no ground bar**, dust as soft
   motes with a shade step.
2. Hearth is the best ambient sheet (flame tongues over crossed logs
   read clearly) but sits on a solid glow oval plate that will read
   as a rug/plate in scene; make glow falloff-only, no hard oval edge.
   Night pool likewise must be verified placed — falloff is smooth
   (19 alpha steps) but unproven over floor tiles.
3. Shadows verified soft in isolation; grounding on marble vs dark
   earth is still unproven — needs the placed screenshot (gate below),
   not more sheet work.

## Exact remaining to final (all sets, in order)

1. Art fixes V-01 (1–4), V-02 (1–4), V-03 (1–4), V-04 (1–2) above;
   whole-set re-QC after (rubric §9), not item-only.
2. Re-sync or delete the 7 stale `Assets/Resources/Production/VFX/`
   copies so no pre-fix art can load.
3. In-engine import/slice at PPU 48 with JSON pivots; drawn-vs-true
   telegraph measurement in game; 3-telegraph + player-VFX overlap
   screenshot at phone size; cast side-by-side on
   white/marble/dark/battlefield; POCO FPS/thermal soak with full
   ambient on; Neonyne verdict.
Only then may any set be called final/production or enter the Final
Assets Space. Until then: **all four sets FAIL as final**, and per
instruction are not passed as placeholders either.
