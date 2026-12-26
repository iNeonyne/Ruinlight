# HD 10 — rubric amendment + fix list + re-QC (2026-12-26)

Neonyne approved: amend rubric for HD tier, fix list. Three parallel
tickets (docs / images / wiring), integrator re-QC.

## Rubric amendment
QC-RUBRIC.md §2.1 HD exception (PPU128 props: gradients/many colours
allowed, no colour cap; replaced by semi-alpha=0, point/no-compression,
declared height, density 110–240 px/unit), §3.1 quantified palette
limits (calibrated signal definitions: bright red hue345–12 sat>55
val>40 ≤2%; vivid purple hue255–330 sat≥45 val>25 ≤0.1% non-corruption;
vivid navy hue210–255 sat≥45 val≤55 ≤10% banners/signage only; white
crystals only), §9.3, §12 decision record. SPEC/doc04/skill aligned.

## Image fixes (script fix_hd10.py, originals backed up)
Shrine purple curtains→navy/black + idle/resonance/secured variants;
stall navy awning→sage/cream, red cross→gold; wagon navy tarp→grey-brown;
bush berries→cream flowers, downscaled 370×384→264×274 (density);
house/well red roofs→muted terracotta-brown; dead-tree tatters→grey-brown,
10 stray islands removed; ancient tree padded 430×512→446×516 (≥8px margin).

## Wiring fixes
Stalls proper blocking tall props 2.2×1.2 (was non-blocking rubble);
secret crystal 0.7u small key (landmark stays 2.4u); footprints shrunk to
visual base (house 3.0×1.7, wagon 2.4×1.3, well 1.6×1.2, bush 0.9×0.6);
bush height 1.15u, signpost 1.9u; shrine state variants wired + flicker.

## Re-QC measurements (integrator, calibrated §3.1)
All 10: semi-alpha=0, density 124–231 px/unit (in 110–240 band),
bright-red ≤0.76%, vivid-purple ≤0.03%, vivid-navy ≤9.76% (well, stone
shadow), white crystals. Self-tests 20/20 ALL GREEN; west-map validator
ALL PASS; Unity capture exit 0, hdprops-after-ingame.png (2400×1080).

## Verdict
**10/10 PASS as HD final-candidates under amended rubric.**
Still NOT strictly final: Neonyne verdict on fixed set, device
FPS/thermal/touch, Elyra PPU48-vs-HD density gap, flat tiles/banners
around them. Strictly-final count remains 0 until those gates pass.
None added to Final Assets yet.
