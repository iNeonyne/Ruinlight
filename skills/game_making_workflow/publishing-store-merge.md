# Publishing/store selective merge (2026-12-26, gaps only)

Storefront/trailer/press preparation. Release gate, explicit-go
rule and placeholder/production labelling in SKILL.md stand and
are not repeated. Preparing assets is agent work; publishing
itself always needs the user's explicit go per version/channel.

- Channel staging: GitHub is the storefront until the user
  chooses otherwise — README + release notes do the store-page
  job (hook line, real screenshots/GIF, what's playable now,
  version, known limits). Steam wishlist/tags/festivals and Play
  ASO do not apply yet; don't build assets for an unchosen
  channel.
- Separate go per channel: GitHub release, APK send, store
  submission, trailer/press posting, social post each need
  their own explicit go for that version and channel. A past go
  (e.g. v0.1.0) never carries forward.
- Screenshot truthfulness: every public screenshot is real
  gameplay from the exact build being released, at phone
  aspect/settings players get; no renders, concept art,
  placeholder/debug UI, or features not in that build. Generated
  art that isn't in the game never appears inside a screenshot
  frame.
- Screenshot set: first three show what the player does (shard
  combat, dash, skill/ultimate), then variety (area, boss/big
  moment, UI/HUD in context); no title/menu-only shots leading.
  Optional short captions must not cover gameplay; check
  readability at thumbnail size and on light backgrounds.
- Trailer: gameplay within first 3-5 seconds, no logo-first
  opening; ~30 s cut for mobile/social (hook -> core mechanic
  -> world -> boss moment -> title + where to get it), longer
  only if a channel needs it. Real captures and real game audio
  only — no AI-generated video, no upscaled/smeared footage;
  captions for key beats; export 16:9 and 9:16 from same edit.
- Key art / icon: same pixel style family as the game — a
  painterly capsule for a pixel game reads as bait. One focal
  point, logo readable at smallest size; zoom 200% checking
  hands, faces, text, edges for fused/melted/pseudo-letter
  artefacts before it ships anywhere.
- Copy: first line says what the player does plus the hook, in
  plain words, no empty hype adjectives. Feature list specific,
  only claims what the released build contains (no unshipped
  chapters/skills); mention accessibility/options that actually
  exist; fill any AI-use disclosure honestly and keep it updated
  when assets change.
- 10-second test: show README/store page to someone who doesn't
  know the game for 10 seconds; if they can't say what you do
  in it, fix the first screenshot and first line before
  anything else.
- Lightweight press kit (only at a public milestone the user
  approves): logo, unwatermarked hi-res screenshots, trailer
  link + downloadable file, one-paragraph and fuller
  description, fact sheet (genre, platform, version, release
  state — no price/monetisation claims), contact. Outreach, if
  ever approved, personalised per outlet, one follow-up maximum.
- Scaled launch timeline: per-release checklist, not a
  12-month countdown — freeze build -> capture screenshots/
  trailer from that build -> draft notes/copy -> user go ->
  publish -> watch crash/blocker reports with hotfix-or-rollback
  decision ready. Play-specific items (listing character limits,
  512x512 icon, 1024x500 feature graphic, IARC age rating,
  privacy policy, data-safety form, internal-testing track,
  clean-install check) sit parked in the checklist and activate
  only if the user chooses Play; account creation, payment and
  terms acceptance are always the user's actions, never an
  agent's.
- Reject: pricing/sale strategy, IAP/ads/monetisation
  assumptions, wishlist/festival/social-blitz programmes,
  review/refund management, Godot factory tooling/generation
  dependencies, router/install steps.
