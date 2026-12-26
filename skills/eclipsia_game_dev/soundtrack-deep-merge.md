# Soundtrack / music deep gaps (2026-12-26 selective merge)

Own wording, gaps only. Existing rules win: score-as-data stems/bar-line
crossfade, region+Elyra+god motifs, seamless loop + tail wrap, phone check,
stingers separate, silence valid (`atmosphere-input-audio-merge.md`); −18
LUFS ±2 / −1 dBTP, perceptual sliders, adaptive hysteresis
(`ui-systems-specs.md`); no voice acting, no FMOD/Wwise, free/local only,
original music, no composer/game imitation. LMMS 1.2.2 + Audacity + ffmpeg
installed (`~/workspace/tools/APPS.md`); agents cannot hear — measurements
plus Neonyne's ears decide.

## Contents
- Cue sheet first
- Leitmotif architecture
- Region / god / boss themes
- Adaptive structure choice
- Fatigue and frequency space
- Mixing / mastering for mobile
- LMMS workflow (agents-only)
- Stem delivery spec
- QA gates
- Rejected

## Cue sheet first
- Before composing: one row per cue — stable ID, game state/place, technique
  (loop/layers/resequence/stinger/silence), bars, tempo, meter, key/mode,
  exit points, allowed next cues, intensity layers, motif used. The sheet is
  the contract; a track without a row is not started, a state without a row
  is a design hole (silence must be chosen, not defaulted).
- Music map covers every state: title, sanctuary, exploration per region,
  tension, combat, boss (per phase), victory/defeat, dialogue, cutscene,
  menu/pause (duck or thin, never restart), death→sanctuary return.
- Brief per cue: emotional job in one sentence, what the player is doing,
  reference = mood words only (never "like <named game/composer>").

## Leitmotif architecture
- Motif = 4–8 notes, distinctive interval shape, singable, survives major↔
  minor and re-instrumentation; test hummed and at phone volume.
- Transformation toolkit, one change at a time so recognition survives:
  mode flip, rhythm stretch/compress, inversion/fragment (first 3 notes),
  instrument swap, harmony recontextualise (same notes, darker chords),
  tempo/ register shift. Corruption = motif detuned/fragmented/wrong-note
  variant — never a new unrelated theme (mirrors entity mimicry rule).
- Motif registry: Elyra (core), Nia (warm, returns wrong in mimicry cues —
  musical tell, never true-return arrangement), Maren, sanctuary/table,
  church, entity (absence/detune, not a tune), each god/region. Registry
  row: notes, home key/mode, allowed transformations, forbidden uses
  (e.g. Elyra full theme only at earned beats, not every combat).
- Theme earns its full statement: fragments early, full arrangement at
  story payoff (finale freedom, epilogue table). Spending it early is a
  pacing bug, same as reveal guards.

## Region / god / boss themes
- One harmonic home per region (mode + signature interval/instrument),
  derived from region identity: West grief/warmth, South life/badlands,
  East craft/endurance, North memory, Center broken/sparse. Shared Threnos
  root: every region theme contains a fragment of one old shared motif —
  Exodus audible; regions drift from it, Center keeps it ruined.
- God themes = region theme through that god's philosophy (Protector
  consonant resolution, Purist unresolved/sterile), not 8 unrelated tracks.
  God death = theme permanently altered in region cue afterwards
  (Ashkar: warmth instrument removed; Morvain: thaw, etc.) — cleansing/
  death audible in exploration, matching visible region change.
- Boss: intro sting → phase-1 loop → build segment → phase-2 loop (same
  motif, added layer/tempo feel, phase change on bar line at decision
  boundary, mirroring boss design) → defeat resolution into sanctuary/
  exploration, never hard cut. Boss motif quotes region/god motif twisted;
  optional bosses reuse family with one signature twist (budget).
- Sanctuary cue is the emotional home: table/soup motif, sparsest
  arrangement, the one players hear most — fatigue-test it hardest.

## Adaptive structure choice
- Vertical layering when intensity changes inside one state (combat
  escalation); horizontal resequencing when material itself changes
  (explore→combat, region crossing); stinger for one-off events on next
  beat/bar; silence/ambience-only where dread or grief needs it.
- Transition table in cue sheet: every from→to pair has exit point +
  bridge (fill, riser, downbeat sting, 1-bar crossfade) — no undefined
  jumps; worst-case transition tested (boss death mid-bar, pause, death,
  fast travel, dialogue interrupt).
