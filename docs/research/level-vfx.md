# Ruinlight — Level Design + VFX Research Spec

Status: ready-to-use implementation spec, 2026-12-26. Scope: isometric pixel action RPG on mobile (POCO X6 Pro 5G target), Unity, 120 FPS render + 60 Hz combat tick with interpolated presentation decoupled, melee floating crystal shards, 3 skills + ultimate (Dawnbrand Arc/Radiance, Cinder Halo/Ember, Umbral Lance/Void, Eclipse Requiem), sanctuaries, branching rooms inside an open-world Western slice, 15 chapters/3 arcs full game. Consistent art per character is a hard rule: same face/hair/outfit/colors/proportions across directions, expressions, animations, concept, sprite, UI portrait; no drift between poses.

## 1. Core principles

1. **Readable threat first.** Every damaging enemy attack has a telegraph: wind-up pose + ground shape + sound cue. Baseline tell ~0.45 s for normal attacks; faster only for weak chip attacks, slower for boss slams. Budget simultaneous telegraphs before enemy count: if the player cannot read every live tell, the encounter is unfair regardless of stats.
2. **Rooms are compositions, not enemy piles.** Escalate by combining archetypes (front-line, ranged/kiter, area-denial/caster, bruiser, support) and terrain rules, not by inflating HP/damage alone.
3. **Handcrafted rooms, varied occupants.** Follow the Hades lesson: hand-drawn/hand-authored chambers, variety from enemy mix, waves, traps/hazards, rewards. Random obstacles inside painted/pixel rooms fight the art and readability; make more rooms instead.
4. **One new problem per region/area.** Each region adds one terrain/combat rule taught by a signature enemy: e.g. West = read wind-ups + corrupted pockets; later regions add gap-crossing, regeneration, rift hazards, etc. Do not stack new rules faster than tutorials/combat challenges can teach them.
5. **Golden path always legible, exploration optional.** Critical route framed by sightlines, light, architecture, map fragments; side branches loop back forward or show reward before commitment. Avoid dead-end backtracking; breadcrumb side routes.
6. **Intensity sawtooth.** Combat peak → breather/sanctuary/reward valley → higher peak. Sustained peak = fatigue and thermal throttling; sustained calm = boredom. Vary encounter length and mode (fight/traversal/story/discovery).
7. **VFX communicate mechanics first, spectacle second.** Every effect answers: hit confirmed? danger radius? element? direction? state change? Basic attack never outshines ultimate; replace weak effects, do not layer more on top.
8. **Mobile fill-rate is the budget.** Count screen area covered by transparent VFX, not particle count. Big soft smoke/glow stacking is the main GPU killer; small hard pixel sparks are cheap.

## 2. Level design specs

### 2.1 Metrics to lock before greybox

Lock player metrics first and build geometry as multiples of them:

- Hero collision radius, dash distance/cooldown, melee arc radius (current demo ~2.35 u, finisher ~2.75 u), skill ranges, enemy radii by archetype, camera view width/height at POCO 20:9 landscape, safe-area/punch-hole margins, touch UI zones (left joystick, right buttons) that must never hide telegraphs.
- Door/corridor width ≥ 2.5× hero diameter for combat rooms; exit lanes obstacle-free. Cover/pillars in a door row/column = softlock risk.
- Arena clear radius: at least dash distance + enemy slam radius + 1 hero width of safe floor in every boss arena; no arena where a telegraph covers 100% of walkable floor without a timed safe pocket.
- Telegraph readability at gameplay zoom on phone: ground shapes ≥ 2 px outline, fill alpha low enough to see floor/enemies, edge pulse for time remaining, color language fixed (see §4.2).

Pipeline: blockout → greybox → playtest → art. Never art-first. Greybox uses neutral materials, placeholder lighting, stand-in enemies; gate = reads, fight works, pacing right, no softlocks, exit lanes clear.

### 2.2 Arena / branching-room design

