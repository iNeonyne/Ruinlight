# Eclipsia Ch1 audio audit — 2026-12-26 (audio team)

Status: **production candidate, NOT final.** 0 audio files are final:
Neonyne listening verdict, POCO speaker/headphone mix test, and
in-context fatigue/telegraph-blind-listen checks are still pending.
Agents cannot hear; everything below is measurement + wiring proof.
No publish. Skills: `eclipsia_game_dev` (soundtrack-deep-merge,
atmosphere-input-audio-merge), `game_making_workflow/teams.md` audio
team. SPEC: `ruinlight-design/chapter1-assets/SPEC.md` §6 (G-01,
H-01..H-12, H-13 folded). Prior QC: `QC-UI-AUDIO.md` (PASS candidate).

## Inventory vs SPEC (111 files, 12 MB)

| Set | Files | SPEC | Note |
|---|---|---|---|
| G-01 West track | 5 stems | 1 track, stems | explore/combat/boss/sanctuary/close, 72 BPM, 8 bars, 26.667 s each |
| H-01 UI | 7 + save + unlock | move/confirm/cancel/advance/choice/skip/unlock/save/denied | complete |
| H-02 Movement | 22 | 6 surfaces ×3, dash ×2, landing/skid | complete |
| H-03 Dual Blades | 9 | swing×4 hit×4 finisher | step-in sound missing (deviation) |
| H-04 Dawnbrand | 4 | cast/arc/impact/ready | complete |
| H-05 Feedback | 12 | 12 named | complete |
| H-06 Enemies | 20 | 4 roles ×5 | complete |
| H-07 Boss | 8 | rise/3 telegraphs/slam/sweep/stagger/defeat | banner-shroud cloth missing (deviation) |
| H-08 Sanctuary | 9 | hum/resonance/assembly/heal/cleanse/menu×2/secured/repair-confirm | candles folded into hum |
| H-09 World | 7 | pool/gate×2/pickup/level-up/interact×2 | complete |
| H-10 Battlefield | 1 × 60 s | 60–120 s + boss-arena variant | boss variant missing (deviation) |
| H-11 Briarford | 3 × 40 s | day/hearth/night | complete |
| H-12 Road/ruins | 2 × 40 s | road, ruins/graves, approach | graves/ruins combined into road loop (deviation) |

Original numpy synth, seeds/triggers/visual twins/licence in
`Assets/Audio/audio_registry.json`. No samples, no voices (text
dialogue only), no FMOD/Wwise, free/local only. Timbeaux SFX /
Music For Your RPG packs: listed in `Docs/THIRD_PARTY.md`, **not
downloaded, not used** — licence/fit unverified until downloaded
and checked; current set needs neither.

## Loudness / loops (ffmpeg ebur128, all 13 loops, 2026-12-26)

Music target −18 ±2 LUFS, −1 dBTP: explore −18.2/−5.9, combat
−17.0/−3.3, boss −18.1/−4.4, sanctuary −18.1/−6.0, close
**−18.0/−9.4 after fix** (was −14.0 LUFS, 4 LU over target — would
jump on crossfade; −4.0 dB re-export, registry updated).
Ambience: battlefield −23.1, Briarford day −22.5, hearth −24.2,
night −26.7, road/ruins −23.0, Aldenmere approach −27.5,
sanctuary hum −27.8, corruption pool −25.3 LUFS (≈5–9 LU under
music; approach/hum may be inaudible on POCO speaker — device check).
Summed stems at unity clip (explore+boss TP +0.7); at in-game music
volume 0.45 worst triple-sum TP −4.8 dBFS, plus priority duck to
35% — safe by construction. **No DSP limiter exists or is claimed.**
Loop seams: worst −33.1 dBFS sample delta (validator, all 13).
Formats: 48 kHz; loops stereo Vorbis 160 kbps streaming import;
one-shots mono WAV, decompress-on-load PCM import.

## Wiring (ProductionAudio)

Found: only 10/111 clips copied to `Resources/Production/Audio`
(the only path ProductionAudio loads) and 6 call sites — 101 clips
could never play. Fixed:

- All 111 clips byte-copied to Resources with fresh GUIDs
  (validator-enforced byte-identical). Cost: +12 MB in build
  (5.6 MB WAV PCM + 5.3 MB OGG); Addressables migration is the
  later fix, not done here.
- Import `normalize: 1 → 0` on all 222 audio metas so authored
  loudness tiers survive import (unverified in-editor).
- `ProductionAudio` v2: 12-voice pool with 3 priority-reserved
  voices (telegraphs can't be stolen by footsteps/UI), pitch-jitter
  variant rotation, 1-bar (3.333 s) equal-power music crossfade,
  2 s ambience crossfade, priority duck 35%, dialogue duck 55%,
  perceptual Music/SFX/Ambience volume API (no settings UI yet),
  pause handling, honest candidate labelling (was "[FINAL]").
- New hooks in GreyboxBootstrap: battlefield ambience at start,
  dialogue duck, dash variants, blade-hit variants (was fixed
  hit_1), enemy defeat, player hit / heavy hit (priority), death
  transition (priority), boss defeat + sanctuary-stem crossfade,
  sanctuary secured tone. **19/111 clips now wired.**

Still unwired (candidate, needs owner events — not faked):
combat/boss/close stems + zone ambience switching (no music-state
machine), footsteps (no surface/step event), swing whiff (no
swing-started event in CombatTickResult), enemy role telegraphs
beyond frontline (SyncEnemyViews hardcodes frontline), boss
telegraph/attack SFX, UI/dialogue SFX (DialogueBox/HUD hooks),
repair/low-HP/level-up/pickup/interact/gate, sanctuary hum/pool
proximity loops, volume sliders UI, DSP limiter.

## Proof

- `python3 Tools/validate_audio.py` — 15/15 PASS (registry/files/
  WAV peaks/OGG seams/Resources byte-identity/meta/GUIDs/call-site
  keys/LUFS record). Wired into `run_validators.py`:
  **80/80 checks, 5 validators PASS**.
- `bash Tools/run_self_tests.sh` — all assemblies compile
  (Gameplay + Presentation incl. new audio code), **20/20 suites
  PASS, ALL GREEN**.
- Not proven: audibility/taste/motif, telegraph distinctness,
  fatigue, POCO speaker vs headphones, in-game mix under combat,
  import-normalize behaviour in editor. Those close candidate →
  final, with Neonyne's ears.
