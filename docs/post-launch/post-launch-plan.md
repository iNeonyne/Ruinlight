# Ruinlight — Post-Launch Plan (Phase 9, plan only)

**Status:** Planning document only. This file creates no code, changes no
canon, approves no content, and authorises no publication. Every release,
patch publication, store/GitHub listing, announcement, and content addition
still needs Neonyne's explicit go for that specific release.

**Scope assumed for planning:** the full game — 15 chapters in 3 arcs,
sanctuaries as the safe/save/fast-travel system, optional dungeons and
optional bosses, bestiary/analysis, and rare variants. Distribution is
**not** confirmed for Ruinlight: free release and GitHub distribution were
Botobia-era rules and must not be assumed here. Where this plan mentions a
store, repository, launcher, or community channel, it is conditional on a
future distribution decision.

---

## 1. Canon guardrails for everything post-launch

These are constraints, not ideas to revisit in a patch:

1. **The ending stands.** Elyra kills the Supreme God to protect the world,
   absorbs/destroys the world's corruption with the remaining crystal
   power, loses her crystal powers completely, the crystals disappear, and
   she becomes an ordinary android who keeps the name Elyra and seeks a
   quiet life.
2. **No post-credits scene** — not at launch, not in a patch, not as a
   "surprise" update, not in marketing that implies one exists.
3. **The outside entity is pushed back beyond reality, not necessarily
   destroyed. Whether it can return is undecided.** No post-launch content,
   patch note, event, or community post may confirm or deny its return, its
   origin, or its true nature until Neonyne decides. "May return" is a
   warning inside the fiction, not a sequel hook to cash in.
4. **No post-ending system may assume crystal powers remain.** Anything
   playable after the epilogue must work for an ordinary android, or be
   explicitly framed as taking place before the ending / as a replay /
   as a non-diegetic archive (see §5). Elyra does not "get her powers back"
   in an update.
5. **Existing system rules stay:** death returns her to the last sanctuary;
   defeated bosses never respawn in the story world; bestiary is
   out-of-combat only with no defeat counts; rare variants carry no
   marker/icon/label and are recognised by their subtle glow/colour;
   bestiary locations are region + named spawn areas, never a guaranteed
   spawn pinpoint; skill-tree resets only at sanctuaries; no conventional
   weapons/armour as rewards (crystal upgrades and materials only, in
   content set before the power loss).
6. **Optional means optional.** No post-launch content may gate the main
   story, the ending, or a "true ending" behind dungeons, rare-variant
   farming, challenge modes, seasonal participation, or community events.
   Rare-variant unique materials (Q200: yes) remain a surprise, never a
   required grind.
7. **No canon by patch note.** Balance numbers, bug fixes, and quality-of-
   life changes are maintenance. New lore, new characters, new regions,
   new endings, and answers to undecided questions are canon decisions and
   need explicit approval recorded in the canon docs first.

---

## 2. Support cadence

Cadence is relative to a hypothetical launch day (T0) because no launch
date or distribution channel is set. Targets below are planning defaults
to confirm or change before launch — they are internal goals, not public
promises, until Neonyne approves publishing them.

### 2.1 Phases

| Phase | Window | Posture |
|---|---|---|
| Launch freeze | T−7d to T0 | No feature changes. Only launch-blocking fixes. Release candidate, save-compatibility check, and rollback build identified in advance. |
| Hypercare | T0 to T+14d | Daily triage. Fast hotfixes for crash/save/progress blockers (§3). Known-issues list updated as issues are confirmed, not speculated. |
| Stabilisation | T+15d to T+6w | One planned patch window per week at most, bundling non-urgent fixes. First balance pass only with enough real play data (§7). |
| Steady support | Month 2–6 | Monthly patch window at most. Optional-content drops, if approved, land here — never during hypercare. |
| Maintenance | Month 7–12 | Quarterly review: fix what is broken, consider one approved content addition, otherwise leave the game alone. |
| Long tail / sunset review | After month 12 | Annual review against the sunset criteria in §8. Support continues only while it is wanted and sustainable. |

### 2.2 Rules for every phase