- **Room size progression:** small chambers early in an area, larger later as enemy count/complexity rises. Single-screen or slight-scroll rooms for normal fights; boss rooms larger with phase space changes (constrict, hazards activate, pillars break).
- **Shape teaches:** walled rooms forgive aiming and reward wall/knockback play early; open/island rooms punish standing still and reward dash routing later. Room shape is a tutorial.
- **Waves:** spawn by archetype role, not random: front-line forces movement, ranged punishes camping, area-denial takes floor, support changes target priority. Cap live enemies by telegraph budget: starting spec ≤6 normal live, ≤3 simultaneous telegraphs, ≤1 boss + ≤4 adds unless adds are non-telegraphing swarm.
- **Spawn points typed:** front/ranged/area/support spawn markers authored per room; enemies prefer their type, fallback anywhere. Never spawn on top of player, in door lanes, or inside active telegraphs. Spawn-in effect 0.35–0.6 s, non-damaging, clearly visible.
- **Hazards/traps neutral and supplementary:** spikes, rift vents, explosive crystal growths, corruption pools hurt enemies more than player or equally with clear telegraphs; best fighting spot near a trap is good design. Hazards escalate with waves (calm entry, dangers activate per wave).
- **Branching:** exits show reward/risk icons (materials, sanctuary, optional boss warning, dungeon depth) before choice, Hades-style. Branch choice is spatial, story remains fixed/non-branching. Optional vault/dungeon branches must never soft-lock main path; skipping is a real choice.
- **Orientation continuity:** exit direction matches next room entry direction (flip/rotate room variant if needed) so player spatial memory holds.
- **Discovery small avenues:** hidden material caches, map fragments, bestiary clues, sanctuary shortcuts, optional boss environmental warnings — not huge empty secret rooms that fight pacing/art.

### 2.3 Open-world slice (West first)

- Build **one representative region** before map-wide content: Western awakening battlefield → ruined capital edge → sanctuary → corrupted pockets → first boss/memory beat. Density over size; no huge empty continent.
- World structure: persistent scene (hero, UI, systems) + additive chunk scenes per area, streamed by proximity with hysteresis (preload distance < unload distance), overlap seams, seam objects in persistent scene or duplicated. Addressables groups by load pattern (region, chapter, dungeon set); memory scales with active gameplay, not total content.
- Natural barriers (mountains, inland seas, forests, corruption) divide regions and gate story unlocks; physical travel via ancient roads/natural routes/dangerous shortcuts + sanctuary fast travel between discovered sanctuaries.
- Landmarks: one orienting silhouette per area (ruined capital spire, sanctuary crystal, rift pillar); frame objective in arch/doorway at decision points; contrast/motion lead the eye.
- Illustrated fantasy map reveals by exploration, NPC/explorer fragments, landmark discovery; unexplored = rough outlines only.
- Enemy placement: regional level min/max clamp, everything scales including optional bosses (danger from level offset/mechanics/environment/warnings), rare variants ~5% subtle readable glow, no marker, deeper dungeons only for dungeon rares.
- Sanctuary placement: before boss, after hard gauntlet, at region entry; rest = heal/repair/save/skill reset/fast travel, respawns regular enemies with radius/timing anti-farm rules, bosses never respawn. Corrupted sanctuaries cleansed permanently.
- Death always → last sanctuary; dungeon progress lost, story/crystal/bestiary progress kept. Retry must be fast: sub-2-second feel target for arena retry where possible, no long unskippable death sequence.

### 2.4 Procedural optional dungeons

- Handcrafted rooms, randomized arrangements; never fully random geometry. Room categories: entry, combat, elite, hazard, reward, sanctuary-lite, boss. Validate generated graphs: reachable boss/reward, no softlock, door lanes clear, depth scaling monotonic. Prior QA pattern: generate tens of thousands, assert 0 invalid.
- Difficulty/rewards increase with depth; final boss guards deepest reward; rewards = crystal upgrades/materials, never conventional weapons/armor. Rare variants deeper only, stronger with depth, unique-material drop chance capped, never a progression farm gate.

### 2.5 Isometric presentation / sorting

