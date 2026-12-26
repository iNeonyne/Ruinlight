// Eclipsia placeholder dialogue box (Chapter 1 format ticket).
// IMGUI like TouchHud (Presentation has no uGUI reference yet);
// migrating to uGUI later replaces only this view. DialogueSession
// owns lines/choices/seen-state; this box only displays + reports
// advance/choose/skip. While open, GreyboxBootstrap pauses the sim
// and hides the touch HUD, so dialogue taps can never attack/dash.
//
// Layout (GAME-FORMAT.md): bottom-centre inside the safe area,
// width min(72% safe, 1240 ref px), speaker plate top-left of the
// box (stage lines: no plate, italic), body wraps to <=3 lines at
// the 100-char budget, choice buttons >=64dp, Skip always visible.
// Typewriter ~55 chars/s; first tap completes the line, next tap
// advances. Keyboard: Space/Enter/E advance, 1-3 choose, Esc skip.
using System;
using Eclipsia.Core;
using Eclipsia.Gameplay;
using Eclipsia.Gameplay.Dialogue;
using Eclipsia.Presentation.Hud;
using UnityEngine;
using UnityEngine.InputSystem;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Eclipsia.Presentation.Dialogue
{
    public sealed class DialogueBox : MonoBehaviour
    {
        private const float CharsPerSecond = 55f;

        private DialogueSession _session;
        private Texture2D _white;
        private GUIStyle _bodyStyle;
        private GUIStyle _stageStyle;
        private GUIStyle _plateStyle;
        private GUIStyle _choiceStyle;
        private GUIStyle _hintStyle;
        private float _styledScale = -1f;
        private string _shownLineId = "";
        private float _lineStartedAt;

        public bool IsOpen
        {
            get { return _session != null && _session.IsOpen; }
        }
        public DialogueSession Session { get { return _session; } }

        public void Bind(DialogueSession session)
        {
            _session = session;
            _shownLineId = "";
        }

        private void Update()
        {
            if (!IsOpen) return;
            TrackLine();
            PollKeyboard();
            PollPointer();
        }

        private void TrackLine()
        {
            DialogueLine line = _session.Current;
            string id = line != null ? line.LineId : "";
            if (id != _shownLineId)
            {
                _shownLineId = id;
                _lineStartedAt = Time.unscaledTime;
            }
        }

        private bool LineFullyShown
        {
            get
            {
                DialogueLine line = _session != null
                    ? _session.Current : null;
                if (line == null) return true;
                float shown = (Time.unscaledTime - _lineStartedAt)
                    * CharsPerSecond;
                return shown >= line.Text.Length;
            }
        }

        private string VisibleText
        {
            get
            {
                DialogueLine line = _session.Current;
                if (line == null) return "";
                int count = Mathf.Clamp(
                    Mathf.FloorToInt((Time.unscaledTime - _lineStartedAt)
                        * CharsPerSecond),
                    0, line.Text.Length);
                return line.Text.Substring(0, count);
            }
        }

        private void AdvanceOrComplete()
        {
            if (_session.AwaitingChoice) return;
            if (!LineFullyShown)
            {
                _lineStartedAt = Time.unscaledTime - 10f;
                return;
            }
            _session.Advance();
            ProductionAudio.Play("sfx_dialogue_advance", 0.5f);
            TrackLine();
        }

        private void PollKeyboard()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;
            if (kb.escapeKey.wasPressedThisFrame)
            {
                ProductionAudio.Play("sfx_ui_skip", 0.6f);
                _session.SkipScene();
                return;
            }
            if (_session.AwaitingChoice)
            {
                if (kb.digit1Key.wasPressedThisFrame) { _session.Choose(0); ProductionAudio.Play("sfx_ui_choice", 0.6f); }
                else if (kb.digit2Key.wasPressedThisFrame) { _session.Choose(1); ProductionAudio.Play("sfx_ui_choice", 0.6f); }
                else if (kb.digit3Key.wasPressedThisFrame) { _session.Choose(2); ProductionAudio.Play("sfx_ui_choice", 0.6f); }
                TrackLine();
                return;
            }
            if (kb.spaceKey.wasPressedThisFrame
                || kb.enterKey.wasPressedThisFrame
                || kb.eKey.wasPressedThisFrame)
                AdvanceOrComplete();
        }

        private void PollPointer()
        {
            Vector2? tap = null;
            Touchscreen screen = Touchscreen.current;
            if (screen != null)
            {
                for (int i = 0; i < screen.touches.Count; i++)
                {
                    var touch = screen.touches[i];
                    if (touch.phase.ReadValue() == TouchPhase.Began)
                    {
                        Vector2 p = touch.position.ReadValue();
                        tap = new Vector2(p.x, Screen.height - p.y);
                        break;
                    }
                }
            }
            if (tap == null && Mouse.current != null
                && Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 p = Mouse.current.position.ReadValue();
                tap = new Vector2(p.x, Screen.height - p.y);
            }
            if (tap == null) return;

            Rect box = BoxRect();
            if (SkipRect(box).Contains(tap.Value))
            {
                ProductionAudio.Play("sfx_ui_skip", 0.6f);
                _session.SkipScene();
                return;
            }
            if (_session.AwaitingChoice)
            {
                for (int i = 0; i < _session.Choices.Count; i++)
                    if (ChoiceRect(box, i).Contains(tap.Value))
                    {
                        _session.Choose(i);
                        ProductionAudio.Play("sfx_ui_choice", 0.6f);
                        TrackLine();
                        return;
                    }
                return; // choices need an explicit tap, never advance
            }
            if (box.Contains(tap.Value)) AdvanceOrComplete();
        }

        // ---------------------------------------------------------- layout

        private float Scale
        {
            get { return HudLayout.ComputeScale(Screen.width, Screen.height); }
        }

        private Rect BoxRect()
        {
            Rect safe = Screen.safeArea;
            Rect2 safeTop = HudLayout.SafeRectTopLeft(
                Screen.width, Screen.height,
                safe.x, safe.y, safe.width, safe.height);
            float s = Scale;
            float w = Mathf.Min(safeTop.W * 0.72f, 1240f * s);
            float h = 232f * s;
            float x = safeTop.X + (safeTop.W - w) * 0.5f;
            float y = safeTop.MaxY - h - 36f * s;
            return new Rect(x, y, w, h);
        }

        private Rect SkipRect(Rect box)
        {
            float s = Scale;
            return new Rect(box.xMax - 132f * s, box.y + 14f * s,
                118f * s, 52f * s);
        }

        private Rect ChoiceRect(Rect box, int index)
        {
            float s = Scale;
            float w = Mathf.Min(box.width * 0.52f, 560f * s);
            float h = 64f * s;
            float x = box.x + (box.width - w) * 0.5f;
            float y = box.y - (index + 1) * (h + 12f * s) - 8f * s;
            return new Rect(x, y, w, h);
        }

        // ------------------------------------------------------------ draw

        private static readonly Color Ink = new Color(0.07f, 0.05f, 0.11f);
        private static readonly Color Panel = new Color(0.10f, 0.08f, 0.16f);
        private static readonly Color Gold = new Color(0.85f, 0.64f, 0.25f);
        private static readonly Color Pale = new Color(0.92f, 0.90f, 0.96f);
        private static readonly Color Muted = new Color(0.72f, 0.70f, 0.80f);

        private void OnGUI()
        {
            if (!IsOpen || _session.Current == null) return;
            EnsureResources();
            Color previous = GUI.color;
            int previousDepth = GUI.depth;
            GUI.depth = -20; // above HUD/debug
            float s = Scale;
            Rect box = BoxRect();
            DialogueLine line = _session.Current;

            // Candidate UI plates (114 loadable; wired here).
            Texture2D plateTex =
                ProductionArt.UiTexture("dialogue_plate");
            if (plateTex != null)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(box, plateTex);
            }
            else
            {
                DrawRect(new Rect(box.x - 3f * s, box.y - 3f * s,
                    box.width + 6f * s, box.height + 6f * s),
                    WithAlpha(Gold, 0.75f));
                DrawRect(box, WithAlpha(Panel, 0.94f));
            }

            if (!line.IsStage)
            {
                var plate = new Rect(box.x + 28f * s, box.y + 16f * s,
                    360f * s, 44f * s);
                Texture2D nameTex =
                    ProductionArt.UiTexture("dialogue_name_plate");
                if (nameTex != null)
                {
                    GUI.color = Color.white;
                    GUI.DrawTexture(plate, nameTex);
                }
                else DrawRect(plate, WithAlpha(Gold, 0.92f));
                GUI.color = WithAlpha(Ink, 1f);
                GUI.Label(new Rect(plate.x + 16f * s, plate.y,
                    plate.width, plate.height),
                    line.SpeakerName, _plateStyle);
            }

            Rect skip = SkipRect(box);
            DrawRect(skip, WithAlpha(Ink, 0.85f));
            Texture2D skipIcon = ProductionArt.UiTexture("icon_skip");
            if (skipIcon != null)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(skip.x + 6f * s,
                    skip.y + 6f * s, 40f * s, 40f * s), skipIcon);
            }
            GUI.color = WithAlpha(Pale, 1f);
            GUI.Label(skip, "Skip >>", _hintStyle);

            var body = new Rect(box.x + 36f * s, box.y + 74f * s,
                box.width - 72f * s, box.height - 116f * s);
            GUI.color = WithAlpha(line.IsStage ? Muted : Pale, 1f);
            GUI.Label(body, VisibleText,
                line.IsStage ? _stageStyle : _bodyStyle);

            if (_session.AwaitingChoice)
            {
                for (int i = 0; i < _session.Choices.Count; i++)
                {
                    Rect choice = ChoiceRect(box, i);
                    Texture2D choiceTex = ProductionArt.UiTexture(
                        "dialogue_choice_plate");
                    if (choiceTex != null)
                    {
                        GUI.color = Color.white;
                        GUI.DrawTexture(choice, choiceTex);
                    }
                    else
                    {
                        DrawRect(new Rect(choice.x - 3f * s,
                            choice.y - 3f * s, choice.width + 6f * s,
                            choice.height + 6f * s),
                            WithAlpha(Gold, 0.85f));
                        DrawRect(choice, WithAlpha(Panel, 0.96f));
                    }
                    GUI.color = WithAlpha(Pale, 1f);
                    GUI.Label(choice, _session.Choices[i], _choiceStyle);
                }
            }
            else
            {
                var hint = new Rect(box.xMax - 300f * s,
                    box.yMax - 44f * s, 264f * s, 34f * s);
                GUI.color = WithAlpha(Muted, 1f);
                GUI.Label(hint, LineFullyShown ? "Tap to continue"
                    : "Tap to show all", _hintStyle);
                if (LineFullyShown)
                {
                    Texture2D chevron = ProductionArt.UiTexture(
                        "dialogue_advance_chevron");
                    if (chevron != null)
                    {
                        GUI.color = Color.white;
                        GUI.DrawTexture(new Rect(box.xMax - 52f * s,
                            box.yMax - 46f * s, 36f * s, 36f * s),
                            chevron);
                    }
                }
            }

            GUI.color = previous;
            GUI.depth = previousDepth;
        }

        private void DrawRect(Rect rect, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(rect, _white);
        }

        private static Color WithAlpha(Color c, float a)
        {
            c.a = a;
            return c;
        }

        private void EnsureResources()
        {
            if (_white == null)
            {
                _white = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                _white.SetPixel(0, 0, Color.white);
                _white.Apply(false, true);
                _white.hideFlags = HideFlags.HideAndDontSave;
            }
            float s = Scale;
            if (_bodyStyle == null || Mathf.Abs(s - _styledScale) > 0.01f)
            {
                _styledScale = s;
                _bodyStyle = MakeStyle(34f * s, FontStyle.Normal);
                _stageStyle = MakeStyle(32f * s, FontStyle.Italic);
                _plateStyle = MakeStyle(28f * s, FontStyle.Bold);
                _plateStyle.alignment = TextAnchor.MiddleLeft;
                _choiceStyle = MakeStyle(30f * s, FontStyle.Bold);
                _choiceStyle.alignment = TextAnchor.MiddleCenter;
                _hintStyle = MakeStyle(22f * s, FontStyle.Bold);
                _hintStyle.alignment = TextAnchor.MiddleCenter;
            }
        }

        private static GUIStyle MakeStyle(float fontSize, FontStyle style)
        {
            return new GUIStyle
            {
                fontSize = Mathf.Max(12, Mathf.RoundToInt(fontSize)),
                alignment = TextAnchor.UpperLeft,
                fontStyle = style,
                wordWrap = true,
                clipping = TextClipping.Clip,
            };
        }

        private void OnDestroy()
        {
            if (_white != null) Destroy(_white);
        }
    }
}