- **One change-set at a time.** A patch is either a hotfix, a maintenance
  patch, or a content drop — not all three. This keeps regressions
  attributable and rollbacks simple.
- **No silent changes.** Every published build gets human-readable notes:
  what changed, what was fixed, known issues, and whether saves are
  affected. Balance changes state the reason, not just the numbers.
- **Save compatibility is a release gate.** A patch that cannot load saves
  from the previous public version does not ship unless Neonyne explicitly
  approves a save break with a migration path and advance warning.
- **Rollback readiness.** The previous known-good build stays available
  (where the distribution channel allows) until the new build has soaked
  through its phase window without a blocker.
- **Quiet is allowed.** If there are no confirmed issues and no approved
  content, the correct cadence is no patch. Cadence is a ceiling on
  churn, not a quota to fill.
- **Explicit go per release.** Finishing a patch internally is not
  permission to publish it. Each publication — including hotfixes, unless
  a standing emergency rule is separately approved — waits for Neonyne's
  go.

---

## 3. Bugfix and patch policy

### 3.1 Severity classes

| Class | Definition | Examples | Response target (internal) |
|---|---|---|---|
| S0 — Blocker | Data loss, save corruption, crash on launch, story progression impossible, security/privacy fault | Save won't load; chapter flag never fires; sanctuary cleanse soft-locks | Triage same day in hypercare; hotfix as soon as a verified fix exists |
| S1 — Major | A system is broken but a workaround exists, or a whole area/boss/dungeon is unplayable | Optional boss cannot be damaged; fast travel to a discovered sanctuary fails; bestiary entry data wrong | Next patch window; hotfix if widespread |
| S2 — Minor | Wrong but playable | Rare-variant glow too subtle/strong on one type; text overflow; minor VFX layering | Bundled into maintenance patches |
| S3 — Cosmetic / wish | Polish and requests | Sprite tweak, extra accessibility option, new dungeon profile | Backlog; only with approval and spare capacity |

### 3.2 Triage rules

- **Reproduce before fixing.** A report becomes a confirmed issue with:
  game version, platform/device, chapter/region/sanctuary, steps, save or
  dungeon seed where relevant (dungeons are seed-reproducible by design —
  use that), and expected vs actual behaviour.
- **Canon check on every fix.** If the "fix" would change story state,
  ending state, bestiary/rare-variant rules, sanctuary rules, or any §1
  guardrail, it stops being a bugfix and becomes a design decision.
- **Balance is not a bug.** Difficulty complaints are data (§7), not
  defects. Balance changes wait for the stabilisation phase, are made in
  small steps, and never silently rewrite enemy weaknesses/resistances
  that players have already recorded in the bestiary — if a weakness must
  change, the bestiary data changes with it and the patch notes say so.
- **No fix by removal.** Deleting a broken optional dungeon/boss to close
  a ticket is a content decision needing approval; the default is repair
  or, for S0 only, temporary disable with a stated plan to restore.
- **Regression pass per patch.** Minimum smoke set: new game start, save/
  load at a sanctuary, death → last sanctuary, sanctuary rest respawn
  rules (regular enemies yes, defeated bosses no), one optional dungeon
  generation from a fixed seed, bestiary open outside combat / refused in
  combat, chapter-flag spot check, and — for any build touching late-game
  flags — the ending sequence end-to-end (power loss, epilogue, no
  post-credits).
- **Versioning.** Public builds use a clear version scheme (e.g.
  `1.0.0` launch, `1.0.x` hotfix/maintenance, `1.x.0` approved content).
  Save files record the version that wrote them; support answers always
  ask for the version first.

### 3.3 What patches must never do

- Add a post-credits scene, restore Elyra's powers, or answer the entity
  question (§1).
- Introduce monetisation, ads, accounts, always-online checks, or
  telemetry by stealth. Any of those is a separate explicit decision
  (§7), never a patch-note surprise.
- Break offline play if the launched game works offline.
- Change distribution terms for existing players without advance notice
  and Neonyne's approval.

---

## 4. Optional content that does not contradict the ending

All items below are **options for approval**, not a roadmap commitment.
Each is labelled by where it sits relative to the ending — that label is
the whole point. Content that cannot be labelled honestly does not ship.

