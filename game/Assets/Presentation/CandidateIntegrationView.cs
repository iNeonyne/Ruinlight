// Ch1 candidate integrator view: places/wires the art-sweep HD
// candidates, UI sprites and audio clips that were loadable but
// unused. Data/rules live in CandidateIntegration (Gameplay,
// pure + self-tested); this MonoBehaviour only renders, animates
// and plays them. Candidates only - independent QC decides
// final. No placeholders: a missing sprite/clip logs an error
// via ArtSweepArt/ProductionAudio and draws/plays nothing.
//
// Alba interior = cutaway alcove at marker_alba during the
// first_meal (day) and chapter1_close (night) scenes, night
// persisting after the close (see CandidateIntegration header
// for the staging decision). Added by GreyboxBootstrap; polls
// Elyra zone/position + DialogueBox session, never touches
// collision, save, combat or streaming state.
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Gameplay;
using Eclipsia.Gameplay.Dialogue;
using Eclipsia.Presentation.Dialogue;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Eclipsia.Presentation
{
    public sealed class CandidateIntegrationView : MonoBehaviour
    {
        /// <summary>Capture hook: force a stage in edit mode
        /// (screenshot tool), bypassing dialogue polling.</summary>
        public static CandidateIntegration.AlbaStage? ForcedStage;

        private sealed class Placed
        {
            public CandidatePlacement Data;
            public SpriteRenderer Renderer;
            public int Phase;
        }

        private readonly List<Placed> _placed = new List<Placed>();
        private readonly List<GameObject> _interiorFloor =
            new List<GameObject>();
        private ElyraController _elyra;
        private DialogueBox _dialogueBox;
        private CandidateIntegration.AlbaStage _stage =
            CandidateIntegration.AlbaStage.Hidden;
        private string _zoneId = "";
        private Vec2 _lastStepPos;
        private bool _stepInit;
        private bool _nearAlba;
        private bool _mapOpen;
        private bool _closeSeen;
        private float _cardUntil;
        private Texture2D _white;
        private SpriteRenderer _nightGrade;
        private GUIStyle _cardStyle;
        private GUIStyle _smallStyle;

        private void Awake()
        {
            BuildPlacements();
            BuildInteriorFloor();
            BuildNightGrade();
            _elyra = FindFirstObjectByType<ElyraController>();
            _dialogueBox = FindFirstObjectByType<DialogueBox>();
            ApplyStage(ForcedStage.HasValue
                ? ForcedStage.Value
                : CandidateIntegration.AlbaStage.Hidden, true);
            int world = 0, interior = 0, ambient = 0;
            for (int i = 0; i < _placed.Count; i++)
            {
                if (_placed[i].Data.Group == CandidateGroup.World)
                    world++;
                else if (_placed[i].Data.Group
                         == CandidateGroup.Interior) interior++;
                else if (_placed[i].Data.Group
                         == CandidateGroup.Ambient) ambient++;
            }
            Debug.Log("[CandidateIntegration] placed " + world
                + " world + " + interior + " interior + " + ambient
                + " ambient HD candidates in Ch1 (candidate, "
                + "QC decides final)");
        }

        private void BuildPlacements()
        {
            var root = new GameObject("CandidateIntegration");
            root.transform.SetParent(transform, false);
            for (int i = 0;
                 i < CandidateIntegration.Placements.Length; i++)
            {
                CandidatePlacement p =
                    CandidateIntegration.Placements[i];
                var go = new GameObject(p.Id);
                go.transform.SetParent(root.transform, false);
                Vec2 render = IsoMath.GroundToRender(
                    new Vec2(p.X, p.Y), p.Band);
                go.transform.position =
                    new Vector3(render.X, render.Y, 0f);
                Vector3 scale = ArtSweepArt.Scale(p.Sprite)
                    * p.ScaleMul;
                go.transform.localScale = scale;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = ArtSweepArt.Sprite(p.Sprite);
                sr.sortingOrder = IsoMath.SortingOrder(
                    new Vec2(p.X, p.Y), p.Band) + p.Layer;
                _placed.Add(new Placed
                {
                    Data = p, Renderer = sr, Phase = i,
                });
            }
        }

        // Night grade as a camera-locked world sprite (not IMGUI)
        // so it renders identically in play and in captures.
        private void BuildNightGrade()
        {
            var go = new GameObject("cand_night_grade");
            go.transform.SetParent(transform, false);
            _nightGrade = go.AddComponent<SpriteRenderer>();
            _nightGrade.sprite =
                ArtSweepArt.Sprite("night_grade_overlay_hd");
            _nightGrade.color = new Color(1f, 1f, 1f, 0.5f);
            _nightGrade.sortingOrder = 9000;
            go.SetActive(false);
        }

        private void LateUpdate()
        {
            if (_nightGrade == null
                || !_nightGrade.gameObject.activeInHierarchy)
                return;
            Camera cam = Camera.main;
            if (cam == null) return;
            Vector3 at = cam.transform.position;
            _nightGrade.transform.position =
                new Vector3(at.x, at.y, 0f);
            float h = cam.orthographicSize * 2f;
            float w = h * cam.aspect;
            // Grade texture is 1024x576 at PPU 128 = 8 x 4.5 units.
            _nightGrade.transform.localScale =
                new Vector3(w / 8f, h / 4.5f, 1f);
        }

        private void BuildInteriorFloor()
        {
            var root = new GameObject("AlbaInteriorFloor");
            root.transform.SetParent(transform, false);
            for (int dx = -3; dx <= 3; dx++)
                for (int dy = -2; dy <= 2; dy++)
                {
                    string tile =
                        CandidateIntegration.InteriorTile(dx, dy);
                    var go = new GameObject("alba_floor_" + dx
                        + "_" + dy);
                    go.transform.SetParent(root.transform, false);
                    Vec2 ground = new Vec2(
                        CandidateIntegration.AlbaX + dx,
                        CandidateIntegration.AlbaY + dy);
                    Vec2 render = IsoMath.GroundToRender(ground, 0f);
                    go.transform.position =
                        new Vector3(render.X, render.Y, 0f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = ArtSweepArt.Sprite(tile);
                    sr.sortingOrder =
                        IsoMath.SortingOrder(ground, 0f) - 300;
                    _interiorFloor.Add(go);
                }
        }

        /// <summary>Show/hide alcove + night dressing, swap night
        /// variants. Public for the screenshot capture tool.</summary>
        public void ApplyStage(CandidateIntegration.AlbaStage stage,
            bool force)
        {
            if (!force && stage == _stage) return;
            _stage = stage;
            bool interior = stage
                != CandidateIntegration.AlbaStage.Hidden;
            bool night = stage
                == CandidateIntegration.AlbaStage.Night;
            if (_nightGrade != null)
            {
                _nightGrade.gameObject.SetActive(night);
                if (night) LateUpdate();
            }
            for (int i = 0; i < _interiorFloor.Count; i++)
                _interiorFloor[i].SetActive(interior);
            for (int i = 0; i < _placed.Count; i++)
            {
                Placed placed = _placed[i];
                CandidatePlacement p = placed.Data;
                bool visible = p.Group == CandidateGroup.World
                    || p.Group == CandidateGroup.Ambient
                    || (p.Group == CandidateGroup.Interior && interior)
                    || (p.Group == CandidateGroup.NightOnly && night);
                placed.Renderer.gameObject.SetActive(visible);
                if (p.Sprite.StartsWith("night_")
                    && p.Sprite.Contains("pool"))
                    placed.Renderer.color =
                        new Color(1f, 1f, 1f, 0.65f);
                if (night && p.NightSprite.Length > 0)
                {
                    placed.Renderer.sprite =
                        ArtSweepArt.Sprite(p.NightSprite);
                    placed.Renderer.transform.localScale =
                        ArtSweepArt.Scale(p.NightSprite) * p.ScaleMul;
                }
                else if (p.SwaySprite.Length == 0
                         && p.Group != CandidateGroup.Ambient)
                {
                    placed.Renderer.sprite =
                        ArtSweepArt.Sprite(p.Sprite);
                    placed.Renderer.transform.localScale =
                        ArtSweepArt.Scale(p.Sprite) * p.ScaleMul;
                }
            }
            if (Application.isPlaying && interior)
            {
                ProductionAudio.PlayAmbience(night
                    ? "amb_interior_night_loop"
                    : "amb_interior_hearth_loop");
                ProductionAudio.PlayMusic(
                    CandidateIntegration.MusicFor("briarford", stage));
                if (stage == CandidateIntegration.AlbaStage.Meal)
                    ProductionAudio.Play(
                        "sfx_interact_confirm", 0.6f);
            }
        }

        private void Update()
        {
            AnimateCandidates();
            if (_elyra == null)
                _elyra = FindFirstObjectByType<ElyraController>();
            if (_dialogueBox == null)
                _dialogueBox = FindFirstObjectByType<DialogueBox>();
            PollStage();
            PollZoneAudio();
            PollFootsteps();
            PollAlbaPrompt();
            PollMap();
        }

        private void AnimateCandidates()
        {
            float t = Time.unscaledTime;
            for (int i = 0; i < _placed.Count; i++)
            {
                Placed placed = _placed[i];
                if (!placed.Renderer.gameObject.activeInHierarchy)
                    continue;
                CandidatePlacement p = placed.Data;
                if (p.Group == CandidateGroup.Ambient
                    || p.Id.StartsWith("cand_amb_"))
                {
                    int frame = (int)((t * 3.5f + placed.Phase) % 3f);
                    string name = frame == 0 ? p.Sprite
                        : p.Sprite + "_f" + (frame + 1);
                    Sprite sprite = ArtSweepArt.Sprite(name);
                    if (sprite != null)
                        placed.Renderer.sprite = sprite;
                }
                else if (p.SwaySprite.Length > 0
                         && _stage
                            != CandidateIntegration.AlbaStage.Night)
                {
                    bool sway = ((int)(t * 1.1f + placed.Phase) % 2)
                        == 0;
                    placed.Renderer.sprite = ArtSweepArt.Sprite(
                        sway ? p.SwaySprite : p.Sprite);
                }
            }
        }

        private void PollStage()
        {
            if (ForcedStage.HasValue) return;
            DialogueSession session = _dialogueBox != null
                ? _dialogueBox.Session : null;
            bool closeSeen = session != null
                && session.HasSeen(AlbaInteraction.CloseTrigger);
            if (closeSeen && !_closeSeen && Application.isPlaying)
            {
                _cardUntil = Time.unscaledTime + 6f;
                ProductionAudio.Play("sfx_unlock_card", 0.8f, true);
                ProductionAudio.Play("sfx_save_confirm", 0.6f);
            }
            _closeSeen = closeSeen;
            ApplyStage(CandidateIntegration.StageFor(
                session != null ? session.ActiveTrigger : null,
                closeSeen), false);
        }

        private void PollZoneAudio()
        {
            if (!Application.isPlaying || _elyra == null) return;
            string zone = _elyra.CurrentZoneId ?? "";
            if (zone == _zoneId) return;
            _zoneId = zone;
            bool night = _stage
                == CandidateIntegration.AlbaStage.Night;
            if (_stage == CandidateIntegration.AlbaStage.Hidden)
            {
                string ambience =
                    CandidateIntegration.AmbienceFor(zone, night);
                if (ambience.Length > 0)
                    ProductionAudio.PlayAmbience(ambience);
                string music = CandidateIntegration.MusicFor(
                    zone, _stage);
                // Never fight the bootstrap boss/combat stems in
                // the clearing; zone music is explore/sanctuary.
                if (music.Length > 0 && zone != "clearing")
                    ProductionAudio.PlayMusic(music);
            }
        }

        private void PollFootsteps()
        {
            if (!Application.isPlaying || _elyra == null) return;
            Vec2 pos = _elyra.GroundPosition;
            if (!_stepInit)
            {
                _lastStepPos = pos;
                _stepInit = true;
                return;
            }
            if ((pos - _lastStepPos).Length < 1.7f) return;
            _lastStepPos = pos;
            bool dialogueOpen = _dialogueBox != null
                && _dialogueBox.IsOpen;
            if (dialogueOpen) return;
            string surface = CandidateIntegration.StepSurfaceFor(
                _zoneId, _stage);
            // Ford crossing stones on the south road.
            if (Mathf.Abs(pos.X - 18f) < 1.5f
                && Mathf.Abs(pos.Y + 38f) < 1.5f)
                surface = "ford";
            ProductionAudio.PlayVariant(
                "sfx_step_" + surface, 3, 0.35f);
        }

        private void PollAlbaPrompt()
        {
            if (_elyra == null) return;
            Vec2 alba = new Vec2(CandidateIntegration.AlbaX,
                CandidateIntegration.AlbaY);
            bool near = AlbaInteraction.InRange(
                _elyra.GroundPosition, alba)
                && _elyra.CurrentZoneId == AlbaInteraction.ZoneId
                && (_dialogueBox == null || !_dialogueBox.IsOpen);
            if (near && !_nearAlba && Application.isPlaying)
                ProductionAudio.Play("sfx_interact_prompt", 0.5f);
            _nearAlba = near;
        }

        private void PollMap()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && kb.mKey.wasPressedThisFrame)
                ToggleMap();
        }

        private void ToggleMap()
        {
            _mapOpen = !_mapOpen;
            if (Application.isPlaying)
                ProductionAudio.Play(_mapOpen
                    ? "sfx_ui_confirm" : "sfx_ui_cancel", 0.6f);
        }

        // ------------------------------------------------------ GUI
        private void OnGUI()
        {
            EnsureGui();
            int previousDepth = GUI.depth;
            Color previous = GUI.color;

            // Night grade is a camera-locked world sprite
            // (BuildNightGrade), under HUD/dialogue IMGUI.

            DrawMapButton();
            if (_mapOpen) DrawMap();
            if (_nearAlba && !_mapOpen) DrawInteractPrompt();
            if (Time.unscaledTime < _cardUntil) DrawChapterCard();

            GUI.color = previous;
            GUI.depth = previousDepth;
        }

        private Rect MapButtonRect()
        {
            float s = Mathf.Max(0.6f, Screen.height / 1080f);
            return new Rect(Screen.width - 150f * s, 24f * s,
                110f * s, 110f * s);
        }

        private void DrawMapButton()
        {
            GUI.depth = -12;
            Rect rect = MapButtonRect();
            Texture2D icon = ProductionArt.UiTexture("icon_map");
            GUI.color = Color.white;
            if (icon != null) GUI.DrawTexture(rect, icon);
            Event e = Event.current;
            if (e != null && e.type == EventType.MouseDown
                && rect.Contains(e.mousePosition))
            {
                ToggleMap();
                e.Use();
            }
        }

        private void DrawInteractPrompt()
        {
            GUI.depth = -15;
            float s = Mathf.Max(0.6f, Screen.height / 1080f);
            var rect = new Rect(Screen.width * 0.5f - 170f * s,
                Screen.height - 330f * s, 340f * s, 96f * s);
            Texture2D btn = ProductionArt.UiTexture("btn_interact");
            Texture2D icon = ProductionArt.UiTexture("icon_interact");
            GUI.color = Color.white;
            if (btn != null) GUI.DrawTexture(rect, btn);
            if (icon != null)
                GUI.DrawTexture(new Rect(rect.x + 18f * s,
                    rect.y + 14f * s, 68f * s, 68f * s), icon);
            GUI.color = new Color(0.92f, 0.90f, 0.96f);
            GUI.Label(new Rect(rect.x + 96f * s, rect.y,
                rect.width - 100f * s, rect.height),
                "Sister Alba", _smallStyle);
        }

        private void DrawChapterCard()
        {
            GUI.depth = -18;
            float s = Mathf.Max(0.6f, Screen.height / 1080f);
            var card = new Rect(Screen.width * 0.5f - 560f * s,
                Screen.height * 0.16f, 1120f * s, 416f * s);
            Texture2D plate = ProductionArt.UiTexture("card_plate");
            Texture2D logo = ProductionArt.UiTexture("logo_eclipsia");
            Texture2D safe =
                ProductionArt.UiTexture("icon_sanctuary_safe");
            GUI.color = Color.white;
            if (plate != null) GUI.DrawTexture(card, plate);
            if (logo != null)
                GUI.DrawTexture(new Rect(card.x + 260f * s,
                    card.y + 36f * s, 600f * s, 172f * s), logo);
            if (safe != null)
                GUI.DrawTexture(new Rect(card.x + 500f * s,
                    card.y + 220f * s, 120f * s, 120f * s), safe);
            GUI.color = new Color(0.92f, 0.90f, 0.96f);
            GUI.Label(new Rect(card.x, card.y + 340f * s,
                card.width, 56f * s),
                "Chapter 1 complete — Ashes of the West",
                _cardStyle);
        }

        private void DrawMap()
        {
            GUI.depth = -25;
            float s = Mathf.Max(0.6f, Screen.height / 1080f);
            GUI.color = new Color(0.04f, 0.03f, 0.08f, 0.88f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width,
                Screen.height), _white);
            float size = Mathf.Min(Screen.height * 0.86f,
                Screen.width * 0.62f);
            var panel = new Rect((Screen.width - size) * 0.5f,
                (Screen.height - size) * 0.5f, size, size);
            Texture2D plate =
                ProductionArt.UiTexture("map_panel_plate");
            Texture2D map = Resources.Load<Texture2D>(
                "Production/west_map_fragment_hd");
            GUI.color = Color.white;
            if (plate != null) GUI.DrawTexture(panel, plate);
            var inner = new Rect(panel.x + size * 0.07f,
                panel.y + size * 0.07f, size * 0.86f, size * 0.86f);
            if (map != null) GUI.DrawTexture(inner, map);
            // Markers: ground -64..64 -> inner rect (north up).
            DrawMarker(inner, 16f, 12f, "marker_sanctuary", s);
            DrawMarker(inner, 38f, -6f, "marker_sanctuary", s);
            DrawMarker(inner, 42f, -30f, "marker_settlement", s);
            DrawMarker(inner, -42f, -30f, "marker_settlement", s);
            DrawMarker(inner, 44f, 30f, "marker_settlement", s);
            DrawMarker(inner, 0f, 27f, "marker_boss", s);
            DrawMarker(inner, CandidateIntegration.AlbaX,
                CandidateIntegration.AlbaY, "marker_objective", s);
            if (_elyra != null)
                DrawMarker(inner, _elyra.GroundPosition.X,
                    _elyra.GroundPosition.Y, "marker_player", s);
            GUI.color = new Color(0.92f, 0.90f, 0.96f);
            GUI.Label(new Rect(panel.x, panel.y - 52f * s,
                panel.width, 48f * s),
                "The West — Chapter 1", _cardStyle);
            var close = new Rect(panel.xMax - 84f * s,
                panel.y + 12f * s, 72f * s, 72f * s);
            Texture2D closeIcon =
                ProductionArt.UiTexture("icon_close");
            GUI.color = Color.white;
            if (closeIcon != null) GUI.DrawTexture(close, closeIcon);
            Event e = Event.current;
            if (e != null && e.type == EventType.MouseDown
                && (close.Contains(e.mousePosition)
                    || !panel.Contains(e.mousePosition)))
            {
                ToggleMap();
                e.Use();
            }
        }

        private void DrawMarker(Rect inner, float groundX,
            float groundY, string iconName, float s)
        {
            Texture2D icon = ProductionArt.UiTexture(iconName);
            if (icon == null) return;
            float u = (groundX + 64f) / 128f;
            float v = 1f - (groundY + 64f) / 128f;
            float size = 54f * s;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(
                inner.x + u * inner.width - size * 0.5f,
                inner.y + v * inner.height - size * 0.5f,
                size, size), icon);
        }

        private void EnsureGui()
        {
            if (_white == null)
            {
                _white = new Texture2D(1, 1, TextureFormat.RGBA32,
                    false);
                _white.SetPixel(0, 0, Color.white);
                _white.Apply(false, true);
                _white.hideFlags = HideFlags.HideAndDontSave;
            }
            float s = Mathf.Max(0.6f, Screen.height / 1080f);
            if (_cardStyle == null)
            {
                _cardStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontStyle = FontStyle.Bold,
                };
                _smallStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleLeft,
                    fontStyle = FontStyle.Bold,
                };
            }
            _cardStyle.fontSize = Mathf.RoundToInt(40f * s);
            _smallStyle.fontSize = Mathf.RoundToInt(34f * s);
        }
    }
}
