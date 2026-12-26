# Modular walls — connected runs (2026-12-26)

Neonyne: walls did not connect. Root cause: the marble and fence
HD segment sprites have opposite native axes — `marble_wall_hd`
runs along ground Y (face slopes down-right), `wood_fence_hd`
along ground X — but the builder used one orientation mapping for
both, so marble runs zigzagged with visible gaps.

System (GreyboxLevelBuilder):
- Straight modules repeat along the authored footprint axis with
  per-family orientation: marble alongY=base / alongX=`_ne`;
  fence alongY=`_ne` / alongX=base.
- Module step = half the rendered module width, so neighbours
  overlap along their own axis; placement is endpoint-anchored
  (first/last centres half a step inside the authored ends) so
  runs cover the full footprint and meet corners.
- Junction modules: where a run end meets a perpendicular
  same-family run, one corner module is placed — HD terrace
  corner scaled to wall height for marble, `fence_post_hd`
  (cropped from the fence centre post, same art family) for
  fences. Deduplicated per cell.
- Near-uniform segment tint (face shading per orientation only);
  strong per-segment value jumps read as disconnected chunks.
- Collision/footprints/sorting unchanged: authored data owns
  blocking; modules sort by their own foot point.

Variation (2026-12-26, Neonyne: "They repeat too much"): 5 segment
variants per family/orientation — base ivy, v2 clean, v3 mossy,
v4 repaired/broken, v5 weathered — derived from the base HD sprite
by `Tools/make_wall_variants.py` (same palette/canvas/pivot, hard
alpha; _ne = mirror). Builder picks weighted (ivy base least
common), deterministic per prop+segment so cell reloads are stable,
never the same variant twice in a row; plus per-segment tint
(0.94-1.00, warm/cool) and height jitter (0.97-1.015, foot pivot
planted). Module step widened 0.50 -> 0.56 of rendered width so
the motif period is longer while neighbours still overlap.

Gate: `Tools/validate_modular_walls.py` (in run_validators --all).
Status: candidate until independent QC/playtest; not final.