### 4.1 Set before the ending (safest category)

Playable with full crystal powers because, in fiction, the ending has not
happened yet. Accessed from a pre-final-boss save, a chapter-select /
"return to before the end" save point, or NG+ (§5.1).

- **Additional optional dungeons** using new dungeon profiles (room pools,
  depth bands, deeper-level rare-variant threshold, reward tables as
  data). Rewards stay crystal upgrades/materials. New profiles are data,
  not new systems.
- **Additional optional bosses** placed in regions/dungeons, scaling like
  other optional bosses, never respawning once defeated in that save.
- **Bestiary completion support:** new enemy types only if they come with
  full analysis/bestiary data (weaknesses/resistances, basic stats, exact
  locations as region + named areas) and rare-variant eligibility decided
  up front. No defeat counts, ever.
- **Sanctuary-adjacent side content:** small authored scenes at existing
  sanctuaries (travellers, repair/quiet moments) set during the journey.
  Must not add sanctuary functions beyond the canon set without approval.
- **Side chapters / interludes** slotted between existing chapters only if
  they change no chapter flags, unlock no region early, and can be skipped
  without the main story noticing. This is the highest-risk item in this
  category — it touches the fixed 15-chapter structure — and needs the
  strongest approval.

### 4.2 Set after the ending (ordinary-android category)

Elyra has no crystal powers, no skills, no ultimate, no repair energy.
Content here is about the quiet life the epilogue promises.

- **Epilogue vignettes:** short, non-combat or minimal-conflict scenes —
  helping ordinary people, forming friendships, travelling beyond the
  kingdoms. No crystal UI, no elemental combat, no "one last fight."
- **A walkable epilogue space** (a village, a road, a home) with people to
  talk to and small tasks that use ordinary abilities: carrying, mending,
  listening. Sanctuaries, if present, are places, not power sources —
  no skill management or resets, because there are no skills.
- **Letters / keepsakes / bestiary-as-memory:** the bestiary readable as a
  record of what she learned, framed as memory. It must not imply she can
  still analyse enemies or fight them with crystals.
- Explicitly **not** in this category: a new threat that "forces" her
  powers back, corruption returning, the entity returning, a successor
  weapon, or a cliffhanger. Any of those reopens undecided canon (§1.3)
  and is out of scope for post-launch planning.

### 4.3 Non-diegetic / archive category (clearly labelled)

Framed outside the fiction so it cannot contradict it: a menu-level
"Archive", "Memories", or "Trials" space, presented as records/replays,
not as events after the ending.

- **Boss rematches / boss rush** against already-defeated bosses, using
  Elyra's pre-ending abilities inside the archive only. The story world
  rule "defeated bosses never respawn" is untouched because this is not
  the story world. Rewards, if any, are archive-only (titles, gallery,
  bestiary notes) — nothing that feeds back into a story save's power.
- **Challenge trials:** fixed loadout/level, no-damage, time, or
  element-restricted variants of existing encounters (§5.2).
- **Gallery / music / lore archive:** concept art, sprite sheets, music
  player, chapter summaries. Lore text must not answer undecided
  questions (entity origin/return, creator identity) as fact.

### 4.4 Content approval checklist (per addition)

1. Timeline label: before-ending, after-ending (ordinary), or archive?
2. Does it touch any §1 guardrail, chapter flag, or undecided question?
3. Is it skippable/optional with zero main-story impact?
4. Does it respect bestiary, rare-variant, sanctuary, and death rules?
5. Save impact: new flags/IDs are additive; old saves load; removing the
   content later would not corrupt saves that used it.
6. Cost: art/audio/QA load vs the support phase it would land in (§2).
7. Neonyne's explicit go to build, and a separate explicit go to publish.

---

## 5. NG+, challenge modes, and dungeon seasons — options

None of these is canon. Framework §2.3 explicitly leaves post-epilogue
play and any NG+-style mode undecided. The options below are framed so a
decision can be made later without breaking §1.

### 5.1 New Game+ options

