# Eclipsia dialogue game format

> **Placeholder implementation (2026-12-26):** `DialogueBox.cs` (IMGUI)
> uses the HUD 1920×1080 match-0.5 scale: box width min(72% safe area,
> 1240 ref px), height 232 ref px, body 34 ref px, typewriter 55 cps,
> gold speaker plate, stage italic/no plate, choices above the box,
> Skip always visible, sim paused + combat HUD hidden while open.
> The 2400×1080 numbers below are the production design reference;
> reconcile at the uGUI/POCO actual-size pass. Line/choice/trigger
> budgets are identical in both.
How authored Ink dialogue fits the game: box size, line length, choices,
and the trigger that starts each knot. This is the contract between
writing (`chapter1.ink`), the validator
(`~/workspace/Eclipsia/Tools/validate_dialogue.py`), and the Unity
dialogue UI. Text only, no voice acting. Fixed authored story: choices
are acceptance verbs, never branching canon.

- Source: `chapter1.ink` beside this file, compiled with inklecate
  1.2.1 (MIT; `~/workspace/tools/bin/inklecate`, recorded in
  `~/workspace/tools/APPS.md`) to `chapter1.json` for Unity import.
- Gate: `python3 ~/workspace/Eclipsia/Tools/validate_dialogue.py`
  must PASS before a dialogue change is integrated. It compiles to a
  temp file only; it never rewrites the shipped `.json`.
- Status labels: dimensions below are the design reference, to be
  verified at actual size on the POCO (landscape, punch-hole, gesture
  bar) before being called final. The validator's character limits are
  a proxy for pixel fit, not a substitute for that device check.

## The box (landscape POCO)

Reference canvas 2400×1080 (20:9), scaled to the device; all numbers
below are reference pixels at that canvas.

| Element | Spec |
|---|---|
| Safe area | Keep box and choices inside L/R inset 64 (notch/punch-hole side gets the larger system inset if bigger), bottom inset 40 (gesture bar), top 48. Never under the camera cutout. |
| Dialogue box | Width 80% of canvas (1920), centred in the safe area; height 272 (≈25% of screen height); bottom edge 40 above the safe-area bottom. Dark translucent fill (≈88% opacity) so the scene stays present but text contrast holds on bright ground. |
| Text column | Left inset 56 inside the box, width capped at 1420 (≈55–60 chars/line at body size). The remaining right zone holds the advance prompt (and a speaker portrait later, if one is approved — not required now). Short measure is deliberate: full-width prose walls do not scan on a phone. |
| Body text | One body face (free/OFL, glyph coverage checked per locale), 44 px, line height 56, max **3 lines** per box. White on the dark fill, target contrast ≥7:1; colour never carries meaning alone. |
| Speaker plate | Name plate overlapping the box's top-left edge (left inset 48, height 64, min width 280, grows with the name). Name in label size; a per-character accent colour may edge the plate, but the name text itself is always present. |
| Stage lines | `#speaker:stage`: **no plate**, italic, slightly muted, same box and measure. Stage text is narration/action, never spoken; do not put quotation marks in it. |
| Advance prompt | Small chevron/dot at the text column's bottom-right, shown only when the line is fully revealed. Whole-pixel motion only (pixel-art UI rule). |

### Line length limits (validator-enforced)

| Limit | Value | Why |
|---|---|---|
| Max chars per box line | **100** | ≈2 lines at the capped measure; the 3rd line is reserved headroom (see localisation). |
| Warn | **>90 chars** | Long lines slow the typewriter and squeeze localisation. Split or trim. |
| Max words | **18** (warn ≥17) | One breath / one beat per box; keeps tap cadence even. |
| Soft cap per knot | 24 box lines (warn) | One uninterrupted sequence before gameplay resumes; longer scenes split into knots with a gameplay beat between. |

Chapter 1 today: 103 box lines, longest 94 chars / 18 words (one
warning). That is the intended shape — mostly short lines, rare long
ones, never a wall.

