# ARCHIVED RESEARCH — NOT CURRENT ECLIPSIA CANON (2026-12-26)

This playbook predates the current Elyra production-v3 identity, palette semantics, and pure 2D art direction. Do not copy its old character colours, outfit details, density rules, or prior protagonist descriptions into new work. Current authority: `docs/gdd-canon.md`, `docs/04_ART_ASSET_BIBLE.md`, `docs/PIXEL_ART_PRODUCTION_BIBLE.md`, and `skills/eclipsia_game_dev/pixel-rig-spec.md`.

# Historical Pixel Character Design Playbook

Status: actionable production playbook, 2026-12-26. Scope: consistency **per character**, 16-direction sprite parts/rig, mobile readability, palette/outline/shading, animation poses.

## 0. Non-negotiable rule

A character is one construction, not a new drawing every pose. Before animation, lock an identity sheet; every direction, expression, skill pose, portrait, and UI crop must match it. Direction failures are usually consistency failures: head grows, face appears on back view, asymmetric detail jumps sides when mirrored, or light flips with the sprite.

For Ruinlight's protagonist Elyra, locked identity anchors are:

- Short white/silver bob; no elf ears; small round android ear units.
- Gold halo/crescent ornament above/behind head; hanging crystal only if it stays readable and does not collide with hair silhouette.
- Black-dominant segmented robot gothic armour-cloth; purple lining/crystals; gold trim/rivets; red diamond chest core; red eyes.
- Mechanical joints/gloves/legs/boots; cape/cloth panels only as large readable shapes.
- Floating purple/red crystal shards are separate rig/VFX parts, never baked into body frames.
- No blue/teal on protagonist. Simplify tiny gold filigree; big shapes win.

## 1. Per-character identity sheet (required before production)

Create one sheet per major character and one compact sheet per enemy family. No sheet = no batch generation.

### 1.1 Five anchors

Write these as exact values, not adjectives:

1. **Silhouette rule:** total height, head height/width, shoulder width, hip width, limb thickness, signature protrusions.
2. **Grid rule:** native pixel size, cell size, foot row, centre column, minimum detail size.
3. **Palette rule:** exact hex ramps per material and where each colour may appear.
4. **Face module:** eye size/positions by facing, mouth rule, blush/mark rule, expression limits.
5. **Signature details:** 1–3 details that must appear in every view where physically visible; list which side they belong to and whether mirroring is allowed.

### 1.2 Turnaround lock

Approve cardinal views first: S/front, E/profile, N/back, W/profile or mirror decision. Compare height, shoulder width, head size, feet row, palette, handedness, strap/patch side, cape/back volume. Only then draw diagonals and in-between facings.

Shared guide rows in every view: halo top (if present), hair top, chin, shoulder, chest core, belt/waist, knee, sole/foot baseline. Head outline/hair silhouette stays stable across turns; face block moves, outline does not randomly reshape. N/back view has no face: hair, nape, shoulders, cape/back details only.

### 1.3 Identity sheet contents

- Front, 3/4 front, profile, 3/4 back, back at production pixel size and 4× preview.
- Height chart beside other cast members at same PPU.
- Palette swatches with hex + material ramp labels.
- Face/expression grid at gameplay size, not only portrait size.
- Part breakdown diagram with pivot points.
- Do-not-change list: hair shape, core position, ornament side, dominant colour blocks, proportions.
- Allowed variation list: cloth sway, shard orbit, expression, damage cracks, ultimate transformation.

## 2. Production specs for Ruinlight

**Decided 2026-12-26** (hero scale/camera/name integration): change only by updating this file and re-approving the turnaround. Protagonist is **Elyra** (replacing Mira; original Aurelith). First area: Western Awakening Battlefield, Chapter 1 Ashes of the West (Phase 1A current gate).

| Item | Spec |
|---|---|
| Camera | **Isometric dimetric (decided 2026-12-26)**, one camera height for all characters; ground footprint 2:1 diamond logic, body not a projected cube |
| Native body size | Hero body **48×72 px** inside cell; major NPCs 44–56×68–80 px; small enemies 32–48 px tall; bosses scale by silhouette, not detail density |
| Frame cell | 96×128 px hero/major character cell; 128×160 px for wide skill/ultimate poses if needed; same cell for all frames in a clip |
| Pivot | **Foot-centre pivot:** x = cell centre, y = foot baseline row; store pivot in metadata, never eyeball per frame |
| PPU | **One pixels-per-unit for whole game: 48 PPU** (hero body 72 px = 1.5 world units tall). Do not mix PPU by character |
| Scaling | Author/export 1× PNG; integer scale only; nearest-neighbour; no bilinear, no non-90° bitmap rotation |
| Light | One locked light direction: above-left/front-left for S/SE/E family; keep world-light logic consistent when turning, do not let painted light flip blindly on mirror |
| Outline | Selective outline: 1 px dark plum/near-black outer edge on hero/major characters; inner details use darker ramp colour, not pure black everywhere |
| Shadow | Separate soft contact shadow under feet; never baked into body sprite; y-sort by foot position |
| Atlas | One atlas per character family/state group where practical; trim transparent pixels only if pivot metadata is preserved |