- Dimetric pixel projection: 2 px across : 1 px down, cell Y = 0.5, PPU = tile diamond width. True-isometric 0.577 breaks pixel stepping.
- Foot/pivot anchor for characters/props: pivot at base/bottom-center; sort by pivot, not center, or tall sprites pop in front of things they are behind.
- Transparency Sort Mode = Custom Axis (0,1,0); Isometric Z-as-Y use (0,1,-0.26). Tilemap Renderer Mode = Individual for per-tile sorting where height matters; dynamic entities separate SpriteRenderers, not static tilemap.
- Depth bands: floor/telegraphs → decals → props/characters Y-sorted → VFX sparks → floating text → UI. Telegraphs always above floor, below characters' feet readability layer; never hidden under player VFX.
- Foreground occluders fade/clip when hero behind; tall south walls low or cutaway. Silhouette readability: enemies/interactables/hazards read by shape alone; two things sharing silhouette = unintended trap.

## 3. Encounter / boss checklist

- [ ] Each enemy archetype has one clear job and one clear tell (pose + shape + sound).
- [ ] Telegraph duration ≥0.45 s normal, ≥0.7 s heavy/boss, chip attacks ≥0.25 s with low damage.
- [ ] ≤3 simultaneous telegraphs; overlapping tells staggered by AI director/token system.
- [ ] Exit lanes, sanctuary path, and dash escape pocket always exist.
- [ ] Waves escalate by combination/terrain, not stat inflation only.
- [ ] Boss attacks in three windows: telegraph → active → recovery/punish. Phase change at HP threshold with clear signal (roar, arena change, color/silhouette shift).
- [ ] Same color = same outcome, always. Silhouette pass done in greybox.
- [ ] Optional boss environmental warning + level display; everything scales.
- [ ] Weakness hidden until hit-to-reveal analysis (Suspected 1 hit / Confirmed 3 / Exact 5 starting spec); bestiary outside combat only, region/spawn areas/conditions, no defeat counts.

## 4. VFX design specs

### 4.1 Timing model

Every effect: **anticipation → impact/overload → dissipation**. Fast in, slow out: peak size in first ~20% of life, rest decay. Pixel VFX cadence 12–16 FPS; anticipation 2–3 frames, impact 1–2 brightest frames, dissipation 4–8 frames. Held impact frame communicates more force than extra similar clouds. Preview at actual camera zoom/phone size; one-pixel sparks vanish when scaled down.

Effect ramps: dark saturated edge → near-white core, hue shifts along ramp, ~5 colors. Reuse one ramp per element across whole game so all Ember looks like same Ember. No outline on flames/glow; darkest ramp color is the edge.

### 4.2 Color language (fixed, never reassign)

- **Enemy danger telegraph:** coral/red fill + bright edge pulse. High-contrast option: stronger edge + pattern.
- **Player melee shards:** purple crystal + white core spark; element tint only on skill forms.
- **Radiance (Dawnbrand Arc):** gold/white sword arc.
- **Ember (Cinder Halo):** orange/red halo ring, dark red edge.
- **Void (Umbral Lance):** violet/black lance, white-violet core.
- **Ultimate (Eclipse Requiem):** black/purple/gold transformation, red core flare; biggest effect in game, reserved scale.
- **Heal/repair/sanctuary:** soft gold/white rising motes, slow, low screen coverage.
- **Corruption:** black/violet rift tendrils + eye motifs, never player-element colors.
- Colorblind/accessibility: telegraphs also differ by shape/edge pattern/pulse, not color alone; settings for shake, damage numbers, high-contrast telegraphs, reduce motion.

### 4.3 Hit feedback stack (fire together, contact point)

On confirmed hit, six channels at once: hitstop, shake, hit flash, contact particles, knockback nudge, impact SFX. Particles spawn at contact point, not enemy center.

Starting numbers (120 FPS presentation over 60 Hz simulation; millisecond values authoritative, frame counts quoted at 60 FPS reference; hitstop scales presentation not simulation, input buffer never frozen):

