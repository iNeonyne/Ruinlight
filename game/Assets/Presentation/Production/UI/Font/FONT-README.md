# F-09 Font — Liberation Sans (body) + Liberation Serif Bold (display/logo)

Licence: **SIL Open Font License 1.1** — full text in `font/LICENSE.txt`
(copyright: Google Corporation 2010 / Red Hat, Inc. 2012, Reserved Font
Name Liberation; source https://github.com/liberationfonts). Free/OFL per
SPEC F-09. Installed to `Assets/Presentation/Production/UI/Font/`.

Files (`font/`): LiberationSans-Regular / -Italic (stage lines) / -Bold /
-BoldItalic, LiberationSerif-Bold (logo/display treatment via weight +
spacing + gold, no second paid font), LICENSE.txt,
font_atlas_liberation_sans_regular.png + font_atlas_metrics.json (bitmap
atlas export, 72px cells, ASCII printable).

Glyph coverage checked by `make_font_assets.py` (fontTools cmap): 2,327
glyphs per Sans face; ASCII printable + — – … ' " " ' ' · • × ← → ↑ ↓ all
present; speaker/place names (ELYRA NIA MAREN SERAPHINE AEVON Briarford
Aldenmere Dawnbrand Cinder Halo) have no tofu. Missing from the required
probe set: ✓ and ⚠ only — do not use those glyphs in UI strings; use
icon sprites instead.

SDF: TextMeshPro SDF atlas generation is a wiring-time Unity step
(Window > TextMeshPro > Font Asset Creator from these TTFs); the bitmap
atlas above is the interim export. Recorded here so F-09 is not silently
half-closed: licence + faces + coverage + atlas done; TMP SDF at wiring.
Logo/damage-number atlas no longer use DejaVu (QC-UI-AUDIO #4/#6).
