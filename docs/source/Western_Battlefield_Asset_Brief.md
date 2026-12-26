# Ruinlight — First Area Pixel-Art Asset Brief
## Western Region: Awakening Battlefield

**Purpose:** A practical art/asset checklist for building the first playable area of *Ruinlight*.

**Art direction:** 2D pixel art. These are sprites, tiles, animated sprite sheets, and layered backgrounds—not 3D models.

**Scope:** The first playable slice of Chapter 1, *Ashes of the West*. Keep the first environment small and reusable. The camera perspective and exact pixel scale have not yet been decided, so this brief deliberately avoids fixed sprite dimensions, tile sizes, and camera-specific layouts.

---

## 1. What the source material establishes

The first area is in the Western Region. Elyra awakens on an ancient battlefield near an abandoned kingdom, surrounded by the remains of thousands of soldiers. The battlefield's true history is initially unknown and should be revealed gradually.

The abandoned Western kingdom was destroyed by corruption several centuries ago. Nature has reclaimed much of it. Its remains include an enormous ruined capital and abandoned villages. Its architecture is classical fantasy: elegant castles, marble buildings, and grand plazas. The ruined capital is mostly peaceful, but dangerous pockets remain. Scavengers and explorers search its ruins for relics, resources, and forgotten knowledge.

Chapter 1 introduces Nia and the travelling healer Maren, establishes the first sanctuary, shows that Elyra's crystal system is damaged and partly locked, and unlocks **Dawnbrand Arc**. The chapter's boss is a corrupted battlefield remnant.

**Naming update:** The protagonist is now called **Elyra**. This replaces the earlier working name Mira. Her original name remains Aurelith unless changed later.

---

## 2. Environment assets to create first

### A. Battlefield ground and terrain
Create a compact set of tiles and larger decorative sprites:

- Dry, cracked earth.
- Trampled dirt and muddy patches.
- Dead grass and sparse weeds.
- Small stones, gravel, and scattered rubble.
- Shallow puddles or dark damp patches.
- Broken earth ridges and shallow craters.
- Battlefield edges that transition naturally into grassland.
- A few patches where nature is beginning to reclaim the battlefield.

### B. War remains
These establish the ancient battle without explaining its history:

- Broken swords and spear shafts.
- Rusted weapon fragments.
- Damaged shields.
- Torn, faded banners.
- Broken wagon pieces.
- Scattered armour pieces.
- Fallen helmets.
- A few large, partially buried weapons.
- Weathered battlefield markers or stakes.

Use environmental storytelling. Avoid making every part of the battlefield equally cluttered; leave readable paths and combat space.

### C. Soldier remains
The battlefield is surrounded by the remains of thousands of soldiers, but the game does not need thousands of unique sprites.

Build a small reusable set:

- Skeleton/body remains in a few poses.
- Armour-covered remains.
- Partially buried remains.
- Small bone and armour clusters.
- Distant silhouette clusters for background density.

Use palette variations, rotation/flipping where appropriate, and different placement to create scale. Keep remains non-graphic and visually consistent with the game's tone.

### D. Ruined kingdom in the distance
The abandoned kingdom should be visible as a destination and a reminder of the wider world:

- Broken castle towers.
- Distant ruined walls.
- Collapsed rooftops.
- Marble columns.
- A damaged gate or arch.
- Overgrown stonework.
- Distant village rooftops or silhouettes.

For the first playable slice, these can mostly be background layers. Do not build the entire capital yet.

### E. Nature reclaiming the ruins
- Grass tufts growing through cracks.
- Small shrubs.
- Roots around stone.
- Vines hanging from walls.
- Moss patches.
- A few small trees or dead trees, depending on the local battlefield composition.
- Flowers or other small signs of life used sparingly.

### F. Corruption traces
Corruption is not an element. It is an outside influence and should not look like a normal elemental effect.

Suggested first-area visual assets (art-direction proposals, not locked canon):
- A few darkened ground patches.
- Unnatural growth or distortion around selected remains.
- Subtle environmental particles.
- One or two visibly corrupted objects or battlefield patches.
- A stronger corruption effect reserved for the boss encounter.

Keep corruption visually distinct from Elyra's red/coral core and crystal effects.

---

## 3. Important interactable landmarks

These are useful focal points for navigation and gameplay:

1. **Elyra's awakening spot** — a clear patch of battlefield where the player first gains control.
2. **First sanctuary** — a memorable, readable landmark that communicates safety and can support healing, repair, saving, and skill management.
3. **Battlefield route marker** — a broken road, banner, or stone marker that guides the player onward.
4. **Ancient relic / skill-unlock focal point** — a small visual staging area for the Dawnbrand Arc unlock, if the planned tutorial uses a physical object or location. The exact unlock presentation is not fixed by this brief.
5. **Boss arena landmark** — a recognizable environmental feature that makes the battlefield-remnant encounter feel distinct.

The precise design and placement of these landmarks still need approval.

---

## 4. Characters and combat sprites

### Elyra — protagonist
Use the approved character reference as the source of truth:

