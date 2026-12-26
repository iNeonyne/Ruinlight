using System;
using System.Collections.Generic;
using System.IO;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Save;
using Eclipsia.Data;
using Eclipsia.Gameplay;
using Eclipsia.Gameplay.Combat;
using Eclipsia.Gameplay.Enemies;
using Eclipsia.Gameplay.Sanctuary;
using Eclipsia.Presentation.Hud;
using UnityEngine;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// Scene entry point + integrator: builds the Gate 1A greybox from
    /// authored data and drives the whole combat loop at 60 Hz -
    /// buffered input (touch + keyboard/gamepad, 200 ms, priority
    /// dash > ultimate > skill > basic) -> CombatLoop (basic chain,
    /// Dawnbrand cast startup->HitReady->ResolveCast, locked
    /// Cinder/Umbral/Eclipse, dash i-frames, hitstop freeze) ->
    /// movement -> enemy pack (tokens, burn/mark ticking, death/
    /// rewards, leash reset) -> remnant boss (phases, <=3 telegraphs,
    /// clearing arena band 2) -> HUD (HP/repair/ult, cooldowns + locked
    /// icons, boss bar, objective). Placeholder art is testing-only.
    ///
    /// Save wiring (ticket A): GameSaveSession loads the newest valid
    /// autosave/manual save before the loop is built (level, unlocks,
    /// sanctuary, resonance/gate, safe position, boss-cleared all
    /// restore), and autosaves only at safe boundaries - sanctuary
    /// rest, shrine resonance, death respawn, boss clear, pause/quit
    /// while safe. A newer-schema or all-corrupt save blocks writes
    /// and applies nothing until a menu can offer update/new-game;
    /// editor edit-mode (screenshot tool) never touches saves.
    ///
    /// Line of sight (ticket A): per-enemy eye-line perception (a
    /// packmate behind a wall does not aggro), enemy/boss strikes
    /// wall-clipped at resolve (WallStopped, telegraph drawn shortened
    /// to the blocking wall). Boss pools are exempt - the hazard is
    /// placed at Elyra's snapshot position; leaving it is the answer.
    ///
    /// Honest greybox limits: no enemy-vs-prop collision (brains can
    /// be shoved into props; LOS endpoint-inside exemption covers
    /// their strikes), Elyra's own attacks are not wall-clipped yet
    /// (enemy/boss only, per ticket), the boss still decides attacks
    /// without LOS (pools keep pressure behind pillars), no enemy
    /// projectiles for Cinder to clear yet.
    /// </summary>
    public sealed class GreyboxBootstrap : MonoBehaviour
    {
        private const int ElyraLevel = 1;
        private const float PlayerRadius = 0.3f; // foot radius (metrics)

        private ElyraController _elyra;
        private TouchHud _hud;
        private GreyboxCamera _camera;
        private CombatLoop _loop;
        private EnemyEncounter _encounter;
        private BossRemnant _boss;
        private SanctuaryService _sanctuary;
        private LevelDef _level;
        private HeightField _heightField;
        private CollisionWorld _collision;
        private LineOfSightWorld _los;
        private GameSaveSession _save;
        private Func<EnemyBrain, EnemyPerception> _perceptionFor;
        private float _playtimeSeconds;
        private bool _bossClearAutosaved;
        private bool _saveBlockedLogged;
        private IElyraInputSource _input;
        private readonly List<EnemyView> _enemyViews = new List<EnemyView>();
        private readonly List<IAttackTarget> _targets = new List<IAttackTarget>();
        private readonly List<SpriteRenderer> _bossTelegraphViews =
            new List<SpriteRenderer>();
        private float _simAccumulator;
        private bool _inSanctuary;
        private int _deathTicksLeft;

        private sealed class EnemyView
        {
            public EnemyActor Actor;
            public Transform Root;
            public SpriteRenderer Body;
            public Transform TelegraphRoot;
            public SpriteRenderer Telegraph;
            public Color BaseColour;
            public double LastHp;
            public float FlashUntil;
        }

        private void Awake()
        {
            Application.targetFrameRate = 120;

            _level = Gate1ALevel.Build();
            List<string> errors = LevelGraphValidator.Validate(_level);
            for (int i = 0; i < errors.Count; i++)
                Debug.LogError("[Gate1A] Level validation: " + errors[i]);
            if (errors.Count == 0)
                Debug.Log("[Gate1A] Level graph OK: crater -> sanctuary -> clearing, resonance gate ordered.");

            var worldRoot = new GameObject("GreyboxWorld");
            GreyboxLevelBuilder.BuiltLevel built =
                GreyboxLevelBuilder.Build(_level, worldRoot.transform);
            _heightField = built.HeightField;
            _collision = built.Collision;
            _los = LevelLineOfSight.Build(_level);

            // Save first: level/unlocks/sanctuary/restore all read it.
            _save = LoadSaveSession();
            int elyraLevel = _save.HasLoadedSave
                ? ElyraStats.ClampLevel(_save.Data.PlayerLevel)
                : ElyraLevel;
            _loop = new CombatLoop(elyraLevel);
            _save.ApplyUnlocks(_loop);
            _sanctuary = new SanctuaryService();
            _sanctuary.Register(new SanctuaryDef(
                SanctuaryService.Gate1ASanctuaryId, "western_battlefield",
                new Vec2(16f, 11f)) { Radius = 3f });
            if (_save.HasLoadedSave) _sanctuary.LoadFromSave(_save.Data);

            _elyra = BuildElyraPlaceholder();
            _elyra.Initialise(_level, built.Collision, built.HeightField);
            _elyra.DrivenExternally = true;
            _elyra.ResonanceGranted += OnResonanceGranted;
            ApplyLoadedSave();
            _perceptionFor = PerceptionFor;

            _hud = new GameObject("TouchHud").AddComponent<TouchHud>();
            _input = new CompositeInputSource(_hud, new InputSystemAdapter());

            BuildEnemyPack();
            BuildBoss();
            if (_save.IsBossCleared)
            {
                _boss.MarkClearedFromSave();
                _bossClearAutosaved = true; // already persisted; no boot write
                Debug.Log("[Gate1A] Save restore: remnant already broken.");
            }
            PushHudState();
            Debug.Log("[Gate1A] Combat wired: basic chain + dash i-frames live, "
                      + "Dawnbrand locked until shrine resonance, "
                      + "Cinder/Umbral/Eclipse locked (later chapters).");

            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
            }
            _camera = cam.GetComponent<GreyboxCamera>();
            if (_camera == null) _camera = cam.gameObject.AddComponent<GreyboxCamera>();
            _camera.Initialise(_elyra, built.RenderBounds);
        }

        private void OnResonanceGranted()
        {
            _loop.Unlock(SkillId.Dawnbrand);
            // Gate opens for movement and sight together, always.
            _los.SetEnabled(Gate1ALevel.ResonanceGateId, false);
            Debug.Log("[Gate1A] Dawnbrand Arc unlocked by shrine resonance.");
            AutosaveAtSafeBoundary(_elyra.GroundPosition, true, "shrine resonance");
        }

        private GameSaveSession LoadSaveSession()
        {
            if (Application.isEditor && !Application.isPlaying)
                return GameSaveSession.Disabled(
                    "editor edit-mode: save load/write disabled");
            var store = new SaveStore(
                Path.Combine(Application.persistentDataPath, "saves"));
            GameSaveSession session = GameSaveSession.Load(store);
            string line = "[Gate1A] Save: " + session.State
                + " (" + session.Detail + ").";
            if (session.WritesBlocked) Debug.LogError(line
                + " Progress this session will NOT be saved.");
            else if (session.State == SaveSessionState.LoadedFromBackup)
                Debug.LogWarning(line
                    + " Primary save was unusable; backup restored.");
            else Debug.Log(line);
            return session;
        }

        /// <summary>Apply loaded progress that lives outside the pure
        /// systems: resonance flag + gate (collision and LOS), and the
        /// safe-boundary position. A stored position that is outside
        /// the level or inside a blocker falls back to the sanctuary
        /// respawn, then to level spawn - never a stuck restore.</summary>
        private void ApplyLoadedSave()
        {
            if (!_save.HasLoadedSave) return;
            if (_save.HasStoryFlag(Gate1ALevel.ResonanceFlag)
                || _loop.IsUnlocked(SkillId.Dawnbrand))
            {
                _elyra.Flags.Add(Gate1ALevel.ResonanceFlag);
                _loop.Unlock(SkillId.Dawnbrand);
                Blocker gate = _collision.Find(Gate1ALevel.ResonanceGateId);
                if (gate != null) gate.Enabled = false;
                _los.SetEnabled(Gate1ALevel.ResonanceGateId, false);
            }

            Vec2 restore = _level.Spawn;
            bool haveRestore = false;
            if (_save.Data.CurrentRegionId == _level.Id)
            {
                var stored = new Vec2((float)_save.Data.PositionX,
                                      (float)_save.Data.PositionY);
                if (_level.GroundBounds.Contains(stored)
                    && _collision.IsFree(stored, _heightField.BandAt(stored)))
                {
                    restore = stored;
                    haveRestore = true;
                }
            }
            SanctuaryDef sanctuary;
            if (!haveRestore
                && _sanctuary.TryGet(_save.Data.LastSanctuaryId, out sanctuary))
            {
                restore = sanctuary.RespawnPoint;
                haveRestore = true;
            }
            if (haveRestore)
            {
                _elyra.Teleport(restore);
                Debug.Log("[Gate1A] Save restore: Elyra at " + restore
                    + ", deaths " + _sanctuary.Deaths + ".");
            }
        }

        /// <summary>Capture + autosave at a moment the caller has
        /// established is safe (rest/resonance/respawn/boss clear).
        /// Never mid-combat: restore teleports Elyra to this position.</summary>
        private void AutosaveAtSafeBoundary(Vec2 safePosition, bool force, string why)
        {
            if (_save == null || _elyra == null || _loop == null) return;
            _save.CaptureSafeBoundary(_level.Id, safePosition, _sanctuary,
                _loop, _elyra.Flags,
                _boss != null ? _boss.IsDead : _save.IsBossCleared,
                (long)_playtimeSeconds);
            string detail;
            SaveWriteResult result = _save.Autosave(force, out detail);
            if (result == SaveWriteResult.Written)
                Debug.Log("[Gate1A] Autosave (" + why + "): " + detail + ".");
            else if (result == SaveWriteResult.Failed)
                Debug.LogError("[Gate1A] Autosave (" + why + "): " + detail);
            else if (result == SaveWriteResult.Blocked && !_saveBlockedLogged)
            {
                _saveBlockedLogged = true;
                Debug.LogError("[Gate1A] Autosave blocked (" + why + "): "
                    + detail);
            }
            // Throttled is silent: the next boundary writes newer data.
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) AutosaveIfSafe("pause");
        }

        private void OnApplicationQuit()
        {
            AutosaveIfSafe("quit");
        }

        /// <summary>Backgrounding must not invent a safe boundary:
        /// pause/quit autosaves only from sanctuary or a cleared
        /// arena. Mid-field progress since the last boundary is lost
        /// if the process dies - the same contract as death return.</summary>
        private void AutosaveIfSafe(string why)
        {
            if (_elyra == null || _loop == null || _loop.IsDead) return;
            bool safe = _elyra.CurrentZoneId == "sanctuary"
                || (_boss != null && _boss.IsDead
                    && _elyra.CurrentZoneId == "clearing");
            if (safe) AutosaveAtSafeBoundary(_elyra.GroundPosition, true, why);
            else Debug.Log("[Gate1A] " + why
                + " outside a safe boundary; no autosave.");
        }

        /// <summary>Per-enemy perception: PlayerVisible is that brain's
        /// own eye-line to Elyra, so cover breaks aggro/search honestly
        /// per packmate. Range, sanctuary and leash stay the brain's.</summary>
        private EnemyPerception PerceptionFor(EnemyBrain brain)
        {
            return new EnemyPerception
            {
                PlayerPosition = _elyra.GroundPosition,
                PlayerVisible = LevelLineOfSight.Sight(
                    _los, _heightField, brain.Position,
                    _elyra.GroundPosition).Clear,
                PlayerInSanctuary = _elyra.CurrentZoneId == "sanctuary",
                PlayerDead = _loop.IsDead,
            };
        }

        /// <summary>
        /// One standard Ch.1 pack in the crater teach zone (threat 9 of
        /// 8-12, 1 attack token): front-line + rusher + 2 swarm + shield.
        /// HP/strike damage priced by EnemyPricing (no placeholder 1.0).
        /// </summary>
        private void BuildEnemyPack()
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
            if (!_encounter.TrySpawnPack(roles, null, homes, false,
                    _loop.Level, _loop.Health.MaxHp, out error))
            {
                Debug.LogError("[Gate1A] Enemy pack refused: " + error);
                return;
            }

            var root = new GameObject("Enemies");
            for (int i = 0; i < _encounter.Actors.Count; i++)
            {
                EnemyActor actor = _encounter.Actors[i];
                var view = new EnemyView
                {
                    Actor = actor,
                    BaseColour = ColourForRole(actor.Brain.Role),
                    LastHp = actor.Vitals.CurrentHp,
                };

                var go = new GameObject("Enemy_" + actor.Brain.Role + "_" + actor.Id);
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

                var body = new GameObject("BodyPlaceholder");
                body.transform.SetParent(go.transform, false);
                body.transform.localScale = new Vector3(0.7f, 1.1f, 1f);
                view.Body = body.AddComponent<SpriteRenderer>();
                view.Body.sprite = GreyboxLevelBuilder.UnitSprite;
                view.Body.color = view.BaseColour;
                view.Body.sortingOrder = 2;

                var telegraphGo = new GameObject("Telegraph_" + actor.Id);
                telegraphGo.transform.SetParent(root.transform, false);
                view.TelegraphRoot = telegraphGo.transform;
                view.Telegraph = telegraphGo.AddComponent<SpriteRenderer>();
                view.Telegraph.sprite = GreyboxLevelBuilder.DiamondSprite;
                view.Telegraph.color = new Color(0.95f, 0.35f, 0.15f, 0.55f);
                view.Telegraph.enabled = false;

                _enemyViews.Add(view);
            }
            SyncEnemyViews();
            Debug.Log("[Gate1A] Enemies wired: " + _encounter.LiveCount
                      + " live, threat " + EncounterComposer.ThreatTotal(roles, null)
                      + " (standard 8-12), attack tokens " + _encounter.Tokens.TokenCap
                      + " (Ch.1), HP priced from TTK bands.");
        }

        private void BuildBoss()
        {
            Vec2 bossPos = new Vec2(0f, 30f);
            Rect2 arena = new Rect2(-8f, 22f, 16f, 12f); // clearing, band 2
            for (int i = 0; i < _level.Props.Count; i++)
                if (_level.Props[i].Id == "remnant_boss")
                    bossPos = _level.Props[i].Footprint.Center;
            for (int i = 0; i < _level.Zones.Count; i++)
                if (_level.Zones[i].Id == "clearing")
                    arena = _level.Zones[i].Rect;

            _boss = new BossRemnant(bossPos, arena, _loop.Level, _loop.Health.MaxHp);
            var root = new GameObject("BossTelegraphs");
            for (int i = 0; i < TelegraphRules.MaxConcurrentTelegraphs; i++)
            {
                var go = new GameObject("BossTelegraph_" + i);
                go.transform.SetParent(root.transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = GreyboxLevelBuilder.DiamondSprite;
                sr.enabled = false;
                _bossTelegraphViews.Add(sr);
            }
            Debug.Log("[Gate1A] Boss wired: corrupted battlefield remnant at "
                      + bossPos + ", HP " + (int)_boss.MaxHp
                      + ", arena clearing band 2, telegraph cap "
                      + TelegraphRules.MaxConcurrentTelegraphs + ".");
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

        private void Update()
        {
            if (_elyra == null || _loop == null) return;
            ElyraInput input = _input.Read();
            QueuePresses(input);

            _simAccumulator += Mathf.Min(Time.deltaTime, 0.25f);
            while (_simAccumulator >= ElyraMetrics.SimStep)
            {
                _simAccumulator -= ElyraMetrics.SimStep;
                TickSim(input);
            }
            _elyra.Render(_simAccumulator / ElyraMetrics.SimStep);
            SyncEnemyViews();
            SyncBossViews();
            PushHudState();
        }

        private void QueuePresses(ElyraInput input)
        {
            if (input.DashPressed) _loop.QueueAction(CombatAction.Dash);
            if (input.AttackPressed) _loop.QueueAction(CombatAction.Attack);
            if (input.Skill1Pressed) _loop.QueueAction(CombatAction.Skill1);
            if (input.Skill2Pressed) _loop.QueueAction(CombatAction.Skill2);
            if (input.Skill3Pressed) _loop.QueueAction(CombatAction.Skill3);
            if (input.UltimatePressed) _loop.QueueAction(CombatAction.Ultimate);
            if (input.RepairPressed) _loop.QueueAction(CombatAction.Repair);
        }

        private void TickSim(ElyraInput input)
        {
            _playtimeSeconds += ElyraMetrics.SimStep;
            if (_deathTicksLeft > 0)
            {
                _deathTicksLeft--;
                if (_deathTicksLeft == 0) Respawn();
                return;
            }

            RebuildTargets();
            CombatTickResult result = _loop.Tick(
                _elyra.GroundPosition, _elyra.FacingGround, _targets, input.AttackHeld);
            if (result.Frozen) return; // hitstop: world holds, cooldowns kept time
            if (result.Refusal != null)
                Debug.Log("[Gate1A] Refused: " + result.Refusal);
            if (result.HasFacingOverride)
                _elyra.SetFacingGround(result.FacingOverride);
            if (result.DashStarted)
                _elyra.BeginDash(input.Move.LengthSquared > 0.01f
                    ? input.Move : _elyra.FacingGround);
            if (result.Kills > 0)
                Debug.Log("[Gate1A] Kill x" + result.Kills
                          + " (repair " + (int)_loop.Repair.Current
                          + ", ult " + (int)_loop.Ultimate.Current + ").");

            _elyra.SimulateTick(input, _loop.MoveSpeedScale, _loop.Dash.IsDashing);
            UpdateSanctuary();

            _encounter.Tick(_perceptionFor, OnEnemyStrike, OnEnemyDeath);

            bool bossBurnKilled = _boss.Tick(
                _elyra.GroundPosition,
                _elyra.CurrentZoneId == "clearing",
                _loop.IsDead,
                OnBossStrike);
            if (bossBurnKilled) ClaimBossReward();
            if (_boss.IsDead && !_bossClearAutosaved)
            {
                // However the remnant died (basic/cast/burn), the clear
                // is a safe boundary and must persist exactly once.
                _bossClearAutosaved = true;
                ClaimBossReward();
                AutosaveAtSafeBoundary(_elyra.GroundPosition, true, "boss clear");
            }

            if (_loop.IsDead && _deathTicksLeft == 0)
            {
                _deathTicksLeft = 72; // 1.2 s death beat, then sanctuary return
                Debug.Log("[Gate1A] Elyra down. Returning to sanctuary.");
            }
        }

        private void RebuildTargets()
        {
            _targets.Clear();
            for (int i = 0; i < _encounter.Actors.Count; i++)
                _targets.Add(_encounter.Actors[i]);
            if (!_boss.IsDead) _targets.Add(_boss);
        }

        private void UpdateSanctuary()
        {
            bool inSanctuary = _elyra.CurrentZoneId == "sanctuary";
            if (inSanctuary && !_inSanctuary && !_loop.IsDead)
            {
                RestResult rest = _sanctuary.Rest(
                    SanctuaryService.Gate1ASanctuaryId, _loop.Health);
                _loop.ResetForSanctuary();
                if (rest != null)
                {
                    Debug.Log("[Gate1A] Sanctuary rest: healed "
                              + (int)rest.HealedAmount + ", respawn set.");
                    SanctuaryDef def;
                    Vec2 safe = _sanctuary.TryGet(
                        SanctuaryService.Gate1ASanctuaryId, out def)
                        ? def.RespawnPoint : _elyra.GroundPosition;
                    AutosaveAtSafeBoundary(safe, true, "sanctuary rest");
                }
            }
            _inSanctuary = inSanctuary;
        }

        private void Respawn()
        {
            RespawnPlan plan = _sanctuary.OnDeath(_loop.Health, _level.Spawn);
            _loop.ResetForSanctuary();
            _elyra.Teleport(plan.Position);
            if (_camera != null) _camera.Snap();
            _encounter.ResetAll();
            _boss.ResetEncounter();
            _inSanctuary = _elyra.CurrentZoneId == "sanctuary";
            Debug.Log("[Gate1A] Respawn at "
                      + (plan.UsedFallbackSpawn ? "level spawn" : plan.SanctuaryId)
                      + " (deaths " + plan.Deaths + ").");
            if (plan.AutosaveRequested)
                AutosaveAtSafeBoundary(plan.Position, true, "death respawn");
        }

        private void OnEnemyStrike(EnemyBrain brain)
        {
            bool overlaps = EnemyStrikeVolume.Overlaps(
                brain, _elyra.GroundPosition, PlayerRadius);
            LineOfSightResult line = LevelLineOfSight.StrikeLine(
                _los, _heightField, brain.TelegraphOrigin,
                _elyra.GroundPosition);
            StrikeOutcome outcome = brain.PendingStrike != null
                ? LevelLineOfSight.ResolveWallClippedStrike(
                    brain.PendingStrike, overlaps,
                    _loop.Dash.IsInvulnerable, line.Clear)
                : StrikeOutcome.AlreadyConsumed;
            if (outcome == StrikeOutcome.CleanHit)
            {
                double damage = brain.ActiveTelegraph.Spec.DamageAt(_loop.Health.MaxHp);
                _loop.TakeDamage(damage);
                Debug.Log("[Gate1A] Enemy strike " + brain.Role + " #" + brain.Id
                          + " clean hit " + (int)damage + " (Elyra HP "
                          + (int)_loop.Health.CurrentHp + ").");
            }
            else
            {
                Debug.Log("[Gate1A] Enemy strike " + brain.Role + " #" + brain.Id
                          + ": " + outcome
                          + (outcome == StrikeOutcome.WallStopped
                              ? " (cover: " + line.BlockerId + ")" : "")
                          + ".");
            }
        }

        private void OnBossStrike(BossTelegraph telegraph)
        {
            bool overlaps = telegraph.Overlaps(_elyra.GroundPosition, PlayerRadius);
            // Sweep/Slam travel from the remnant and stop on cover;
            // Pool is placed at Elyra's snapshot and is exempt.
            LineOfSightResult line = BossTelegraph.IsWallClippable(telegraph.Kind)
                ? LevelLineOfSight.StrikeLine(_los, _heightField,
                      telegraph.Origin, _elyra.GroundPosition)
                : new LineOfSightResult { Blocked = false, ClipFraction = 1f };
            StrikeOutcome outcome = LevelLineOfSight.ResolveWallClippedStrike(
                telegraph.Strike, overlaps, _loop.Dash.IsInvulnerable,
                line.Clear);
            if (outcome == StrikeOutcome.CleanHit)
            {
                double damage = telegraph.Telegraph.Spec.DamageAt(_loop.Health.MaxHp);
                _loop.TakeDamage(damage);
                Debug.Log("[Gate1A] Boss " + telegraph.Kind + " clean hit "
                          + (int)damage + " (Elyra HP "
                          + (int)_loop.Health.CurrentHp + ").");
            }
            else
            {
                Debug.Log("[Gate1A] Boss " + telegraph.Kind + ": " + outcome
                          + (outcome == StrikeOutcome.WallStopped
                              ? " (cover: " + line.BlockerId + ")" : "")
                          + ".");
            }
        }

        private void OnEnemyDeath(EnemyActor actor)
        {
            double repair, ultimate;
            if (actor.TryClaimKillReward(out repair, out ultimate))
            {
                _loop.GrantReward(repair, ultimate);
                Debug.Log("[Gate1A] " + actor.Brain.Role + " #" + actor.Id
                          + " died (burn/status): +" + (int)repair + " repair, +"
                          + (int)ultimate + " ult.");
            }
        }

        private void ClaimBossReward()
        {
            double repair, ultimate;
            if (_boss.TryClaimKillReward(out repair, out ultimate))
            {
                _loop.GrantReward(repair, ultimate);
                Debug.Log("[Gate1A] Remnant broken: +" + (int)repair
                          + " repair, +" + (int)ultimate + " ult.");
            }
        }

        private string Objective()
        {
            if (_boss.IsDead) return "The remnant is broken. (greybox end)";
            if (_elyra.CurrentZoneId == "clearing" || _boss.Engaged)
                return "Break the corrupted battlefield remnant";
            if (_elyra.HasResonance) return "Cross the causeway to the clearing";
            if (_elyra.CurrentZoneId == "sanctuary")
                return "Resonate with the golden shrine";
            if (_elyra.CurrentZoneId == "approach")
                return "Reach the sanctuary terrace";
            if (_elyra.CurrentZoneId == "causeway")
                return "Cross the causeway to the clearing";
            return "Fight east through the crater";
        }

        private void PushHudState()
        {
            if (_hud == null || _elyra == null) return;
            bool bossBar = _boss.Engaged && !_boss.IsDead;
            _hud.SetState(HudState.FromCombat(
                _loop.Health, _loop.Repair, _loop.Ultimate,
                _loop.Verb.Cooldowns, _loop.Verb.Eclipse, _loop.Verb.Unlocks,
                (float)_loop.Dash.CooldownRemainingSeconds,
                (float)DashRules.CooldownSeconds,
                Objective(),
                bossBar ? "Corrupted Battlefield Remnant" : "",
                bossBar ? (float)_boss.Vitals.CurrentHp : 0f,
                bossBar ? (float)_boss.MaxHp : 0f,
                _boss.Phase));
        }

        private void SyncEnemyViews()
        {
            for (int i = 0; i < _enemyViews.Count; i++)
            {
                EnemyView view = _enemyViews[i];
                EnemyBrain brain = view.Actor.Brain;
                Vec2 ground = brain.Position;
                float height = _heightField != null ? _heightField.HeightAt(ground) : 0f;
                Vec2 render = IsoMath.GroundToRender(ground, height);
                view.Root.position = new Vector3(render.X, render.Y, 0f);
                int order = IsoMath.SortingOrder(ground, height);
                view.Body.sortingOrder = order + 2;
                view.Body.enabled = brain.State != EnemyState.Dead;

                double hp = view.Actor.Vitals.CurrentHp;
                if (hp < view.LastHp) view.FlashUntil = Time.unscaledTime + 0.08f;
                view.LastHp = hp;
                view.Body.color = Time.unscaledTime < view.FlashUntil
                    ? Color.white : view.BaseColour;

                bool telegraphing = brain.IsTelegraphing;
                view.Telegraph.enabled = telegraphing;
                if (telegraphing)
                {
                    Vec2 origin = brain.TelegraphOrigin;
                    float reach = brain.Profile.PreferredRange + 0.6f;
                    // Wall-clipped read: the diamond shortens to the
                    // cover that will stop the strike, so standing
                    // behind the wall visibly leaves the telegraph.
                    Vec2 centre;
                    float clippedReach;
                    ClipTelegraph(origin, brain.TelegraphDirection, reach,
                        out centre, out clippedReach);
                    float originHeight = _heightField != null
                        ? _heightField.HeightAt(centre) : 0f;
                    Vec2 originRender = IsoMath.GroundToRender(centre, originHeight);
                    view.TelegraphRoot.position =
                        new Vector3(originRender.X, originRender.Y - 0.04f, 0f);
                    float progress = (float)brain.ActiveTelegraph.Progress;
                    float width = (reach + clippedReach)
                        * (0.4f + 0.6f * progress);
                    view.TelegraphRoot.localScale = new Vector3(width, width, 1f);
                    view.Telegraph.sortingOrder =
                        IsoMath.SortingOrder(origin, originHeight) + 1;
                    view.Telegraph.color = new Color(
                        0.95f, 0.35f, 0.15f, 0.35f + 0.4f * progress);
                }
            }
        }

        private void SyncBossViews()
        {
            for (int i = 0; i < _bossTelegraphViews.Count; i++)
            {
                SpriteRenderer sr = _bossTelegraphViews[i];
                if (i >= _boss.LiveTelegraphs.Count)
                {
                    sr.enabled = false;
                    continue;
                }
                BossTelegraph t = _boss.LiveTelegraphs[i];
                Vec2 centre;
                float clippedReach = t.Radius;
                if (BossTelegraph.IsWallClippable(t.Kind))
                {
                    // Sweep clips along its cone direction; Slam clips
                    // toward Elyra (the lane the strike must travel).
                    // Pool is exempt and always draws in full.
                    Vec2 clipDir = t.Kind == BossAttackKind.Sweep
                        ? t.Direction
                        : (_elyra.GroundPosition - t.Origin).Normalized;
                    if (clipDir.LengthSquared < 1e-6f) clipDir = t.Direction;
                    ClipTelegraph(t.Origin, clipDir, t.Radius,
                        out centre, out clippedReach);
                    if (t.Kind == BossAttackKind.Sweep)
                        centre = centre + t.Direction * (t.Radius * 0.5f);
                }
                else centre = t.Origin;
                float height = _heightField != null ? _heightField.HeightAt(centre) : 2f;
                Vec2 render = IsoMath.GroundToRender(centre, height);
                sr.transform.position = new Vector3(render.X, render.Y - 0.04f, 0f);
                float progress = (float)t.Telegraph.Progress;
                float width = (t.Radius + clippedReach)
                    * (0.4f + 0.6f * progress);
                sr.transform.localScale = new Vector3(width, width, 1f);
                sr.sortingOrder = IsoMath.SortingOrder(centre, height) + 1;
                Color colour = t.Kind == BossAttackKind.Pool
                    ? new Color(0.55f, 0.25f, 0.85f)
                    : t.Kind == BossAttackKind.Slam
                        ? new Color(0.95f, 0.25f, 0.10f)
                        : new Color(1.00f, 0.46f, 0.56f);
                colour.a = 0.35f + 0.4f * progress;
                sr.color = colour;
                sr.enabled = true;
            }
        }

        /// <summary>
        /// Shorten a telegraph diamond to the first occluder along its
        /// strike lane: centre shifts back toward the origin and the
        /// forward reach becomes the clip distance. Unclipped, centre
        /// is the origin and reach is whole (the previous drawing).
        /// Greybox approximation of the clipped volume - the strike
        /// itself resolves on the exact origin->Elyra line.
        /// </summary>
        private void ClipTelegraph(Vec2 origin, Vec2 direction, float reach,
            out Vec2 centre, out float clippedReach)
        {
            centre = origin;
            clippedReach = reach;
            if (_los == null || direction.LengthSquared < 1e-6f) return;
            Vec2 dir = direction.Normalized;
            LineOfSightResult line = LevelLineOfSight.StrikeLine(
                _los, _heightField, origin, origin + dir * reach);
            if (line.Clear) return;
            clippedReach = reach * line.ClipFraction;
            centre = origin + dir * ((clippedReach - reach) * 0.5f);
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
            // Debug line sits below the HUD bars + objective (top-left).
            string flags = _elyra.HasResonance ? "dawnbrand_resonance" : "-";
            GUI.Label(new Rect(12, 190, 1100, 24),
                "Gate1A greybox | zone: " + _elyra.CurrentZoneId
                + " | band: " + _elyra.Band
                + " | HP " + (int)_loop.Health.CurrentHp + "/" + (int)_loop.Health.MaxHp
                + " | enemies: " + _encounter.LiveCount
                + " | boss: " + (_boss.IsDead ? "dead"
                    : (int)_boss.Vitals.CurrentHp + "hp p" + _boss.Phase)
                + " | flags: " + flags
                + " | save: " + (_save != null ? _save.State.ToString() : "-")
                + " | WASD move, Shift run, Space dash, J attack, 1/2/3 skills, Q ult, R repair");
        }
    }
}