| Event | Hitstop | Shake | Flash | Particles | Knockback |
|---|---|---|---|---|---|
| Light melee | 2–3 f (33–50 ms) | tiny, directional | white 2–3 f | 6–12 sparks, 150–300 ms | 0.25 char widths |
| Medium/skill | 4–6 f | small trauma | white/element 3–4 f | 10–20, cone along hit | 0.5 char widths |
| Heavy/finisher | 6–9 f | medium trauma | 4–6 f | 20–30 + ring | 1 char width, stagger |
| Kill | 6–12 f | medium | dissolve/shatter | crystal/material burst | — |
| Player hurt | 4–6 f | larger, directional | red vignette edge only | shard break pieces | i-frames + dash cancel window |
| Ultimate cast | 8–12 f | large, decaying | transformation flash | full shard orbit burst | arena ring, capped coverage |

- Shake = trauma² curve; light adds ~0.15 trauma, heavy ~0.4, boss slam ~0.7; decay 0.1–0.25 s; never shake HUD; amplitude as % screen height (~0.4% light, ~1.5% explosion); settings slider to 0.
- Hit flash: flat white/hot silhouette 60–80 ms; contrast frame first, then spark, then settle.
- Smear: one frame, ~50 ms, swept arc filled with two brightest ramp colors, opaque, blade/shards snap to arc end same frame. Player attacks skip long anticipation (input lag); enemy attacks keep anticipation as warning.
- Damage numbers after freeze, pooled, capped count, crit/weakness larger + element icon; weakness reveal label small, not oversized.
- Dynamic range: jab and crit must not share same freeze/shake/spark; biggest feedback for ~1 in 10 events.

### 4.4 Crystal shard VFX (signature)

- Idle orbit: 6 shards, slow bob/rotate, small purple glow sprites, no trails at idle (save fill-rate), readable silhouette around Elyra without covering face/core.
- Melee chain: shards form arc/scythe shapes per swing, one-frame smear arc, white contact spark, shard return tween with overshoot. Finisher: larger arc + ring + longer hitstop.
- Skill forms auto-transform: Dawnbrand = radiant sword arc; Cinder Halo = ember ring around hero expanding; Umbral Lance = void spear thrust/line. Form change readable in silhouette before element color registers.
- Shield/defensive forms: crystal plates snap into arc, bright flash on block showing hit connected with no damage.
- Shard break/repair: hit breaks shards visibly (cracks, missing pieces, falling fragments); repair energy spends with gold mote gather + shard reform flash; sanctuary rest repairs all with slow ring. Critical HP: shards unstable, faster orbit, red core pulse, more aggressive pose language.
- Ultimate transformation: armor/shard silhouette changes, terrifying unstable divine form, eclipse ring, then post-state visible body damage + repair cost capped/non-lethal, never punishing enough to avoid ult.
- Trails: short ribbon/sprite trails only during dash/skills/ult, length capped, alpha-clipped or additive small area; dash afterimages 3–5 ghosts fading fast, pooled.

### 4.5 Telegraph VFX shapes

Four procedural shapes cover most attacks: circle (slam/radial), cone (breath/sweep), line/rectangle (beam/charge/lane), ring/donut (safe center or safe edge must be explicit). Fill shows area, edge pulse + shrinking inner shape shows time remaining; completion triggers active frames. True hit radius = drawn radius, no invisible extra margin. Telegraphs render above floor decals, below character sprites' upper bodies, never under player skill VFX; if overlap unavoidable, telegraph edge draws on top.

### 4.6 Pixel VFX production rules

- Same canvas size every frame, contact/pivot point identical coordinates in every cel including transparent anticipation frames; 2–4 px gutter, power-of-two sheets, zero-padded frame names.
- Nearest/Point filtering, integer scale, no fractional transform sampling, ASTC compression checked for pixel bleed; atlas padding prevents bleed.
- Build around one gameplay event: slash = weapon contact point; explosion = ground/projectile center; telegraph = true radius.
- Per-character consistency applies to VFX attached to characters: shard count/shape, core color, halo/crescent motif identical across concept, sprite, portrait, ult form.
- Base textures reused: soft dot, 4–6 px spark streak, smoke blob, ring, shard silhouette; tint/ramp does the rest. Replace weak effects, do not stack.

## 5. Performance specs (mobile)

