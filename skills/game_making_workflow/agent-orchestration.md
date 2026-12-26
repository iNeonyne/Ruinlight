# Agent orchestration — Neonyne does not control agents

## Contents
- [Rule](#rule)
- [Coordinator decides](#coordinator-decides)
- [Gates: only four](#gates-only-four)
- [Tickets and parallelism](#tickets-and-parallelism)
- [Status digest, no spam](#status-digest-no-spam)
- [Failure handling](#failure-handling)

## Rule
Neonyne directs the game (what, publish/spend/delete/canon go/no-go; asset final is independent-QC-decided). The coordinator
(main agent) owns how agents are used. Never ask Neonyne how many
agents, which roles, or whether to parallelise — decide, briefly say
the plan in one line, and run it. "Use more agents" / "speed" from
Neonyne means raise parallelism within the caps below, not a request
to manage the team.

## Coordinator decides
- **Count by dependency graph, not by habit:** 1 agent for a single
  sequential ticket; 2–5 for independent tickets/files; up to ~12
  only for wide independent sweeps (research, audits, asset batches
  with disjoint files). Beyond ~12 coordination waste beats speed.
- **Roles per ticket:** implementer always; reviewer independent for
  anything non-trivial; security only when flagged (secrets, publish,
  downloads, licences); playtester for playable milestones; designer
  for roadmap/canon sync; gardener/improver in background batches,
  never blocking the critical path.
- **Specialist teams** (Neonyne, 2026-12-26; tables `SKILL.md` §7,
  detail `teams.md` + `art-team.md`, briefs `templates/roles.md`):
  Art (Descriptor→Concept→Makers→Consistency→QC→Integrator→Playtest),
  Code (Spec→Implementers→Reviewer→Integrator→Playtest),
  Level (Descriptor→Greybox→Playtest→Dressing→QC),
  Story (Canon check→Writer→Continuity→Integrator→Playtest),
  Audio (Descriptor→Concept→Composer+SFX→Consistency→QC→Integrator→Playtest; agents can't hear, Neonyne's ears decide),
  QA (Planner→Runner→Triager→Reviewer; never fixes own findings),
  Release (Builder→Security→Device→Publisher; explicit go to send),
  Improver (Scout→Ideator→Challenger→Prototyper→Handoff→Verifier;
  cross-cutting ideas/improvements for the other teams, background
  capacity, max 3 ranked proposals per cycle, owning team decides
  adoption — never blocks the critical path or implements in
  another team's domain).
  Maker never checks their own work; coordinator assigns teams/roles
  without asking Neonyne.
- **One integrator** merges, compiles, resolves conflicts, owns the
  status digest. Parallel writers get disjoint files; overlapping
  code gets branches/worktrees or sequencing, decided by coordinator.
- **Decision quality:** use `agent-decision-protocol.md` for research, option comparison, evidence language and the independent reviewer's challenge checklist. The coordinator records why the selected approach is the smallest reversible change that meets acceptance.
- **Briefs are self-contained:** ticket, acceptance, files in/out,
  skills to read by name, evidence required, stop conditions.
  Subagents never inherit chat context — put facts in the brief.
- **Auto-merge skills:** per canonical rule in `SKILL.md` §0.

## Gates: only four
Stop and ask Neonyne only for:
1. **Verdict** — look/feel/story/design choice only he can judge
   (show concrete options/pictures prepared in advance).
2. **Publish/send** — GitHub *release*, APK send, store, outreach:
   explicit go each time, per channel/version. (Source auto-upload to
   `iNeonyne/Eclipsia` hourly/after milestones is standing-authorised
   after gitleaks; that is backup sync, not a release.)
3. **Spend** — paid tools/assets/services, plan-heavy waves beyond
   the agreed scope.
4. **Delete/scope** — deleting work, scrapping/changing locked
   canon or direction, resuming stopped building.
Everything else inside approved scope: decide and proceed. A "stop /
hold / don't build" from Neonyne overrides everything immediately.

## Tickets and parallelism
- Approved roadmap = approved tickets. Coordinator slices milestones
  into tickets (goal, acceptance, files, dependencies, evidence,
  rollback) without asking per ticket.
- Pipeline by default: start each ticket when its dependencies land;
  barrier (wait for all) only for dedupe, cross-comparison, counts,
  or frozen-set merges.
- Review up front to avoid fix cycles; iteration budget 3 rounds per
  ticket, then coordinator re-scopes/splits or brings Neonyne one
  clear choice — never silent loop-until-green.
- Scripted checks (tests, validators, screenshots, status refresh)
  over agent re-reading; no polling loops.

## Status digest, no spam
- One short digest per milestone or when Neonyne asks: done / running
  (count + what) / blocked (named blocker) / next / decisions needed
  (max 3, options prepared). Label version, local vs published,
  placeholder vs production, candidate vs final.
- No per-agent progress pings. Blockers that need a gate decision are
  raised immediately with options; everything else waits for digest.
- STATE digest at top of roadmap doc 06 stays the durable record;
  chat digest mirrors it, never contradicts it.

## Failure handling
- Failed agent/ticket: coordinator retries once with corrected brief,
  reassigns, or splits — Neonyne hears about it in the digest with
  what changed, not as a request to manage it.
- Unknown outcome of an irreversible action: stop, verify state,
  report plainly; never repeat blindly.
- Licence/build/device blockers: state exact blocker, what was
  proven, what is unproven, and the cheapest unblock option.