- Short white/silver bob.
- Red eyes and red/coral core.
- Black, purple, and gold gothic mechanical armour-cloth.
- Segmented panels and visible mechanical joints.
- Gold halo/crescent ornament.
- Cape/cloth panels that remain readable at sprite size.
- Floating crystal shards.
- No blue or teal on the character.

Suggested sprite work:
- Idle.
- Walk/run.
- Jump/fall only if the chosen movement style needs them.
- Basic attack.
- Hit reaction.
- Dodge/evade.
- Skill cast and recovery.
- Damaged/low-health visual state.
- Death/defeat state.
- Crystal idle and attack effects.

### Nia and Maren
They are introduced in Chapter 1. Prepare:
- One readable overworld sprite for Nia.
- One readable overworld sprite for Maren.
- Idle and simple movement animations.
- Portraits only if the dialogue presentation uses portraits.

Their exact sprite dimensions and animation counts depend on the camera and dialogue style.

### Chapter 1 boss: corrupted battlefield remnant
The boss is established in the chapter outline, but its exact appearance and mechanics are not locked here.

For a first art pass, make:
- A distinct silhouette larger or more imposing than ordinary battlefield remains.
- Idle animation.
- Telegraph/wind-up animation.
- Main attack animation.
- Recovery/stagger animation.
- Damage and defeat animations.
- Corruption effects that visually belong to the Outside, not an elemental type.

Treat the design as a placeholder until the boss concept is approved.

---

## 5. Visual effects

Create these as separate reusable sprite effects where possible:

- Elyra's crystal idle shimmer.
- Crystal shard movement/trail.
- Dawnbrand Arc activation.
- Radiance hit flash or impact.
- Sword-arc slash.
- Enemy hit spark.
- Damage flash.
- Dodge trail.
- Sanctuary activation / safe-area effect.
- Corruption pulse and environmental distortion.
- Boss attack warning and impact.
- Dust, falling leaves, and small debris.

Dawnbrand Arc is a Radiance skill that forms a greatblade. Its transformation and attack should read clearly even at the final in-game sprite scale.

---

## 6. Background and atmosphere layers

Prepare separate layers so the scene can gain depth:

- Far sky / distant atmosphere.
- Distant ruined castle silhouette.
- Distant battlefield silhouettes.
- Midground broken walls and banners.
- Foreground grass, stones, and debris.
- Optional weather or particle overlay.

The amount of parallax depends on the camera choice. If the game is top-down or isometric, these can instead be layered environmental tiles and foreground occluders.

---

## 7. Recommended production order

Build only what is needed to test the first playable slice:

1. **Blockout tiles:** ground, path, battlefield edge, wall/rubble.
2. **Navigation landmarks:** awakening spot, sanctuary placeholder, route marker.
3. **Elyra placeholder sprite:** enough animation to move and attack.
4. **One basic enemy placeholder:** for movement and combat testing.
5. **Dawnbrand Arc effect and attack animation.**
6. **Boss placeholder:** test the encounter space and readability.
7. **Battlefield dressing:** weapons, remains, banners, stones, grass.
8. **Distant ruined kingdom:** background silhouettes and a few recognizable structures.
9. **Nia and Maren sprites:** for the opening scene.
10. **Polish:** lighting, particles, corruption effects, animation cleanup, palette consistency.

Do not spend time detailing every ruin before the movement, combat, and camera are working.

---

## 8. Suggested folder structure

```text
art/
  characters/
    elyra/
    nia/
    maren/
  enemies/
    battlefield_remnant/
    common/
  environment/
    western_battlefield/
      tiles/
      props/
      ruins/
      nature/
      corruption/
      landmarks/
  effects/
    crystals/
    radiance/
    corruption/
    combat/
    sanctuary/
  backgrounds/
    western_battlefield/
  ui/
```

---

## 9. Asset checklist

### Essential for the first greybox
- [ ] Ground/path tiles
- [ ] Battlefield edge tiles
- [ ] Wall and rubble tiles
- [ ] Awakening spot
- [ ] Sanctuary placeholder
- [ ] Elyra placeholder sprite
- [ ] Basic enemy placeholder
- [ ] Dawnbrand Arc placeholder effect
- [ ] Boss placeholder

### Needed for the first art-complete pass
- [ ] Battlefield weapon props
- [ ] Soldier-remain clusters
- [ ] Torn banners
- [ ] Grass, weeds, roots, and moss
- [ ] Ruined wall and column props
- [ ] Distant castle silhouettes
- [ ] Nia sprite
- [ ] Maren sprite
- [ ] Corruption environment effects
- [ ] Boss sprite and animations
- [ ] Sanctuary art and activation effect
- [ ] Combat and crystal effects

---

## 10. Decisions intentionally left open

Do not lock these while creating the first assets:

- Camera perspective: side-scrolling, top-down, or isometric.
- Tile size and target sprite resolution.
- Exact battlefield map layout and dimensions.
- Exact sanctuary appearance.
- Exact boss design and attack set.
- Exact Dawnbrand Arc unlock presentation.
- Weather, time of day, and final colour palette.

These should be decided before producing large quantities of final-resolution art. The asset list above is based on the established Western Region and Chapter 1 material; proposed visual details are suggestions, not new story canon.