- Intensity parameter from pacing table (existing), smoothed + hysteresis;
  layers enter/leave over whole bars, removal slower than addition
  (combat ends musically after it ends mechanically, briefly).
- Tempo feel changes via layer density/subdivision, not actual BPM jumps
  mid-loop (stem sync); real tempo change only at segment boundary.

## Fatigue and frequency space
- Exploration loops heard for hours: texture/rhythm over hooks, melody
  sparse or absent in base layer, variation segments (A/B/A′) and
  occasional rest bars; hook density budgeted per cue in sheet.
- Leave frequency space for SFX/dialogue: music midrange thins during
  combat/dialogue states (arrangement, not just ducking); telegraph and
  hit sounds own their band — checked in worst-case mix, not solo.
- Repetition audit: loop length vs expected dwell time per area; short
  loop + long dwell = add segment or thin arrangement, never just louder.

## Mixing / mastering for mobile
- Mix order: arrangement/levels first, EQ second, compression last;
  fix masking by removing/revoicing a part before carving EQ.
- Mono compatibility check mandatory (phone speaker): lead, bass line and
  motif audible in mono at low volume; stereo width is decoration only.
  Bass carries harmonic information above sub range (small speakers have
  no sub) — sub is weight for headphones, never the only root.
- Master chain: gentle bus compression → limiter as safety only (existing
  −18 LUFS ±2, −1 dBTP); loudness matched across cues so state changes
  don't jump volume; per-cue integrated + short-term loudness recorded.
- Reference check on POCO speaker + cheap earbuds + headphones; anything
  judged only on studio-ish playback is unjudged. Agents report
  measurements; Neonyne listening verdict closes the cue.

## LMMS workflow (agents-only)
- Song plan as data first (JSON/text: tempo, key, sections in bars, motif
  notes, chord progression, parts, automation moves) → build .mmp →
  headless render (`lmms --allowroot`, TMPDIR inside tools/apps per
  APPS.md) → measure (ffmpeg loudnorm/astats: LUFS, true peak, seam,
  per-section levels) → fix plan, re-render. Plan is source; .mmp is
  build artefact; never hand-edit rendered audio to fix composition.
- Deterministic: fixed seed for any generated part, render-twice diff for
  repeatability when procedural elements used.
- Licence-safe sounds only: LMMS built-in synths/factory samples,
  FreePats CC0, GeneralUser GS (free any use) — each SoundFont/sample
  recorded in THIRD_PARTY with licence before use; no ripped/unknown
  samples, no paid packs, no AI-music service output without licence +
  Neonyne go.
- Change every 8 bars in long cues (part in/out, pattern swap, chord,
  automation move) so loops don't feel static; automation (filter/swell)
  authored in plan, not improvised.
- Audacity for surgical edits (seam trim, tail wrap, stinger cut);
  ffmpeg for loudness/loop checks and format conversion. Vorbis for
  music stems (existing import rule), loop points sample-exact.

## Stem delivery spec
- Per adaptive cue: stems same length/tempo/start, named
  `cueid_stem_role.ogg` (pad/bass/lead/percussion/texture), plus full mix
  reference, cue-sheet row, plan file, loudness report. Stems start at
  same scheduled dspTime, identical loop length (existing Unity rule);
  alignment re-checked after several loops in engine.
- Stem count budgeted (decode/memory): default ≤5 per cue; extra stem
  needs justification in sheet. Inactive stems paused, not silent-playing.
- Versioned: re-render bumps cue version in sheet; old stems tombstoned,
  never silently overwritten (save/quest ID discipline applied to audio).

## QA gates
- Seam: loopcheck (length = bars×240/BPM s, seam click/level diff,
  10-loop listen/measure), tail reverb wrapped not truncated.
- Harmony check: every note against cue key/chords in plan (script),
  motif notes match registry exactly unless transformation declared.
- State sweep: every cue-sheet transition exercised in engine or harness;
  undefined transition = fail. Pause/background/death/fast-travel during
  each cue type.
- Fatigue: sanctuary + each region exploration looped 15 min at gameplay
  volume; annoyance notes are defects with severity.
- Honesty label: agent-measured vs Neonyne-heard stated per cue; no cue
  called final on measurements alone.

## Rejected
FMOD/Wwise adoption, paid DAW/sample/AI-music services, synth vocals/
voice acting, genre-template packs (dubstep/lofi/chiptune defaults —
16-bit console style only if Neonyne chooses it), sibling-skill installs/
scripts wholesale, streaming loudness targets, sub-only bass, melody-
dense exploration loops.
