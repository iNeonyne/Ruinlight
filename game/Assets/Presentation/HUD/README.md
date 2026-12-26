# Touch HUD — Framework V2 ticket B + CF-2 crystal forms

Status: greybox HUD code + headless self-tests, wired into
`GreyboxBootstrap` at Framework V2 integration (composite input, state
push from combat pools, repair/Dawnbrand/ultimate presses). Not
production art, not device-tested. Placeholder visuals must not define
Gate 1A.

## Files (all under `Assets/Presentation/HUD/`, nothing else touched)

| File | Contents |
|---|---|
| `HudLayout.cs` | Pure layout math: safe area, 1920×1080 match-0.5 scaling, left stick + right action arc, centre-third dead zone, mirrored (left-handed) layout, stick deadzone/run/screen→ground |
| `HudState.cs` | Pure state/rules: `HudState` snapshot, `HudAction`, denied reasons, 120 ms `HudInputBuffer`, `HudState.FromCombat(...)` one-liner |
| `TouchHud.cs` | `MonoBehaviour` view + multitouch (Input System `Touchscreen`, mouse fallback for editor), implements `IElyraInputSource` |
| `HudInputSource.cs` | `CompositeInputSource`: merge HUD + keyboard/gamepad adapter (strongest move wins) |
| `HudSelfTests.cs` | Framework-free tests, `RunAll()` → empty = pass (layout sweep incl. POCO safe area, stick, buffer, denied rules, resource separation) |

## Why IMGUI, not uGUI

`Eclipsia.Presentation.asmdef` references Core/Data/Gameplay/InputSystem
only — no `UnityEngine.UI`. Compile files were out of scope for this
ticket, so the view draws with core IMGUI (`GUI.DrawTexture`, generated
disc texture) and needs zero new dependencies. Layout/state/rules are
pure and survive a uGUI migration unchanged; only `TouchHud.cs` would be
replaced (CanvasScaler 1920×1080 match 0.5, safe-area anchors,
`InputSystemUIInputModule` on the EventSystem). IMGUI is fine for
greybox but allocates/layouts per `OnGUI` — do not ship it as final UI
without a POCO frame-time check.

## What it does

- **Stick**: floating origin in the left zone (clamped inside safe area),
  0.18 radial deadzone with rescaling, full tilt (≥0.92) = run.
- **Buttons**: ATK (held = keep swinging, sublabel = current form),
  DASH, 3 skill buttons + ULT showing the **current crystal form's
  kit** (white crystal face, element edge glow only, short labels
  DAWN/TWIN/WALTZ, CINDER/EMBER/AEGIS, UMBRAL/TOLL/ORBIT), REPAIR
  top-right, and a **FORM** button atop the skill arc that cycles
  forms — hidden until a second form unlocks (Gate 1A = Dual Blades
  only, no invisible tap target). Locked buttons show their reason
  (LOCKED RESONANCE / CH.2 / CRYSTAL UPGRADE / CH.8); FORM shows
  MORPH / switch-cooldown / ULT LOCK state. Multitouch: stick +
  buttons simultaneously, slide-off cancels, cancel/background/
  focus-loss releases everything.
- **Bars**: HP (+ Cinder shield overlay, LOW label + pulse ≤30%),
  repair energy (gold tick at the 25 cost, READY state), ultimate gauge
  (READY / ECLIPSE countdown). Cooldown veil + seconds on skill buttons,
  LOCKED state, ready-pop ring, denied-press toast with reason
  (never silence). Colour never carries state alone — labels everywhere.
- **Safe area**: recomputed on size/orientation/safe-area change, last
  good layout kept if the OS reports empty mid-rotation. All controls
  inside safe area; centre third clear; targets ≥64 dp at POCO density.
- **Presses**: 200 ms buffer; pressing a skill just before it readies
  still counts. Dash/attack are never swallowed by the HUD.

## Integrator wiring (done in GreyboxBootstrap, Framework V2 integration)

```csharp
var hud = new GameObject("TouchHud").AddComponent<TouchHud>();
hud.SetState(HudState.FromCombat(health, repair, ultimate,
    loop.Verb.Cooldowns, loop.Verb.Eclipse, loop.Verb.Forms,
    loop.Verb.Unlocks, dashCooldownRemaining, dashCooldownTotal,
    objective, bossName, bossHp, bossMaxHp, bossPhase)); // CF-2 kit snapshot
hud.Pressed += action => combat.QueueAction(action); // or poll hud.ConsumePress(a) per tick
elyra.InputSource = new CompositeInputSource(hud, new InputSystemAdapter());
```

Notes: `TouchHud.Read()` consumes the buffered Dash press — combat must
not also `ConsumePress(Dash)` when the HUD is a movement source.
`HudStick.ScreenToGround` duplicates `InputSystemAdapter`'s conversion
(that file was out of scope); fold into one shared helper when merging.
REPAIR owns the top-right corner — a future minimap/pause ticket must
not also claim it. The greybox debug `OnGUI` label was relocated below
the HUD bars when wiring.

## Canon / assumptions

- Basic + dash + 3 skills + ultimate + Form button (CF-2); each form's
  element is fixed, corruption is not an element and is not used as an
  Elyra resource colour (Void violet ≠ corruption; labels disambiguate).
  Per-skill cooldowns persist across forms; cooldowns / repair energy /
  ult gauge are separate bars/pools. Skills start LOCKED with reasons;
  unlocks are story state (Dawnbrand resonance Ch.1, Sword Ch.2,
  Scythe Ch.4, Skill 2/3 crystal upgrades, ultimates Ch.8).
- Repair press is denied at full HP (no wasted 25 energy) and below 25
  energy, with the reason shown. Ultimate denied until full / while
  Eclipse is active. The 8% HP ult price and 1 HP floor stay in combat;
  the HUD only displays gauge state.
- Run = full stick tilt is a greybox assumption (no separate run button);
  revisit with playtest. Button labels are greybox text, not final icons
  or localisation.

## Verify

Headless (no Unity): compile `HudLayout/HudState/HudSelfTests` with
`Assets/Core/Vec2.cs` + `Assets/Core/Combat/*.cs` and call
`HudSelfTests.RunAll()`. In Unity: add `TouchHud` to a scene object,
press Play, mouse-drag the stick / click buttons; run `RunAll()` from
an EditMode test or debug menu. POCO touch/thermal/frame-time check is
still owed before any feel or performance claim.