### 2.1 Why this size

At mobile size, identity must survive before detail. A 48×72 native body gives room for bob/halo/core/cape blocks while still forcing simplification. If a detail disappears at actual POCO gameplay size, it is noise: enlarge, merge, or remove it.

## 3. Palette, outline, shading

### 3.1 Palette discipline

- Lock palette before drawing the cast. Adding colours mid-project breaks consistency.
- Use ramps: shadow → base → highlight, 3–4 values per material. Hue-shift shadows cooler/deeper and highlights warmer/brighter; do not only darken/lighten.
- Reserve strongest saturation/value contrast for identity focal points and gameplay danger. Backgrounds stay narrower in value/saturation than characters.
- Colour alone must never carry critical information. Pair colour with shape, icon, motion, or label.

### 3.2 Elyra starting ramp (tune once, then lock)

Use as starting production palette; final hex values must be sampled/approved on identity sheet.

| Material | Shadow | Base | Highlight | Notes |
|---|---|---|---|---|
| Hair silver-white | #8E93B8 | #D9DCEC | #FFFFFF | Cool shadow, warm-white highlight; keep bob block readable against dark coat |
| Armour black | #111018 | #23202E | #3A354A | Not pure black; purple-grey highlight separates panels |
| Purple lining/crystal | #3B145E | #7B2CBF | #C77DFF | Crystal highlight may add near-white sparkle pixel |
| Gold trim/halo | #7A4A12 | #D9A441 | #FFE29A | Use sparingly; trim lines must be ≥1 px and form big shapes |
| Red core/eyes | #6E0B18 | #D90429 | #FF758F | Focal accent; danger telegraphs must not rely on same red alone |
| Skin/android face | #B98A7A | #E8C4B0 | #FFF0E6 | Keep face simple; eyes carry expression |
| Outline | #0B0912 | — | — | Selective outer outline; inner seams use material shadow |

### 3.3 Outline rules

Do:
- 1 px selective outline around outer silhouette and major overlapping forms (hair over coat, arm over torso, cape behind legs).
- Break outline where light hits top edge if it improves form, but keep separation from background.
- Clean diagonal steps: consistent runs such as 2-2-2 or 3-2-1; remove stray pixels/jaggies.

Don't:
- Pure black outline around every internal detail; it turns armour into noise.
- Pillow shading: shading following outline inward on all sides.
- Gradient/blur/anti-aliased edges inside pixel sprite; export PNG transparent, never JPEG.

### 3.4 Shading rules

- One light source for all sprites/tiles. Form shadow, ambient occlusion at overlaps, and cast/contact shadow are separate.
- Far limbs one shade darker; near limbs base/highlight. This is depth, not a new palette.
- Large flat colour blocks first; add shade only where volume or separation needs it.
- Dithering only for large cloth/cape areas if tested at gameplay size; never on face/core/halo.

## 4. 16-direction sprite parts and rig

### 4.1 Direction model

Gameplay facing is continuous angle; art facing is quantized to 16 directions at 22.5° steps. Use hysteresis so facing does not flicker on boundary: switch only after angle crosses boundary by a small margin or movement persists for a few ticks.

Direction order in data/sheets must be fixed everywhere. Recommended order clockwise from East:

`E, ESE, SE, SSE, S, SSW, SW, WSW, W, WNW, NW, NNW, N, NNE, NE, ENE`

For isometric movement, screen direction and world direction differ. Store both: gameplay vector for movement/aim, art facing index for sprite selection. Test diagonals heavily because isometric play spends much time there.

### 4.2 Drawn vs mirrored

Full 16 drawn directions is the quality target for Elyra and major bosses. Mirroring is a cost saver only after asymmetry audit:

