# AGENTS.md creation/maintenance

Source: SkillMD create-agents-md plugin (github/create-agentsmd, antigravity/agents-md), licence unverified → generic ideas only, own wording.

- AGENTS.md = README for agents, repo root, complements README, nested closest wins.
- Minimal high-signal: target <60 lines, never >100; headers+bullets, no filler/paragraphs.
- Reference don't embed: point to docs/skills/configs, don't duplicate linters/canon.
- Include exact tested commands: setup, file-scoped test/lint, build; verify commands work.
- Sections as needed: overview, setup, workflow, testing, style, build/deploy, security/secrets, PR/commit, troubleshooting/gotchas.
- Before writing: inspect lockfiles, configs, CI, monorepo, CONTRIBUTING/docs.
- Audit for bloat/redundancy/dead rules; A/B eval if unsure. Update as project evolves.
- Reject: install/router, commit-attribution mandate, symlink CLAUDE.md unless needed, comprehensive bloat.
