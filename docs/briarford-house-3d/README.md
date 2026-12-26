# Briarford House — 3D version (Sculta)

3D version of `../ch1-final-10-v2/02_briarford_house.png`, keeping the same art style:
cream timber-frame walls, steep terracotta shingle roof with dormer, stone chimney,
arched wooden door with iron bands, warm glowing windows, flower boxes, ivy,
stone foundation and steps, firewood logs and lantern.

- `briarford_house.glb` — model with materials (20 named parts), Y-up for viewers/Unity/Blender
- `briarford_house.obj` — same model, OBJ
- `briarford_house.sculta` — editable Sculta source (rebuild: `sculta eval --strict --scene --out briarford_house.glb --render preview_iso.png --view iso --size 1024 briarford_house.sculta`)
- `preview_iso.png` / `preview_quad.png` — Sculta renders (iso + front/right/top/iso)
- `preview_pixel.png` — pixel-art version of the iso render (same geometry/camera, HD pixel textures: shingles, plaster, wood grain, stone, ivy)

Notes: flat stylised materials matching the sprite palette (no pixel texture —
that texture detail lives in the 2D sprite). All 20 parts watertight (WT=ok, NM=0).
Candidate only, not integrated into the game (game is 2D sprites; 3D is for
reference/rendering props into sprites if wanted).
