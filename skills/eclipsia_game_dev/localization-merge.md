# Localization merge (2026-12-26)

Own wording, gaps only. Source: flxnsee/gamedev-toolkit
`game-localization` (MIT, HEAD 954a30b). Already held
elsewhere (do not duplicate): strings externalised, stable
semantic IDs/keys not literals, translator comments/length
budget, pseudoloc, RTL/per-script fonts, +30–40% expansion
(`ui-systems-specs.md`, top-shortlist-merge.md).

## Checker gate (the gap)
- Nobody reads every string in every language: run an
  automated checker over translation files **without opening
  the engine**, in CI/pre-release, strict mode = missing or
  fuzzy/unreviewed entries fail the gate.
- Checks that matter for Eclipsia: placeholders identical to
  source (`{0}`, `{name}`, Smart String args), rich-text tags
  balanced/intact, duplicate/empty keys, unquoted commas
  shifting CSV columns, non-UTF-8 (Excel-saved) files,
  translations far wider than source (UI overflow risk),
  plural-form headers correct per language, keys used in
  code/dialogue with no table entry, table entries no longer
  used anywhere.
- Unity route: Localization package String Tables round-trip
  via CSV (Key/Id column + one column per locale, comments
  columns preserved); checker runs on the exported CSVs so
  the gate works headless. Ink dialogue lines carry stable
  IDs that must exist in the table — same check.
- Fix the translation, not the source string, unless the
  source itself is wrong; a source change re-flags every
  locale entry for that key as needing review.
- Never build sentences by concatenating fragments in code:
  one whole message per key with placeholders, so word order
  and plurals stay the translator's to arrange.

## Reject
Godot/Unreal formats and `tr()` paths, the loc_check.py
script wholesale (write our own checker to this spec when
localization starts; executes-scripts capability), VO
localization (no voice acting), install/router.
