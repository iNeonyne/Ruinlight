# Elyra pixel/rig specification detail

> Moved verbatim from `eclipsia_game_dev/SKILL.md` in the 2026-12-26 skills refactor (selective loading). Content preserved; this file is the canonical detail, SKILL.md keeps the stub.

- Identity sheet per major character before any batch (five anchors, do-not-change vs allowed-variation; cardinal turnaround approved before diagonals).
- Pixel specs (decided 2026-12-26; change only by re-approving the
  turnaround): fixed isometric dimetric angle, 2:1 ground-diamond
  logic; hero body **48×72 px in 96×128 px cell** (128×160 wide
  skill/ult poses), NPCs 44–56×68–80, small enemies 32–48 tall, bosses
  scale by silhouette; **new production standard: 256 PPU for all world-space sprites** (characters, terrain, architecture, props, vegetation, enemies, VFX); UI uses independent screen-space scaling. The former 48 PPU character/tile/VFX set and 128 PPU HD prop/tile set are legacy migration inputs, not new production tiers. Preserve approved world-space dimensions, foot-centre pivot and silhouette; calculate replacement source dimensions from declared world size × 256, then resolve integer-cell rounding explicitly in the asset spec. Never blindly upscale.
  pivot = foot centre, stored in metadata, never eyeballed; author/
  export 1× PNG, integer scale only, nearest-neighbour, no bilinear,
  no arbitrary bitmap rotation, no JPEG; one locked light
  (above/front-left) that must not flip on mirror; selective 1 px
  dark-plum outline (HD props: deliberate dark edge/value separation),
  no pillow shading/blur/AA fringe inside sprites; 3–4-value
  hue-shifted ramps per material at PPU 48, **HD exception (Neonyne
  approved 2026-12-26): HD PPU-128 props may use painterly
  detailed-pixel gradients/many colours, no colour-count cap, if
  binary alpha (0 semi), point/no-compression import, declared world
  height, effective density 110–240 px/unit (`~/workspace/ruinlight-design/chapter1-assets/QC-RUBRIC.md` §2.1);
  palette semantics stay hard (§3.1)**; backgrounds
  narrower in value/saturation than characters; no new colour for one
  pose/skill/enemy without palette approval; colour never carries
  critical info alone (pair shape/icon/motion/label), gameplay-critical
  shapes ≥3:1 local value contrast; elements keep strong contrast and
  must not blend together.
- 16-direction rig: facing quantized 16 directions @22.5° with
  hysteresis, fixed order `E,ESE,SE,SSE,S,SSW,SW,WSW,W,WNW,NW,NNW,N,NNE,NE,ENE`;
  art facing separate from continuous movement/aim. Elyra/major bosses
  draw all 16 (twin-tails (superseded A3/porcelain design, not v3), face cracks, core, dress, shard orbit make
  mirroring risky — never mirror Elyra); mirror 9→16 only after an
  asymmetry audit; minor enemies/NPCs may use 8, data format still
  supports 16. Parts are directional sprites swapped by facing with
  integer-pixel offsets (no mesh deformation stretching pixels);
  shards/cloth/core pulse procedural, pixel-snapped, follow-through lag
  1–2 frames settling 3→2→1→0 px; expressions are face-module swaps only.
  Parts: cloth back, leg/boot far+near, torso, skirt panels, belt,
  arm/glove far+near, head, hair back/front, face, hanging crystal, core
  glow overlay, shards[], per-skill weapon form, damage overlay; shadow
  separate. Sockets: foot_center, core, hand_near/far, shard_orbit_center,
  head_top, face_center, hit_center. Frame budgets/direction: idle 4–6,
  walk 6 (100–140 ms/f), run 6–8, dash 3–5, basic melee 4–6/hit, skill
  6–10, ult transform 10–16, hit react 2–4, death 6–10, interact 4–8;
  held pose ≥80 ms; player anticipation tiny, enemy long/clear. Naming
  `char_elyra_walk_se_03_cape_back.png` + metadata JSON (cell, PPU, pivot,
  palette/direction/mirror/parts/layer order/sockets/timings/identity
  version). Readability gates: actual POCO size + HUD, 50%/25% shrink,
  silhouette, grayscale, busy background, 0.7 s glance, colour-vision sim,
  low/bright light, 16-direction turn, thermal/FPS with full VFX.
- Props/environment have painted volume directly in 2D pixel art: top/front/side planes, thickness, bevels, folds, stepped shading, overlap, and separate contact shadows. No 3D models, renders, bakes, or 3D-to-sprite workflows. Blender may be used only as optional spatial reference; Sculta is not part of production art. See `../../docs/PIXEL_ART_PRODUCTION_BIBLE.md`.

