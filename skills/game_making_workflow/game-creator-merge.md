# Game Creator plugin — selective gap merge

Source: SkillMD plugin `playableintelligence/game-creator` (27 skills),
checked 2026-12-26. Licence: no LICENSE file in upstream repo
(GitHub API `license: null`); README reportedly states MIT and one
audio dependency is AGPL — treated as unverified, so generic ideas
only, own wording, no text/code/scripts/templates copied, no install.

Most of the bundle does not fit Eclipsia and was rejected, not merged:
Phaser/Three.js browser engines, Meshy/World Labs/Retro Diffusion
paid generation, Play.fun monetization + gateables/paywall hooks,
PartyKit multiplayer, viral/quick one-shot pipelines, browser deploy,
tweet fetching, template cloning. Already covered elsewhere and not
duplicated: make/design/review/improve loops, screenshot-regression
QA, pixel assets, procedural audio, architecture, promo/trailer,
visual polish/juice.

## Gaps merged

### 1. Agent-readable state snapshot beside every screenshot
A screenshot alone is ambiguous evidence for an agent (cooldowns,
HP, enemy intent, objective state are invisible). QA/headless runs
emit a small deterministic text/JSON state snapshot next to each
capture: scene/cell, Elyra position/facing/HP, active cooldowns,
live enemies with state, objective/quest flags, seed, build version.
Assertions read the snapshot; screenshots judge looks. Snapshot
schema is versioned and stable-ID based; it is a debug/QA surface,
stripped or gated in release builds, never a gameplay API.

### 2. Scripted input replay as the QA/promo driver
Record scripted input sequences (timestamped inputs + seed) once,
replay them headlessly for regression, screenshot sets, and promo
capture — one deterministic route serves QA evidence and trailer
footage, instead of hand-playing for each. Replay divergence
(state snapshot diff at checkpoints) is a failing check, investigated
before re-recording; never silently re-baseline. Promo capture uses
real gameplay via replay, consistent with trailer truthfulness rules.

### 3. Improve pass = one highest-impact change, then re-measure
An "improve the game" pass ranks candidate fixes by player impact,
implements only the top one, re-runs the same evidence (snapshot +
screenshots + playtest probe), and only then ranks again. Batching
several polish changes in one pass destroys attribution — if it got
better or worse, nobody knows which change did it. This complements
the continuous-improvement ledger: declined/low-impact items stay
recorded, not re-proposed each pass.
