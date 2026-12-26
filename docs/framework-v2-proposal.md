# Eclipsia Framework V2 — Start From 0 Proposal

**Status: PROPOSAL ONLY.** Show Neonyne before replacing/deleting old code. Building stopped until explicit resume. Assets deleted 2026-12-26 (recoverable trash 30 days); fresh art only if approved.

## Keep (not restarted)
- Story/canon 12 chapters §25, dark fantasy, no dialogue for now, no voice acting.
- Elyra identity/locked reference, Nia/Maren/gods/regions/Exodus.
- Isometric dimetric pixel, 48 PPU, hero 48×72 in 96×128, foot pivot, never mirror Elyra.
- Unity+C# Built-in RP, 120 FPS render + 60 Hz sim, POCO X6 Pro 5G reference.
- 3 skills + ultimate fixed elements, dash, soft aim, sanctuaries, no gear/parry/stamina/lock-on.
- All 4 custom skills + apps pipeline.

## New Unity project (if approved)
`Eclipsia/` fresh, pinned Unity 6000.3.x, packages: Input System, Cinemachine, Addressables, 2D Tilemap/Extras, Ink; DOTween presentation-only gitignored. No URP/DOTS/DI/NavMesh/FMOD.
Assemblies: Core (pure rules) / Data (stable IDs) / Gameplay (sim/streaming/save) / Presentation (sprites/VFX/camera/UI/audio) / Editor (validators/build). Story data separate.
Scenes: Boot → Persistent (Elyra/camera/HUD/pools) + Addressables additive cells. Author continuous greybox, cut cells after; predictive residency, hysteresis, epoch cancel, delta persistence by stable ID, no in-region loading screens/invisible walls.
Camera: Cinemachine deadzone+lookahead+view clamp per region, texel snap, shake last, hard-cut respawn.
Collision: foot-box only, foot-Y sorting, height bands stairs-only, swept dash, grid pathfinding no corner-cut.
Perf: 8.33ms frame, ~5.4ms sustained, tick ≤2.5ms, ≤100 draw calls combat, atlases by co-use, zero hot alloc, thermal ladder never cuts sim/input/telegraphs. Throwaway APK proof first milestone.

## Combat numbers (proposal, tune by playtest)
Elyra L1 HP1000 AP100, growth HP×1.05/AP×1.045 per level, cap50. Basic chain 0.42+0.48+0.72 AP/1.16s. Dawnbrand Radiance 5s 1.60AP, Cinder Halo Ember 9s 1.10AP+12% shield, Umbral Lance Void 13s 2.60AP, Eclipse Requiem 12s +35% dmg, cost 8% HP never below1. Dash 3.6u/0.32s i-frames .04-.26 CD.55. Repair 30 energy=18% HP. Weak ×1.35 resist ×0.70.
TTK: fodder1.5-2.5s standard4-6 bruiser9-14 elite18-30 boss90-150. Max6 enemies/3 telegraphs/2 melee tokens. Telegraph windups light.45 standard.60 heavy.85 signature1.05. Encounter threat 6 early/9 mid/12 late.

## Art/apps pipeline (fresh assets)
Greybox → style lock → pilot → batch. LibreSprite sprites, Sculta-first props (Blender fallback recorded), Tiled maps (LDtk cut), Inkscape icons, LMMS music, Audacity SFX/clean, ffmpeg capture, PIL validator/packer only.
Style: 1px plum outline, locked front-left warm light, value ground<props<cast, palette audit, white/light/dark/battlefield + greyscale + POCO gates. Cast side-by-side one family before production. VFX registry, element shape+motion identity, corruption≠Void≠Elyra red. UI landscape thumbs, accessibility first boot. Cutscene in-engine, Timeline only ticket+go.

## Roadmap gates
R0 audit/licence/packaging proof → Greybox proof (metrics, level gym, camera/collision/sorting walk-test, uncoached playtest) → Gate1A Ch1 slice POCO verdict → R2 thin streaming slice residency trace → C1-C12 chapter gates (boss/ability per roadmap) → QA/release explicit go each APK/publish.
Cut/park: scatter design, art before greybox, placeholder in gate builds, side camera, Godot, multiplayer/liveops, procedural dungeons early, updater/cloud before channel.

## Decisions needed
1. Approve fresh project vs salvage old code after R0 audit?
2. Delete old Unity project after approval or archive?
3. Combat numbers as starting tune?
4. Elyra candidate refine vs locked exact redraw?
