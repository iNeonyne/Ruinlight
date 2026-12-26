# Ruinlight — First Area Production Tickets

**Area:** Western Region — Awakening Battlefield (Chapter 1 first playable slice)
**Companion:** [asset-checklist.md](asset-checklist.md) — scale specs (§2), POCO budgets (§3), folders (§4), QA codes (§7) are defined there and referenced here, not repeated.
**Status:** planning only. No code, no publish. Each ticket still needs its concept/approval gate before production.
**Camera:** isometric dimetric for now for every ticket/beat below.
**Side camera is parked as a future option only** (2026-12-26) — there
is no side-camera ticket, and no ticket includes side segments,
transitions, or profile sprite sets in the first area/demo.

> **Order rule: greybox playable first.** Tickets are listed in dependency
> order. Phases 0–2 produce a playable slice with placeholder art; **no
> Phase 3+ (art-complete) ticket starts until the Phase 2 greybox gate
> (FA-09) passes on the POCO.** Within a phase, tickets with no dependency
> between them may run in parallel.

**Ticket fields:** Depends (must finish first) · Deliverables · Acceptance/QA
(ticket-specific checks + checklist QA codes) · Budget (art-facing POCO caps).
Sizes are authoring px on the 64 px/u grid (chunk = 2 px). Elyra is the
protagonist name everywhere; "Mira" must not appear in any deliverable.

---

## Phase 0 — Playable ground (greybox)

### FA-01 · Spec & palette lock for the slice
- **Depends:** —
- **Deliverables:** One-page confirmation of checklist §2 scale table applied to this area; western battlefield region palette ramps (floor/wall/prop, 3 tones each, mid-dark desaturated combat floor); corruption palette-break swatch (distinct from Elyra red/coral and all element hues); atlas list + folder tree (§4) created empty.
- **Acceptance/QA:** Palette passes QA-READ on paper (hero swatches out-contrast every floor swatch; telegraph swatch highest saturation); corruption swatch distinguishable from core red in greyscale; no hero purple/gold/red as large environment fields (sanctuary accent excepted).
- **Budget:** — (paper gate; prevents rework that would break FA-09)

### FA-02 · Greybox iso tileset
- **Depends:** FA-01
- **Deliverables:** `ph_` tiles 64×32: dry cracked earth base, trampled dirt/path, battlefield→grassland edge (straight/corner), wall/rubble blocker (1 u module, 0.5 u height steps), combat-floor variant, lightest + darkest floor test pair. Flat value + sparse 1–2 chunk detail only.
- **Acceptance/QA:** QA-SCALE (chunk-aligned, no per-tile outline, no shimmer on camera pan), QA-READ (path vs combat floor vs blocker distinguishable in greyscale), QA-SORT (wall base contact shadow; character sorts cleanly in front/behind wall).
- **Budget:** Tiles in `atlas_world_west`; environment draw calls ≤40 in combat view.

### FA-03 · Greybox landmarks & route blockout
- **Depends:** FA-02
- **Deliverables:** Placeholder silhouettes at final scale/footprint: awakening spot (clear patch), route marker, sanctuary (1.2–2.2 u, interact outline + accent + idle cue), Dawnbrand unlock staging marker, boss arena landmark + visible arena boundary. Blockout layout connecting all five beats with readable paths and open combat space (layout itself is a proposal until approved).
- **Acceptance/QA:** Walkable vs blocked readable everywhere (no invisible-wall look); each landmark identifiable at 50% downscale (QA-READ); sanctuary spotted as "usable" at a glance; combat space fits Elyra + enemy + telegraphs without prop clutter.
- **Budget:** Landmarks batched into `atlas_world_west`; no per-landmark draw-call sprawl.

---

## Phase 1 — Playable combat (greybox)

### FA-04 · Elyra rig spike (16-direction placeholder parts)
- **Depends:** FA-01 (can run parallel with FA-02/FA-03)
- **Deliverables:** Block-quality part set on 96×128 canvas, feet pivot centred, ~0.25 u below feet: `cape_back, leg_l/r, skirt_panels, torso, core, arm_upper_l/r, arm_fore_l/r, hand_l/r, head, hair, halo, cape_front, shadow` — **all 16 directions authored, never mirrored**; sockets `core/halo/shard_orbit/hand_l/r/feet/head_top`; poses idle, walk/run, dash, basic attack, hurt, death, interact; 3 crystal shard shape variants as rig objects (never baked in).
- **Acceptance/QA:** QA-DIR (turn-in-place video/strip: constant height/pivot/palette, zero vertical bob, back view reads as Elyra), QA-SCALE, QA-PAL (identity colours present, zero blue/teal on character), QA-READ on lightest/darkest floor; feet visible in run cycle; cape never hides both feet.
- **Budget:** All parts fit one ≤2048 atlas (`atlas_elyra_core`), split by state never by direction; part count must batch within character draw-call share (≤50 total characters/enemies).

