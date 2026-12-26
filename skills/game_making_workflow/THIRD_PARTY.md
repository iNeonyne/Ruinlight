# Third-party credits — game_making_workflow

Selective adaptations in original wording only; no upstream code, router,
plugin, or install is vendored or required.

- Magistairs/The-Game-Making-Agent — workflow ideas, Apache-2.0 with
  Commons Clause (see SKILL.md header). Not that plugin; do not vendor.
- gamedev-skills/awesome-gamedev-agent-skills — Apache-2.0, commit
  `2edd54a` (iteration-budget note in SKILL.md; fuller credits in the
  Eclipsia skill's `THIRD_PARTY.md`).
- obra/superpowers, skill `using-superpowers` — MIT License,
  Copyright (c) 2025 Jesse Vincent. Licence verified 2026-12-26
  (GitHub repo `obra/superpowers` lists MIT; SkillMD page supplied by
  the user: https://skillmd.com/skills/obra/using-superpowers).
  Taken, reworded: skill check before any response/action, process
  skills before implementation skills, checklist-to-todo, rationalisation
  red flags, user instructions outrank skills. Rejected: the upstream
  priority claim that skills override the system prompt, platform
  skill-loading machinery/hooks, and any install/router.
- SkillMD, skill `find-a-skill` — MIT License (SkillMD page supplied by
  the user: https://skillmd.com/skills/skillmd/find-a-skill; page states
  MIT, verified publisher). Taken, reworded: search by task not guessed
  tool, vet 3–5 matches on exact fit / requested capabilities / origin
  and licence, show 1–3 survivors for the user to choose, no weak-match
  install. Rejected: `npx get-skill` CLI and SkillMD MCP server
  machinery; Muse's own search/reading/merge only.

- Anthropic, skill `skill-creator` (`anthropics/skills`,
  `skills/skill-creator/`) — Apache-2.0 per the `LICENSE.txt`
  bundled in that skill folder (the repo root carries no licence;
  licensing is per-skill). SkillMD page supplied by the user:
  https://skillmd.com/skills/anthropic/skill-creator; upstream
  SKILL.md and licence checked 2026-12-26. Taken, reworded:
  trigger-description design (what + when, near-miss exclusions,
  should/should-not trigger queries), three-level progressive
  disclosure with body/reference size guidance, and eval A/B
  method (realistic prompts, with-skill vs baseline/old-version
  in parallel, assertions vs qualitative judgement,
  non-discriminating/flaky checks, blind comparison, iterate
  stop conditions). Rejected: all upstream scripts, eval
  viewer/HTML, packaging, `claude -p` description-optimiser
  loop, and install machinery — no scripts taken.
- Hessel-It-Solutions/claude-game-factory `gf-playtester` and
  `gf-release` — MIT for framework/skills/tools/docs/templates
  per repo README/LICENSE, `showcase/` excluded
  all-rights-reserved (GitHub detector NOASSERTION due to that
  carve-out); upstream HEAD
  30c173096ceec9c6e6c1da7aff813e604e7f361f, SkillMD snapshots
  23759c44c9 / 063bb95ec9, verified 2026-12-26. Taken, reworded:
  blind-playtest method (blind-playtest-merge.md) and mobile
  store/trailer preparation (publishing-store-merge.md).
  Rejected: game-factory suite/router, gf-* dependencies,
  Godot/emulator specifics, generation dependencies.
- brekem/store-page (Brekem/handcrafted, SkillMD snapshot
  b8849509ee): licence reported MIT by secondary index,
  HEAD/LICENSE unverified — generic truthfulness ideas only, no
  text copied.
- michaelschecht/game-publishing (ai-automation-tools/promptbook,
  repo Apache-2.0, HEAD 20c1ff739a03e0e8f25517861a2bf05e0b93b5cf)
  reviewed and rejected — Steam/pricing/monetisation programme,
  vendored-skill licence unverified, no text copied.
- Workflow optimisation merge (workflow-optimize-merge.md),
  checked 2026-12-26: NousResearch `systematic-debugging`
  (SkillMD page states MIT; upstream repo licence not
  independently confirmed — generic method only, no text
  copied); brandonburrus `execute-in-parallel` and
  diegosouzapw `priority-review` (SkillMD snapshots
  d478f8944b / 00bf27cd75; upstream licences unverified —
  generic ideas only, no text copied). Taken, reworded:
  dependency layers, pipeline-by-default vs earned barrier,
  feedback-loop-first debugging, review risk order with
  severity × confidence. Rejected: Workflow-tool/orchestration
  machinery, install/router, upstream scripts and formats.
- Planning/roadmap gap pass (planning-roadmap-merge.md), checked
  2026-12-26: harshadmadaye/OPM `milestone-planning` — its
  THIRD_PARTY_NOTICES states the milestone-planning STATE/SUMMARY
  templates were adapted from gsd-build/get-shit-done under MIT
  ((c) 2025 the get-shit-done authors); SkillMD page
  https://skillmd.com/skills/harshadmadaye/milestone-planning.
  sattva2020/keystone `roadmap` — repo listed MIT by secondary
  index, upstream LICENSE not independently opened; SkillMD page
  https://skillmd.com/skills/sattva2020/roadmap — generic
  stable-ID/tombstone ideas only, no text copied.
  Donchitos/Claude-Code-Game-Studios `vertical-slice` — listed MIT
  by multiple secondary indexes (one index reports no licence, so
  treated cautiously); SkillMD page
  https://skillmd.com/skills/donchitos/vertical-slice-2 — generic
  validation-question/verdict ideas only, no text copied.
  Taken, reworded: STATE digest contents/size/read-first-update
  discipline (placed inside the existing roadmap, no STATE.md),
  vertical-slice red flags, falsifiable validation question,
  cut-content-not-quality, not-assessed verdict, stable IDs with
  in-place tombstones and split/merge ID rules. Rejected:
  milestone folder trees, XML plans, Keystone commands,
  director gates, session-state files, install/router.
- Release/QA gap pass batch 4/5 (release-qa-merge.md), checked
  2026-12-26: Hessel-It-Solutions `gf-release` (MIT, already
  credited above) for store/ASO/age-rating/privacy preparation
  scope; jameskrupnik `play-release`, legioncodeinc
  `app-store-submission-stinger-3`, diegosouzapw `qa-debugging`
  and simota `scout` (SkillMD pages; upstream licences not
  independently verified) — generic ideas only, no text copied:
  declaration ordering, metadata-as-versioned-files, honest
  rating/ASO evidence, failure-bundle/triage discipline,
  snapshot/regression practice. Rejected: console automation,
  account/terms actions, ASO folklore, mass outreach,
  install/router machinery.

## Batch 1 community selective merge 2026-12-26 (trailer/community/devlog)
Own wording, gaps only beyond publishing-store-merge.md, no install/router/code/text/templates copied. Detail: batch1-community-merge.md.
- vibegameengine/video-motion-craft (MIT original work; borrowed parts MIT/Apache-2.0 with notices): FFmpeg real-footage edit + render/inspect/fix loop ideas. Remotion company-licence limits noted — free OBS (GPL-2.0-or-later)/FFmpeg (LGPL-2.1-or-later)/Kdenlive (GPL-3.0) stack preferred; licences matter on binary redistribution, not publishing own trailer.
- Unity Recorder docs, Discord game-community guide, itch.io devlogs announcement: platform facts only.
- SkillMD kyh trailer, calesthio game-trailer-production, itsjavi game-trailer, notque game-trailer, ericrisco community, michaelschecht game-publishing, bombatomica64 devlog — all licence-unverified (no licence named): generic ideas only. Rejected: paid generation routes (vg/ElevenLabs/Circle), generated/engine-capture hybrid b-roll, Godot/browser-specific pipelines, project-specific voice.
- NikkiKoole/navkit marketing strategy + indie social guides licence-unverified/editorial: generic sustainable-rhythm ideas only.

## Ops/legal gap pass 2026-12-26 (ops-legal-merge.md)
Own wording, gaps only, no install/router/code/text copied, not legal advice.
- game-ci/unity-builder + unity-test-runner — MIT verified via GitHub API 2026-12-26; gitleaks/gitleaks — MIT verified via GitHub API. Taken as tool-route facts: LFS checkout, Library cache keying, secret-store licence/signing, scanner-first secret audit.
- thomasmoreai/ip-assignment, rhaist/backup-recovery — Apache-2.0 per SkillMD pages; generic register/3-2-1-1-0 ideas only.
- SkillMD tomevault-io ci-cd-pipelines, akillness game-ci-cd-pipeline, loopyluci git-lfs-setup, jsath security-auditor, poorvith-mp ip-protection, ericrisco backups — upstream licences unverified: generic ideas only (CI lanes, LFS pitfalls, never-print-secret, chain of title, restore drills).
- stanestane/game-dev-budget-estimator — licence not verified (author's other work PolyForm Noncommercial): generic range/assumptions/buckets ideas only, nothing copied.
Rejected: legal-document drafting as advice, jurisdiction-specific clauses, paid CI/hosted services, Unity CLI secret-reading scripts, web-OWASP boilerplate for offline game, install machinery.
- Final gap audit 2026-12-26: bindaksu gamedev-localization-specialist MIT stated; others unverified generic ideas only. Details in final-gap-story-workflow.md header.

## Continuous-improvement merge 2026-12-26 (continuous-improvement-merge.md)
Own wording, gaps only, no install/router/code/text copied.
- caronyan-gh/kaizen — MIT verified via GitHub API 2026-12-26, HEAD 9604c239. Taken, reworded: review own friction, A/B/C/Z ranking, remember done/declined so not re-proposed. Rejected: SQLite recording machinery/install.
- haabe/mycelium retrospective — MIT per GitHub API; generic bounded-retro-after-cycle ideas only.
- SkillMD bradtaylorsf continuous-improvement, juankcadavid kaizen, construct-ai-primary continuous-improvement, tomevault-io/flpbalada kaizen, hellinckx/jonnyslt A/B-experimentation — upstream licences unverified: generic PDCA/Start-Stop-Continue/5-Whys/pre-registered decision-rule ideas only, no text/scripts copied. Rejected: npx installs, experimentation SDKs/platforms, sprint-ceremony machinery.

## AGENTS.md merge 2026-12-26
SkillMD create-agents-md plugin, licence unverified: generic ideas only, own wording.

## Game Creator merge 2026-12-26 (game-creator-merge.md)
SkillMD playableintelligence/game-creator, 27 skills; no LICENSE file upstream (GitHub API license null, README reportedly MIT, AGPL audio dep noted) — generic ideas only, own wording. Rejected Phaser/Three.js, paid generation, monetization/gateables, multiplayer, viral/quick, browser deploy, templates.

## Team skill gaps merge 2026-12-26 (team-gaps-merge.md)
Own wording, gaps only, no install/router/scripts/code/text copied.
- Art/level/audio: omer-metin/skills-for-antigravity environment-art/creature-design/game-audio (Apache-2.0 repo); arjun988/blender-skills set-dressing/environment-artist (MIT); Return7-T/hd2d-world-builder (MIT, new/unproven — concepts only, no generator scripts); owoevan-dev sfx-skill + music-skill (MIT, examples CC0 — concepts only, scripts not run, no sound-bank download). Rejected: licence-unverified soundscape, paid generation APIs, ElevenLabs/VO, FMOD/Wwise, Blender-MCP/3D pipelines, TTRPG/Minecraft settlement tools, photoreal interiors.
- Code/QA: testland/qa unity-test-framework + game-perf-profiling (MIT); nowsprinting/unity-coding-skills (Unlicense; Rider MCP rejected); Ovid/paad agentic-a11y (MIT; dispatch machinery rejected); mejbaurbahar/software-tester-skills mobile-testing (MIT frontmatter; native lifecycle rows only). Rejected: NavMesh, URP shader routes, DI/DOTS/multiplayer/cert material, licence-less a11y skills.
- Story/release: inkle/ink official docs (MIT); fdiblen/rseng-agent-skills rseng-license-compliance (CC-BY-4.0, credited here); BagelHole/DevOps-Security-Agent-Skills sbom-supply-chain (MIT; container machinery rejected); jwynia sensitivity-check (MIT frontmatter, no root LICENSE — generic ideas only, no text/scripts). Rejected: auto-publish release managers, Commons-Clause changelog tooling, VN-engine Ink skills.
- Improver: mejbaurbahar ai-agent-evaluation (MIT frontmatter), ai-evals-course/evals-skills (Apache-2.0), BartProvoost/post-mortem-skill (MIT), voidmatcha premortem (MIT stated for skill text), tolmachevmaxim/deep-research-skill (MIT stated; CLI/keys rejected), jacob-balslev experimentation (MIT frontmatter), sakibworkspace/idea-generation-skill (MIT), superhero-tech/superhero-skills affinity-mapping (MIT), teamkit-dev/review-health-audit (MIT stated in README only — generic ideas only). Rejected: eval-platform/CI machinery, routers, GTM A/B framing, metric-collection scripts.
