# Release/QA gap merge (2026-12-26, batch 4/5)

Privacy, age rating, ASO, press/influencer outreach, beta
programme, bug triage, automated UI testing, screenshot
regression, memory profiling. Gaps only: storefront/trailer
truthfulness, explicit-go-per-channel and press-kit contents
live in `publishing-store-merge.md`; blind playtest method in
`blind-playtest-merge.md`; debugging discipline in
`workflow-optimize-merge.md`. Nothing here authorises a store
submission, outreach send, or beta invite — each needs the
user's explicit go for that channel/version.

## Privacy / consent

- Data inventory before any form: list every SDK/package and
  what it collects/transmits (analytics, crash, ads, account,
  identifiers), plus permissions requested and why. The
  privacy policy, store data-safety/privacy-label answers and
  in-game text must all describe the same inventory; a form
  answer that disagrees with the build is a release blocker.
- Collect nothing by default: no analytics/ads/account SDK
  enters the build without a ticket naming the data, purpose,
  retention and opt-out. "No data collected" is a claim to
  verify against the shipped package list, not an assumption.
- Consent where required (e.g. EEA): consent prompt and an
  in-app privacy-options entry point ship together in the
  same build; never publish a message telling players to use
  a control that isn't in the app. Withdrawal must actually
  stop the collection it controls — test it.
- Children's data is a hard gate: if the target audience
  could include under-13s, stop and get explicit direction
  before any data collection, ads or account feature.
- Privacy policy lives at a stable public URL, linked from
  store listing and in-game settings, versioned with the
  build that changed the inventory. Account creation, terms
  acceptance and form submission are the user's actions.

## Age rating

- Answer rating questionnaires (IARC on Play, Apple age
  rating) from the actual build: violence type/intensity,
  horror, language, gambling-like mechanics, user-generated
  content, unrestricted web access. Dark-fantasy violence and
  horror themes are answered honestly — understating to win
  a lower rating risks removal and misleads parents.
- Order matters on Play: content rating first, then target
  audience, then data safety; later forms stay locked or
  misleading until earlier ones are submitted.
- Rating, store copy, screenshots and trailer must agree:
  marketing must not show content the rating answers deny,
  and the rating must not hide content the trailer shows.
- Re-answer when content changes (new chapter, boss, mechanic);
  keep the questionnaire answers in the release checklist so
  the next version diffs against them.

## ASO (only once a store channel is chosen)

- Metadata is versioned in the repo (title, short/full
  description, keywords) with a preflight check for character
  limits and missing locales — the listing is code-reviewed
  like code, not typed into a console from memory.
- Title/short description carry the primary search phrase
  plus what the player does; keyword fields: no repeats, no
  competitor names, no unshipped features. Describe the
  released build accurately; do not present guessed ranking
  weights or caption-indexing claims as platform facts.
- Conversion evidence over folklore: judge icon/screenshots
  by the 10-second test and, once live, actual product-page
  conversion; change one element at a time and record the
  before/after. Localise listing copy with the game text,
  never machine-translated unchecked.
- Rejection readiness: reviewer notes with how to reach
  gameplay fast, test account if any, offline/weak-network
  behaviour verified on a real device before submission.

## Press / influencer outreach

- Outreach is prepared, never sent, without explicit go per
  campaign. Target list is small and specific: outlets/
  creators who already cover this genre/platform, with a
  one-line why-them note each; no mass blasts, no bought
  lists, no fake engagement.
