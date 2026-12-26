# Tool / package evaluation: <name>

Complete before adopting. Project rules still bind: free assets/packages
only unless the user explicitly approves a paid exception; store-bought
or Asset Store files stay out of the public repository even when free,
with re-acquisition documented.

- **Name / exact version, tag, or commit:**
- **Official source:** <URL — upstream, not a mirror>
- **Licence:** <licence, attribution duties, commercial/paid terms>
- **Date checked:** <YYYY-MM-DD>
- **Maintenance:** <last release/commit, release cadence, open-issue
  health, maintainer count — as of the date checked>
- **Compatibility:** <engine versions, target platform/device, tested in
  this project? how>
- **Transitive dependencies:** <what else it pulls in>

## Need
- Problem it solves:
- Why built-in or already-installed tooling is insufficient:
- Alternatives considered (including native/do-nothing): <with why not>

## Risk
- **Security / supply chain:** install scripts, native binaries, network
  calls, telemetry/analytics, accounts/API keys, permissions, update
  channel, signing/provenance.
- Known issues/limitations:
- Data ownership: does it own canon, combat rules, save format,
  progression, or gates? (Must be no.)
- Integration cost: <setup, learning, code/assets that would depend on it>

## Fork check (only if adopting a fork)
- Upstream activity vs fork activity:
- Fork delta: <what the fork changes and why upstream lacks it>
- Who maintains the delta when upstream moves on:
- Licence compatibility of the delta:

## Removal plan
<How it is uninstalled/rolled back: files, settings, data migration,
fallback behaviour. Pin the version; upgrade one package at a time with
compile/test/screenshot regression.>

## Decision
- **Verdict:** REJECT | EXPERIMENT (throwaway, named expiry) | ADOPT
- **User approval:** <required for paid/licence-restricted/cloud/account
  deps; name + date, or "not required — free, local, no telemetry">
- **Provenance record:** <where licence/source/version/modifications are logged>