## Tags every line carries

```ink
=== ch1_wake ===
White light. Wind. Banners that do not move. #speaker:stage #id:ch1_wake_001 #trigger:game_start
Damage. #speaker:elyra #id:ch1_wake_002
```

- `#speaker:<id>` — exactly one per spoken/stage line. Known Ch.1 ids:
  `elyra`, `nia`, `maren`, `alba`, `stage`. Plate names: Elyra, Nia,
  Maren, Alba; `stage` shows no plate. A new speaking character needs
  a registry entry here (and a scope-budget check) before use.
- `#id:<stable_id>` — exactly one per line, unique file-wide,
  `ch<chapter>_<scene>_<nnn>`. IDs are forever: never reuse a retired
  ID, never renumber to close a gap. Localisation, backlog, seen-state
  and save flags key off these IDs, not off text.
- `#trigger:<event>` — exactly one per knot, on the **knot's first
  dialogue line** (a tag-only line after the header is also accepted;
  tags on the header line itself are invalid Ink). Lowercase
  snake_case, unique per file. See the trigger table below.
- No other tag keys. The validator fails unknown keys so a typo
  (`#speker:`) cannot silently drop a plate or an ID.

## Choices

- **Max 3 simultaneous choices**; each **≤32 chars** (warn >24), one
  short verb phrase ("Accept the name"). Fixed story: a choice is the
  player performing the authored beat, not branching it. Every choice
  reconverges immediately (gather) unless a later design decision says
  otherwise.
- Buttons stack above the box, right-aligned to the box edge: width
  min(760, 42% of safe width), height 76, gap 16 — comfortably above
  minimum touch target, thumb-reachable in landscape grip, clear of
  the punch-hole and gesture bar. Max 3 keeps the stack inside the
  screen above the 272-high box.
- One-shot choices (`*`) for story segments played once; sticky (`+`)
  only for repeatable hub talk. Ch.1 has one one-shot choice:
  `[Accept the name]` in `ch1_naming`.
- Choices appear only after the preceding line finishes revealing.
  Skipping a choice segment applies the authored default (Ch.1: the
  name is accepted) — a skip can never soft-lock a story flag.

## Triggers: one knot = one game segment

The game does **not** play the Ink story end to end. Each knot is one
dialogue segment **ending in `-> DONE`**: the game event in the table
diverts the story to that knot (by trigger), the box sequence plays,
`DONE` ends the segment, and gameplay resumes until the next trigger.
No knot diverts into the next segment — pre/post-fight beats such as
the boss intro/outro are separate triggered knots with gameplay
between them. The validator enforces DONE-termination for Chapter 1.

Rules for every segment:

- **Combat pauses.** Simulation, enemies, telegraph timers and the
  boss freeze for the whole segment; player input is locked except
  advance / choice / skip / auto. Dialogue never plays over live
  telegraphs. Camera holds its framing (slow authored push-in allowed
  later; no free camera).
- **Effects fire once.** The `#trigger:` identifies the segment on
  entry; gameplay effects (unlocks, flags, name set) apply at the
  timing in the table, behind a seen-flag in the single narrative
  store, so re-entering or skipping a segment never re-grants or
  re-charges anything. Saves happen at segment end / sanctuary, never
  mid-box.
- **Skip / auto / backlog.** Hold-to-skip (or a skip button) ends the
  segment and still applies its end effects once. Auto-advance is a
  player toggle, off by default: advance after reveal plus reading
  time scaled by line length. A backlog lists seen lines by speaker
  (stage lines included, italic) so a missed tap is recoverable.

### Chapter 1 trigger table