- Pitch = one personalised paragraph (what the player does,
  what's new/playable now, version, platform) + press kit
  link + a build/key only if approved. One follow-up maximum,
  then stop. Disclose AI use and any paid relationship
  honestly; never offer payment for a positive review.
- Embargo/review builds are labelled with version and known
  limits; a creator hitting a known blocker we hid is worse
  than a delayed pitch. Track who got what build so a
  hotfix can be re-sent to the same list.

## Beta programme

- Beta is a question, not a launch: name what it must answer
  (device spread, first-area readability, crash rate) and the
  exit criteria before inviting anyone. Internal track first,
  then a small external cohort; widen only on evidence.
- Cohort rules: build/version labelled, known-issues list
  shipped with it, one feedback channel, save-compatibility
  warning if saves may break. Testers are told what to play
  and what to report; unstructured "try it" wastes the cohort.
- Feedback intake feeds bug triage (below) with build number
  mandatory; close the loop by telling testers what changed
  in the next beta. Beta data collection follows the privacy
  inventory above — testers consent to exactly what's logged.
- Stop conditions: blocker crash rate, save corruption, or
  the question answered. A beta that never ends is a release
  nobody approved.

## Bug triage

- Every report becomes a ticket with: build/version, device,
  repro steps or "not reproduced", expected vs actual,
  evidence (screenshot/log/video), severity and frequency.
  Reports without a build number get one question back, not
  a guess.
- Severity by player impact, not reporter volume: blocker
  (crash, save loss, soft-lock, progression stop), major
  (feature broken, workaround exists), minor (visual/text),
  note. Priority = severity × frequency × release proximity;
  duplicates merge into the oldest ticket with counts kept.
- Triage cadence: sweep new reports before each milestone
  gate and before any release; blockers block the gate.
  "Cannot reproduce" needs the attempts recorded (build,
  device, steps) and stays open through one more build
  before closing.
- Regression flag: a bug that worked in an earlier build
  names that build — bisect before fixing, and the fix ticket
  carries a regression test at the lowest effective layer.

## Automated UI testing

- Automate the stable paths, eyeball the feel: menu flow,
  settings persistence, save/load, sanctuary rest, dialogue
  advance, HUD state changes. Each test drives real input
  events and asserts visible state, not internal flags alone.
- Tests run headless on the target aspect ratios (including
  punch-hole/safe-area insets) with fixed seed/save fixtures;
  a test that needs a human to set up state is a fixture bug.
- Flake discipline: a flaky UI test is quarantined with a
  ticket the day it flakes twice — never retried-until-green
  in the gate. Timing waits poll a condition with a timeout,
  never fixed sleeps.
- Coverage honesty: report which screens/flows have no
  automated path; manual screenshot checks cover those until
  a ticket automates them.

## Screenshot regression

- Golden screenshots from fixed cameras/saves/settings per
  milestone scene (title, hub, combat, dialogue, boss);
  capture at phone aspect, same quality settings as release.
- Diff with a threshold plus human review of flagged shots:
  pixel-diff catches layout/overlap/sorting breaks, but
  animation/VFX frames need masked regions or a frozen
  deterministic state — never raise the threshold to silence
  a real change.
- Updating a golden is a reviewed change: the diff image is
  attached to the ticket and the reviewer confirms the new
  look is intended, placeholder vs production labelled.
- Screenshot set doubles as store-capture source only when
  taken from the exact release build (see publishing merge).

## Memory profiling

- Profile the build on the target device, not the editor:
  peak memory, steady-state after warm-up, and growth over a
  long session (leak = monotonic growth across scene/area
  cycles, measured over repeated loops, not one snapshot).
- Compare snapshots before/after a change and across area
  transitions: textures/sprites, audio, meshes, managed heap,
  and Addressables/streamed content that failed to unload.
  Unload claims need a snapshot showing the drop.
- Budget per area/scene with headroom for the weakest target
  device; an area that only fits after the OS kills other
  apps is over budget. GC allocation in steady gameplay
  stays at zero — allocation spikes are memory bugs too.
- Record device, build, session length and numbers in the
  ticket; "memory looks fine" without a snapshot pair is
  unproven. Thermal soak and FPS evidence stay with the
  performance skill; memory numbers come from the same run.

## Rejected

Store-console automation/scripts, account/terms actions by
agents, ASO keyword-stuffing and ranking folklore, mass
outreach/review buying, permanent open beta, retry-until-
green test gates, threshold-raising to hide visual diffs,
editor-only profiling claims, install/router machinery.
