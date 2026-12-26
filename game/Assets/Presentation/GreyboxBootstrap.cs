using System;
using System.Collections.Generic;
using System.IO;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Difficulty;
using Eclipsia.Core.Save;
using Eclipsia.Data;
using Eclipsia.Gameplay;
using Eclipsia.Gameplay.Combat;
using Eclipsia.Gameplay.Content;
using Eclipsia.Gameplay.Dialogue;
using Eclipsia.Gameplay.Enemies;
using Eclipsia.Gameplay.Performance;
using Eclipsia.Core.Streaming;
using Eclipsia.Gameplay.Sanctuary;
using Eclipsia.Gameplay.Streaming;
using Eclipsia.Presentation.Dialogue;
using Eclipsia.Presentation.Feel;
using Eclipsia.Presentation.Hud;
using UnityEngine;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// Scene entry point + integrator: builds the Gate 1A greybox from
    /// authored data and drives the whole combat loop at 60 Hz -
    /// buffered input (touch + keyboard/gamepad, 200 ms, priority
    /// dash > ultimate > form > skill > basic) -> CombatLoop (crystal
    /// forms CF-2: Dual Blades basic chain + Dawnbrand in Gate 1A,
    /// Sword/Scythe/ultimates locked with reasons, morph switching,
    /// dash i-frames, hitstop freeze) ->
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
    /// Chapter 1 + difficulty wiring (integrator, Ticket B hooks): the
    /// Chapter1Slice chain drives the HUD objective / boss name /
    /// placeholder dialogue label (zone entry, shrine resonance, boss
    /// death; death never regresses it), and DifficultySelection prices
    /// strikes at resolve (band-capped, same-tick melt guard), windups
    /// at telegraph begin (floor-held), enemy/boss HP at spawn/reset,
    /// attack tokens (Ch.1 always 1) and Elyra's damage/soft-aim.
    /// Pending difficulty changes apply only at encounter boundaries
    /// (sanctuary rest, resonance, respawn, encounter cleared, boss
    /// clear). CurrentStepId + difficulty persist via GameSaveSession.
    /// No settings UI yet: selection restores from save, default
    /// Standard; presets are still pending Neonyne's decision.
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
        private readonly List<EnemyEncounter> _encounters =
            new List<EnemyEncounter>();
        private BossRemnant _boss;
        private SanctuaryService _sanctuary;
        private StreamingDirector _streaming;
        private LevelDef _level;
        private HeightField _heightField;
        private CollisionWorld _collision;
        private LineOfSightWorld _los;
        private GameSaveSession _save;
        private Chapter1Slice _chapter1;
        private DialogueSession _dialogue;
        private DialogueBox _dialogueBox;
        private Vec2 _albaPosition;
        private bool _albaFound;
        private bool _albaHintLogged;
        private DifficultySelection _difficulty;
        private string _placeholderLabel = "";
        private string _lastZoneId = "";
        private bool _encounterWasCleared;
        private double _sameTickStrikePercent; // melt guard accumulator
        private Func<EnemyBrain, EnemyPerception> _perceptionFor;
        private float _playtimeSeconds;
        private bool _bossClearAutosaved;
        private bool _saveBlockedLogged;
        private IElyraInputSource _input;
        // CF-2 PLACEHOLDER crystal-form visual (white shards, element
        // edge glow only; production form art is a later gate).
        private Transform _formVisualRoot;
        private SpriteRenderer _formEdge;
        private SpriteRenderer _formCrystal;
        private SpriteRenderer _formCrystal2;
        private readonly List<EnemyView> _enemyViews = new List<EnemyView>();
        private readonly List<IAttackTarget> _targets = new List<IAttackTarget>();
        private readonly List<SpriteRenderer> _bossTelegraphViews =
            new List<SpriteRenderer>();
        private float _simAccumulator;
        private bool _inSanctuary;
        // VFX flipbook view (slash/dawnbrand; sheets NOT final - re-QC
        // FAIL, fix running - structure only) + final audio/shrine hooks.
        private SpriteRenderer _vfxSr;
        private string _vfxSheet = "";
        private int _vfxRow;
        private float _vfxStart;
        private int _slashRow;
        private int _deathTicksLeft;
        // Performance wiring: pool host (cell prop/shadow nodes),
        // frame stats + FrameTimingManager capture, quality ladder
        // (120 -> 60 -> 40 panel-divisor caps, render scale first;
        // sim/input/telegraph fairness never degrade). Ladder
        // auto-steps only on mobile from CPU work time, never from
        // the vsync interval and never in the editor.
        private PerformancePoolHost _poolHost;
        private FrameTimingCapture _frameTiming;
        private QualityLadder _qualityLadder;
        private readonly FrameStats _frameStats = new FrameStats(7200);
        private bool _dialogueFpsCapped;
        private int _dialogueFpsCap = 60; // panel divisor (45 on 90 Hz)
        // Sanctuary POIs cached at Awake (CurrentSanctuaryId runs
        // per tick; previously scanned every POI + a service lookup).
        private readonly List<PoiDef> _sanctuaryPois = new List<PoiDef>();
        private readonly List<float> _sanctuaryRadii = new List<float>();
        // Game feel (presentation only): shake/flash/banners/numbers/
        // fades + AV sync cues, priced by GameFeelRules canon bands.
        private GameFeelDirector _feel;
        private bool _bossWasEngaged;
        private int _bossPhaseSeen = 1;
        private double _bossLastHp = -1.0;
        private bool _dawnbrandWasReady;
        private readonly HashSet<BossTelegraph> _bossTelegraphsSeen =
            new HashSet<BossTelegraph>();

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
            public bool WasTelegraphing;
        }

        private void Awake()
        {
            SetupPerformance();

            // Bigger West map greybox (Neonyne 2026-12-26): Gate 1A
            // opening embedded in a 128x128 region, 16 streaming cells.
            // Placeholder only; Gate 1A scope/verdict unchanged.
            _level = WestMapLevel.Build();
            List<string> errors = LevelGraphValidator.Validate(_level);
            for (int i = 0; i < errors.Count; i++)
                Debug.LogError("[Gate1A] Level validation: " + errors[i]);
            if (errors.Count == 0)
                Debug.Log("[WestMap] Level graph OK: crater -> sanctuary -> clearing + villages/roads, resonance gate ordered.");

            var worldRoot = new GameObject("GreyboxWorld");
            // This scene (GreyboxGate1A) is the persistent base scene:
            // Elyra, camera, HUD, managers and global collision live
            // here and are never unloaded. Cell visuals stream per 32u
            // cell additively on top of it (Addressables proof loader;
            // cells without a built Addressable scene, or a missing
            // catalog, fall back to WestCellLoader activation — see
            // Docs/ADDRESSABLES-PROOF.md).
            GreyboxLevelBuilder.BuiltLevel built =
                GreyboxLevelBuilder.BuildGlobalRules(_level);
            var cells = CellPartition.Partition(_level, 32f);
            List<string> cellErrors = CellPartition.Validate(_level, cells);
            for (int i = 0; i < cellErrors.Count; i++)
                Debug.LogError("[WestMap] Cell partition: " + cellErrors[i]);
            Debug.Log("[WestMap] " + cells.Count + " streaming cells, "
                      + _level.Zones.Count + " zones, " + _level.Pois.Count
                      + " POIs (placeholder greybox).");
            _streaming = gameObject.AddComponent<StreamingDirector>();
            _streaming.Configure(new AddressableCellLoaderCore(
                new AddressablesCellSceneBackend(),
                new WestCellLoader(cells, worldRoot.transform, _level.Zones),
                new HashSet<CellCoord>(cells.Keys),
                delegate(string message) { Debug.LogWarning(message); }));
            _heightField = built.HeightField;
            _collision = built.Collision;
            _los = LevelLineOfSight.Build(_level);

            // Save first: level/unlocks/sanctuary/restore all read it.
            _save = LoadSaveSession();
            _difficulty = _save.RestoreDifficulty();
            _chapter1 = new Chapter1Slice();
            string restoredStep = _save.RestoreChapter1(_chapter1);
            List<string> chapterErrors = Chapter1Content.Validate(_level);
            for (int i = 0; i < chapterErrors.Count; i++)
                Debug.LogError("[Gate1A] Chapter1 content: " + chapterErrors[i]);
            Debug.Log("[Gate1A] Chapter1 step: " + restoredStep
                + " | difficulty: " + _difficulty.ActiveLabel
                + " (" + DifficultyPresets.Describe(_difficulty.ActiveLabel) + ")");
            int elyraLevel = _save.HasLoadedSave
                ? ElyraStats.ClampLevel(_save.Data.PlayerLevel)
                : ElyraLevel;
            _loop = new CombatLoop(elyraLevel, _difficulty);
            _save.ApplyUnlocks(_loop);
            _sanctuary = new SanctuaryService();
            _sanctuary.Register(new SanctuaryDef(
                SanctuaryService.Gate1ASanctuaryId, "western_battlefield",
                new Vec2(16f, 11f)) { Radius = 3f });
            for (int i = 0; i < _level.Pois.Count; i++)
            {
                PoiDef poi = _level.Pois[i];
                if (poi.Kind != "sanctuary" || poi.Id == "sanctuary_awakening")
                    continue;
                _sanctuary.Register(new SanctuaryDef(
                    poi.Id, WestMapLevel.RegionId, poi.Position) { Radius = 3f });
                // Cache for the per-tick CurrentSanctuaryId check,
                // with the authored SanctuaryDef radius.
                SanctuaryDef def;
                _sanctuaryPois.Add(poi);
                _sanctuaryRadii.Add(_sanctuary.TryGet(poi.Id, out def)
                    ? def.Radius : 3f);
            }
            if (_save.HasLoadedSave) _sanctuary.LoadFromSave(_save.Data);

            _elyra = BuildElyraPlaceholder();
            BuildFormPlaceholder(_elyra.transform);
            BuildVfxView();
            if (Application.isPlaying)
            {
                ProductionAudio.Ensure(transform);
                ProductionAudio.PlayMusic("music_west_explore_stem");
                ProductionAudio.PlayAmbience("amb_battlefield_loop");
            }
            _elyra.Initialise(_level, built.Collision, built.HeightField);
            _elyra.DrivenExternally = true;
            _elyra.ResonanceGranted += OnResonanceGranted;
            ApplyLoadedSave();
            if (_streaming != null)
                _streaming.GroundPositionProvider = () => _elyra.GroundPosition;
            _perceptionFor = PerceptionFor;

            _hud = new GameObject("TouchHud").AddComponent<TouchHud>();
            _input = new CompositeInputSource(_hud, new InputSystemAdapter());
            BuildDialogue();

            BuildEncounters();
            BuildBoss();
            _encounterWasCleared = AllEncountersCleared();
            ConsumePlaceholderDialogue();
            // Chapter 1 opening scene, fresh chain only: a restored
            // save past awakening never replays the wake even if its
            // seen-flags predate dialogue wiring. first_combat is NOT
            // queued here - it fires on the first enemy engagement
            // (QueueFirstCombatDialogue), so the fight scene plays at
            // the fight, not at boot.
            if (_chapter1.CurrentStepId == "ch1_awakening")
                QueueDialogue("game_start");
            // Boot recovery: resonance/boss-clear autosaves land
            // before their scenes queue, so quitting mid-naming or
            // mid-outro left those beats unseen with nothing to
            // re-queue them. Re-queue what the world state proves is
            // owed, in canon order (meal/close recover at Alba).
            List<string> owed = Chapter1Dialogue.RecoveryTriggers(
                _dialogue, _elyra.HasResonance, _save.IsBossCleared);
            for (int i = 0; i < owed.Count; i++)
                QueueDialogue(owed[i]);
            if (_save.IsBossCleared)
            {
                _boss.MarkClearedFromSave();
                _bossClearAutosaved = true; // already persisted; no boot write
                Debug.Log("[Gate1A] Save restore: remnant already broken.");
            }
            PushHudState();
            Debug.Log("[Gate1A] Combat wired: Dual Blades chain + dash i-frames live, "
                      + "Dawnbrand locked until shrine resonance, "
                      + "Sword/Scythe/ultimates locked (later chapters), "
                      + "Form button hidden until a second form unlocks.");

            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
            }
            _camera = cam.GetComponent<GreyboxCamera>();
            if (_camera == null) _camera = cam.gameObject.AddComponent<GreyboxCamera>();
            // Dynamic resolution is the ladder's first lever (game
            // view scales, UI stays native). Built-in RP: camera
            // opt-in + ScalableBufferManager in ApplyQualityStep.
            cam.allowDynamicResolution = true;
            _camera.Initialise(_elyra, built.RenderBounds);
            _feel = gameObject.AddComponent<GameFeelDirector>();
            _feel.Initialise(_camera); // boot fade-in transition
            // Depth layers (background ruins/mist + foreground edge
            // occluders, parallax) so the greybox never reads flat.
            if (GetComponent<DepthLayers>() == null)
                gameObject.AddComponent<DepthLayers>();
            // Ch1 candidate integrator: HD candidate placements,
            // Alba interior cutaway + night close, ambient VFX,
            // map/card UI, zone/footstep audio hooks (candidates,
            // QC decides final; see Docs/CH1-CANDIDATE-INTEGRATION.md).
            if (GetComponent<CandidateIntegrationView>() == null)
                gameObject.AddComponent<CandidateIntegrationView>();
        }

        /// <summary>Performance budgets/pooling/frame-stats/ladder
        /// wiring. Pool prewarm happens here, at the load boundary,
        /// never mid-combat. Edit-mode capture creates no pools and
        /// never steps the ladder.</summary>
        private void SetupPerformance()
        {
            int panelHz = Mathf.RoundToInt(
                (float)Screen.currentResolution.refreshRateRatio.value);
            if (panelHz <= 0) panelHz = 120; // POCO target; divisor caps stay safe
            _qualityLadder = new QualityLadder(panelHz);
            int[] caps = QualityLadder.FpsCapLadder(panelHz);
            _dialogueFpsCap = caps.Length > 1
                ? System.Math.Min(60, caps[1] == 45 ? 45 : 60)
                : caps[0];
            if (_dialogueFpsCap > caps[0]) _dialogueFpsCap = caps[0];
            Application.targetFrameRate = _qualityLadder.CurrentFpsCap;
            if (!Application.isPlaying) return;
            _poolHost = gameObject.AddComponent<PerformancePoolHost>();
            GreyboxLevelBuilder.SetPoolHost(_poolHost);
            _poolHost.PrewarmAll();
            _frameTiming = gameObject.AddComponent<FrameTimingCapture>();
            Debug.Log("[Perf] panel " + panelHz + " Hz, fps cap "
                + _qualityLadder.CurrentFpsCap + " (ladder "
                + string.Join("->", QualityLadder.FpsCapLadder(panelHz))
                + "), pools prewarmed sprite "
                + _poolHost.SpriteNodes.CountInactive + " mesh "
                + _poolHost.MeshNodes.CountInactive
                + ", budgets: active renderers <= "
                + PerformanceBudgets.MaxActiveRenderers
                + ", resident built cells <= "
                + PerformanceBudgets.MaxResidentBuiltCells
                + ", cell build slice "
                + PerformanceBudgets.CellBuildNodesPerFrame + " work/tick.");
        }

        /// <summary>Apply the ladder's current step: render scale
        /// (GPU-bound lever), then cosmetic caps (no particle system
        /// yet — cap is recorded for its admission check), shadow/
        /// post steps are no-ops today (blob shadows, no post), FPS
        /// cap last by panel divisor. Sim 60 Hz, input buffer and
        /// telegraph/enemy caps are never touched. Every step logs.</summary>
        private void ApplyQualityStep()
        {
            if (_qualityLadder == null) return;
            float scale = _qualityLadder.CurrentRenderScale;
            ScalableBufferManager.ResizeBuffers(scale, scale);
            if (!_dialogueFpsCapped)
                Application.targetFrameRate = _qualityLadder.CurrentFpsCap;
            Debug.Log("[Perf] quality step " + _qualityLadder.Step
                + ": renderScale " + scale.ToString("0.00")
                + ", fpsCap " + _qualityLadder.CurrentFpsCap
                + ", cosmeticParticleCap " + _qualityLadder.CosmeticParticleCap
                + " (sim " + _qualityLadder.SimHz + " Hz, buffer "
                + _qualityLadder.InputBufferMs + " ms unchanged)"
                + (_frameTiming != null
                    ? " | " + _frameTiming.Summarise(
                        1000f / _qualityLadder.CurrentFpsCap)
                    : ""));
        }

        /// <summary>Per rendered frame: frame-interval stats
        /// (missed-refresh/hitch census) + FrameTimingManager
        /// capture; the ladder observes CPU main-thread work time
        /// on mobile only. Editor/desktop timings never step it.</summary>
        private void ObservePerformance()
        {
            _frameStats.Record(Time.unscaledDeltaTime * 1000f);
            if (_frameTiming == null) return;
            _frameTiming.CaptureFrame();
            if (!Application.isMobilePlatform || !_frameTiming.HasTimings)
                return;
            float cpuMs = _frameTiming.LastCpuMainMs;
            if (cpuMs >= 0f && _qualityLadder.ObserveFrame(cpuMs))
                ApplyQualityStep();
        }

        private void OnDestroy()
        {
            if (_poolHost != null)
                GreyboxLevelBuilder.ClearPoolHost(_poolHost);
        }

        private void OnResonanceGranted()
        {
            // Resonance fires inside SimulateTick, before this tick's
            // FeedChapterZone: feed the sanctuary entry first, or a
            // restore beside the shrine would notify Dawnbrand while
            // the chain still expects SanctuaryReached and the
            // objective would stick on "Resonate" forever.
            FeedChapterZone();
            _loop.Unlock(SkillId.Dawnbrand);
            if (_chapter1.NotifyDawnbrandResonated())
                OnChapterStepAdvanced("shrine resonance");
            ApplyDifficultyBoundary("shrine resonance");
            // Gate opens for movement and sight together, always.
            _los.SetEnabled(Gate1ALevel.ResonanceGateId, false);
            Debug.Log("[Gate1A] Dawnbrand Arc unlocked by shrine resonance.");
            ShrineStateView.SetAllState("resonance");
            ProductionAudio.Play("sfx_sanctuary_resonance", 0.9f, true);
            if (_feel != null)
            {
                _feel.PlayEvent(FeelEvent.Resonance);
                _feel.ShowBanner("DAWNBRAND",
                    "Crystal shards remember the dawn",
                    (float)GameFeelRules.SanctuaryBannerSeconds,
                    new Color(1f, 0.85f, 0.45f));
            }
            PlayVfx("unlock", 0);
            AutosaveAtSafeBoundary(_elyra.GroundPosition, true, "shrine resonance");
            // Meet before resonance/naming, always: a restore beside
            // the shrine can grant resonance before the sanctuary
            // zone-entry meet ever queued, and naming without the
            // meet would play the beats out of order.
            QueueDialogue("meet_nia_maren");
            QueueDialogue("sanctuary_resonance");
            QueueDialogue("name_accept");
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
            // remnant_broken restores only from a cleared remnant,
            // never from the flag alone (GameSaveSession strips a
            // legacy entry-granted flag on load): checkpoint gate
            // opens for movement and sight together.
            if (_save.IsBossCleared)
            {
                _elyra.GrantRemnantBroken();
                _los.SetEnabled(WestMapLevel.AldenmereCheckpointGateId, false);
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
            _save.CaptureProgress(_chapter1, _difficulty);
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
        /// pause/quit autosaves only from sanctuary, a cleared arena,
        /// or Briarford (rest village, no authored enemies; this is
        /// what persists the first_meal/chapter1_close seen flags).
        /// Mid-field progress since the last boundary is lost if the
        /// process dies - the same contract as death return.</summary>
        private void AutosaveIfSafe(string why)
        {
            if (_elyra == null || _loop == null || _loop.IsDead) return;
            bool safe = CurrentSanctuaryId().Length > 0
                || _elyra.CurrentZoneId == AlbaInteraction.ZoneId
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
                // Any sanctuary (terrace zone or shrine radius, kept
                // current by UpdateSanctuary before the encounter tick).
                PlayerInSanctuary = _inSanctuary,
                PlayerDead = _loop.IsDead,
            };
        }

        /// <summary>
        /// Authored West packs (WestEncounterPlacement, QC-01/QC-02):
        /// teach-safe spine pack + banner/graves/corruption/aldenmere
        /// pockets. Each pack is its own EnemyEncounter (own token
        /// pool); placement separation beyond combined aggro ranges
        /// means only one pool can engage at once, so the Ch.1
        /// single-attacker rule stays structural. Actor ids are unique
        /// across packs via cumulative idBase. Placement only here:
        /// placeholder views, no character art.
        /// HP/strike damage priced by EnemyPricing (no placeholder 1.0).
        /// </summary>
        private void BuildEncounters()
        {
            var root = new GameObject("Enemies");
            int idBase = 0;
            int liveTotal = 0;
            List<WestPack> packs = WestEncounterPlacement.Build();
            for (int p = 0; p < packs.Count; p++)
            {
                var encounter = new EnemyEncounter(
                    Chapter1Content.ChapterNumber, _difficulty, idBase);
                string error;
                if (!encounter.TrySpawnPack(packs[p].Roles, null,
                        packs[p].Homes, false,
                        _loop.Level, _loop.Health.MaxHp, out error))
                {
                    Debug.LogError("[WestMap] Pack " + packs[p].Id
                                   + " refused: " + error);
                    continue;
                }
                idBase += packs[p].Roles.Count;
                liveTotal += encounter.LiveCount;
                _encounters.Add(encounter);
                BuildEnemyViews(root, encounter);
            }
            SyncEnemyViews();
            Debug.Log("[WestMap] Enemies wired: " + _encounters.Count
                      + " packs, " + liveTotal + " live, attack tokens "
                      + (_encounters.Count > 0
                          ? _encounters[0].Tokens.TokenCap : 0)
                      + " per pack (Ch.1, difficulty "
                      + _difficulty.ActiveLabel
                      + "), HP priced from TTK bands x difficulty.");
        }

        private bool AllEncountersCleared()
        {
            for (int i = 0; i < _encounters.Count; i++)
                if (!_encounters[i].Cleared) return false;
            return _encounters.Count > 0;
        }

        private int LiveEnemyCount()
        {
            int n = 0;
            for (int i = 0; i < _encounters.Count; i++)
                n += _encounters[i].LiveCount;
            return n;
        }

        private void BuildEnemyViews(GameObject root,
                                     EnemyEncounter encounter)
        {
            for (int i = 0; i < encounter.Actors.Count; i++)
            {
                EnemyActor actor = encounter.Actors[i];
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

                var body = new GameObject("Body");
                body.transform.SetParent(go.transform, false);
                string roleKey = RoleKey(actor.Brain.Role);
                body.transform.localScale =
                    ProductionArt.CharacterScale(roleKey);
                view.Body = body.AddComponent<SpriteRenderer>();
                view.Body.sprite = ProductionArt.Character(roleKey, 0);
                if (view.Body.sprite == null)
                    Debug.LogError("[CANDIDATE] enemy HD missing: "
                        + roleKey + " - no placeholder fallback");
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

            _boss = new BossRemnant(bossPos, arena, _loop.Level,
                _loop.Health.MaxHp, _difficulty);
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
            return Color.white; // HD sprite carries its own colours
        }

        private static string RoleKey(EnemyRole role)
        {
            switch (role)
            {
                case EnemyRole.Swarm: return "enemy_swarm";
                case EnemyRole.Rusher: return "enemy_rusher";
                case EnemyRole.Shield: return "enemy_shield";
                default: return "enemy_frontline";
            }
        }

        private void Update()
        {
            if (_elyra == null || _loop == null) return;
            ProductionAudio.SetDialogueDuck(
                _dialogue != null && _dialogue.IsOpen);
            ObservePerformance();
            // Dialogue pauses the sim and hides combat HUD: taps are
            // advance/choose/skip only, never attack/dash/stick.
            // Static dialogue caps at 60 FPS (heat); combat/exploration
            // restore the ladder cap. Input stays responsive either way.
            if (_dialogue != null && _dialogue.IsOpen)
            {
                _hud.Visible = false;
                if (!_dialogueFpsCapped)
                {
                    _dialogueFpsCapped = true;
                    Application.targetFrameRate = _dialogueFpsCap;
                }
                return;
            }
            QueueFirstCombatDialogue();
            QueueZoneDialogue();
            QueueAlbaDialogue();
            if (_dialogue != null && _dialogue.IsOpen)
            {
                _hud.Visible = false;
                if (!_dialogueFpsCapped)
                {
                    _dialogueFpsCapped = true;
                    Application.targetFrameRate = _dialogueFpsCap;
                }
                return;
            }
            if (_dialogueFpsCapped)
            {
                _dialogueFpsCapped = false;
                if (_qualityLadder != null)
                    Application.targetFrameRate = _qualityLadder.CurrentFpsCap;
            }
            _hud.Visible = true;
            ElyraInput input = _input.Read();
            QueuePresses(input);

            _simAccumulator += Mathf.Min(Time.deltaTime, 0.25f);
            while (_simAccumulator >= ElyraMetrics.SimStep)
            {
                _simAccumulator -= ElyraMetrics.SimStep;
                using (PerfMarkers.SimTick.Auto())
                    TickSim(input);
            }
            _elyra.Render(_simAccumulator / ElyraMetrics.SimStep);
            SyncFormPlaceholder();
            SyncVfxView();
            SyncEnemyViews();
            SyncBossViews();
            using (PerfMarkers.HudUpdate.Auto())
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
            if (input.FormPressed) _loop.QueueAction(CombatAction.Form);
        }

        private void TickSim(ElyraInput input)
        {
            _playtimeSeconds += ElyraMetrics.SimStep;
            _sameTickStrikePercent = 0.0; // melt guard is per sim tick
            if (_deathTicksLeft > 0)
            {
                _deathTicksLeft--;
                if (_deathTicksLeft == 0) Respawn();
                return;
            }

            RebuildTargets();
            CombatTickResult result = _loop.Tick(
                _elyra.GroundPosition, _elyra.FacingGround, _targets,
                input.AttackHeld, input.RunHeld);
            if (result.Frozen) return; // hitstop: world holds, cooldowns kept time
            if (result.Refusal != null)
            {
                // Never silent: denied tick + HUD reason (toast).
                if (_feel != null) _feel.PlayEvent(FeelEvent.Refused);
                Debug.Log("[Gate1A] Refused: " + result.Refusal);
            }
            if (result.HasFacingOverride)
                _elyra.SetFacingGround(result.FacingOverride);
            if (result.DashStarted)
            {
                ProductionAudio.PlayVariant("sfx_dash", 2, 0.65f);
                _elyra.BeginDash(input.Move.LengthSquared > 0.01f
                    ? input.Move : _elyra.FacingGround);
            }
            if (result.HasDisplacement)
                _elyra.Displace(result.Displacement); // step-in/Twinfall, no i-frames
            if (result.FormSwitchStarted)
                Debug.Log("[Gate1A] Crystal form morph -> "
                    + _loop.Verb.Forms.PendingForm + " (placeholder shards).");
            if (result.FormSwitchCompleted)
                Debug.Log("[Gate1A] Crystal form: " + _loop.CurrentForm + ".");
            if (result.HitsLanded > 0)
            {
                PlayVfx("slash", _slashRow);
                _slashRow = (_slashRow + 1) % 4;
                ProductionAudio.PlayVariant("sfx_blade_hit", 4, 0.7f);
                if (_feel != null) _feel.PlayEvent(
                    result.Kills > 0 ? FeelEvent.Finisher : FeelEvent.Hit);
            }
            if (result.CastStarted)
            {
                PlayVfx("dawnbrand", 0);
                ProductionAudio.Play("sfx_dawnbrand_arc", 0.85f, true);
                if (_feel != null) _feel.PlayEvent(FeelEvent.Cast);
            }
            if (result.Kills > 0)
            {
                ProductionAudio.Play(
                    "sfx_enemy_frontline_defeat", 0.7f);
                if (_feel != null) _feel.PlayEvent(FeelEvent.Kill);
            }
            if (result.Kills > 0)
                Debug.Log("[Gate1A] Kill x" + result.Kills
                          + " (repair " + (int)_loop.Repair.Current
                          + ", ult " + (int)_loop.Ultimate.Current + ").");

            _elyra.SimulateTick(input, _loop.MoveSpeedScaleFor(input.RunHeld), _loop.Dash.IsDashing);
            FeedChapterZone();
            UpdateSanctuary();

            bool bossBurnKilled;
            using (PerfMarkers.EnemyLoop.Auto())
            {
                for (int i = 0; i < _encounters.Count; i++)
                    _encounters[i].Tick(_perceptionFor, OnEnemyStrike,
                                        OnEnemyDeath);
                bool allCleared = AllEncountersCleared();
                if (allCleared && !_encounterWasCleared)
                    ApplyDifficultyBoundary("encounter cleared");
                _encounterWasCleared = allCleared;

                bossBurnKilled = _boss.Tick(
                    _elyra.GroundPosition,
                    _elyra.CurrentZoneId == "clearing",
                    _loop.IsDead,
                    OnBossStrike);
            }
            if (bossBurnKilled) ClaimBossReward();
            // Boss moment: first engage = rise cue + banner + boss stem;
            // phase applied at a decision boundary = stagger cue bundle.
            if (_boss.Engaged && !_bossWasEngaged && !_boss.IsDead)
            {
                if (_feel != null)
                {
                    _feel.PlayEvent(FeelEvent.BossIntro);
                    _feel.ShowBanner(
                        _chapter1.BossName != ""
                            ? _chapter1.BossName
                            : Chapter1Content.BossDisplayName,
                        "Break the remnant",
                        (float)GameFeelRules.BossBannerSeconds,
                        new Color(0.85f, 0.70f, 1f));
                }
                ProductionAudio.PlayMusic("music_west_boss_stem");
                _bossPhaseSeen = _boss.Phase;
            }
            _bossWasEngaged = _boss.Engaged;
            if (_boss.Engaged && _boss.Phase > _bossPhaseSeen)
            {
                _bossPhaseSeen = _boss.Phase;
                if (_feel != null) _feel.PlayEvent(FeelEvent.BossPhase);
                Debug.Log("[Gate1A] Remnant phase " + _boss.Phase + ".");
            }
            if (_boss.IsDead && !_bossClearAutosaved)
            {
                // However the remnant died (basic/cast/burn), the clear
                // is a safe boundary and must persist exactly once.
                _bossClearAutosaved = true;
                // remnant_broken is granted here, on boss defeat -
                // never on clearing entry. Opens the Aldenmere
                // checkpoint gate (movement via controller, sight
                // here) before the boss-clear autosave captures it.
                _elyra.GrantRemnantBroken();
                _los.SetEnabled(WestMapLevel.AldenmereCheckpointGateId, false);
                Debug.Log("[Gate1A] remnant_broken granted; "
                          + "Aldenmere checkpoint gate open.");
                if (_chapter1.NotifyRemnantDefeated())
                    OnChapterStepAdvanced("remnant defeated");
                ApplyDifficultyBoundary("boss clear");
                ClaimBossReward();
                AutosaveAtSafeBoundary(_elyra.GroundPosition, true, "boss clear");
                ProductionAudio.Play("sfx_boss_defeat", 0.9f, true);
                if (_feel != null)
                {
                    _feel.PlayEvent(FeelEvent.BossDefeated);
                    _feel.ShowBanner("REMNANT BROKEN",
                        "The battlefield breathes again",
                        (float)GameFeelRules.BossBannerSeconds,
                        new Color(1f, 0.85f, 0.45f));
                }
                ProductionAudio.PlayMusic(
                    "music_west_sanctuary_stem");
                QueueDialogue("remnant_boss_outro");
            }

            if (_loop.IsDead && _deathTicksLeft == 0)
            {
                _deathTicksLeft = 72; // 1.2 s death beat, then sanctuary return
                ProductionAudio.Play("sfx_death_transition", 0.85f, true);
                if (_feel != null)
                {
                    _feel.PlayEvent(FeelEvent.Death);
                    // Fade inside the 1.2 s beat; respawn fades back in.
                    _feel.FadeToBlack(
                        (float)GameFeelRules.DeathFadeOutSeconds);
                }
                Debug.Log("[Gate1A] Elyra down. Returning to sanctuary.");
            }
        }

        private void RebuildTargets()
        {
            _targets.Clear();
            for (int p = 0; p < _encounters.Count; p++)
                for (int i = 0; i < _encounters[p].Actors.Count; i++)
                    _targets.Add(_encounters[p].Actors[i]);
            if (!_boss.IsDead) _targets.Add(_boss);
        }

        private string CurrentSanctuaryId()
        {
            if (_elyra.CurrentZoneId == "sanctuary")
                return SanctuaryService.Gate1ASanctuaryId;
            // Cached sanctuary POIs + authored radii (Awake); this
            // runs per tick, so no full POI scan or service lookup.
            for (int i = 0; i < _sanctuaryPois.Count; i++)
            {
                float radius = _sanctuaryRadii[i];
                if ((_sanctuaryPois[i].Position - _elyra.GroundPosition)
                        .LengthSquared <= radius * radius)
                    return _sanctuaryPois[i].Id;
            }
            return "";
        }

        private void UpdateSanctuary()
        {
            string sanctuaryId = CurrentSanctuaryId();
            bool inSanctuary = sanctuaryId.Length > 0;
            if (inSanctuary && !_inSanctuary && !_loop.IsDead)
            {
                // QC-03 respawn-regression guard: resting at the banner
                // shrine before the remnant is broken heals/discovers
                // but must not silently move the death point away from
                // the boss (runback would double). Once the remnant is
                // broken, banner rest moves respawn normally (Alba leg).
                bool holdRespawn = sanctuaryId == "sanctuary_banner_road"
                    && (_boss == null || !_boss.IsDead)
                    && _sanctuary.LastSanctuaryId
                        == SanctuaryService.Gate1ASanctuaryId;
                RestResult rest = _sanctuary.Rest(sanctuaryId, _loop.Health,
                                                  !holdRespawn);
                _loop.ResetForSanctuary();
                ApplyDifficultyBoundary("sanctuary rest");
                if (rest != null)
                {
                    Debug.Log("[Gate1A] Sanctuary rest: healed "
                              + (int)rest.HealedAmount
                              + (rest.RespawnMoved
                                  ? ", respawn set."
                                  : ", respawn held at first sanctuary "
                                    + "until the remnant is broken."));
                    SanctuaryDef def;
                    string safeId = rest.RespawnMoved
                        ? sanctuaryId : _sanctuary.LastSanctuaryId;
                    Vec2 safe = _sanctuary.TryGet(safeId, out def)
                        ? def.RespawnPoint : _elyra.GroundPosition;
                    AutosaveAtSafeBoundary(safe, true, "sanctuary rest");
                    ShrineStateView.SetAllState("secured");
                    ProductionAudio.Play("sfx_sanctuary_heal", 0.8f, true);
                    if (_feel != null)
                    {
                        _feel.PlayEvent(FeelEvent.SanctuaryRest);
                        _feel.ShowBanner("SANCTUARY",
                            rest.HealedAmount > 0.5
                                ? "Restored +" + (int)rest.HealedAmount
                                : "Safe ground",
                            (float)GameFeelRules.SanctuaryBannerSeconds,
                            new Color(1f, 0.85f, 0.45f));
                    }
                    ProductionAudio.Play(
                        "sfx_sanctuary_secured", 0.7f, true);
                }
            }
            _inSanctuary = inSanctuary;
        }

        private void Respawn()
        {
            _chapter1.OnDeath(); // chain never regresses (gameplay-only return)
            ApplyDifficultyBoundary("death respawn");
            RespawnPlan plan = _sanctuary.OnDeath(_loop.Health, _level.Spawn);
            _loop.ResetForSanctuary();
            _elyra.Teleport(plan.Position);
            if (_camera != null) _camera.Snap();
            for (int i = 0; i < _encounters.Count; i++)
                _encounters[i].ResetAll();
            _encounterWasCleared = AllEncountersCleared();
            _boss.ResetEncounter();
            _bossWasEngaged = false;
            _bossPhaseSeen = 1;
            _bossTelegraphsSeen.Clear();
            if (_feel != null)
            {
                _feel.ResetFeel(); // rest state across the hard cut
                _feel.FadeIn((float)GameFeelRules.RespawnFadeInSeconds);
            }
            ProductionAudio.PlayMusic("music_west_explore_stem");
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
                double damage = PricedStrikeDamage(
                    brain.ActiveTelegraph.Spec);
                _loop.TakeDamage(damage);
                ProductionAudio.Play("sfx_player_hit", 0.85f, true);
                if (_feel != null)
                {
                    _feel.PlayEvent(FeelEvent.PlayerHurt);
                    _feel.SpawnDamageNumber(
                        new Vector3(_elyra.RenderPosition.X,
                                    _elyra.RenderPosition.Y + 1.1f, 0f),
                        damage, _loop.Health.MaxHp,
                        DamageNumberKind.Player);
                }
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
                double damage = PricedStrikeDamage(telegraph.Telegraph.Spec);
                _loop.TakeDamage(damage);
                ProductionAudio.Play(
                    "sfx_player_heavy_hit", 0.9f, true);
                if (_feel != null)
                {
                    _feel.PlayEvent(FeelEvent.PlayerHeavyHurt);
                    _feel.SpawnDamageNumber(
                        new Vector3(_elyra.RenderPosition.X,
                                    _elyra.RenderPosition.Y + 1.1f, 0f),
                        damage, _loop.Health.MaxHp,
                        DamageNumberKind.Player);
                }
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

        /// <summary>HUD objective is the Chapter 1 chain's current
        /// step; once the remnant is broken the chain is terminal, so
        /// the Alba closing beats own the objective instead.</summary>
        private string Objective()
        {
            string closing = AlbaInteraction.ObjectiveOverride(
                _dialogue, _boss != null && _boss.IsDead);
            if (closing != "") return closing;
            return _chapter1 != null ? _chapter1.ObjectiveText : "";
        }

        /// <summary>
        /// Zone-entry feed for the objective chain. Called every tick
        /// (chain ignores out-of-order/duplicate reports), so teleports
        /// and respawns cannot miss a transition.
        /// </summary>
        private void FeedChapterZone()
        {
            string zone = _elyra.CurrentZoneId;
            if (zone == _lastZoneId) return;
            _lastZoneId = zone;
            if (_chapter1.OnZoneEntered(zone))
                OnChapterStepAdvanced("zone " + zone);
        }

        private void OnChapterStepAdvanced(string why)
        {
            Debug.Log("[Gate1A] Chapter1 step -> " + _chapter1.CurrentStepId
                + " (" + why + "): " + _chapter1.ObjectiveText);
            ConsumePlaceholderDialogue();
        }

        /// <summary>
        /// Ink runtime + placeholder box. Compiled chapter1.json ships
        /// in Resources/Dialogue (inklecate gate: validate_dialogue.py);
        /// seen scenes restore from story flags and never replay.
        /// Missing/corrupt JSON logs and disables dialogue, never
        /// blocks gameplay.
        /// </summary>
        private void BuildDialogue()
        {
            // Alba interaction anchor: authored marker prop, read
            // once (West map data itself is not edited here).
            for (int i = 0; i < _level.Props.Count; i++)
            {
                if (_level.Props[i].Id != AlbaInteraction.MarkerPropId)
                    continue;
                _albaPosition = _level.Props[i].Footprint.Center;
                _albaFound = true;
            }
            if (!_albaFound)
                Debug.LogError("[Gate1A] Alba marker missing from level: "
                    + AlbaInteraction.MarkerPropId
                    + " (first_meal/chapter1_close cannot fire)");
            TextAsset asset = Resources.Load<TextAsset>(
                Chapter1Dialogue.ResourcePath);
            if (asset == null)
            {
                Debug.LogError("[Gate1A] Dialogue JSON missing at Resources/"
                    + Chapter1Dialogue.ResourcePath);
                return;
            }
            try
            {
                _dialogue = new DialogueSession(
                    asset.text, _save.Data.StoryFlags);
            }
            catch (Exception e)
            {
                Debug.LogError("[Gate1A] Dialogue load failed: " + e.Message);
                return;
            }
            _dialogue.SceneFinished += OnDialogueSceneFinished;
            _dialogueBox = new GameObject("DialogueBox")
                .AddComponent<DialogueBox>();
            _dialogueBox.Bind(_dialogue);
            Debug.Log("[Gate1A] Dialogue ready: Ink runtime, "
                + Chapter1Dialogue.Triggers.Length + " Ch.1 triggers.");
        }

        private void QueueDialogue(string triggerId)
        {
            if (_dialogue == null) return;
            if (_dialogue.QueueTrigger(triggerId))
            {
                _hud.Visible = false;
                Debug.Log("[Gate1A] Dialogue scene: " + triggerId);
            }
        }

        /// <summary>
        /// First-fight scene on first enemy engagement (Alert =
        /// "armour stands up wrong"): checked before the sim ticks,
        /// so the scene pauses the fight it introduces. The gate
        /// (Chapter1Dialogue.ShouldFireFirstCombat) keeps it out of
        /// order after meet/naming and exactly-once.
        /// </summary>
        private void QueueFirstCombatDialogue()
        {
            if (_dialogue == null || _dialogue.IsOpen
                || _dialogue.HasSeen("first_combat"))
                return;
            bool engaged = false;
            for (int p = 0; p < _encounters.Count && !engaged; p++)
                for (int i = 0; i < _encounters[p].Actors.Count; i++)
                {
                    EnemyState state = _encounters[p].Actors[i].Brain.State;
                    if (state == EnemyState.Alert
                        || state == EnemyState.Combat)
                    {
                        engaged = true;
                        break;
                    }
                }
            if (Chapter1Dialogue.ShouldFireFirstCombat(_dialogue, engaged))
                QueueDialogue("first_combat");
        }

        /// <summary>Zone-entry story triggers (exactly-once in session).</summary>
        private void QueueZoneDialogue()
        {
            string zone = _elyra.CurrentZoneId;
            if (zone == "sanctuary") QueueDialogue("meet_nia_maren");
            else if (zone == "clearing")
                QueueDialogue("remnant_boss_intro");
        }

        /// <summary>
        /// Alba interaction: proximity to marker_alba in Briarford
        /// (greybox idiom, like shrine resonance; no talk verb yet).
        /// AlbaInteraction owns the canon gate - naming before meal,
        /// remnant before meal, close after meal - so an early
        /// open-world visit fires nothing and invents no lines; the
        /// reason logs once per approach. Firing here inherits the
        /// Update contract: sim paused, combat HUD hidden, Skip in
        /// the box, seen-once in the session.
        /// </summary>
        private void QueueAlbaDialogue()
        {
            if (_dialogue == null || !_albaFound || _dialogue.IsOpen)
                return;
            bool namingReached = _elyra.HasResonance;
            bool remnantDefeated = _boss != null && _boss.IsDead;
            string next = AlbaInteraction.NextTrigger(
                _dialogue, _elyra.CurrentZoneId,
                _elyra.GroundPosition, _albaPosition,
                namingReached, remnantDefeated);
            if (next != null)
            {
                _albaHintLogged = false;
                QueueDialogue(next);
                return;
            }
            string blocked = AlbaInteraction.BlockedReason(
                _dialogue, _elyra.CurrentZoneId,
                _elyra.GroundPosition, _albaPosition,
                namingReached, remnantDefeated);
            if (blocked == "")
            {
                _albaHintLogged = false;
                return;
            }
            if (!_albaHintLogged)
            {
                _albaHintLogged = true;
                Debug.Log("[Gate1A] Alba: first_meal held - " + blocked
                    + ".");
            }
        }

        private void OnDialogueSceneFinished(string triggerId)
        {
            // Persist seen-state with the next safe-boundary autosave
            // (story flags union); autosave now when already safe.
            _elyra.Flags.Add(Chapter1Dialogue.SeenFlag(triggerId));
            Debug.Log("[Gate1A] Dialogue finished: " + triggerId);
            if (AlbaInteraction.ShouldChainClose(triggerId, _dialogue))
            {
                // Quiet close follows the meal (finished or skipped).
                // Autosave between scenes first, while no scene is
                // open, so first_meal seen-state persists even if
                // the player quits mid-close; Briarford is a safe
                // boundary, and returning to Alba recovers the close.
                AutosaveIfSafe("dialogue " + triggerId);
                QueueDialogue(AlbaInteraction.CloseTrigger);
                return;
            }
            if (_dialogue != null && !_dialogue.IsOpen)
                AutosaveIfSafe("dialogue " + triggerId);
        }

        /// <summary>Placeholder dialogue label, once per step entry.
        /// Label only - no drafted lines (dialogue ticket owns text).</summary>
        private void ConsumePlaceholderDialogue()
        {
            string label;
            if (_chapter1 != null
                && _chapter1.TryConsumePlaceholderDialogue(out label))
            {
                _placeholderLabel = label;
                Debug.Log("[Gate1A] Dialogue label: " + label
                    + " (placeholder, not authored text)");
            }
        }

        /// <summary>
        /// Encounter boundary: pending difficulty applies here, never
        /// mid-telegraph. Token cap re-derives inside the encounter.
        /// </summary>
        private void ApplyDifficultyBoundary(string why)
        {
            bool applied = false;
            for (int i = 0; i < _encounters.Count; i++)
                applied |= _encounters[i]
                    .ApplyDifficultyAtEncounterBoundary();
            if (applied)
                Debug.Log("[Gate1A] Difficulty applied at " + why + ": "
                    + _difficulty.ActiveLabel + ", attack tokens "
                    + (_encounters.Count > 0
                        ? _encounters[0].Tokens.TokenCap : 0) + ".");
            else if (_difficulty != null
                     && _difficulty.ApplyAtEncounterBoundary())
                Debug.Log("[Gate1A] Difficulty applied at " + why + ": "
                    + _difficulty.ActiveLabel + ".");
        }

        /// <summary>
        /// Enemy/boss strike damage after difficulty: authored percent
        /// re-priced by DifficultyRules (band ceiling caps Hard, Story
        /// may go below the band floor), then the same-tick melt guard
        /// caps combined strikes landing in one sim tick.
        /// </summary>
        private double PricedStrikeDamage(TelegraphSpec spec)
        {
            double maxHp = _loop.Health.MaxHp;
            double percent = DifficultyRules.StrikeDamagePercent(
                spec.Tier, spec.DamagePercentOfMaxHp, _difficulty.Active);
            double allowed = DifficultyRules.CapSameTickDamagePercent(
                _sameTickStrikePercent + percent) - _sameTickStrikePercent;
            if (allowed < 0.0) allowed = 0.0;
            _sameTickStrikePercent += allowed;
            return maxHp * allowed;
        }

        private void PushHudState()
        {
            if (_hud == null || _elyra == null) return;
            bool bossBar = _boss.Engaged && !_boss.IsDead;
            HudState hudState = HudState.FromCombat(
                _loop.Health, _loop.Repair, _loop.Ultimate,
                _loop.Verb.Cooldowns, _loop.Verb.Eclipse,
                _loop.Verb.Forms, _loop.Verb.Unlocks,
                (float)_loop.Dash.CooldownRemainingSeconds,
                (float)_loop.DashCooldownTotalSeconds,
                Objective(),
                bossBar ? (_chapter1.BossName != ""
                    ? _chapter1.BossName
                    : Chapter1Content.BossDisplayName) : "",
                bossBar ? (float)_boss.Vitals.CurrentHp : 0f,
                bossBar ? (float)_boss.MaxHp : 0f,
                _boss.Phase);
            _hud.SetState(hudState);
            // Cooldown-ready owns its frequency: tick lands with the
            // HUD ready-pop, not a quiet fill (Dawnbrand = Ch.1 skill).
            bool dawnReady = hudState.Skill1.Ready;
            if (dawnReady && !_dawnbrandWasReady && _feel != null)
                _feel.PlayEvent(FeelEvent.DawnbrandReady);
            _dawnbrandWasReady = dawnReady;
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
                if (hp < view.LastHp)
                {
                    // White/hot flash 70 ms + pooled number, same frame
                    // as hitstop/SFX at the contact point.
                    view.FlashUntil = Time.unscaledTime
                        + (float)GameFeelRules.FlashSeconds;
                    if (_feel != null && view.LastHp > 0.0)
                        _feel.SpawnDamageNumber(
                            new Vector3(render.X, render.Y + 1.0f, 0f),
                            view.LastHp - hp, view.Actor.MaxHp,
                            DamageNumberKind.Enemy);
                }
                view.LastHp = hp;
                view.Body.color = Time.unscaledTime < view.FlashUntil
                    ? new Color(1f, 0.92f, 0.85f) : Color.white;
                // HD frame: attack lean while telegraphing, breath
                // idle otherwise; flip toward move/telegraph facing.
                int eframe = brain.IsTelegraphing ? 2
                    : (Mathf.Sin(Time.time * 2.2f + view.Actor.Id) > 0f
                        ? 1 : 0);
                Sprite es = ProductionArt.Character(
                    RoleKey(brain.Role), eframe);
                if (es != null && view.Body.sprite != es)
                    view.Body.sprite = es;
                Vec2 face = brain.IsTelegraphing
                    ? brain.TelegraphDirection : brain.MoveIntent;
                if (face.X > 0.05f) view.Body.flipX = true;
                else if (face.X < -0.05f) view.Body.flipX = false;

                bool telegraphing = brain.IsTelegraphing;
                view.Telegraph.enabled = telegraphing;
                if (!telegraphing) view.WasTelegraphing = false;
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
                    // DRAWN == TRUE: full true radius from tick 0 (no
                    // grow-in); only the fill/lock column advances.
                    // Circle true radius 30 ground px = 0.625u at PPU48
                    // (ch1-vfx.json true_geometry); scale = radius/0.625.
                    float radius = Mathf.Max(0.2f, clippedReach);
                    Sprite tele = ProductionArt.VfxFrame("telegraph", 0,
                        ProductionArt.TelegraphColumn(progress));
                    if (tele != null)
                    {
                        view.Telegraph.sprite = tele;
                        // Fill densifies + edge pulses to lock; the
                        // footprint itself never pulses (drawn = true).
                        view.Telegraph.color =
                            GameFeelDirector.TelegraphTint(progress);
                        float sc = radius / 0.625f;
                        view.TelegraphRoot.localScale =
                            new Vector3(sc, sc, 1f);
                    }
                    else
                    {
                        view.Telegraph.sprite =
                            GreyboxLevelBuilder.DiamondSprite;
                        view.Telegraph.color = new Color(1f, 0f, 1f, 0.8f);
                        view.TelegraphRoot.localScale =
                            new Vector3(radius * 2f, radius * 2f, 1f);
                    }
                    view.Telegraph.sortingOrder =
                        IsoMath.SortingOrder(origin, originHeight) + 1;
                    if (!view.WasTelegraphing)
                    {
                        view.WasTelegraphing = true;
                        ProductionAudio.Play(
                            "sfx_enemy_frontline_telegraph", 0.75f, true);
                    }
                }
            }
        }

        private void SyncBossViews()
        {
            // Boss damage numbers on HP drop (ghost bar lags in HUD).
            double bossHp = _boss.Vitals.CurrentHp;
            if (_feel != null && _bossLastHp > bossHp && bossHp >= 0.0
                && GreyboxLevelBuilder.BossRenderer != null)
            {
                Vector3 bp = GreyboxLevelBuilder.BossRenderer
                    .transform.position;
                _feel.SpawnDamageNumber(
                    new Vector3(bp.x, bp.y + 1.4f, 0f),
                    _bossLastHp - bossHp, _boss.MaxHp,
                    DamageNumberKind.Boss);
            }
            _bossLastHp = bossHp;
            // New boss telegraph = its own warn cue, same frame the
            // shape appears (was silent; shape+sound, never colour alone).
            for (int i = 0; i < _boss.LiveTelegraphs.Count; i++)
            {
                BossTelegraph live = _boss.LiveTelegraphs[i];
                if (_bossTelegraphsSeen.Add(live) && _feel != null)
                    _feel.PlayEvent(
                        live.Kind == BossAttackKind.Slam
                            ? FeelEvent.BossTelegraphSlam
                            : live.Kind == BossAttackKind.Pool
                                ? FeelEvent.BossTelegraphPool
                                : FeelEvent.BossTelegraphSweep);
            }
            if (_boss.LiveTelegraphs.Count == 0)
                _bossTelegraphsSeen.Clear();
            // HD boss body: attack lean while telegraphing, breath
            // idle otherwise, hidden once dead (was: static
            // placeholder prop that stayed after death).
            SpriteRenderer bossSr = GreyboxLevelBuilder.BossRenderer;
            if (bossSr != null)
            {
                bossSr.enabled = !_boss.IsDead;
                if (!_boss.IsDead)
                {
                    int bframe = _boss.LiveTelegraphs.Count > 0 ? 2
                        : (Mathf.Sin(Time.time * 1.4f) > 0f ? 1 : 0);
                    Sprite bs = ProductionArt.Character(
                        "boss_remnant", bframe);
                    if (bs != null && bossSr.sprite != bs)
                        bossSr.sprite = bs;
                }
            }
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
                // DRAWN == TRUE radius from tick 0; fill column only
                // advances. Pool = ring row, sweep = cone row, slam =
                // circle row (ch1-vfx.json true_geometry).
                int row = t.Kind == BossAttackKind.Pool ? 3
                    : t.Kind == BossAttackKind.Sweep ? 1 : 0;
                float trueRadius = row == 1 ? 52f / 48f : 0.625f;
                Sprite tele = ProductionArt.VfxFrame("telegraph", row,
                    ProductionArt.TelegraphColumn(progress));
                float radius = Mathf.Max(0.2f, clippedReach);
                if (tele != null)
                {
                    sr.sprite = tele;
                    sr.color = GameFeelDirector.TelegraphTint(progress);
                    float sc = radius / trueRadius;
                    sr.transform.localScale = new Vector3(sc, sc, 1f);
                }
                else
                {
                    sr.sprite = GreyboxLevelBuilder.DiamondSprite;
                    sr.color = new Color(1f, 0f, 1f, 0.8f);
                    sr.transform.localScale =
                        new Vector3(radius * 2f, radius * 2f, 1f);
                }
                sr.sortingOrder = IsoMath.SortingOrder(centre, height) + 1;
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

        /// <summary>
        /// HD white-crystal form weapon sprite (dual/sword/scythe
        /// candidates), element-tinted edge glow behind. Morph =
        /// shrink/orbit pulse. Candidate, not final.
        /// </summary>
        private void BuildFormPlaceholder(Transform parent)
        {
            var root = new GameObject("CrystalForm");
            root.transform.SetParent(parent, false);
            _formVisualRoot = root.transform;
            _formEdge = MakeFormQuad(root.transform, "EdgeGlow", 3);
            _formCrystal = MakeFormQuad(root.transform, "WhiteCrystal", 4);
            _formCrystal2 = MakeFormQuad(root.transform, "WhiteCrystal2", 4);
            _formCrystal2.enabled = false;
            SyncFormPlaceholder();
        }

        private static SpriteRenderer MakeFormQuad(
            Transform parent, string name, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = sortingOrder;
            return sr;
        }

        private void SyncFormPlaceholder()
        {
            if (_formVisualRoot == null || _loop == null || _elyra == null)
                return;
            FormId form = _loop.Verb.IsMorphing
                ? _loop.Verb.Forms.PendingForm : _loop.CurrentForm;
            Color edge;
            switch (CrystalFormCatalog.GetForm(form).Element)
            {
                case Element.Radiance: edge = new Color(1f, 0.85f, 0.45f); break;
                case Element.Ember: edge = new Color(1f, 0.45f, 0.15f); break;
                case Element.Void: edge = new Color(0.42f, 0.16f, 0.72f); break;
                default: edge = Color.white; break;
            }
            float morphPulse = _loop.Verb.IsMorphing
                ? 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 28f) : 1f;
            Vec2 facing = _elyra.FacingGround;
            _formVisualRoot.localPosition = new Vector3(
                facing.X * 0.55f, 0.75f + facing.Y * 0.28f, 0f);
            _formVisualRoot.localRotation = Quaternion.identity;
            string formKey = form == FormId.Sword ? "sword"
                : form == FormId.Scythe ? "scythe" : "dual";
            Sprite weapon = ProductionArt.FormWeapon(formKey);
            float wscale = (form == FormId.Scythe ? 0.62f : 0.52f)
                * morphPulse;
            _formCrystal.sprite = weapon;
            _formCrystal.transform.localScale =
                new Vector3(wscale, wscale, 1f);
            _formCrystal.transform.localPosition = Vector3.zero;
            _formCrystal.flipX = facing.X < -0.05f;
            _formCrystal.color = Color.white; // white crystal
            _formCrystal2.enabled = false;
            _formEdge.sprite = weapon;
            _formEdge.transform.localScale =
                new Vector3(wscale * 1.10f, wscale * 1.10f, 1f);
            _formEdge.transform.localPosition = Vector3.zero;
            _formEdge.flipX = _formCrystal.flipX;
            edge.a = 0.45f;
            _formEdge.color = edge; // element = edge glow only
        }

        private void BuildVfxView()
        {
            var go = new GameObject("VfxFlipbook");
            go.transform.SetParent(_elyra.transform, false);
            go.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            _vfxSr = go.AddComponent<SpriteRenderer>();
            _vfxSr.enabled = false;
        }

        /// <summary>Play a VFX flipbook row at Elyra (slash/dawnbrand/
        /// unlock). Sheets are NOT final (re-QC FAIL); fixed sheets
        /// drop in via Resources copies with no code change.</summary>
        private void PlayVfx(string sheet, int row)
        {
            if (_vfxSr == null) return;
            _vfxSheet = sheet; _vfxRow = row;
            _vfxStart = Time.unscaledTime;
            _vfxSr.sprite = ProductionArt.VfxFrame(sheet, row, 0);
            _vfxSr.enabled = _vfxSr.sprite != null;
        }

        private void SyncVfxView()
        {
            if (_vfxSr == null || !_vfxSr.enabled) return;
            int frames = ProductionArt.VfxFrames(_vfxSheet);
            int frame = Mathf.FloorToInt((Time.unscaledTime - _vfxStart)
                * ProductionArt.VfxFps(_vfxSheet));
            if (frame >= frames) { _vfxSr.enabled = false; return; }
            _vfxSr.sprite = ProductionArt.VfxFrame(_vfxSheet, _vfxRow, frame);
            _vfxSr.sortingOrder = IsoMath.SortingOrder(
                _elyra.GroundPosition, _elyra.Band) + 6;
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

            // Body: PRODUCTION Elyra sprite v2 (improved uploaded design, Neonyne approved), 96x128 cell at
            // 48 PPU, foot pivot.
            var body = new GameObject("Body");
            body.transform.SetParent(root.transform, false);
            var bodySr = body.AddComponent<SpriteRenderer>();
            bodySr.sortingOrder = 2;
            body.AddComponent<ElyraPlaceholderSprite>().EnsureInitialized();

            return controller;
        }

        private bool _showDebug;
        private void OnGUI()
        {
            if (Input.GetKeyDown(KeyCode.F1)) _showDebug = !_showDebug;
            if (!_showDebug || _elyra == null) return;
            // Debug line sits below the HUD bars + objective (top-left).
            string flags = _elyra.HasResonance ? "dawnbrand_resonance" : "-";
            GUI.Label(new Rect(12, 190, 1100, 24),
                "Gate1A greybox | zone: " + _elyra.CurrentZoneId
                + " | band: " + _elyra.Band
                + " | HP " + (int)_loop.Health.CurrentHp + "/" + (int)_loop.Health.MaxHp
                + " | enemies: " + LiveEnemyCount()
                + " | boss: " + (_boss.IsDead ? "dead"
                    : (int)_boss.Vitals.CurrentHp + "hp p" + _boss.Phase)
                + " | form: " + _loop.CurrentForm
                + (_loop.Verb.IsMorphing
                    ? "->" + _loop.Verb.Forms.PendingForm : "")
                + " | flags: " + flags
                + " | step: " + (_chapter1 != null ? _chapter1.CurrentStepId : "-")
                + " | dialogue: " + (_dialogue != null && _dialogue.IsOpen
                    ? _dialogue.ActiveTrigger : _placeholderLabel)
                + " | difficulty: " + (_difficulty != null
                    ? _difficulty.ActiveLabel.ToString() : "-")
                + " | save: " + (_save != null ? _save.State.ToString() : "-")
                + " | WASD move, Shift run, Space dash, J attack, 1/2/3 form skills, Q ult, R repair, Tab form");
        }
    }
}