- Frame budget 8.33 ms at 120 FPS render (60 Hz sim tick ≤2.5 ms typical, tick frame inside budget); design for thermal soak 15–20 min on POCO, not burst FPS. Dynamic render scale 0.75–0.85 default (floor ~0.65, 0.05 steps, UI native), HDR off unless needed, MSAA 2× max, Depth/Opaque Texture off unless shader needs them, 1–2 fullscreen passes max. Thermal ladder: render scale → cosmetic VFX/particles → shadows → post/bloom → VFX density/glow → render FPS cap 120 → 90 → 60 last resort; never cut 60 Hz sim, input buffering, interpolation, or telegraph clarity.
- Overdraw is #1 GPU killer: minimize transparent overlap, large soft particles, fullscreen UI transparency stacks. Prefer opaque/alpha-clipped pixel sprites, small additive sparks, capped glow area. Use Rendering Debugger overdraw view in QA.
- Built-in Particle System (Shuriken) default for mobile; VFX Graph only if compute support + budget proven on POCO. Set capacity/max particles on every system, pool all VFX/projectiles/damage numbers/enemies with ObjectPool, no Instantiate/Destroy in combat, no per-frame allocations.
- Draw calls target ≤120 hard in combat (≤100 preferred) for 120 FPS: sprite atlases per region/character, SRP Batcher compatible shaders, static batching for props, GPU instancing where applicable. Texture memory budget ~250–400 MB live mid-tier; ASTC, max size caps, mipmaps checked for pixel art.
- VFX budgets starting spec: ≤300 live particles normal combat, ≤800 ultimate/boss peak, ≤12 simultaneous additive glows, telegraph fills ≤25% screen coverage, damage numbers ≤24 live, afterimages ≤5. Quality tiers Low/Medium/High scale particle rate, glow, shake, render scale.
- Streaming: additive chunks + Addressables, preload by proximity, hysteresis, strict lifetime/release, pooling to avoid allocation spikes; profile memory on unload. Smaller chunks + tighter unload on mobile.
- Simulation: 60 Hz combat tick separate from 120 FPS interpolated presentation; hitstop/shake/flash presentation-only; timestamped input buffering (~120 ms) through freeze and consumed on next tick, recovery-cancel into dash where designed.
- QA gates: POCO screenshot/video at gameplay zoom, FPS/thermal soak, overdraw view, worst-case room (max enemies + ult + telegraphs + hazards) frame time, memory after chunk load/unload cycles, no softlock door-lane test, telegraph readability test with player VFX at max.

## 6. Implementation checklist

### Level
- [ ] Metrics locked, greybox before art, exit lanes clear, golden path legible.
- [ ] Room archetype composition + typed spawn points + wave script data-driven.
- [ ] Branch exits show reward/risk; optional content never gates story.
- [ ] Sanctuary/breather pacing in intensity graph; death → sanctuary fast retry.
- [ ] Chunk streaming with hysteresis/overlap/persistent seam objects; Addressables groups by load pattern.
- [ ] Isometric sorting: foot pivot, custom axis, depth bands, occluder fade.
- [ ] Dungeon generator validated (reachability, no softlock, depth scaling).

### VFX
- [ ] Color language fixed; telegraph shapes true-radius with time pulse.
- [ ] Hit stack: hitstop/shake/flash/contact particles/knockback/SFX together.
- [ ] Crystal forms readable by silhouette; shard break/repair/ult states visible.
- [ ] Pixel sheets: same canvas/pivot, gutter, nearest filtering, integer scale.
- [ ] Pools + capacities + quality tiers; overdraw/FPS/thermal QA on POCO.
- [ ] Accessibility: shake slider, high-contrast telegraphs, reduce motion, damage-number toggle.

## 7. Sources