| Option | Shape | Pros | Cons / risks |
|---|---|---|---|
| A. No NG+ | One journey; replay = new game. Archive (§4.3) covers rematches. | Ending keeps maximum weight; zero balance/save complexity. | Less replay value for completionists. |
| B. NG+ as retelling | After the ending, start again framed as the story retold/remembered. Carry over bestiary knowledge (and optionally map fragments); levels/skills/crystals reset to story-appropriate states; enemies scale up. | Powers returning is explained by the frame, not by undoing the ending. Bestiary carry-over fits "knowledge remains". | Needs careful framing text; scaling pass across all 15 chapters; save-slot design. |
| C. NG+ carry-everything | Keep level, skills, crystal upgrades from the start; world scales to match. | Power-fantasy replay; simple to explain. | Breaks early-chapter design and memory-unlock pacing; risks trivialising or walling content; weakest fit with the story's loss theme. |
| D. Chapter select | Replay individual chapters from a completed save, at chapter-appropriate state. | Targeted replay, boss practice, missed optional content. | State reconstruction per chapter is fiddly; flag interactions. |

**Planning recommendation (not a decision):** A at launch; consider B
only if players ask for replay and capacity exists. C is not recommended.
Whichever is chosen, NG+ must never be required to see story content, a
different ending, or the "real" ending — there is one ending.

### 5.2 Challenge mode options

- **Archive trials** (§4.3): fixed-state encounters with conditions
  (no-damage, timer, restricted elements, no repair). Self-contained,
  no story-save impact. Lowest risk.
- **Difficulty modifiers on a new game:** enemy scaling offsets, reduced
  repair, harsher death penalty — chosen at file creation, changeable
  only at sanctuaries if at all. Must not lock content or endings behind
  a modifier.
- **Self-imposed challenge support:** in-game trackers/badges for
  no-death, low-level, or dungeon-depth runs, recorded locally. Cheap,
  community-friendly, no balance risk. Badges are archive/profile only.
- Not planned: ranked ladders, online leaderboards, or competitive modes.
  They imply accounts, anti-cheat, and ongoing server costs that no
  decision has authorised (see §7).

### 5.3 "Dungeon seasons" options

Seasonal/live-service framing fits Ruinlight poorly: it is a fixed,
authored 15-chapter story with a definitive ending, and distribution/
monetisation are undecided. If rotating dungeon content is ever wanted,
the honest shapes are:

| Option | Shape | Notes |
|---|---|---|
| A. No seasons | Dungeon profiles are permanent additions (§4.1). | Recommended default. Nothing expires; late players get everything. |
| B. Rotating spotlight | Existing dungeon profiles take turns being highlighted with a featured seed/depth challenge; all content stays available. | Rotation is presentation, not access. No FOMO, no expiry, no exclusive rewards. |
| C. Timed new profiles | A new dungeon profile arrives periodically and stays permanently. | This is just a content cadence (§2), not a season. Call it that. |
| D. True seasons (expiring content/rewards) | Time-limited dungeons, seasonal currency, expiring rewards. | **Not recommended.** Contradicts the game's complete-story shape, punishes late players, creates permanent live-ops obligation, and pressures the ending/entity guardrails for "event" story beats. Would need a separate explicit decision to even consider. |

If B or C is ever adopted: featured seeds are shareable (seed + profile +
depth), rewards remain crystal upgrades/materials in before-ending
content, rare-variant rules are unchanged (deeper levels only, no
markers), and nothing seasonal may reference the entity returning.

---

## 6. Community and feedback

Channels depend on the undecided distribution decision, so this section
plans functions, not platforms. Do not open a Discord, forum, subreddit,
or store community page on the assumption of a channel that has not been
chosen.

### 6.1 Functions to cover, wherever they live

- **Known-issues and patch-notes home:** one canonical place, linked from
  wherever the game is distributed. Dated entries; resolved issues marked
  resolved, not deleted.
- **Bug-report intake:** a template asking for version, platform/device,
  chapter/region/sanctuary, steps, expected vs actual, save/seed if
  relevant, and screenshots/video. Reports without a version get a polite
  ask, not a guess.
- **Feedback intake:** separate from bugs — difficulty, accessibility,
  controls, readability (element contrast, telegraphs), localisation
  wishes. Labelled as read-and-considered, never as a promise.
