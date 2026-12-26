# Batch 1 community merge (2026-12-26) — trailer production, community/Discord, devlog/social

Own wording, gaps only beyond `publishing-store-merge.md` (GitHub
storefront, trailer truthfulness/gameplay-first-3–5s/real captures, key
art, 10-second test, press kit, per-release checklist — not repeated).
Sources/licences/rejections in `THIRD_PARTY.md` (batch 1 entry).
No posting/publishing without Neonyne's explicit go per post/channel.

## Trailer production gaps

- Classify before cutting: teaser, gameplay trailer, launch/update
  trailer, store video, 15–30 s social cut, 6–10 s bumper are different
  deliverables; name the primary, derive cutdowns deliberately, never
  blind-crop the master.
- Freeze the filmed build: record commit/version, platform, capture date,
  resolution/FPS, known visual bugs; keep filming that snapshot while
  development continues.
- Make the build filmable: capture-only mode with deterministic seed/
  replay or scripted input, repeatable spawns, clean-feed toggle, HUD
  on/off variants, debug-overlay suppression, director camera logged
  whenever it differs from the player camera.
- Shot list on a beat map: measure music first; each shot gets purpose,
  viewer question, in/out points, audio hit; one complete action per
  shot — enter before wind-up, leave after payoff.
- Capture for the edit: several clean takes per beat with handles, wide
  context + readable mediums; audit hero animations frame-by-frame at
  reduced speed before building the edit around them.
- Provenance log per shot: shot ID, build, level/mode, HUD/camera/speed
  modifications, approval status. Any speed/damage/cooldown/behaviour/
  FOV change for filming is recorded and disclosed or the shot is dropped.
- Real slow motion only: slow simulation/time scale and capture extra
  frames; never frame-interpolate/stretch to imply smoother performance.
- Pixel-art capture: native resolution, nearest-neighbour/integer
  scaling, sprites checked on dark battlefield and light backgrounds,
  vertical cut keeps Elyra/shards/enemies/HUD readable without smoothing.
  Unity Recorder is editor-only — device footage still needed for
  performance claims. Free stack: OBS/FFmpeg/Kdenlive; avoid tools with
  company-licence limits when a free equivalent exists.
- Audio gate: game's own music/SFX preferred; rights documented for any
  external track; temp music removed before export; intelligible muted,
  phone speakers, headphones; ~−14 LUFS integrated, true peak ≤−1 dBTP
  for social/store masters.
- Accessibility: captions for speech/meaningful sounds, high-contrast
  short title cards, nothing essential by colour/audio alone, flashing/
  rapid-cut review.
- Review gates beyond the 10-second test: contact sheet of every shot,
  ffprobe/format check, loudness report, muted viewing, phone-size
  viewing, scrub/click-through (random entry points still read as gameplay).
- Reproducible archive: timeline/shot list, capture settings, music
  grid, decisions, source takes together — re-cut changes data and
  re-renders instead of starting from a flattened MP4.
- Hard rejects: paid trailer generators, AI/generated gameplay or
  establishing shots presented as world footage, stock footage, fake
  HUD/UI, unimplemented features, 120 FPS claims unless captured and
  substantiated on the claimed device/mode.

## Community / Discord gaps

- Purpose before channels: one sentence for who it's for, one outcome it
  moves (playtest feedback, demo downloads, follows); cut channels/
  rituals that don't serve it. Don't open a public community before
  there's something to playtest or follow — an empty server is a cost.
- Start minimal: rules/info, announcements, general discussion,
  clips/media, feedback forum, bug-report forum, private admin/mod log.
  Split a channel only when one demonstrably overflows.
- Onboard to a first action: rules acknowledgement, optional interest/
  playtester role, prompted introduction, one obvious help/bug route.
  Measure time-to-first-response, not member count.
- Moderation before the invite is public: Community features,
  verified-email verification, explicit-media filtering, AutoMod keyword/
  spam/mention rules to a private log, raid protection/CAPTCHA, slowmode
  for busy channels, least-privilege roles, 2FA for moderators.
- Incident rules written early: warn → timeout/mute → kick → ban,
  scam-DM warning ("we will never DM you first"), raid lockdown steps,
  who can pause invites. Consistency over severity.
- Protect attention: opt-in announcements role for routine posts;
  `@everyone` only for genuinely urgent all-member events.
- Close the feedback loop visibly: before/after when feedback changes the
  game, generic credit, standing "known issues / fixed from feedback"
  thread so reporting feels worthwhile.
- Participate before promoting elsewhere: follow each venue's
  self-promotion rules, contribute first, tailor posts. Never buy
  members/followers/views/engagement.
- Health metrics: returning members, answered-question rate,
  time-to-first-response, playtest sign-ups/completions, follows/
  downloads per post. Likes/member count are secondary diagnostics.

## Devlog / social gaps

- Sustainable solo rhythm: one short weekly capture session batched;
  derive one devlog note, one screenshot/GIF, one vertical clip from the
  same real moment; adapt caption/format per platform, never identical
  text everywhere. Frequency over polish; roughly an hour a week cap so
  marketing never eats development.
- Clip-folder habit: replay buffer/capture shortcut during playtests;
  emergent combat, bugs, before/after saved immediately, named by
  feature/date/build for later devlogs/trailers.
- Social clip shape: surprising/satisfying action within ~2 s, one
  mechanic/change clearly, captions for muted viewing, clean upload
  without another platform's watermark, one soft next step.
- Devlog shape: title names the change; visual first; what changed, why,
  one real problem/failed attempt, what's next, exactly one link/CTA.
  Honest process over hype; a quiet week is reported as quiet.
- Source from evidence only: commits, build notes, screenshots/clips,
  developer notes. Never invent progress, opinions, metrics, or player
  feedback. Drafts stay draft-only until Neonyne approves exact post +
  media. Where a platform attaches devlogs to the project page and
  follower feeds (e.g. itch.io), prefer that over a separate blog.
