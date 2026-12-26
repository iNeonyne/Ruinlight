# Final gap merge D — story/workflow/QA/release/marketing/localization (2026-12-26)

Own wording, real gaps only. Audit verdict: story/writing
(`eclipsia_game_dev/lore-writing.md`, ~6.1k words: consequence
chains, voice cards, quest/env/codex, dark-fantasy, pacing/
foreshadowing, belief, monoculture, entity, naming, continuity,
edit discipline), level/open-world (`level_design/SKILL.md`:
greybox gates, guidance, pacing, 2.5D sorting, chunk streaming,
POI/persistence, secrets, playtest evidence), workflow
(planning/roadmap, optimize, ops-legal, templates), QA/release/
marketing (release-qa: privacy/age/ASO/press/beta/triage/UI-test/
screenshot/memory; publishing-store; batch1-community: trailer/
Discord/devlog; blind-playtest) are already deep — **no new
material merged for those**. The three gaps below were missing
or one-line mentions only.

Sources/licences (for parent to fold into THIRD_PARTY.md; not
edited here): SkillMD `bindaksu/gamedev-localization-specialist`
— MIT per its SkillMD page (checked 2026-12-26), selective
adaptation. SkillMD `fcsouza/game-localization`,
`gabrielmoreira/exploratory-test-charter` and post-launch web
guides — licence unverified: generic ideas only, own wording,
no text/code copied. Rejected: TMS/vendor/VO pipelines,
LiveOps/event cadence, China-licensing detail, paid tools,
install/router machinery, Steam/wishlist/refund machinery
(unchosen channel), script execution.

## 1. Localization process (beyond the checker gate)

Already held, not repeated: externalised strings, stable
semantic keys, translator comments/length budget, pseudoloc,
RTL/per-script fonts, +30–40% expansion, automated checker
(`eclipsia_game_dev/localization-merge.md`, ui-systems-specs).

- **Glossary + style guide before any translation:** locked
  renderings per language for canon terms (Elyra, sanctuary,
  crystal shards, god/region names, skill names), a
  do-not-translate list, formality/register and punctuation
  rules per language, and how invented terms are handled.
  A term translated two ways is a bug class the checker
  flags; glossary changes re-flag every string using the term.
- **Context package, not a spreadsheet:** each string ships
  with where it appears (screenshot or screen name), speaker
  and listener for dialogue (pronoun/politeness choices depend
  on it), tone, placeholder meanings, and length budget.
  Dialogue context comes from the voice card + beat, so
  translation never has to guess who is speaking to whom.
- **String freeze + delta cycle:** per release/chapter, a
  freeze date after which source text changes only via a
  named exception; exports contain new/changed strings only,
  with old source shown; a meaning change gets a **new key**
  (typo fix keeps the key) so stale translations cannot
  silently match. Late text that misses the freeze waits for
  the next cycle or ships source-language with the gap logged
  — never machine-translated unchecked to fill the hole.
- **Short strings grow most:** budget expansion by source
  length, not a flat +30–40% — 1–10-char labels can double;
  buttons/HUD labels are the truncation risk, long dialogue
  the least. CJK is shorter in characters but needs height/
  point size, not width.
- **Grammar lives in the message:** plurals/gender/select
  branches inside the localized message (Unity Localization
  Smart Strings), never `if count == 1` in code; test plural
  strings at 0/1/2/3/5/11/21/100 per shipped locale. Where an
  inserted name cannot agree grammatically, use a
  topic-comment shape ("Picked up: {item}") instead of a
  sentence that forces agreement. Numbers/dates/durations
  formatted per locale; format with the locale the text came
  from when falling back.
- **Locale scope is a support promise:** ship only languages
  that can be kept current every chapter/update; a stale
  half-English chapter is worse than no language. Regional
  variants are separate locales (pt vs pt-BR, zh-Hans vs
  zh-Hant) with an explicit fallback chain; language picker
  shows each language in its own name.
- **Glyph coverage is a gate:** every character in every
  shipped locale file must draw in the bundled font for that
  text style (checker extension); font fallback chain and
  atlas budget planned per script before translation starts,
  only the active language's atlases resident.
