# Chapter 1 NO-PLACEHOLDERS pass — 2026-12-26

Neonyne: stop placeholders, final only. **Update 2026-12-26: verdict gate removed, strictly-final = 10** (HD-10 props, QC-RUBRIC §13); everything below remains HD **candidate** pending independent QC/playtest/device-where-applicable. This pass removes every placeholder/rejected
asset reachable in Ch1 runtime code + Resources and wires HD
detailed-pixel candidates with **no placeholder fallback** (missing
candidate = loud magenta + LogError).

## Inventory found reachable (before) → replacement

| Was reachable | Now |
|---|---|
| Nia/Maren placeholder sheets, static S-idle | `nia_hd`/`maren_hd` (+breath idle frame, CastIdleView) |
| Alba/Vey/Tomas = tinted generic villager placeholder | distinct `alba_hd`/`vey_hd`/`tomas_hd` |
| Live enemies = coloured UnitSprite quads (sheet unused) | `enemy_frontline/rusher/swarm/shield_hd`, idle/attack-lean frames, flip to facing, hit-flash tint |
| Boss = static placeholder frame 0, stayed after death | `boss_remnant_hd` idle/attack frames, hidden on death |
| PPU48 rejected env: grave, Millow/Veywatch houses, marble wall, wood fence, corruption crystal | `grave_hd`, `millow_house_hd`, `veywatch_house_hd`, `marble_wall_hd(_ne)`, `wood_fence_hd(_ne)`, `corruption_crystal_hd` in HD table |
| PPU48 rejected tiles: crater, graves ground | `tile_hd_crater`, `tile_hd_graves` (HD tiles now cover all 10 tile keys) |
| Crystal form = diamond quads | white-crystal `form_dual_blades/sword/scythe_hd` + element edge glow |
| DepthLayers = flat silhouette/mist quads | `depth_skyline_hd` + `depth_foreground_hd` sprites (mist band quad retained) |
| Terrace/cliff/stair = flat grey diamonds | `cliff_strata_hd` textured cliff/riser/tread/terrace-top |
| Elyra production sheet loaded from Resources/Placeholder | moved to `Resources/Production/elyra_production_sheet.png` |
| Debug OnGUI line always visible | hidden, F1 toggles |
| PlaceholderArt loader + Resources/Placeholder sheets | deleted from runtime (recoverable copy outside project); grey-volume fallback deleted |

Gate: `python3 Tools/validate_no_placeholders.py` — PASS (all 22 prop
keys + 10 tile keys HD/character covered, files present, hard alpha).
Self-tests 20/20, validators 80/80 at time of writing.

## Honest remaining list (not placeholder, not final)

- **Candidate, verdict/device pending:** all HD props/tiles/cast/
  enemies/boss/forms above; UI (113) and audio candidates; VFX sheets
  (re-QC pending, semi-alpha filtering undecided).
- **Single south-facing pose set** for cast/enemies/boss (idle breath +
  attack lean only) — no 8-direction sheets, no walk cycles for cast.
- **Elyra** PPU48 density vs HD PPU128 gap still open (~192px re-author
  proposed, not approved); no attack/dash/hit/death body frames.
- **Procedural effects retained:** contact/cast shadow diamonds,
  telegraph fallback diamond only if VFX sheet missing (magenta loud),
  mist band quad, pool hazard diamond under HD pool decal.
- **OnGUI** HUD/dialogue rendering (candidate UI textures, code layout).
- **Baked Addressable West cells regenerated** after this pass
  (BatchGenerateProofSubsetAndBuild OK; no 'placeholder' nodes in
  baked cell scenes).
- Unreachable PPU48 env files retained as replaced set (grass tuft,
  stairs/terrace props, broken column, torn banner): map never returns
  those keys; variants remain disabled until HD versions pass QC.
