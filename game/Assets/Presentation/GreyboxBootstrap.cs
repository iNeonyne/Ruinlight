using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Data;
using Eclipsia.Gameplay;
using Eclipsia.Gameplay.Enemies;
using Eclipsia.Presentation.Hud;
using UnityEngine;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// Scene entry point: builds the Gate 1A greybox from authored data,
    /// spawns Elyra's placeholder (brightest value, foot pivot, diamond
    /// contact shadow), wires input + camera, and minimally wires the
    /// touch HUD and one Chapter 1 enemy pack (Framework V2 integration).
    /// Placeholder art is testing-only and must not define Gate 1A;
    /// production sprites replace the body quads later.
    ///
    /// Minimal combat wiring, honestly scoped: HUD presses drive repair
    /// (25 energy -> 18% HP), Dawnbrand cooldown once resonance unlocks
    /// it, and the ultimate gauge/Eclipse state; Cinder/Umbral stay
    /// locked (Ch.2 / later). Enemy brains tick at 60 Hz and strikes are
    /// consumed once and logged — damage pricing is encounter data that
    /// does not exist yet, so no HP is deducted here. Line-of-sight is
    /// not modelled (brains still enforce aggro range, sanctuary
    /// no-aggro, leash and the Ch.1 single attack token).
    /// </summary>
    public sealed class GreyboxBootstrap : MonoBehaviour
    {
        private ElyraController _elyra;
        private TouchHud _hud;
        private EnemyEncounter _encounter;
        private readonly List<EnemyView> _enemyViews = new List<EnemyView>();

        // Combat pools the HUD displays (three separate resources, canon).
        private HealthState _health;
        private RepairEnergyPool _repair;
        private UltimateGauge _ultimate;
        private SkillCooldowns _cooldowns;
        private EclipseState _eclipse;
        private float _simAccumulator;

        private sealed class EnemyView
        {
            public EnemyBrain Brain;
            public Transform Root;
            public SpriteRenderer Body;
            public SpriteRenderer Telegraph;
        }

        private void Awake()
        {
            Application.targetFrameRate = 120;

            LevelDef level = Gate1ALevel.Build();
            List<string> errors = LevelGraphValidator.Validate(level);
            for (int i = 0; i < errors.Count; i++)
                Debug.LogError("[Gate1A] Level validation: " + errors[i]);
            if (errors.Count == 0)
                Debug.Log("[Gate1A] Level graph OK: crater -> sanctuary -> clearing, resonance gate ordered.");

            var worldRoot = new GameObject("GreyboxWorld");
            GreyboxLevelBuilder.BuiltLevel built = GreyboxLevelBuilder.Build(level, worldRoot.transform);

            _health = new HealthState(ElyraStats.MaxHp(1));
            _repair = new RepairEnergyPool();
            _ultimate = new UltimateGauge();
            _cooldowns = new SkillCooldowns();
            _eclipse = new EclipseState();

            _elyra = BuildElyraPlaceholder();
            _elyra.Initialise(level, built.Collision, built.HeightField);

            // Touch HUD + keyboard/gamepad merged: strongest move wins,
            // dash press is consumed by TouchHud.Read (never twice).
            _hud = new GameObject("TouchHud").AddComponent<TouchHud>();
            _hud.Pressed += OnHudPressed;
            _elyra.InputSource = new CompositeInputSource(_hud, new InputSystemAdapter());
            PushHudState();
            Debug.Log("[Gate1A] HUD wired: repair cost " + ElyraStats.RepairEnergyCost
                      + ", Dawnbrand locked until resonance, Cinder/Umbral locked.");

            BuildEnemyPack(built.HeightField);

            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
            }
            GreyboxCamera greyCam = cam.GetComponent<GreyboxCamera>();
            if (greyCam == null) greyCam = cam.gameObject.AddComponent<GreyboxCamera>();
            greyCam.Initialise(_elyra, built.RenderBounds);
        }

        /// <summary>
        /// One standard Ch.1 pack in the crater teach zone (threat 9 of
        /// 8-12, 1 attack token): front-line + rusher + 2 swarm + shield.
        /// Grey placeholder bodies with diamond shadows; telegraph diamond
        /// grows with windup progress (shape + label-free greybox cue).
        /// </summary>
        private void BuildEnemyPack(HeightField heightField)
        {
            _encounter = new EnemyEncounter(1);
            var roles = new List<EnemyRole>
            {
                EnemyRole.FrontLine, EnemyRole.Rusher,
                EnemyRole.Swarm, EnemyRole.Swarm, EnemyRole.Shield,
            };
            var homes = new List<Vec2>
            {
                new Vec2(4.5f, -2f), new Vec2(5.5f, 0.5f),
                new Vec2(3f, 1.5f), new Vec2(6f, 2.5f), new Vec2(4f, -4.5f),
            };
            string error;
            if (!_encounter.TrySpawnPack(roles, null, homes, false, out error))
            {
                Debug.LogError("[Gate1A] Enemy pack refused: " + error);
                return;
            }

            var root = new GameObject("Enemies");
            for (int i = 0; i < _encounter.Enemies.Count; i++)
            {
                EnemyBrain brain = _encounter.Enemies[i];
                var view = new EnemyView { Brain = brain };

                var go = new GameObject("Enemy_" + brain.Role + "_" + brain.Id);
                go.transform.SetParent(root.transform, false);
                view.Root = go.transform;

                var shadow = new GameObject("Shadow");
                shadow.transform.SetParent(go.transform, false);
                shadow.transform.localPosition = new Vector3(0f, -0.05f, 0f);
                shadow.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
                var shadowSr = shadow.AddComponent<SpriteRenderer>();
                shadowSr.sprite = GreyboxLevelBuilder.DiamondSprite;
                shadowSr.color = new Color(0f, 0f, 0f, 0.45f);
                shadowSr.sortingOrder = 0;

                var telegraph = new GameObject("Telegraph");
                telegraph.transform.SetParent(go.transform, false);
                telegraph.transform.localPosition = new Vector3(0f, -0.04f, 0f);
                view.Telegraph = telegraph.AddComponent<SpriteRenderer>();
                view.Telegraph.sprite = GreyboxLevelBuilder.DiamondSprite;
                view.Telegraph.color = new Color(0.95f, 0.35f, 0.15f, 0.55f);
                view.Telegraph.sortingOrder = 1;
                view.Telegraph.enabled = false;

                var body = new GameObject("BodyPlaceholder");
                body.transform.SetParent(go.transform, false);
                body.transform.localScale = new Vector3(0.7f, 1.1f, 1f);
                view.Body = body.AddComponent<SpriteRenderer>();
                view.Body.sprite = GreyboxLevelBuilder.UnitSprite;
                view.Body.color = ColourForRole(brain.Role);
                view.Body.sortingOrder = 2;

                _enemyViews.Add(view);
            }
            SyncEnemyViews(heightField);
            Debug.Log("[Gate1A] Enemies wired: " + _encounter.LiveCount
                      + " live, threat " + EncounterComposer.ThreatTotal(roles, null)
                      + " (standard 8-12), attack tokens " + _encounter.Tokens.TokenCap + " (Ch.1).");
        }

        private static Color ColourForRole(EnemyRole role)
        {
            // Muted corruption-adjacent greys/purples; never Elyra's red core.
            switch (role)
            {
                case EnemyRole.Swarm: return new Color(0.45f, 0.38f, 0.50f);
                case EnemyRole.Rusher: return new Color(0.55f, 0.30f, 0.45f);
                case EnemyRole.Shield: return new Color(0.38f, 0.36f, 0.48f);
                default: return new Color(0.50f, 0.34f, 0.52f); // FrontLine
            }
        }

        private HeightField _heightFieldForViews;

        private void SyncEnemyViews(HeightField heightField)
        {
            if (heightField != null) _heightFieldForViews = heightField;
            for (int i = 0; i < _enemyViews.Count; i++)
            {
                EnemyView view = _enemyViews[i];
                Vec2 ground = view.Brain.Position;
                float height = _heightFieldForViews != null
                    ? _heightFieldForViews.HeightAt(ground) : 0f;
                Vec2 render = IsoMath.GroundToRender(ground, height);
                view.Root.position = new Vector3(render.X, render.Y, 0f);
                int order = IsoMath.SortingOrder(ground, height);
                view.Body.sortingOrder = order + 2;
                view.Telegraph.sortingOrder = order + 1;
                bool telegraphing = view.Brain.IsTelegraphing;
                view.Telegraph.enabled = telegraphing;
                if (telegraphing)
                {
                    float scale = 1.2f + 1.6f * (float)view.Brain.ActiveTelegraph.Progress;
                    view.Telegraph.transform.localScale = new Vector3(scale, scale, 1f);
                }
                view.Body.enabled = view.Brain.State != EnemyState.Dead;
            }
        }

        private void Update()
        {
            if (_elyra == null) return;
            _simAccumulator += Mathf.Min(Time.deltaTime, 0.25f);
            while (_simAccumulator >= ElyraMetrics.SimStep)
            {
                _simAccumulator -= ElyraMetrics.SimStep;
                TickSim();
            }
            SyncEnemyViews(null);
            PushHudState();
        }

        private void TickSim()
        {
            _cooldowns.Tick();
            _eclipse.Tick();
            if (_encounter == null) return;
            var perception = new EnemyPerception
            {
                PlayerPosition = _elyra.GroundPosition,
                PlayerVisible = true, // greybox: no LOS model yet
                PlayerInSanctuary = _elyra.CurrentZoneId == "sanctuary",
                PlayerDead = _health.IsDead,
            };
            _encounter.Tick(perception, OnEnemyStrike);
        }

        private void OnEnemyStrike(EnemyBrain brain)
        {
            // Strike resolves exactly once; damage pricing is encounter
            // data (not authored yet), so consume + log, deduct nothing.
            float dist = (brain.Position - _elyra.GroundPosition).Length;
            bool overlaps = dist <= brain.Profile.PreferredRange + 0.6f;
            StrikeOutcome outcome = brain.PendingStrike != null
                ? brain.PendingStrike.TryConsume(overlaps, false, false)
                : StrikeOutcome.AlreadyConsumed;
            Debug.Log("[Gate1A] Enemy strike " + brain.Role + " #" + brain.Id
                      + ": " + outcome + " (greybox, no damage priced yet).");
        }

        private void OnHudPressed(HudAction action)
        {
            switch (action)
            {
                case HudAction.Repair:
                    if (_repair.TrySpendRepair())
                        _health.Heal(ElyraStats.RepairHealAmount(_health.MaxHp));
                    break;
                case HudAction.Skill1:
                    if (_elyra.Flags.Contains(Gate1ALevel.ResonanceFlag))
                        _cooldowns.TryCast(SkillId.Dawnbrand);
                    break;
                case HudAction.Ultimate:
                    if (_ultimate.TryConsumeAll())
                    {
                        _health.ApplyUltimateSelfDamage(); // 8% HP, floor 1
                        _eclipse.Activate();
                    }
                    break;
                // Attack/Dash/Skill2/Skill3: no combat verb wired yet
                // (dash moves via TouchHud.Read; Cinder/Umbral locked).
            }
            PushHudState();
        }

        private void PushHudState()
        {
            if (_hud == null || _elyra == null) return;
            _hud.SetState(HudState.FromCombat(
                _health, _repair, _ultimate, _cooldowns, _eclipse,
                _elyra.Flags.Contains(Gate1ALevel.ResonanceFlag),
                false, false,
                _elyra.DashCooldownRemaining, ElyraMetrics.DashCooldown));
        }

        private static ElyraController BuildElyraPlaceholder()
        {
            var root = new GameObject("Elyra");
            var controller = root.AddComponent<ElyraController>();

            // Contact shadow: iso diamond over the 0.60x0.36 foot box
            // (diamond width 0.96, height 0.48), sorted under the body.
            var shadow = new GameObject("Shadow");
            shadow.transform.SetParent(root.transform, false);
            shadow.transform.localPosition = new Vector3(0f, -0.05f, 0f);
            shadow.transform.localScale = new Vector3(0.96f, 0.96f, 1f);
            var shadowSr = shadow.AddComponent<SpriteRenderer>();
            shadowSr.sprite = GreyboxLevelBuilder.DiamondSprite;
            shadowSr.color = new Color(0f, 0f, 0f, 0.45f);
            shadowSr.sortingOrder = 1;

            // Body: PLACEHOLDER Elyra sprite, 48x72 in 96x128 cell at
            // 48 PPU, foot pivot. Greybox only, not production art.
            var body = new GameObject("BodyPlaceholder");
            body.transform.SetParent(root.transform, false);
            var bodySr = body.AddComponent<SpriteRenderer>();
            bodySr.sortingOrder = 2;
            body.AddComponent<ElyraPlaceholderSprite>();

            return controller;
        }

        private void OnGUI()
        {
            if (_elyra == null) return;
            // Debug line sits below the HUD bars (top-left stack).
            string flags = _elyra.Flags.Contains(Gate1ALevel.ResonanceFlag)
                ? "dawnbrand_resonance" : "-";
            GUI.Label(new Rect(12, 150, 900, 24),
                "Gate1A greybox | zone: " + _elyra.CurrentZoneId
                + " | band: " + _elyra.Band
                + " | facing: " + IsoMath.FacingNames[_elyra.FacingIndex]
                + " | ground: " + _elyra.GroundPosition
                + " | flags: " + flags
                + " | enemies: " + (_encounter != null ? _encounter.LiveCount : 0)
                + " | WASD move, Shift run, Space dash");
        }
    }
}