- Top-down action-adventure design codex — readable threat, ~0.45 s tells, telegraph budget, exit lanes, archetype composition: https://hayao.dev/docs/codex/genre-action-adventure
- Hades encounters/bosses analysis — hand-made rooms, one new problem per region, archetype roles, waves: https://teemo.dev/game-design/hades/systems/encounters-and-bosses/
- Hades level design thread summary — design kit full/half cover, typed spawn points, biome principles, smaller→larger chambers, exit orientation continuity, neutral traps: https://threadreaderapp.com/scrolly/1311777010239193088
- Kotaku Hades level design — biome principles, archipelago enemy traversal, small discovery avenues: https://kotaku.com/hades-level-design-is-less-random-than-it-seems-1845254545
- Level design skill summary — blockout→greybox→playtest→art, metrics first, sightlines, golden path, intensity sawtooth: https://skillmd.com/skills/ericrisco/level-design
- Vlambeer juice principles — shake, hitstop 30–100 ms, anticipation 200–500 ms, hit flash 60–80 ms: https://github.com/ivala2081/vibe-game/blob/HEAD/taste/vlambeer-juice.md
- Pixel impacts/game feel rules — five-beat strike, one-frame smear, contrast frame, hitstop numbers, directional shake: https://pixeli.pebbly.space/knowledge/rules/81-impacts-and-game-feel
- Boss game-feel devlog — input buffer, hitstop presentation-only, trauma² shake, telegraph/active/recovery, six-channel hit feedback: https://zerionstudio.itch.io/folklore-boss-rush/devlog/1827191/i-rebuilt-the-boss-fight-around-four-layers-of-game-feel
- Hit feedback in frames — feedback stack timing, attacker/target freeze, shake % screen height, knockback as balance: https://gamedesignerx.com/blog/hit-feedback-in-frames-designing-impact-with-hit-stop-shake-and-knockback
- Combat feedback toolkit — circle/cone/line/rectangle telegraphs, warn/contact/weight/outcome jobs: https://anorihon.itch.io/combat-feedback-toolkit
- Pixel VFX sprite sheet guide — pivot lock, anticipation/impact/dissipation frames, 12–16 FPS, gutter, nearest filtering: https://pixelartvfx.com/blog/pixel-art-vfx-sprite-sheet-guide-godot-unity/
- Pixel effects guide — glowing ramps dark edge→white core, hue shift, flash/growth/smoke timing: https://pixemith.com/guides/pixel-art-effects-fire-explosion-magic/
- Real-time VFX rules — anticipation→overload→processing, scale of importance, replace don't layer: https://agentarea.ai/skills/sdf-01-gloriousagentskills-packs-domains-gamedev-skills-vfx/
- Unity performance insights — pooling, draw calls <200 mobile, overdraw, fullscreen pass limits: https://github.com/ryanjbrant/xrai/blob/HEAD/KnowledgeBase/_UNITY_PERF_OPTIMIZATION_INSIGHTS.md
- Unity VFX/URP insights — capacity on every system, particle LOD, transparent overdraw rules: https://github.com/ryanjbrant/xrai/blob/HEAD/KnowledgeBase/_UNITY_VFX_URP_XR_INSIGHTS.md
- Budget Android particle benchmarks — screen coverage/overdraw costs more than particle count, Shuriken safer on budget phones: https://vantrexstudios.medium.com/unity-particle-effects-on-budget-android-phones-real-60-fps-benchmarks-3b5df4743542
- Unity mobile optimization — render scale, HDR/MSAA/depth texture, ASTC, overdraw, UI canvas splitting: https://devforgeunity.com/unity-mobile-game-optimization/
- Unity isometric tilemap manual — custom axis sorting (0,1,0), Z-as-Y (0,1,-0.26), dimetric projection: https://docs.unity.cn/2019.2/Documentation/Manual/Tilemap-Isometric-CreateIso.html
- Isometric tilemap cell/pivot/sort guide — cell Y 0.5, PPU = diamond width, pivot/sort fault table: https://gridwright.dev/blog/isometric-tilemap-unity/
- Unity Subway Surfers City case study — chunk-based levels, Addressables streaming, pooling, strict lifetime control: https://unity.com/resources/sybo-subway-surfers-city
- Level streaming pattern — additive chunks, preload/unload hysteresis, seam overlap, memory verification: https://skillsadd.com/nice-wolf-studio/unity-claude-skills/unity-level-design
- Unity performance/streaming overview — additive async scenes, Addressables by load pattern, texture memory budgets, thermal checks: https://game-ace.com/blog/unity-performance-optimization/