| Knot | `#trigger:` | Game event that starts it | Effect timing | Gate 1A greybox |
|---|---|---|---|---|
| `ch1_wake` | `game_start` | New game / chapter start; Elyra wakes on the Western Awakening Battlefield | Input locked, wake staging on entry | Fired |
| `ch1_first_fight` | `first_combat` | Tutorial remnants stir after the wake beat | Encounter armed on entry; enemies aggro only after the segment ends | Fired |
| `ch1_found` | `meet_nia_maren` | Scripted road encounter: Nia and Maren find Elyra | Nia/Maren join as followers after the segment | Fired |
| `ch1_sanctuary` | `sanctuary_resonance` | First sanctuary shrine resonance (Dawnbrand / Dual Blades assemble) | Unlock visual during the stage beats; Dawnbrand flag + save at segment end, once | Fired |
| `ch1_naming` | `name_accept` | Naming at the sanctuary, immediately after resonance | Name "Elyra" set on the `[Accept the name]` choice step; HUD/register name updates after the segment | Fired |
| `ch1_boss_intro` | `remnant_boss_intro` | Corrupted battlefield remnant rises on the causeway (lines `ch1_boss_001`–`005`) | Boss frozen during segment; health bar + combat unpause at segment end | Fired |
| `ch1_boss_outro` | `remnant_boss_outro` | Remnant defeated (lines `ch1_boss_006`–`010`) | Sanctuary-secured flag + save at segment end, once | Fired |
| `ch1_briarford` | `first_meal` | Alba's first meal in Briarford (herb run / register) | Recipe/register flags at segment end | Fired — proximity to `marker_alba` in Briarford, gated on naming + remnant done (`AlbaInteraction`); an early open-world visit fires nothing |
| `ch1_close` | `chapter1_close` | Night close; chapter end | Chapter-complete card + save when wired | Fired — chains onto `first_meal` ending (finished or skipped), autosave between scenes; returning to Alba recovers it if quit mid-close. No chapter-complete card yet; HUD objective shows chapter complete |

The boss is split intro/outro because pre- and post-fight lines cannot
play in one box sequence: the fight happens between the two segments.
The old single `ch1_boss` knot must not remain beside the pair; the
validator fails if it does.

## Typewriter and input

- Reveal at ≈45 chars/sec with short pauses on sentence punctuation;
  stage lines reveal at the same rate. A settings option makes reveal
  instant (accessibility / reduced motion) and a text-size option
  scales body text up (box height grows; the 3-line cap holds).
- **Tap 1 completes** the current line instantly; **tap 2 advances**.
  Taps anywhere on the box count; taps on choice buttons only choose.
  Debounce ≈150 ms so a double-tap cannot skip a whole line unread.
  The advance prompt appears only once the line is complete.
- Gamepad/keyboard mirror the same verbs (confirm = tap). No dialogue
  input may leak into combat: the advance tap that ends a segment does
  not buffer a dash/attack (input buffer clears on segment end).

## Localisation

- Budget **+30% expansion** over English source. That is what the
  limits buy: a 100-char source line localises to ≈130 chars, which
  fills the reserved 3rd line at the capped measure instead of
  overflowing; a 90-char line (the warn threshold) lands at ≈117 and
  stays comfortable. Choice buttons at 32 chars localise to ≈42 —
  button width above already allows it; keep choices verb-short.
- Strings externalise by `#id:`; a source-text change re-flags that
  ID's translations for review. Never build sentences by concatenating
  fragments. Pseudolocalisation (+30%, accented) must fit the box
  before any locale ships; RTL locales mirror plate/button alignment.

## Authoring checklist

1. One knot per game segment; `#trigger:` on its first dialogue line;
   knot ends `-> DONE` (never diverts into the next segment).
2. Every line: one known `#speaker:`, one unique stable `#id:`.
3. ≤100 chars / ≤18 words per line (aim ≤90); ≤3 choices, ≤32 chars.
4. No dead ends, no unreachable knots — the validator checks all of
   it, plus a clean inklecate compile and that speaker/id/trigger tags
   survive into the compiled JSON the runtime reads.
5. Run `python3 ~/workspace/Eclipsia/Tools/validate_dialogue.py`;
   PASS (warnings reviewed) before integration. A new speaker, a new
   trigger, or a limit change updates this file in the same change.