- If character is symmetric and light logic is adjusted, draw 9 and mirror 7.
- If handedness, scar, strap, ornament side, core asymmetry, cape clasp, or weapon hand matters, draw all affected directions.
- Elyra: halo/crescent, core, ear units, cloth panels, and shard orbit make mirroring risky. Default: draw all 16 for idle/walk/attack key poses; mirror only secondary cloth/hair sway if identity check passes.
- Enemies/NPCs: 8 directions may be enough for minor characters, but data format must support 16 so hero/bosses do not need a separate system.

Memory warning: directions multiply every frame of every animation. Budget before drawing: directions × frames × cell size. Prefer fewer, stronger poses over many mushy in-betweens.

### 4.3 Part breakdown

Separate parts so consistency is enforced by reuse, not redrawn from scratch:

- `shadow` (separate, not character part)
- `cape_back`, `cloth_panels_back`
- `leg_far`, `boot_far`, `leg_near`, `boot_near`
- `torso_armour`, `skirt_panels`, `belt`
- `arm_far`, `glove_far`, `arm_near`, `glove_near`
- `head`, `hair_back`, `hair_front`, `face`, `ear_units`
- `halo_crescent`, `hanging_crystal`
- `core_glow` (additive/overlay, separate)
- `shards[]` (separate orbiting rig/VFX)
- `weapon_form` per skill: sword/spear/bow/shield crystal forms
- `damage_overlay` cracks/sparks for critical/ultimate aftermath

Each part needs: native canvas, pivot, default layer order by facing, palette ramp, allowed transforms. Layer order changes by facing: e.g. cape behind body in S, partially side-visible in E/W, front-most back mass in N; far arm behind torso, near arm in front.

### 4.4 Rig approach in Unity

Use hybrid rig, not pure skeletal deformation for pixel art:

- Directional part sprites are swapped by facing; bones/transforms move parts with integer-pixel offsets where possible.
- Avoid mesh deformation that stretches pixels, rotates bitmaps at arbitrary angles, or creates new colours. If Unity 2D Animation/SpriteSkin is used, keep deformation tiny and test pixel crispness; safer default is transform hierarchy + sprite swaps.
- PSD/PSB or layered source can import parts as sprites and generate a rig prefab, but source layers must already obey palette/grid/pivot rules. Unity PSD Importer supports PSB layers, Mosaic, Character Rig, and SpriteSkin when bone/weight data exists.
- Sprite Library/Resolver style swaps are good for expressions, damage states, ultimate armour pieces, and crystal forms if variants share pivots/bone names.
- Shards, halo bob, cape/cloth sway, core pulse: procedural transform animation with pixel-snapped offsets and follow-through delay.
- Animation clips key part transforms and sprite swaps; gameplay code owns facing, state, hit timing, and VFX sockets.

### 4.5 Pivot and socket specs

Define sockets in character metadata:

- `foot_center`: sorting, shadow, movement origin.
- `core`: chest core centre for glow/repair/ultimate.
- `halo_center`: ornament anchor.
- `hand_near`, `hand_far`: skill form attach points by facing.
- `shard_orbit_center`: usually core/shoulder height; shards orbit in screen space with depth order by y/angle.
- `head_top`, `face_center`: UI portrait crop, dialogue marker, status icons.
- `hit_center`, `hurtbox_offset`: gameplay readability; visual sprite may be larger than hurtbox.

## 5. Animation poses and timing

Animate volume, not lines. Preserve total pixel mass; if squash lowers height by 1–2 px, widen by about the same. Pose-to-pose first: key poses, then in-betweens only where motion needs them. Four strong poses beat twelve mushy ones.

### 5.1 Frame budgets

| State | Frames per direction | Timing notes |
|---|---:|---|
| Idle | 4–6 | Breathing 1 px, hair/cloth/shard sway offset 1 frame; personality in idle |
| Walk | 6 | 3 drawings + mirrored half cycle where allowed; 100–140 ms/frame |
| Run/dash move | 6–8 | Lean into direction, cloth/hair trail, foot plants clear |
| Dash | 3–5 | Anticipation ≤50 ms for player, stretch/smear separate VFX, recovery settle |
| Basic melee combo | 4–6 per hit | Wind-up short, strike fast, impact hold 80–120 ms, recovery cancellable by design |
| Skill cast | 6–10 | Crystal form appears by skill; anticipation readable, release pose held |
| Ultimate transform | 10–16 | Silhouette changes, armour/shards unstable, end damage state separate |
| Hit react | 2–4 | Directional flinch, squash, core flicker; do not redraw identity |
| Death/down | 6–10 | Collapse/dissolve by story state; keep silhouette readable until fade |
| Interact/sanctuary | 4–8 | Kneel/reach/repair pose; calm timing |

