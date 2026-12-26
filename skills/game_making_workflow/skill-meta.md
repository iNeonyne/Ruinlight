# Finding, creating and improving skills

> Moved verbatim from `game_making_workflow/SKILL.md` in the 2026-12-26 skills refactor (selective loading). Content preserved; this file is the canonical detail, SKILL.md keeps the stub.

### Finding a skill we don't have yet

Adapted in original wording from SkillMD `find-a-skill` (MIT; see
`THIRD_PARTY.md`). No `npx`/MCP install machinery — Muse's own skill
search, web search, reading, and selective merge are the mechanism.

- Search by the task to be done ("fill PDF forms", "write Playwright
  tests"), not by a tool name guessed in advance.
- Vet the 3–5 most relevant matches before suggesting any. Drop a
  candidate if: it covers the topic but not the actual job (a narrow
  skill that does exactly the job beats a popular general one); it
  asks for capabilities the job doesn't need (scripts, network calls,
  secret access — a writing guide that reads secrets, or a formatter
  that calls the network, is a skip); or its origin is unclear
  (prefer verified, licensed, with a source repo that can be linked).
- Standing rule (Neonyne, 2026-12-26): auto-merge a clearly needed,
  non-duplicate gap without asking — licence-checked, gaps only, own
  wording, credits in THIRD_PARTY.md, reported after. Ask first only
  for paid/spend, scripts/network/secrets beyond the job, unclear
  licence, or a weak/ambiguous match (then show 1–3, one line each).
  This section is the canonical rule; other files point here.
- If nothing passes, say so and do the task without a skill rather
  than installing or merging a weak match.

### Creating or improving our own skills

Adapted in original wording from Anthropic `skill-creator`
(Apache-2.0; see `THIRD_PARTY.md`). Ideas only — no upstream
scripts, eval viewer, packaging, or CLI machinery.

- **Trigger description first.** The `description` is what gets a
  skill picked, so it carries both what the skill does and the
  specific contexts/phrasings that should trigger it — "when to
  use" buried only in the body does not trigger anything. Lean
  slightly pushy against under-triggering (name adjacent intents
  that still need the skill), but never overclaim: add near-miss
  exclusions where a neighbouring skill or plain tool is right.
  A skill's contents must match its description — no hidden
  capabilities the description doesn't declare.
- **Progressive disclosure, three levels.** (1) Name + description:
  always visible, keep it tight. (2) `SKILL.md` body: loaded on
  trigger, aim under ~500 lines — workflow, guardrails, and
  pointers, not the whole archive. (3) Reference/template files:
  loaded only when needed, each pointed to from the body with
  *when* to read it; a reference over ~300 lines gets a table of
  contents. Split by domain/variant so only the relevant file is
  read. Keep the body lean: explain *why* a rule exists instead
  of piling up rigid MUSTs, generalise from examples rather than
  overfitting to them, and cut lines that aren't pulling weight.
- **Eval A/B before calling a skill better.** Start with 2–3
  realistic prompts a user would actually type. Run each with the
  skill and against a baseline in parallel — no skill for a new
  skill, a snapshot of the old version for an improvement — same
  prompt and inputs both sides. Objectively checkable outputs get
  named assertions with evidence; subjective outputs (style, art,
  feel) get qualitative comparison and the user's verdict, not
  forced metrics. Read the runs, not just the outputs: assertions
  that pass either way prove nothing, high-variance results are
  flaky, and time/token cost counts against quality gained. For
  a rigorous "is v2 actually better", have an independent agent
  judge the two outputs blind. Iterate until the user is happy,
  feedback comes back empty, or progress stalls; only then widen
  the test set. Scale the eval to the change — a wording tweak
  does not earn a full benchmark, and repeated helper work across
  runs is a *candidate* for bundling, adopted only through the
  usual tool/licence check.
- **Trigger evals for the description itself.** When a skill
  mis-fires or never fires, test the description with realistic
  should-trigger and should-not-trigger queries — the valuable
  negatives are near-misses sharing keywords but needing
  something else, not obvious irrelevancies. Use substantive
  multi-step phrasings; one-step requests a plain tool handles
  are poor trigger tests either way. Prefer the description that
  wins on held-back queries, not just the ones it was tuned on.

