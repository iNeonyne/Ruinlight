# B — WITH SKILLS · greybox A/B notes

Slice: Western Awakening Battlefield, spawn crater → path → sanctuary
(+1 terrace) → combat clearing. Isometric 2:1, grey boxes/primitives
only, PIL render 1600×900, no Unity build/APK/integration.
Skills read first: `eclipsia_game_dev` (+ design-specs level/camera,
isometric-merge), `level_design` (+ greybox brief), `game_making_workflow`.

## Applied from skills
- Metrics first: tile = 1u (48 PPU), Elyra 1.5u scale markers at all
  three beats, foot box 0.5×0.35u, path 2–3u wide (≥2.5× hero
  diameter), melee 2.35u ring drawn in clearing.
- Authored layout, no random scatter: S-curve critical path, one
  landmark (sanctuary shrine, tallest + reserved gold accent),
  gold reserved for route/sanctuary only, path = brightest ground.
- Depth: crater bowl −1, ground 0, sanctuary terrace +1, back cliffs
  +2, background ruin silhouettes (low contrast), sparse low
  foreground occluders at corners, contact shadow under every
  actor/prop, value hierarchy ground < props < Elyra (white).
- Pacing sawtooth: teach (crater) → path → rest (sanctuary breather)
  → combat (clearing, 2 enemy stand-ins, 3 ground telegraphs max).
- Camera inset: 20:9 view frame clamped to level, deadzone box,
  eased lookahead arrow, hard-cut respawn note.

## Checks performed (script asserts, run before render)
- Route walkable (BFS, 4-way, height change only on stairs/crater
  slope): spawn→sanctuary 10 tiles, sanctuary→clearing 11 tiles,
  clearing→spawn return 20 tiles. No soft-lock, return path exists.
- Collision footprints: 16 blocker footprint tiles declared per prop
  (orange foot-box diamonds drawn at bases, not sprite bounds);
  0 blockers on the critical path.
- Sorting: entities painter-sorted by foot-Y (x+y); asserted order
  Elyra-behind-column → column → Elyra-in-front, both markers drawn
  flanking the column as the visual sort test.
- Camera: centre clamp computed from level rect shrunk by half-view
  (7×3.15u): x ∈ [7, 14], y ∈ [3.15, 8.85] — view never leaves level.
- Checks caught 2 real faults before first render: a banner pole
  standing on the critical path, and the crater bowl having no legal
  exit step. Both fixed in layout, re-asserted green.

## Time taken
~3 minutes total including reading the three skills; render script
itself 0.23 s. Two fix iterations from check failures + visual review.

## Weaknesses (honest)
- Static PIL proof only: no real controller walk-test, dash, camera
  follow in motion, or POCO frame check — those need Unity greybox.
- South foreground is still fairly empty/flat; occluders are sparse
  by design but the area would need authored dressing later.
- Shrine reads as twin towers rather than a shrine; greybox-acceptable,
  art pass must fix silhouette.
- Sort-test behind-marker only peeks past the column; proof is in the
  asserted draw order more than the picture.
- Camera is a diagram inset, not a simulated follow over the map.