Player anticipation must be tiny or none; extra wind-up feels like input lag. Enemy/boss anticipation should be longer and clearer because it is a warning.

### 5.2 Pose rules

- Every key pose passes silhouette test as solid black at gameplay size.
- Arcs, not straight lines: head, hands, shard tips, cape edge follow curves.
- Follow-through: hair, cape, cloth, halo crystal, shards lag 1–2 frames and settle 3→2→1→0 px.
- Exaggerate at sprite scale: strike extension, lean, squash, eye/core flash must read on phone.
- Held readable pose ≥80 ms; impact/accent holds around 120–170 ms when player must notice.
- Walk/run: same foot baseline and centre of mass in all directions or character bobs when turning.
- Attack poses: crystal form silhouette must not cover face/core for more than the strike frame; telegraphs/VFX carry range, body carries identity.

### 5.3 Expression rules

Expressions are face-module swaps, not new heads. Keep head outline, hair, ear units, halo position fixed. Change eyes/brows/mouth only within locked grid coordinates. At gameplay size, expression may be only eye shape + head tilt; portrait UI can use larger version of same module.

## 6. Mobile readability tests

Run these before approving any character batch:

1. **Actual-size test:** view on POCO at gameplay camera distance, landscape, HUD on.
2. **50%/25% test:** shrink screenshot; identity and facing still readable.
3. **Silhouette test:** fill character black; distinguish Elyra/NPC/enemy/boss and facing.
4. **Grayscale test:** remove colour; player, enemies, hazards, pickups found in under a second.
5. **Busy-background test:** place on darkest, brightest, most saturated region art; outline/value separation still works.
6. **Glance test:** flash frame ~0.7 s; player can point to hero, nearest enemy, danger telegraph.
7. **Colour-vision test:** simulate deuteranopia/protanopia/tritanopia; weakness/danger/rare variant not colour-only.
8. **Sunlight/brightness test:** low brightness and bright ambient; core/face/halo still separate.
9. **Motion test:** turn through all 16 directions while walking/attacking; no height bob, face-on-back, side-swap, or light flip.
10. **Thermal/FPS test:** many characters + shards/VFX on POCO; atlas/draw calls and overdraw within budget.

Contrast floor: gameplay-critical shapes should aim for at least 3:1 value contrast against local background, measured locally rather than screen average.

## 7. Do / Don't

### Do

- Lock identity sheet, turnaround, palette, PPU, cell, pivot, light, outline before batch work.
- Reuse parts/cels across frames; move/swap parts instead of redrawing whole character.
- Draw cardinal views first, approve, then diagonals/in-betweens.
- Keep signature details large: bob, halo/crescent, red core, black coat mass, purple shards.
- Separate body, cloth, halo, core glow, shards, weapon forms, shadow, damage overlay.
- Test at gameplay size early and often.
- Name assets by character/state/direction/frame/part; keep metadata with pivots/sockets.
- Use automated checks for palette, bbox, foot row, colour count, transparent margin, naming.

### Don't

- Generate each pose independently and hope identity survives.
- Mirror asymmetric characters without audit.
- Rotate/scale pixel bitmaps arbitrarily in engine.
- Add new colours for one pose/skill/enemy without palette approval.
- Bake shards, shadow, telegraphs, or VFX into body frames.
- Put tiny filigree, text, chains, or jewellery where phone size turns it to noise.
- Use blue/teal on Elyra; reserve danger colour logic so red core does not confuse hazards.
- Make every element equally bright/detailed; one focal hierarchy per character.
- Let cape/hair/weapon tangents kiss body outline and flatten depth; overlap clearly or separate with negative space.

## 8. Implementation checklist

### Art production

- [ ] Identity sheet approved with five anchors and do-not-change list.
- [ ] Cardinal turnaround approved at native size and 4×.
- [ ] Palette ramps locked with hex values; no unapproved colours in files.
- [ ] Part list, pivots, sockets, layer order by facing defined.
- [ ] 16-direction idle set complete; turn test passes without bob/drift.
- [ ] Walk/run/dash key poses approved in S/E/N/SE before full set.
- [ ] Basic melee + 3 skills + ultimate key poses approved; crystal forms separate.
- [ ] Hit/death/interact poses approved.
- [ ] Expression swaps use same head/hair module.
- [ ] Silhouette/grayscale/busy-background/glance tests pass on POCO screenshot.

### Unity integration