- **LQA in context, on device:** spreadsheet review cannot
  catch truncation, wrong-context, or tone errors. Per
  locale, a native reviewer plays the build (or, agent-only,
  reviews captured screens per string) and files bugs as:
  locale, build, key, type (truncation / mistranslation /
  untranslated / broken placeholder / missing glyph / wrong
  plural-gender / inconsistent term / cultural), severity
  (blocks progress or wrong meaning vs cosmetic vs
  preference), screenshot, suggested fix, and **fix-by owner**
  (translator vs developer vs layout budget) — most
  "translation" bugs are developer/layout bugs. Fixes are
  regressed on a later build, not assumed.
- **Culturalization review before content lock** for each
  target market actually chosen: symbols, gestures, colours,
  religious imagery (pantheon/church content), death/corpses,
  humour — change as little as possible, log every change
  per market, and never let a market variant silently alter
  canon for other locales. Store/README copy and screenshot
  text localize with the game text, captured from the
  localized build, not translated captions over English shots.

## 2. Exploratory QA charters (beside blind playtest + automated UI)

Blind playtest measures unaided comprehension; automated UI
tests verify known paths; neither hunts unknown defects.
Per milestone/release candidate, run chartered sessions:

- **Charter shape:** "Explore <area> with <build/save/device/
  tactics> to discover <risk>", one mission per session,
  timeboxed (~45–90 min; split rather than sprawl), 3–6
  charters prioritised by risk (new, complex, save/progression-
  touching, historically buggy first). Off-charter finds are
  logged as new charter candidates, not chased.
- **Game tours to pick from:** interruption (background, call,
  notification, low battery, kill-and-relaunch mid-combat/
  dialogue/save), sequence-break (reach areas/objectives out
  of order, skip triggers, backtrack through one-way gates),
  state abuse (die/rest/teleport at every scripted beat,
  repeat-claim rewards, save at boundary moments), boundary
  (0/max crystals, full/empty inventory equivalents, longest
  names/numbers, min/max settings incl. text size and
  accessibility options combined), antisocial input (mash,
  simultaneous inputs, disconnect controller mid-action).
- **Oracles named in advance:** spec/canon doc, consistency
  with the same system elsewhere, save-state integrity after
  the abuse, "would a player be soft-locked or misled".
  No oracle = no way to recognise a bug.
- **Session report is the deliverable:** charter verbatim,
  build/device/save used, areas covered vs not covered, bugs
  filed (into existing triage with build number mandatory),
  new risks/questions, follow-up charters. Coverage honesty:
  an area no charter touched is listed as untested, never
  implied tested. Charters complement scripted/automated
  checks; they never replace the release gate.

## 3. Post-launch support & patch communication

Existing merges stop at publish → watch → hotfix-or-rollback.
Once any public build exists (GitHub release counts):

- **Support window decided before release:** how long
  hotfix-level attention lasts, who/what checks reports and
  how often, the one official report channel, and what
  players should include (version, device, repro, save if
  relevant). Boundaries stated honestly; no implied promise
  of endless content or individual replies to suggestions.
- **Known-issues list from day one:** published with the
  release (release notes/README), grouped critical /
  scheduled / under-investigation, each with workaround if
  one exists; updated when status changes, entries removed
  only when the fix ships in a named version. Players
  reporting an already-listed issue get pointed to it, not
  a fresh investigation.
- **Patch notes in player-visible language:** grouped
  (crashes/stability first, then gameplay, UI/text,
  performance, known issues), each line naming what the
  player would have experienced, not the internal code
  change; partial fixes said to be partial; save-compat
  impact stated explicitly every patch. Notes are drafted
  from tickets but reviewed as a public document; posting
  still needs Neonyne's explicit go per version/channel.
- **No date promises:** communicate ranges/confidence or
  "in the next patch" only when the fix is already verified
  in a build; a missed promised date costs more trust than
  silence. Reply to the original reporter when their bug is
  fixed, where the channel allows.
- **Staged rollout if/when a store channel is chosen:**
  ship to a small percentage first where the platform
  supports it, watch crash/blocker signals, halt on a
  save-loss or progression blocker; the halt/rollback
  decision-maker and threshold are named in the release
  checklist before publishing, not improvised after.
  (Parked until channel choice, like Play items elsewhere.)
- **Support feeds the roadmap, not the reverse:** recurring
  reports become tickets with counts (existing triage);
  feature requests are logged and batched for milestone
  review, never promised in-thread. End-of-support, if it
  comes, is announced with final version + known issues
  left standing, not silent abandonment.
