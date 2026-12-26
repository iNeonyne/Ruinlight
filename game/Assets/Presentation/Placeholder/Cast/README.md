# Nia + Maren Holt PLACEHOLDER cast (Eclipsia Ch.1)

Greybox/testing only - NOT production, do not add to Final Assets.
Consistent cast style with Elyra A porcelain-mourner placeholder: same proportions
(head top ~32, feet 110), 1px dark-plum outline, light above/front-left.
48x72 character in 96x128 cell, 48 PPU, foot pivot (48,112) = (0.5,0.125).
Each: 8 dirs (S,SE,E,NE,N,NW,W,SW), idle x2, walk x4 = 48 frames.
Sheet rows=dirs, cols=idle0,idle1,walk0-3 (576x1024).

- Nia: young warm girl, brown hair + side braid, cream/rust dress + apron, mustard scarf.
- Maren Holt: man, dark hair/beard, sage healer coat, satchel + herb staff.
  NO corrupted arm in Ch.1 - both arms normal, matching sleeves/hands.

Regenerate: `python3 make_cast_placeholder.py.txt` (PIL).
Resources copies: Assets/Resources/Placeholder/nia_placeholder_sheet.png,
maren_placeholder_sheet.png. Show sheet: your_files/placeholder-art/cast-sheet.png
(PLACEHOLDER, white|dark, Elyra reference row for scale). No code integration.
