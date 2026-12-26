# Skill spec — <name>

- ID: `skill_<slug>` · Slot: Normal 1/2/3 / Ultimate (exactly 3 + 1; no
  fourth slot, no extra button)
- **Element (permanently fixed):** <one element> — no swapping, no
  manual weapon switching; activation auto-transforms the crystal form.
  Corruption is not an element.
- Crystal form: · Unlock source/beat: (e.g. Dawnbrand Arc wakes via
  sanctuary/relic/remnant resonance in Ch.1 — not protecting Nia;
  Cinder Halo Ch.2 is the first protection choice) · Tree nodes:

## Activation
- Input (semantic action), targeting/soft auto-aim, range/area:
- Startup/active/recovery (60 Hz sim ticks), cancel rules, hit profile
  (one hit per target per swing where applicable), combo routes in/out:

## Resources — kept separate, never cross-paid
- Own cooldown timer: · Crystal repair energy interaction: ·
  Ultimate gauge interaction: (ultimate only: modest self-damage,
  never below 1 HP)
- Values status: approved / placeholder data (mark honestly):

## Effects & feedback
- Damage/status/control, weak/neutral/resisted behaviour, enemy reaction:
- Animation/VFX (fixed colour language per element), audio, HUD state:
- Upgrades (tree nodes; ultimate upgrades separate):

## Tests
- Valid/invalid activation, on-cooldown feedback, interrupted/cancelled,
  target lost, scene transition/death, save/load of unlock + timers,
  resource independence (cooldown ≠ repair ≠ ultimate):