### FA-05 · Basic enemy placeholder + telegraph
- **Depends:** FA-01, FA-02 (floor pair for readability)
- **Deliverables:** One standard-class enemy (1.1–1.6 u, 128×128 canvas, 0.30 u footprint; identity/design TBD — silhouette-first placeholder): idle/move, telegraph wind-up (silhouette +≥15%), attack, hurt, death; ground telegraph shape (filled + 1-chunk bright edge + pulse); level-display anchor; contact shadow. 8 directions + mirror only with symmetry proof, else 16.
- **Acceptance/QA:** QA-READ (telegraph readable over busiest greybox floor and at 50% downscale; wind-up reads before hit lands), QA-DIR, QA-SORT (Y-sort vs Elyra both ways); greyscale: enemy ≠ Elyra ≠ telegraph.
- **Budget:** `atlas_enemies_west`; telegraph exempt from effect recycling; enemy + Elyra + VFX within ≤150 draw calls / ≤400 particles at FA-09.

### FA-06 · Dawnbrand Arc placeholder + core combat VFX
- **Depends:** FA-04 (shard sockets), FA-05 (target to hit)
- **Deliverables:** Crystal idle bob/shimmer placeholder, shard trail, Dawnbrand activation flash, greatblade crystal form assembly, sword-arc slash, Radiance impact, enemy hit spark, damage flash (both sides), dodge trail/afterimages (≤6 ghosts). Radiance shape language = rays/dawn arcs.
- **Acceptance/QA:** Greatblade form reads before hitbox active and at final sprite scale; QA-READ in greyscale (Radiance ≠ corruption ≠ telegraph); no full-screen flash >0.1 s; reduce-motion variant defined; QA-SORT (shards/VFX bands correct, never over Elyra's head unless marked foreground).
- **Budget:** Pooled, ≤24 simultaneous effect instances, per-effect particle cap + lifetime recorded; `atlas_vfx_combat`; transparent overdraw kept small (hard sparks over big soft glows).

---

## Phase 2 — Playable slice (greybox gate)

### FA-07 · Boss placeholder — corrupted battlefield remnant
- **Depends:** FA-03 (arena), FA-05 (telegraph language), FA-06 (hit feedback)
- **Deliverables:** ≈4 u silhouette (256×320 canvas, 0.80–1.10 u footprint), 16 directions authored: idle, telegraph/wind-up, main attack, recovery/stagger, hurt, defeat; boss ground telegraph + impact placeholder; corruption pulse placeholder (outside-influence read, not an element, not Elyra red). Design is placeholder until concept approval (FA-19).
- **Acceptance/QA:** QA-SORT worst case (boss never occludes telegraphs/Elyra), QA-READ (boss vs enemy vs Elyra distinct at a glance), telegraph timing readable before damage; arena landmark + boss read as one encounter.
- **Budget:** `atlas_boss_remnant` resident only for boss encounter; boss VFX inside global particle/effect caps.

### FA-08 · Sanctuary loop placeholders + minimal HUD
- **Depends:** FA-03, FA-04
- **Deliverables:** Sanctuary activation/safe-area placeholder effect, heal/repair cue, death→sanctuary return presentation placeholder; HUD greybox: health / repair energy / ultimate gauge as three distinct shapes, skill button + Dawnbrand icon placeholder (32×32-chunk master), sanctuary prompt, boss health bar. 9-slice frame placeholder.
- **Acceptance/QA:** Sanctuary state (safe/active) readable without colour alone; HUD never covers Elyra/telegraphs in combat framing; touch targets ≥56 dp (72 dp primary), safe areas respected; text contrast ≥4.5:1.
- **Budget:** UI ≤20 draw calls; `atlas_ui_core`; menus/sanctuary may cap render at 60 FPS.

### FA-09 · GREYBOX GATE — playable slice + POCO soak ⛔ blocks Phase 3+
- **Depends:** FA-02…FA-08
- **Deliverables:** Playable end-to-end slice (awakening → combat → route marker → sanctuary → Dawnbrand unlock → boss placeholder → death returns to sanctuary); logged POCO X6 Pro 5G numbers; placeholder swap test result (one final-quality asset on a greybox slot, no pivot/scale/sorting change); go/no-go report.
- **Acceptance/QA:** All checklist §5.4 items pass; **15–20 min thermal soak in representative combat: 120 FPS render target (frame ≤8.33 ms, aim 6–7 ms cold), 60 Hz tick ≤2.5 ms typical / ≤3.5 ms p95, draw calls ≤150, particles ≤400, resident textures ≤96 MB**; readability at 2400×1080 + 50% downscale on lightest/darkest floors. Failure = report and fix greybox, **not** proceed to dressing.
- **Budget:** This ticket *is* the budget proof. Numbers logged from device, never estimated.

---

## Phase 3 — Art-complete combat

### FA-10 · Elyra final part set ×16
- **Depends:** FA-09; concept picture approved before production
- **Deliverables:** Final parts (same list/canvas/pivot as FA-04) with full state set: idle, walk/run, dash, basic attack, hurt light/heavy, skill cast + recovery, damaged/low-health overlay (cracked panels, dimmed core, missing shard), critical-health pose + core/eye pulse, death/defeat, sanctuary rest, interact/memory-absorb; crystal idle shimmer + attack forms. Identity lock per checklist §2.2; filigree simplified to 1-chunk shapes.
- **Acceptance/QA:** QA-DIR, QA-PAL (≤32 colours, **automated zero blue/teal-dominant pixels**, red ≤3%, gold trim-only), QA-READ (incl. back/side views, greyscale, 50% downscale), QA-SWAP onto FA-04 slots; same-hand test next to approved reference at phone size.
- **Budget:** One ≤2048 atlas; ASTC 6×6, point filtering, no mips; QA-PERF soak spot-check with final VFX.

### FA-11 · Basic enemy final
- **Depends:** FA-09; enemy identity/concept approved (decision gate — do not invent canon)
- **Deliverables:** Final sprite set replacing FA-05 slot-for-slot: full states + telegraph poses, level anchor, rare-variant palette/part swap (perceptible, **no marker**, no second directional set).
- **Acceptance/QA:** QA-READ/DIR/SORT as FA-05 at final quality; silhouette distinct from Elyra/boss/remains in a pack; QA-SWAP; variant reads as same family, different threat.
- **Budget:** `atlas_enemies_west` shared with future west enemies; variant adds no atlas page.

### FA-12 · Combat + crystal + Radiance VFX final
- **Depends:** FA-10 (sockets/forms), FA-11
- **Deliverables:** Final versions of FA-06 set + weakness vs resisted hit feedback (shape/weight, not colour alone), combo/finisher flash if in slice scope, dash rim-flash, hit-stop flash. Per-effect cap/lifetime sheet.
- **Acceptance/QA:** QA-READ greyscale element separation; photosensitivity + reduce-motion pass; telegraphs never culled under cap pressure (stress test at 24 effects / 400 particles).
- **Budget:** Global caps unchanged (≤400 particles, ≤24 instances, ≤6 afterimages); QA-PERF soak re-run.

---

## Phase 4 — Art-complete place (dressing, cullable in layers)

### FA-13 · Battlefield terrain final
- **Depends:** FA-09 (FA-01 palette)
- **Deliverables:** Checklist §6.1 set: cracked earth ×3, dirt/mud ×2, dead-grass overlay ×3, stones/gravel/rubble ×4, puddle/damp ×2, ridge/crater ×2, edge set + reclaiming patches ×3, broken road ×3. Quiet combat floors; detail density low in combat space.
- **Acceptance/QA:** QA-SCALE (no tile grid read), QA-READ (Elyra/enemy/telegraph still win on every variant; puddles never read as telegraphs), QA-SWAP; tiling repetition not obvious across the arena.
- **Budget:** `atlas_world_west` ASTC 8×8, mips on; environment ≤40 draw calls; dressing in cullable layers for thermal ladder step 4.

### FA-14 · War remains + soldier remains
- **Depends:** FA-13 (placement on final ground)
- **Deliverables:** Checklist §6.2 + §6.3 sets (weapons/shields/banners/wagon/armour/helmets/buried weapons/markers; remains ×3 poses + armour-covered ×2 + buried ×2 + clusters ×4 + distant silhouettes ×3, palette variants ×2). Non-graphic, tone-consistent; placement leaves paths/combat space clear — not uniformly cluttered.
- **Acceptance/QA:** Environmental storytelling without explaining history; QA-READ (remains never mistaken for live enemies/interactables — shadow-tone edges, no accent, no outline unless interactive); flip/rotation safety; banner sway (max 1 animated variant) inside particle/animation budget.
- **Budget:** Batched static props; distant clusters as backdrop layer, first dressing layer culled under thermal pressure.

### FA-15 · Nature reclaiming
- **Depends:** FA-13
- **Deliverables:** Checklist §6.4: grass tufts ×4, shrubs ×3, roots ×2, vines ×2, moss ×3, small/dead trees ×2, flowers ×2 sparing.
- **Acceptance/QA:** QA-SORT (foreground trees/props fade or cut away — occlusion is a fail), accent budget (flowers/life signs never out-contrast Elyra), nature reads as reclaiming, not as a lush meadow (battlefield stays dominant).
- **Budget:** Same atlas/batching as FA-13/14; ambient leaf/dust particles belong to FA-17 caps, not per-prop emitters.

---

## Phase 5 — Art-complete mood (backdrop + corruption)

### FA-16 · Distant ruined kingdom + background layers
- **Depends:** FA-09 (can parallel Phase 4)
- **Deliverables:** Checklist §6.5: castle towers ×2, ruined walls ×2, rooftops ×2, marble columns ×3, gate/arch ×1, overgrown stonework ×3, village silhouettes ×2; layered backdrop (sky/atmosphere → castle silhouette → battlefield silhouettes → midground walls/banners → foreground occluders). Classical marble/castle/plaza language, nature-reclaimed. **Backdrop only — capital not built.**
- **Acceptance/QA:** Destination read ("that is where we're going") without competing with gameplay layer (value/saturation below combat layer); QA-SORT foreground occluders fade; parallax/layering correct for fixed iso camera; no placeholder silhouettes remain in final slice (QA-FINAL).
- **Budget:** Backdrop pieces ≤512×256, ASTC 8×8; backdrop + foreground layers separately cullable (thermal ladder).

### FA-17 · Corruption environment + ambient VFX
- **Depends:** FA-13, FA-16 (placement), FA-01 (palette break)
- **Deliverables:** Checklist §6.6 + ambient: darkened patches ×3, distorted remains ×2, corrupted object ×1–2, subtle environmental particles, dust/leaves/debris overlay. Boss-strength corruption reserved to FA-19.
- **Acceptance/QA:** Corruption ≠ element, ≠ Elyra red/coral, ≠ telegraph — greyscale + colour separation test; palette break but chunk/outline/tone rules intact; ambient layer is first cull under thermal ladder and slice still reads without it.
- **Budget:** Ambient particles inside global ≤400 cap with lowest priority; no always-on full-screen distortion pass.

### FA-18 · Landmarks final (awakening / route / unlock / arena)
- **Depends:** FA-13…FA-15; Dawnbrand unlock presentation decision (gate)
- **Deliverables:** Final dressing for awakening spot, route marker, Dawnbrand unlock focal point, boss arena landmark — slot-for-slot over FA-03 placeholders.
- **Acceptance/QA:** QA-SWAP; each landmark still identifiable at 50% downscale; unlock staging reads as a story beat without UI text doing all the work; arena boundary still honest (visible = blocked).
- **Budget:** Batched with world atlas; unlock VFX inside FA-12 caps.

---

## Phase 6 — Story cast, boss final, polish

### FA-19 · Boss final — corrupted battlefield remnant
- **Depends:** FA-09, FA-12, FA-17; **boss concept + attack set approved first** (decision gate)
- **Deliverables:** Final ×16 part set over FA-07 slots: idle/telegraph/main attack/recovery-stagger/hurt/defeat + phase/part swaps if designed; boss corruption VFX (stronger than ambient), warning + impact final.
- **Acceptance/QA:** QA-DIR, QA-READ, QA-SORT worst-case occlusion, telegraph fairness (readable before damage at 120 FPS presentation), corruption separation tests as FA-17; QA-SWAP.
- **Budget:** `atlas_boss_remnant` ≤2048 page, resident only in encounter; QA-PERF soak with boss + full VFX.

### FA-20 · Nia + Maren sprites (+ portraits if used)
- **Depends:** FA-09; character concepts approved; dialogue-portrait decision (gate)
- **Deliverables:** Nia ×16 + idle/move; Maren ×16 + idle/move (96×128 canvas, scale class per approved concept — child class for Nia only if concept says so); portraits neutral + 2–3 expressions each **only if** dialogue presentation uses portraits (HD pixel, same ramps, never painterly).
- **Acceptance/QA:** QA-DIR (story-critical: authored, not mirrored), QA-READ next to Elyra (same hand/grid/light; Elyra still reads special via halo/shards/palette, not size), QA-PAL; opening-scene staging readable at phone size.
- **Budget:** Portraits in `atlas_portraits`, loaded outside combat, unloaded on exit; NPC parts share character draw-call budget.

### FA-21 · Sanctuary final + UI final
- **Depends:** FA-18, FA-20 (scene context); sanctuary appearance decision (gate)
- **Deliverables:** Sanctuary final art + activation/heal/cleanse/safe-area VFX; clean/corrupted/cleansing state family (one icon + VFX + prop language); HUD/UI final over FA-08 (9-slice frames, chunk-segmented bars, Dawnbrand icon final, boss bar, prompts); left-handed mirror + text-size settings respected.
- **Acceptance/QA:** Sanctuary state readable without colour alone; QA-READ/QA-FINAL (no smooth vector UI, no default engine theme); touch targets/safe areas/contrast as FA-08; heal/repair/save/skill functions each have a readable cue.
- **Budget:** UI ≤20 draw calls, `atlas_ui_core`; sanctuary VFX pooled inside global caps.

### FA-22 · Art-complete gate — final slice QA
- **Depends:** FA-10…FA-21
- **Deliverables:** Final-slice verification report: screenshots/video at 2400×1080 vs approved concepts, full QA code sweep, POCO soak numbers with final art, placeholder retirement list (every `ph_*` gone or explicitly out of slice), known-issues list.
- **Acceptance/QA:** **QA-FINAL** (zero placeholders/mixed styles in the slice), QA-PERF (120 FPS render + 60 Hz sim sustained after 15–20 min soak, all §3 budgets), QA-READ final pass incl. greyscale + 50% downscale; Neonyne visual verdict on device before placeholders are retired for good.
- **Budget:** Gate failure reverts the offending batch to greybox density/art — budget is not renegotiated inside this ticket.

---

## Dependency graph (summary)

```text
FA-01 ─┬─ FA-02 ─ FA-03 ─┬────────────── FA-07 ─┐
       │                 └─ FA-08 ──────────────┤
       ├─ FA-04 ─ FA-06 ────────────────────────┤
       └─ FA-05 ──────── FA-07                  ├─ FA-09 GREYBOX GATE
                                                ┘        │
        ┌────────────────────────────────────────────────┘
        ├─ FA-10 ─ FA-12 ─┬─ FA-19 ─┐
        ├─ FA-11 ─────────┘         │
        ├─ FA-13 ─┬─ FA-14 ─┐       ├─ FA-22 FINAL GATE
        │         ├─ FA-15 ─┼─ FA-18┤
        │         └─ FA-17 ─┘       │
        ├─ FA-16 ─── FA-17          │
        ├─ FA-20 ─── FA-21 ─────────┘
        └─ (FA-18 + FA-20) ─ FA-21
```

**Parallel tracks after FA-01:** ground (FA-02→03), Elyra (FA-04), enemy
(FA-05) run concurrently; FA-06 joins Elyra+enemy; FA-07/08 join everything
into FA-09. After the gate: combat art (FA-10→12), place (FA-13→15),
backdrop (FA-16), and cast (FA-20) are independent tracks.

## Decision gates (block only their own ticket, never the greybox)

| Decision | Blocks | Greybox proceeds with |
|---|---|---|
| Basic enemy identity/design | FA-11 | Silhouette placeholder (FA-05) |
| Boss concept + attack set | FA-19 | Placeholder remnant (FA-07) |
| Dawnbrand unlock presentation | FA-18 (unlock focal point) | Staging marker (FA-03) |
| Sanctuary final appearance | FA-21 | Placeholder landmark (FA-03/08) |
| Dialogue portraits yes/no | FA-20 portraits | Overworld sprites only |
| Map layout/dimensions final | FA-13…15 placement | Blockout layout (FA-03) |
| Weather/time-of-day/final palette | FA-16/17 polish | FA-01 region ramps |