- **Spoiler policy:** ending, final boss, and late-chapter discussion
  behind spoiler marking in any official space; patch notes avoid ending
  spoilers by default. Elyra's power loss is the emotional core — official
  channels protect it for new players.
- **Conduct/moderation:** a short written code of conduct before any
  public space opens; harassment, hate, and spam removed; no
  developer-impersonation tolerance. Moderation load is a real cost —
  if nobody can moderate it, do not open it.

### 6.2 Feedback handling rules

- **Triage weekly in hypercare, per patch window after** (§2), into the
  severity classes of §3.1 plus a separate design-feedback log.
- **Close the loop visibly:** "fixed in 1.0.3", "confirmed, investigating",
  "working as designed because…" — especially for canon-adjacent reports
  (e.g. "boss didn't respawn", "rare variant had no marker", "powers
  didn't come back after the ending"), where the answer is the design,
  explained kindly and once, in a pinned FAQ.
- **No roadmap promises.** Public language stays at "we're looking at"
  until Neonyne approves announcing a specific thing. Undecided canon
  (entity return, NG+, seasons, distribution terms) is never teased as
  forthcoming content.
- **Accessibility and localisation requests** are logged as first-class
  feedback (text size, remapping, colour/contrast options, subtitle
  needs, language wishes) and weighed in maintenance patches; they are
  not S3 afterthoughts by default.
- **Fan work:** a plain-language fan-content stance (fan art, videos,
  mods if applicable) decided before launch, so the first fan work is met
  with a policy instead of improvisation. Mod support itself is a
  separate decision — not assumed by this plan.

---

## 7. Metrics and privacy

Default posture: **collect as little as possible, ideally nothing.**
Ruinlight is a single-player story game; it does not need accounts,
tracking, or behavioural analytics to function, and no decision has
authorised any of them.

### 7.1 Principles

- **No telemetry by default.** If crash reporting or analytics are ever
  proposed, they require a separate explicit decision, a plain-language
  privacy notice before launch, and opt-in consent in-game (off by
  default, changeable any time, game fully playable with it off).
- **No accounts, no ads, no sale/sharing of player data** under this
  plan. Introducing any of these is a new decision, not a patch.
- **Local-first diagnostics:** an in-game "copy diagnostic info" action
  (version, platform, chapter, dungeon seed) that the player pastes into
  a bug report themselves. The player sees exactly what leaves their
  device, because they send it.
- **Saves stay the player's.** Save export/backup is a support feature,
  not a data-collection channel. Support never asks for more of a save
  than the issue needs, and deletes received saves after the issue closes.

### 7.2 If metrics are ever approved, the maximum useful set

Aggregate and anonymous only, each tied to a decision it would inform:

| Metric | Decision it informs |
|---|---|
| Crash rate by version/platform | Whether a hotfix is needed (§3) |
| Chapter completion funnel (reached Ch. N) | Where players get stuck; difficulty/balance review |
| Deaths by boss/region (aggregate) | Balance pass targeting (§3.2) |
| Optional dungeon entry/depth reached | Whether dungeon difficulty/rewards are calibrated |
| Bestiary completion rate | Whether analysis pacing works |
| Settings usage (accessibility options) | Which options to improve/keep |

Explicitly not collected: identity, location, device identifiers for
tracking, play-session surveillance, chat/social data, or anything about
players who opted out. Retention: raw events, if any, deleted on a short
fixed cycle; only aggregates kept. Any third-party analytics/crash SDK
must be named in the privacy notice with what it receives.

### 7.3 Privacy readiness checklist (pre-launch, if distribution happens)

- Privacy notice matching the actual build (if nothing is collected, say
  exactly that — it is a feature).
- Store/platform privacy labels filled from the same facts, not copied
  from a template.
- Contact route for privacy questions; deletion process if any data
  exists to delete.
- Age-rating / content descriptors consistent with the game's content.

---

## 8. Sunset and preservation

Plan the end of support at the beginning, so the game never depends on
infrastructure or attention that may not exist later.

### 8.1 Sunset criteria (any of these triggers a review, not an auto-shutdown)

- Support load exceeds sustainable capacity for two consecutive review
  periods (§2.1).
- A platform/store change makes the current build unshippable without a
  major port.
- Neonyne decides the game is complete and support should wind down.
- Twelve months with no S0/S1 issues and no approved content pending —
  the game is simply done, which is a success state.

### 8.2 Sunset procedure

1. **Announce in advance** in the canonical notes home (§6.1): what is
   ending (patches? community space? distribution?), what is not (the
   game itself), and the date. Minimum one full patch-window of notice;
   longer if distribution is ending.
2. **Final maintenance patch** if needed: remove or neutralise any
   dependency on servers/accounts (there should be none under §7),
   confirm full offline play from a fresh install, confirm saves from
   all prior public versions still load or ship a converter.
3. **Known-issues freeze:** publish the final known-issues list honestly,
   including anything that will not be fixed.
4. **Community wind-down:** archive or read-only the official space
   rather than deleting it overnight; leave patch notes and FAQ readable
   as long as the channel allows.
5. **No rug-pulls:** sunset never removes the game from players who have
   it, never adds DRM/ads/telemetry on the way out, and never "ends"
   with a story change. The ending players bought/found stays the ending.

### 8.3 Preservation

- **Build archive:** keep the final public build, the launch build, and
  each content-drop build, with version notes and checksums, in at least
  two locations. (Where they are hosted publicly depends on the
  distribution decision; the archive itself is internal regardless.)
- **Source and asset archive:** project source, design docs (canon,
  framework, roadmap, this plan), and a list of third-party assets with
  their licences, so a future port/remaster — or a future Neonyne
  decision to open-source — starts from facts. Open-sourcing is not
  assumed or promised by this plan.
- **Save-format documentation:** a short internal spec of the save
  format and version history, so saves remain readable/convertible years
  later.
- **Documentation snapshot:** final patch notes, FAQ, controls/accessibility
  guide, and bestiary/dungeon rules summary preserved with the build
  archive.
- **If distribution ever ends:** where legally and practically possible,
  leave a lawful way for existing owners to re-download or back up their
  copy, announced before any delisting.

---

## 9. Decision log — open items this plan does not decide

Each needs Neonyne's explicit decision before the relevant work starts:

1. Distribution channel(s) and terms for Ruinlight (free/paid, GitHub,
   store, other) — Botobia rules do not carry over automatically.
2. Launch date/scope confirmation for the full game vs the demo slice.
3. Whether the §2 cadence targets and §3 response targets become public
   commitments or stay internal.
4. Any optional content from §4, and its timeline label.
5. NG+ (none / retelling / other), challenge modes, dungeon rotation
   (§5) — including the decision to do none of them.
6. Community channels, moderation ownership, fan-content/mod stance (§6).
7. Any telemetry/crash reporting beyond local diagnostics (§7) — default
   is none.
8. Localisation and accessibility scope for launch vs post-launch.
9. Sunset timing and preservation hosting when that day comes (§8).
10. The entity's return, origin, and nature; Elyra's creator; and every
    other undecided canon item — untouched by post-launch work until
    decided in canon first.

---

## 10. One-page summary

- Protect the ending: Elyra loses her powers, no post-credits, entity
  return undecided — in content, patches, marketing, and community posts.
- Support in phases: hypercare → stabilisation → steady → maintenance →
  sunset review; cadence is a ceiling, quiet is allowed, every publish
  needs an explicit go.
- Patch by severity; reproduce first; saves always load; balance waits
  for data; no monetisation/telemetry/accounts by stealth.
- Optional content is labelled before-ending, after-ending (ordinary
  Elyra), or non-diegetic archive — and optional always means optional.
- NG+/challenge/seasons are options, not commitments; expiring seasonal
  content is not recommended for this game.
- Community: one notes home, templated bug reports, spoiler protection,
  no roadmap promises, moderation before opening any space.
- Privacy: collect nothing by default; local diagnostics the player
  sends themselves; any metrics need opt-in and a named purpose.
- Sunset/preservation planned from day one: advance notice, offline-
  forever final build, archived builds/source/save spec, no rug-pulls.