- [ ] One PPU, nearest-neighbour, integer scaling, pixel-snap policy documented.
- [ ] Character prefab hierarchy matches part list; pivots/sockets in metadata.
- [ ] Facing quantization 16 directions with hysteresis; art facing separate from movement vector.
- [ ] Layer order/y-sort by foot position; shadow separate.
- [ ] Shards/halo/cloth procedural motion pixel-snapped and follow-through delayed.
- [ ] Sprite swaps for expression/damage/ultimate/crystal forms share pivots.
- [ ] Atlas packing preserves pivot metadata; no bilinear compression artifacts on hero.
- [ ] Automated import validation: cell size, palette, naming, foot row, bbox, colour count.
- [ ] Performance test: hero + enemies + shards/VFX, FPS/thermal soak on POCO.

### Review gate

- [ ] Neonyne sees concept/turnaround before batch modelling/sprite production.
- [ ] Neonyne sees in-game screenshot/video at phone size before calling art done.
- [ ] Any identity drift is fixed in source parts, not patched per frame.

## 9. Asset naming and metadata

Recommended naming:

```text
char_elyra_idle_e_00_body.png
char_elyra_idle_e_00_hair_front.png
char_elyra_walk_se_03_cape_back.png
char_elyra_skill_dawnbrand_s_04_weapon_form.png
char_elyra_expr_neutral_face.png
char_elyra_ult_transform_n_08_torso.png
```

Metadata JSON per character should include: cell size, PPU, pivot, foot row, guide rows, palette version, direction order, mirror policy, part list, layer order by facing, sockets, state frame counts/timings, identity-sheet version.

## 10. Sources

- Pixel-art sprite principles: silhouette first, constrained palette, animate volume, respect grid/integer scaling. https://github.com/mkurman/zorai/blob/HEAD/skills/nontechnical/absolutelyskilled/pixel-art-sprites/SKILL.md
- Sprite style system: lock PPU, palette/ramps, light, outline, camera, proportions; readability before detail. https://github.com/dodoxtech/asset-canon-ui/blob/HEAD/.agents/skills/asset-sprite/SKILL.md
- Pixel art for games: sprite/tile size, limited palette, silhouette blockout, outlines, one light source, PNG/integer export. https://windowworkshopstudios.com/blog/how-to-make-pixel-art-for-games
- Views and directions: shared rows, mirror rules, top-down/isometric facing, one canvas/foot row. https://pixeli.pebbly.space/knowledge/rules/37-views-and-directions
- Top-down animation: direction budget, layer order, no face on back view, walk cycles/timing. https://pixeli.pebbly.space/knowledge/rules/47-top-down-animation
- Rotation/turnarounds: never rotate pixel art algorithmically, lock turnaround, 16-direction redraw logic, sheet maths. https://pixeli.pebbly.space/knowledge/rules/75-rotation-and-turnarounds
- Unity directional sprites and 4/8/16 direction cost: https://sunforgetools.com/guide/unity/8-directional-sprites/
- Unity 2D Animation/PSD Importer workflow: layered parts, Mosaic, Character Rig, SpriteSkin. https://docs.unity3d.com/Packages/com.unity.2d.animation@16.0//manual/PreparingArtwork.html
- Unity PSD Importer overview: PSB layers to sprites/prefab, Character Rig, Sprite Library generation notes. https://docs.unity3d.com/Packages/com.unity.2d.psdimporter@6.1/manual/index.html
- Animation principles for pixel art: squash/stretch volume, anticipation, staging, follow-through, exaggeration, appeal. https://github.com/ervareza/agent-skill-pixel-art/blob/HEAD/skills/pixel-art/references/animation_principles.md
- Timing/spacing: tick ladder, holds, anticipation budget, arcs, follow-through offsets. https://pixeli.pebbly.space/knowledge/rules/40-timing-and-spacing
- Animate by moving cels/parts, frame budgets, key poses: https://github.com/alejandrocastellanos/aseprite-mcp/blob/HEAD/aseprite_mcp/skills/05-animation.md
- Character turnaround/model sheet consistency: https://www.dreampixelforge.com/blog/character-turnaround
- Consistent pixel character identity anchors: silhouette, grid, palette, face module, signature detail. https://domer.io/blog/how-to-create-consistent-pixel-characters-in-ai-video
- Small-screen silhouette readability: https://shanestue668.yousher.com/what-makes-a-character-silhouette-recognisable-on-a-small-screen
- Game visual readability: silhouette, value contrast, saturation focus, outline, danger colour, grayscale/glance tests. https://aigamedev.ai/tutorials/visual-readability-in-games/
