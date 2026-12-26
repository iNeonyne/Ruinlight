// Eclipsia Framework V2 ticket B - touch HUD view + multitouch input.
// Greybox implementation on core IMGUI + Input System touch: the
// Presentation asmdef has no UnityEngine.UI (uGUI) reference and compile
// files are outside this ticket's disjoint scope, so this draws with
// GUI.DrawTexture and generated textures only - zero new dependencies.
// Layout/state/rules live in HudLayout.cs / HudState.cs (pure, tested);
// migrating to uGUI later keeps those and replaces only this file.
// CF-2: skill/ult buttons show the current crystal form's kit (white
// crystal face, element edge glow only); the Form button cycles forms
// and stays hidden until a second form unlocks (Gate 1A).
// Integrator contract (see README.md in this folder):
//   var hud = gameObject.AddComponent<TouchHud>();
//   hud.SetState(HudState.FromCombat(...));   // initial push + on change
//   hud.Pressed += action => { ... };          // or hud.ConsumePress(a)
//   elyra.InputSource = new CompositeInputSource(hud, keyboardAdapter);
using System;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Eclipsia.Presentation.Hud
{
    public sealed class TouchHud : MonoBehaviour, IElyraInputSource
    {
        [SerializeField] private bool _mirrored;       // left-handed layout
        [SerializeField] private float _opacity = 0.94f;
        [SerializeField] private bool _visible = true;
        [SerializeField] private bool _mouseFallback = true; // editor testing

        /// <summary>Accepted press (already passed HudRules). Attack also sets AttackHeld.</summary>
        public event Action<HudAction> Pressed;
        /// <summary>Refused press with reason; HUD already flashes the reason on screen.</summary>
        public event Action<HudAction, HudDenied> Denied;

        public HudInputBuffer Buffer { get { return _buffer; } }
        public bool AttackHeld { get; private set; }
        public Vec2 MoveScreen { get; private set; }   // screen space, y-up, 0..1
        public bool StickActive { get { return _stickTouchId != NoTouch; } }
        public HudLayout Layout { get { EnsureLayout(); return _layout; } }

        public bool Mirrored
        {
            get { return _mirrored; }
            set { if (_mirrored != value) { _mirrored = value; _hasLayout = false; } }
        }

        public bool Visible
        {
            get { return _visible; }
            set { _visible = value; if (!value) ReleaseAll(); }
        }

        private const int NoTouch = int.MinValue;
        private const int MouseTouchId = -100;
        private const int MaxTouches = 16;

        private readonly HudInputBuffer _buffer = new HudInputBuffer();
        private HudState _state = HudState.Default();

        private HudLayout _layout;
        private bool _hasLayout;
        private int _lastWidth, _lastHeight;
        private Rect _lastSafeArea;

        // Touch ownership: one stick touch, buttons tracked per action.
        private int _stickTouchId = NoTouch;
        private Vec2 _stickOrigin;   // top-left px
        private Vec2 _stickCurrent;  // top-left px
        private readonly int[] _buttonTouchId = new int[8];
        private readonly int[] _seenTouchIds = new int[MaxTouches];
        private readonly bool[] _buttonHeld = new bool[8];

        // Feedback timestamps (unscaled seconds).
        private readonly float[] _readyPopUntil = new float[8];
        // Ghost (damage-lag) bars: pale segment shows HP just lost,
        // holds briefly then drains to the true value. Feedback only;
        // the true fraction + numbers beside it never lag.
        private float _hpGhost = 1f, _bossGhost = 1f;
        private float _hpGhostHoldUntil, _bossGhostHoldUntil;
        private HudAction _deniedAction;
        private string _deniedText = "";
        private float _deniedUntil;

        // Cached draw resources (no per-frame allocation in steady state).
        private Texture2D _disc;
        private Texture2D _white;
        private GUIStyle _labelStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _barStyle;
        private float _styledScale = -1f;
        private string _hpText = "", _repairText = "", _ultText = "";
        private int _hpTextKey = int.MinValue, _repairTextKey = int.MinValue, _ultTextKey = int.MinValue;
        private readonly string[] _cooldownText = new string[8];
        private readonly int[] _cooldownTextKey = new int[8];

        public TouchHud()
        {
            for (int i = 0; i < 8; i++)
            {
                _buttonTouchId[i] = NoTouch;
                _cooldownText[i] = "";
                _cooldownTextKey[i] = int.MinValue;
            }
        }

        /// <summary>
        /// Push current gameplay state. Call once at startup (events do not
        /// replay) and whenever HP/energy/gauge/cooldowns change; cheap
        /// enough to call every frame during greybox, but change-only is
        /// the contract the uGUI version will rely on.
        /// </summary>
        public void SetState(HudState state)
        {
            float now = Time.unscaledTime;
            PopIfBecameReady(HudAction.Skill1, _state.Skill1, state.Skill1, now);
            PopIfBecameReady(HudAction.Skill2, _state.Skill2, state.Skill2, now);
            PopIfBecameReady(HudAction.Skill3, _state.Skill3, state.Skill3, now);
            if (state.UltimateUnlocked && !_state.UltimateFull && state.UltimateFull)
                _readyPopUntil[(int)HudAction.Ultimate] = now + 0.45f;
            if (!_state.RepairAffordable && state.RepairAffordable)
                _readyPopUntil[(int)HudAction.Repair] = now + 0.45f;
            if (state.HpFraction < _state.HpFraction - 0.001f)
                _hpGhostHoldUntil = now + 0.35f;
            if (state.HpFraction > _hpGhost) _hpGhost = state.HpFraction;
            if (state.BossVisible && state.BossFraction < _state.BossFraction - 0.001f)
                _bossGhostHoldUntil = now + 0.35f;
            if (!state.BossVisible || state.BossFraction > _bossGhost)
                _bossGhost = state.BossFraction;
            _state = state;
        }

        private void PopIfBecameReady(HudAction action, HudSkillSlot before, HudSkillSlot after, float now)
        {
            if (!before.Ready && after.Ready)
                _readyPopUntil[(int)action] = now + 0.45f;
        }

        /// <summary>Buffered press check for combat's 60 Hz tick (200 ms window).</summary>
        public bool ConsumePress(HudAction action)
        {
            return _buffer.Consume(action, Time.unscaledTime);
        }

        /// <summary>
        /// Semantic input for the integrator: movement + every buffered
        /// button press, consumed exactly once here. CombatLoop re-buffers
        /// presses for its 200 ms priority window; do not also poll
        /// ConsumePress when the HUD feeds Read().
        /// </summary>
        public ElyraInput Read()
        {
            return new ElyraInput
            {
                Move = HudStick.ScreenToGround(MoveScreen),
                RunHeld = HudStick.IsRun(MoveScreen),
                DashPressed = ConsumePress(HudAction.Dash),
                AttackPressed = ConsumePress(HudAction.Attack),
                AttackHeld = AttackHeld,
                Skill1Pressed = ConsumePress(HudAction.Skill1),
                Skill2Pressed = ConsumePress(HudAction.Skill2),
                Skill3Pressed = ConsumePress(HudAction.Skill3),
                UltimatePressed = ConsumePress(HudAction.Ultimate),
                RepairPressed = ConsumePress(HudAction.Repair),
                FormPressed = ConsumePress(HudAction.Form),
            };
        }

        private void Update()
        {
            // Ghost drain on unscaled time (hitstop never stalls HUD).
            float now = Time.unscaledTime;
            float drain = 0.55f * Time.unscaledDeltaTime;
            if (now >= _hpGhostHoldUntil && _hpGhost > _state.HpFraction)
                _hpGhost = Mathf.Max(_state.HpFraction, _hpGhost - drain);
            if (now >= _bossGhostHoldUntil && _bossGhost > _state.BossFraction)
                _bossGhost = Mathf.Max(_state.BossFraction, _bossGhost - drain);
            EnsureLayout();
            if (!_visible) return;
            PollTouches();
            UpdateStickVector();
        }

        private void OnDisable() { ReleaseAll(); }
        private void OnApplicationPause(bool paused) { if (paused) ReleaseAll(); }
        private void OnApplicationFocus(bool focused) { if (!focused) ReleaseAll(); }

        /// <summary>Cancel/background/blur: no stuck stick or held button, ever.</summary>
        public void ReleaseAll()
        {
            _stickTouchId = NoTouch;
            MoveScreen = Vec2.Zero;
            AttackHeld = false;
            for (int i = 0; i < 8; i++)
            {
                _buttonTouchId[i] = NoTouch;
                _buttonHeld[i] = false;
            }
            _buffer.Clear();
        }

        // ---------------------------------------------------------- layout

        private void EnsureLayout()
        {
            int w = Screen.width, h = Screen.height;
            Rect safe = Screen.safeArea;
            if (_hasLayout && w == _lastWidth && h == _lastHeight && safe == _lastSafeArea)
                return;
            // OS may report an empty safe area mid-rotation: keep last good.
            if (_hasLayout && (safe.width <= 0f || safe.height <= 0f)
                && w == _lastWidth && h == _lastHeight)
                return;
            Rect2 safeTopLeft = HudLayout.SafeRectTopLeft(
                w, h, safe.x, safe.y, safe.width, safe.height);
            _layout = HudLayout.Compute(w, h, safeTopLeft, _mirrored);
            _lastWidth = w;
            _lastHeight = h;
            _lastSafeArea = safe;
            _hasLayout = true;
        }

        // ----------------------------------------------------------- input

        private void PollTouches()
        {
            // Seen ids this frame, to release touches that vanished silently.
            int[] seen = _seenTouchIds;
            int seenCount = 0;

            Touchscreen screen = Touchscreen.current;
            if (screen != null)
            {
                var touches = screen.touches;
                for (int i = 0; i < touches.Count && seenCount < MaxTouches; i++)
                {
                    var touch = touches[i];
                    TouchPhase phase = touch.phase.ReadValue();
                    if (phase == TouchPhase.None) continue;
                    int id = touch.touchId.ReadValue();
                    Vector2 pos = touch.position.ReadValue(); // bottom-left origin
                    Vec2 topLeft = new Vec2(pos.x, Screen.height - pos.y);
                    seen[seenCount++] = id;
                    HandleTouch(id, topLeft, phase);
                }
            }

            if (_mouseFallback && Mouse.current != null)
            {
                var mouse = Mouse.current;
                bool down = mouse.leftButton.isPressed;
                if (down || mouse.leftButton.wasReleasedThisFrame)
                {
                    Vector2 pos = mouse.position.ReadValue();
                    Vec2 topLeft = new Vec2(pos.x, Screen.height - pos.y);
                    TouchPhase phase = mouse.leftButton.wasPressedThisFrame
                        ? TouchPhase.Began
                        : (mouse.leftButton.wasReleasedThisFrame
                            ? TouchPhase.Ended : TouchPhase.Moved);
                    if (seenCount < MaxTouches) seen[seenCount++] = MouseTouchId;
                    HandleTouch(MouseTouchId, topLeft, phase);
                }
            }

            // Release owners whose touch disappeared without an Ended phase.
            if (_stickTouchId != NoTouch && !Contains(seen, seenCount, _stickTouchId))
                ReleaseStick();
            for (int a = 0; a < 8; a++)
            {
                int id = _buttonTouchId[a];
                if (id != NoTouch && !Contains(seen, seenCount, id))
                    ReleaseButton((HudAction)a);
            }
        }

        private static bool Contains(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++) if (ids[i] == id) return true;
            return false;
        }

        private void HandleTouch(int id, Vec2 pos, TouchPhase phase)
        {
            switch (phase)
            {
                case TouchPhase.Began:
                    OnTouchBegan(id, pos);
                    break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (id == _stickTouchId) _stickCurrent = pos;
                    else CancelButtonIfSlidOff(id, pos);
                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (id == _stickTouchId) ReleaseStick();
                    for (int a = 0; a < 8; a++)
                        if (_buttonTouchId[a] == id) ReleaseButton((HudAction)a);
                    break;
            }
        }

        private void OnTouchBegan(int id, Vec2 pos)
        {
            // Buttons first (they never overlap the stick zone), then stick.
            for (int a = 0; a < 8; a++)
            {
                var action = (HudAction)a;
                if (action == HudAction.Form && !_state.FormButtonVisible)
                    continue; // hidden until Ch.2: no invisible tap target
                if (_buttonTouchId[a] == NoTouch && _layout.ButtonFor(action).Contains(pos))
                {
                    _buttonTouchId[a] = id;
                    _buttonHeld[a] = true;
                    if (action == HudAction.Attack) AttackHeld = true;
                    OnButtonPressed(action);
                    return;
                }
            }
            if (_stickTouchId == NoTouch && _layout.StickZone.Contains(pos))
            {
                _stickTouchId = id;
                _stickOrigin = _layout.ClampStickOrigin(pos); // floating origin
                _stickCurrent = pos;
            }
        }

        private void CancelButtonIfSlidOff(int id, Vec2 pos)
        {
            for (int a = 0; a < 8; a++)
            {
                if (_buttonTouchId[a] != id) continue;
                HudCircle button = _layout.ButtonFor((HudAction)a);
                float dx = pos.X - button.Center.X, dy = pos.Y - button.Center.Y;
                float cancel = button.Radius * 1.6f;
                if (dx * dx + dy * dy > cancel * cancel)
                    ReleaseButton((HudAction)a);
            }
        }

        private void ReleaseStick()
        {
            _stickTouchId = NoTouch;
            MoveScreen = Vec2.Zero;
        }

        private void ReleaseButton(HudAction action)
        {
            _buttonTouchId[(int)action] = NoTouch;
            _buttonHeld[(int)action] = false;
            if (action == HudAction.Attack) AttackHeld = false;
        }

        private void OnButtonPressed(HudAction action)
        {
            float now = Time.unscaledTime;
            HudDenied denied = HudRules.DeniedReason(action, _state);
            if (denied == HudDenied.None)
            {
                _buffer.Press(action, now);
                if (Pressed != null) Pressed(action);
                return;
            }
            // Pressing a skill inside the buffer window before it readies
            // still counts; combat re-checks cooldown when consuming.
            if (denied == HudDenied.OnCooldown
                && _state.SlotFor(action).CooldownRemaining <= HudInputBuffer.DefaultWindowSeconds)
            {
                _buffer.Press(action, now);
                if (Pressed != null) Pressed(action);
                return;
            }
            _deniedAction = action;
            _deniedText = denied == HudDenied.Locked
                ? LockedReasonFor(action) : HudRules.DeniedText(denied);
            _deniedUntil = now + 0.9f;
            if (Denied != null) Denied(action, denied);
        }

        private string LockedReasonFor(HudAction action)
        {
            if (action == HudAction.Ultimate
                && !string.IsNullOrEmpty(_state.UltimateLockedReason))
                return _state.UltimateLockedReason;
            HudSkillSlot slot = _state.SlotFor(action);
            return !string.IsNullOrEmpty(slot.LockedReason)
                ? slot.LockedReason : HudRules.DeniedText(HudDenied.Locked);
        }

        private static Color ElementColour(Element element)
        {
            // Edge glow only; the crystal itself stays white.
            switch (element)
            {
                case Element.Radiance: return Radiance;
                case Element.Ember: return Ember;
                case Element.Void: return VoidViolet;
                default: return Gold;
            }
        }

        private void UpdateStickVector()
        {
            if (_stickTouchId == NoTouch)
            {
                MoveScreen = Vec2.Zero;
                return;
            }
            // HudStick works y-up; stored positions are top-left origin.
            Vec2 originYUp = new Vec2(_stickOrigin.X, -_stickOrigin.Y);
            Vec2 currentYUp = new Vec2(_stickCurrent.X, -_stickCurrent.Y);
            MoveScreen = HudStick.Evaluate(originYUp, currentYUp, _layout.StickBase.Radius);
        }

        // ----------------------------------------------------------- draw

        private static readonly Color Ink = new Color(0.07f, 0.05f, 0.11f);
        private static readonly Color Panel = new Color(0.10f, 0.08f, 0.16f);
        private static readonly Color Gold = new Color(0.85f, 0.64f, 0.25f);
        private static readonly Color CoreRed = new Color(0.85f, 0.02f, 0.16f);
        private static readonly Color Coral = new Color(1.00f, 0.46f, 0.56f);
        private static readonly Color Radiance = new Color(1.00f, 0.85f, 0.45f);
        private static readonly Color Ember = new Color(1.00f, 0.45f, 0.15f);
        private static readonly Color VoidViolet = new Color(0.42f, 0.16f, 0.72f);
        private static readonly Color Crystal = new Color(0.78f, 0.49f, 1.00f);
        private static readonly Color Pale = new Color(0.92f, 0.90f, 0.96f);
        private static readonly Color Grey = new Color(0.38f, 0.36f, 0.44f);

        private void OnGUI()
        {
            if (!_visible) return;
            EnsureLayout();
            EnsureDrawResources();
            Color previous = GUI.color;
            int previousDepth = GUI.depth;
            GUI.depth = -10;

            DrawBars();
            DrawObjective();
            DrawBossBar();
            DrawStick();
            DrawButton(HudAction.Attack, "ATK",
                CrystalFormCatalog.ShortName(_state.CurrentForm), Coral);
            DrawButton(HudAction.Dash, "DASH", "", Pale);
            DrawSkillButton(HudAction.Skill1, _state.Skill1);
            DrawSkillButton(HudAction.Skill2, _state.Skill2);
            DrawSkillButton(HudAction.Skill3, _state.Skill3);
            DrawButton(HudAction.Ultimate,
                string.IsNullOrEmpty(_state.UltimateShortName)
                    ? "ULT" : _state.UltimateShortName, "eclipse", Gold);
            DrawButton(HudAction.Repair, "REPAIR", "crystal", Crystal);
            if (_state.FormButtonVisible)
                DrawButton(HudAction.Form, "FORM",
                    CrystalFormCatalog.ShortName(_state.Morphing
                        ? _state.PendingForm : _state.CurrentForm),
                    ElementColour(CrystalFormCatalog
                        .GetForm(_state.CurrentForm).Element));
            DrawDeniedToast();

            GUI.color = previous;
            GUI.depth = previousDepth;
        }

        private void DrawBars()
        {
            float s = _layout.Scale;
            // HP (+ shield overlay, low-HP pulse + LOW label: never colour alone)
            Rect2 hp = _layout.HpBar;
            DrawBarFrame(hp, _state.LowHp
                ? "bar_hp_low_pulse_frame" : "bar_hp_frame");
            Color hpColor = _state.LowHp
                ? Color.Lerp(CoreRed, Coral, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 7f))
                : CoreRed;
            if (_hpGhost > _state.HpFraction)
                FillBar(hp, _hpGhost, WithAlpha(Pale, 0.55f), "bar_hp_ghost");
            FillBar(hp, _state.HpFraction, hpColor, "bar_hp_fill");
            if (_state.Shield > 0f)
            {
                float x = hp.X + hp.W * _state.HpFraction;
                float w = Mathf.Min(hp.W * _state.ShieldFraction, hp.MaxX - x);
                if (w > 0f) DrawRect(new Rect(x, hp.Y, w, hp.H), WithAlpha(Pale, 0.75f));
            }
            int hpKey = Mathf.RoundToInt(_state.Hp) * 100000
                + Mathf.RoundToInt(_state.MaxHp) + (_state.LowHp ? 1 : 0);
            if (hpKey != _hpTextKey)
            {
                _hpTextKey = hpKey;
                _hpText = "HP " + Mathf.CeilToInt(_state.Hp) + "/" + Mathf.RoundToInt(_state.MaxHp)
                    + (_state.Shield > 0f ? "  +" + Mathf.RoundToInt(_state.Shield) + " shield" : "")
                    + (_state.LowHp ? "  LOW" : "");
            }
            DrawBarText(hp, _hpText);

            // Repair energy (separate pool; gold tick = 25-energy cost)
            Rect2 repair = _layout.RepairBar;
            DrawBarFrame(repair, "bar_repair_frame");
            FillBar(repair, _state.RepairFraction,
                _state.RepairAffordable ? Crystal : VoidViolet,
                "bar_repair_fill");
            float tickX = repair.X + repair.W * _state.RepairCostFraction;
            DrawRect(new Rect(tickX - 1.5f * s, repair.Y - 2f * s, 3f * s, repair.H + 4f * s),
                WithAlpha(Gold, 0.95f));
            int repairKey = Mathf.FloorToInt(_state.RepairEnergy) * 10
                + (_state.RepairAffordable ? 1 : 0);
            if (repairKey != _repairTextKey)
            {
                _repairTextKey = repairKey;
                _repairText = "REPAIR " + Mathf.FloorToInt(_state.RepairEnergy)
                    + "/" + Mathf.RoundToInt(_state.RepairMax)
                    + (_state.RepairAffordable ? "  READY" : "");
            }
            DrawBarText(repair, _repairText);

            // Ultimate gauge (separate pool; full/active stated in text)
            Rect2 ult = _layout.UltBar;
            DrawBarFrame(ult, "bar_ult_frame");
            FillBar(ult, _state.UltimateActive ? 1f : _state.UltimateFraction,
                _state.UltimateFull || _state.UltimateActive ? Gold : Grey,
                _state.UltimateFull || _state.UltimateActive
                    ? "bar_ult_fill" : "bar_ult_locked_fill");
            int ultKey = _state.UltimateActive
                ? 100000 + Mathf.CeilToInt(_state.UltimateActiveRemaining * 10f)
                : Mathf.FloorToInt(_state.UltimateGauge) * 10 + (_state.UltimateFull ? 1 : 0);
            if (ultKey != _ultTextKey)
            {
                _ultTextKey = ultKey;
                _ultText = _state.UltimateActive
                    ? "ECLIPSE " + _state.UltimateActiveRemaining.ToString("0.0") + "s"
                    : "ULT " + Mathf.FloorToInt(_state.UltimateGauge)
                        + "/" + Mathf.RoundToInt(_state.UltimateMax)
                        + (_state.UltimateFull ? "  READY" : "");
            }
            DrawBarText(ult, _ultText);
        }

        private void DrawObjective()
        {
            if (string.IsNullOrEmpty(_state.Objective)) return;
            Rect2 rect = _layout.ObjectiveLine;
            float s = _layout.Scale;
            Texture2D objectivePlate =
                ProductionArt.UiTexture("objective_line_plate");
            if (objectivePlate != null)
            {
                GUI.color = WithAlpha(Color.white, 0.95f);
                GUI.DrawTexture(new Rect(rect.X - 6f * s,
                    rect.Y - 2f * s, rect.W + 12f * s,
                    rect.H + 4f * s), objectivePlate);
            }
            else
            {
                DrawRect(new Rect(rect.X - 6f * s, rect.Y - 2f * s,
                    rect.W + 12f * s, rect.H + 4f * s),
                    WithAlpha(Ink, 0.55f));
                DrawRect(new Rect(rect.X - 6f * s, rect.Y - 2f * s,
                    4f * s, rect.H + 4f * s), WithAlpha(Gold, 0.95f));
            }
            Texture2D objectiveIcon =
                ProductionArt.UiTexture("icon_objective");
            if (objectiveIcon != null)
            {
                GUI.color = WithAlpha(Color.white, 1f);
                GUI.DrawTexture(new Rect(rect.X + 2f * s,
                    rect.Y + 2f * s, rect.H - 4f * s,
                    rect.H - 4f * s), objectiveIcon);
            }
            var textRect = new Rect(rect.X + 8f * s + rect.H,
                rect.Y, rect.W - rect.H, rect.H);
            GUI.color = WithAlpha(Ink, 0.9f);
            GUI.Label(new Rect(textRect.x + 1f, textRect.y + 1f,
                textRect.width, textRect.height), _state.Objective, _barStyle);
            GUI.color = WithAlpha(Pale, 1f);
            GUI.Label(textRect, _state.Objective, _barStyle);
        }

        private void DrawBossBar()
        {
            if (!_state.BossVisible) return;
            Rect2 bar = _layout.BossBar;
            float s = _layout.Scale;
            DrawBarFrame(bar);
            // Corruption purple fill + phase ticks at 66%/33%: shape and
            // label carry the phase, colour never alone.
            if (_bossGhost > _state.BossFraction)
                FillBar(bar, _bossGhost, WithAlpha(Coral, 0.65f), "bar_boss_ghost");
            FillBar(bar, _state.BossFraction, VoidViolet, "bar_boss_fill");
            float[] ticks = { 0.66f, 0.33f };
            for (int i = 0; i < ticks.Length; i++)
            {
                float x = bar.X + bar.W * ticks[i];
                DrawRect(new Rect(x - 1.5f * s, bar.Y - 3f * s, 3f * s, bar.H + 6f * s),
                    WithAlpha(Gold, 0.95f));
            }
            string text = _state.BossName + "  -  phase " + _state.BossPhase;
            var textRect = new Rect(bar.X, bar.Y, bar.W, bar.H);
            GUIStyle centred = _barStyle;
            TextAnchor old = centred.alignment;
            centred.alignment = TextAnchor.MiddleCenter;
            GUI.color = WithAlpha(Ink, 0.9f);
            GUI.Label(new Rect(textRect.x + 1f, textRect.y + 1f,
                textRect.width, textRect.height), text, centred);
            GUI.color = WithAlpha(Pale, 1f);
            GUI.Label(textRect, text, centred);
            centred.alignment = old;
        }

        private void DrawStick()
        {
            Vec2 origin = StickActive ? _stickOrigin : _layout.StickBase.Center;
            float r = _layout.StickBase.Radius;
            Texture2D stickBase =
                ProductionArt.UiTexture("stick_base");
            if (stickBase != null)
            {
                GUI.color = WithAlpha(Color.white, 0.9f);
                GUI.DrawTexture(new Rect(origin.X - r, origin.Y - r,
                    r * 2f, r * 2f), stickBase);
            }
            else
            {
                DrawDisc(origin, r, WithAlpha(Ink, 0.45f));
                DrawDisc(origin, r * 0.94f, WithAlpha(Panel, 0.45f));
            }
            Vec2 knob = origin;
            if (StickActive)
            {
                Vec2 delta = new Vec2(_stickCurrent.X - origin.X, _stickCurrent.Y - origin.Y);
                float max = r * 0.62f;
                if (delta.Length > max) delta = delta.Normalized * max;
                knob = new Vec2(origin.X + delta.X, origin.Y + delta.Y);
            }
            bool run = HudStick.IsRun(MoveScreen);
            Texture2D stickKnob =
                ProductionArt.UiTexture("stick_knob");
            if (stickKnob != null)
            {
                float kr = _layout.StickKnobRadius;
                GUI.color = WithAlpha(run ? Gold : Color.white, 0.95f);
                GUI.DrawTexture(new Rect(knob.X - kr, knob.Y - kr,
                    kr * 2f, kr * 2f), stickKnob);
            }
            else
            {
                DrawDisc(knob, _layout.StickKnobRadius, WithAlpha(run ? Gold : Pale, 0.85f));
                DrawDisc(knob, _layout.StickKnobRadius * 0.72f, WithAlpha(Panel, 0.9f));
            }
            if (run)
                DrawCenteredText(
                    new Rect2(origin.X - r, origin.Y + r + 4f * _layout.Scale, r * 2f, 30f * _layout.Scale),
                    "RUN", _smallStyle);
        }

        private void DrawSkillButton(HudAction action, HudSkillSlot slot)
        {
            string label = string.IsNullOrEmpty(slot.ShortName)
                ? "SKILL" : slot.ShortName;
            string sub = slot.Element == Element.None
                ? "" : slot.Element.ToString().ToLowerInvariant();
            DrawButton(action, label, sub, ElementColour(slot.Element));
        }

        private void DrawButton(HudAction action, string label, string subLabel, Color accent)
        {
            HudCircle button = _layout.ButtonFor(action);
            float now = Time.unscaledTime;
            bool held = _buttonHeld[(int)action];
            float radius = button.Radius * (held ? 0.94f : 1f);

            // Ready pop: expanding gold ring flash (shape + motion, not colour alone).
            float popLeft = _readyPopUntil[(int)action] - now;
            if (popLeft > 0f)
            {
                float t = 1f - popLeft / 0.45f;
                DrawDisc(button.Center, button.Radius * (1f + 0.18f * t),
                    WithAlpha(Gold, 0.55f * (1f - t)));
            }

            bool locked = false;
            float cooldownFraction = 1f; // 1 = ready
            string status = subLabel;
            if (action == HudAction.Skill1 || action == HudAction.Skill2 || action == HudAction.Skill3)
            {
                HudSkillSlot slot = _state.SlotFor(action);
                locked = !slot.Unlocked;
                cooldownFraction = slot.ReadyFraction;
                if (locked)
                    status = string.IsNullOrEmpty(slot.LockedReason)
                        ? "LOCKED" : slot.LockedReason;
                else if (slot.CooldownRemaining > 0f)
                    status = CooldownText(action, slot.CooldownRemaining);
            }
            else if (action == HudAction.Dash)
            {
                if (_state.DashCooldownTotal > 0f && _state.DashCooldownRemaining > 0f)
                    cooldownFraction = 1f - _state.DashCooldownRemaining / _state.DashCooldownTotal;
            }
            else if (action == HudAction.Ultimate)
            {
                locked = !_state.UltimateUnlocked;
                cooldownFraction = _state.UltimateActive ? 1f : _state.UltimateFraction;
                if (locked)
                    status = string.IsNullOrEmpty(_state.UltimateLockedReason)
                        ? "LOCKED" : _state.UltimateLockedReason;
                else if (_state.UltimateActive)
                    status = CooldownText(action, _state.UltimateActiveRemaining) + "s";
                else if (_state.UltimateFull)
                {
                    status = "READY";
                    float pulse = 0.5f + 0.5f * Mathf.Sin(now * 6f);
                    DrawDisc(button.Center, button.Radius * (1.05f + 0.05f * pulse),
                        WithAlpha(Gold, 0.35f + 0.3f * pulse));
                }
                else status = CachedIntText(action, Mathf.FloorToInt(_state.UltimateGauge),
                    Mathf.RoundToInt(_state.UltimateMax));
            }
            else if (action == HudAction.Form)
            {
                if (_state.UltimateActive)
                {
                    locked = true;
                    status = "ULT LOCK";
                }
                else if (_state.Morphing)
                {
                    cooldownFraction = _state.MorphTotal > 0f
                        ? 1f - _state.MorphRemaining / _state.MorphTotal : 1f;
                    status = "MORPH";
                }
                else if (_state.SwitchCooldownRemaining > 0f)
                {
                    cooldownFraction = _state.SwitchCooldownTotal > 0f
                        ? 1f - _state.SwitchCooldownRemaining
                            / _state.SwitchCooldownTotal : 1f;
                    status = CooldownText(action, _state.SwitchCooldownRemaining);
                }
            }
            else if (action == HudAction.Repair)
            {
                cooldownFraction = _state.RepairCost > 0f
                    ? Mathf.Clamp01(_state.RepairEnergy / _state.RepairCost) : 1f;
                status = _state.RepairAffordable
                    ? "READY" : CachedIntText(action, Mathf.FloorToInt(_state.RepairEnergy),
                        Mathf.RoundToInt(_state.RepairCost));
            }

            Color face = locked ? Grey : accent;
            if (_state.Dead) face = Grey;
            bool crystalFace = action == HudAction.Skill1
                || action == HudAction.Skill2 || action == HudAction.Skill3
                || action == HudAction.Form || action == HudAction.Ultimate;
            // FINAL UI button art (visuals only; hit areas, labels,
            // cooldown veil and status text unchanged). Missing final
            // texture fails loudly once via loader cache + magenta disc,
            // never a placeholder disc stack.
            Texture2D btnTex = ProductionArt.UiTexture(
                FinalButtonTexture(action, locked, held));
            if (btnTex != null)
            {
                GUI.color = WithAlpha(Color.white, _state.Dead ? 0.55f : 1f);
                GUI.DrawTexture(new Rect(button.Center.X - radius,
                    button.Center.Y - radius, radius * 2f, radius * 2f),
                    btnTex);
            }
            else
            {
                Debug.LogError("[FINAL] UI button texture missing: " + action);
                DrawDisc(button.Center, radius, WithAlpha(
                    new Color(1f, 0f, 1f), 0.9f));
            }

            // Cooldown sweep: dark veil over the un-ready fraction + seconds.
            if (cooldownFraction < 1f)
            {
                float veilH = radius * 1.56f * (1f - cooldownFraction);
                DrawRect(new Rect(
                    button.Center.X - radius * 0.78f,
                    button.Center.Y + radius * 0.78f - veilH,
                    radius * 1.56f, veilH),
                    WithAlpha(Ink, 0.62f));
            }

            float s = _layout.Scale;
            bool paleFace = false; // FINAL button art: pale labels on dark face
            DrawCenteredText(new Rect2(
                button.Center.X - radius, button.Center.Y - 34f * s, radius * 2f, 40f * s),
                label, _labelStyle, paleFace);
            if (!string.IsNullOrEmpty(status))
                DrawCenteredText(new Rect2(
                    button.Center.X - radius, button.Center.Y + 8f * s, radius * 2f, 32f * s),
                    status, _smallStyle, paleFace);
        }

        private string CachedIntText(HudAction action, int value, int max)
        {
            int key = value * 100000 + max;
            int i = (int)action;
            if (_cooldownTextKey[i] != key)
            {
                _cooldownTextKey[i] = key;
                _cooldownText[i] = value + "/" + max;
            }
            return _cooldownText[i];
        }

        private string CooldownText(HudAction action, float remaining)
        {
            int key = Mathf.CeilToInt(remaining * 10f);
            int i = (int)action;
            if (_cooldownTextKey[i] != key)
            {
                _cooldownTextKey[i] = key;
                _cooldownText[i] = (key / 10f).ToString("0.0");
            }
            return _cooldownText[i];
        }

        private static string FinalButtonTexture(HudAction action,
                                                 bool locked, bool held)
        {
            string baseName;
            switch (action)
            {
                case HudAction.Attack: baseName = "btn_basic"; break;
                case HudAction.Dash: baseName = "btn_dash"; break;
                case HudAction.Skill1: baseName = "btn_skill1_dawnbrand"; break;
                case HudAction.Skill2: baseName = "btn_skill2"; break;
                case HudAction.Skill3: baseName = "btn_skill3"; break;
                case HudAction.Ultimate: baseName = "btn_ultimate"; break;
                case HudAction.Repair: baseName = "btn_repair"; break;
                case HudAction.Form: baseName = "btn_form"; break;
                default: baseName = "btn_basic"; break;
            }
            // Candidate UI: locked/pressed variants exist for
            // every button; fall back to base if a file is absent
            // (UiTexture returns null, disc drawing takes over).
            if (locked) return baseName + "_locked";
            if (held) return baseName + "_pressed";
            return baseName;
        }

        private void DrawDeniedToast()
        {
            if (Time.unscaledTime > _deniedUntil || _deniedText.Length == 0) return;
            HudCircle button = _layout.ButtonFor(_deniedAction);
            float s = _layout.Scale;
            var rect = new Rect2(
                button.Center.X - 130f * s,
                button.Center.Y - button.Radius - 52f * s,
                260f * s, 40f * s);
            DrawRect(ToRect(rect), WithAlpha(Ink, 0.85f));
            DrawCenteredText(rect, _deniedText, _smallStyle);
        }

        // ------------------------------------------------------ primitives

        private Color WithAlpha(Color c, float alpha)
        {
            c.a = alpha * _opacity;
            return c;
        }

        private void DrawDisc(Vec2 center, float radius, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(
                new Rect(center.X - radius, center.Y - radius, radius * 2f, radius * 2f),
                _disc);
        }

        private void DrawRect(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, _white);
        }

        private void DrawBarFrame(Rect2 bar)
        {
            DrawBarFrame(bar, null);
        }

        // Candidate UI bar frame texture (bar_*_frame) when named.
        private void DrawBarFrame(Rect2 bar, string textureName)
        {
            float s = _layout.Scale;
            Texture2D frame = textureName != null
                ? ProductionArt.UiTexture(textureName) : null;
            if (frame != null)
            {
                GUI.color = WithAlpha(Color.white, 1f);
                GUI.DrawTexture(new Rect(bar.X - 2f * s,
                    bar.Y - 2f * s, bar.W + 4f * s, bar.H + 4f * s),
                    frame);
                return;
            }
            DrawRect(new Rect(bar.X - 2f * s, bar.Y - 2f * s, bar.W + 4f * s, bar.H + 4f * s),
                WithAlpha(Gold, 0.55f));
            DrawRect(ToRect(bar), WithAlpha(Ink, 0.82f));
        }

        private void FillBar(Rect2 bar, float fraction, Color color)
        {
            FillBar(bar, fraction, color, null);
        }

        // Candidate UI bar fill texture, clipped by fraction via
        // DrawTextureWithTexCoords so the authored gradient does
        // not squash as the bar drains.
        private void FillBar(Rect2 bar, float fraction, Color color,
            string textureName)
        {
            if (fraction <= 0f) return;
            Texture2D fill = textureName != null
                ? ProductionArt.UiTexture(textureName) : null;
            if (fill != null)
            {
                GUI.color = WithAlpha(Color.white, 0.95f);
                GUI.DrawTextureWithTexCoords(
                    new Rect(bar.X, bar.Y, bar.W * fraction, bar.H),
                    fill, new Rect(0f, 0f, fraction, 1f));
                return;
            }
            DrawRect(new Rect(bar.X, bar.Y, bar.W * fraction, bar.H), WithAlpha(color, 0.92f));
        }

        private void DrawBarText(Rect2 bar, string text)
        {
            var rect = new Rect(bar.X + 10f * _layout.Scale, bar.Y, bar.W, bar.H);
            GUI.color = WithAlpha(Ink, 0.9f);
            GUI.Label(new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height), text, _barStyle);
            GUI.color = WithAlpha(Pale, 1f);
            GUI.Label(rect, text, _barStyle);
        }

        private void DrawCenteredText(Rect2 rect, string text, GUIStyle style)
        {
            DrawCenteredText(rect, text, style, false);
        }

        private void DrawCenteredText(Rect2 rect, string text, GUIStyle style,
            bool darkText)
        {
            Rect r = ToRect(rect);
            GUI.color = WithAlpha(darkText ? Pale : Ink, 0.9f);
            GUI.Label(new Rect(r.x + 1f, r.y + 1f, r.width, r.height), text, style);
            GUI.color = WithAlpha(darkText ? Ink : Pale, 1f);
            GUI.Label(r, text, style);
        }

        private static Rect ToRect(Rect2 r)
        {
            return new Rect(r.X, r.Y, r.W, r.H);
        }

        private void EnsureDrawResources()
        {
            if (_disc == null)
            {
                const int size = 128;
                _disc = new Texture2D(size, size, TextureFormat.RGBA32, false);
                var pixels = new Color32[size * size];
                float half = size * 0.5f;
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((1f - d) * half); // 1px soft edge
                    pixels[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
                _disc.SetPixels32(pixels);
                _disc.Apply(false, true);
                _disc.wrapMode = TextureWrapMode.Clamp;
                _disc.filterMode = FilterMode.Bilinear;
                _disc.hideFlags = HideFlags.HideAndDontSave;

                _white = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _white.SetPixel(0, 0, Color.white);
                _white.Apply(false, true);
                _white.hideFlags = HideFlags.HideAndDontSave;
            }

            float s = _layout.Scale;
            if (_labelStyle == null || Mathf.Abs(s - _styledScale) > 0.01f)
            {
                _styledScale = s;
                _labelStyle = MakeStyle(30f * s, TextAnchor.MiddleCenter, FontStyle.Bold);
                _smallStyle = MakeStyle(21f * s, TextAnchor.MiddleCenter, FontStyle.Bold);
                _barStyle = MakeStyle(23f * s, TextAnchor.MiddleLeft, FontStyle.Bold);
            }
        }

        private static GUIStyle MakeStyle(float fontSize, TextAnchor anchor, FontStyle fontStyle)
        {
            return new GUIStyle
            {
                fontSize = Mathf.Max(10, Mathf.RoundToInt(fontSize)),
                alignment = anchor,
                fontStyle = fontStyle,
                clipping = TextClipping.Overflow,
            };
        }

        private void OnDestroy()
        {
            if (_disc != null) Destroy(_disc);
            if (_white != null) Destroy(_white);
        }
    }
}
