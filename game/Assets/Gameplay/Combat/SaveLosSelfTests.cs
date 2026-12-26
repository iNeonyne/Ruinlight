// Ticket A fixtures: line of sight / wall-clipped strikes and save
// wiring into bootstrap (GameSaveSession). Framework-free RunAll()
// -> failures; empty = pass. Called from IntegratorSelfTests so the
// existing headless harness and EditMode wrappers cover it unchanged.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Save;
using Eclipsia.Data;
using Eclipsia.Gameplay.Enemies;
using Eclipsia.Gameplay.Sanctuary;

namespace Eclipsia.Gameplay.Combat
{
    public static class SaveLosSelfTests
    {
        private static void Check(List<string> f, string name, bool condition)
        {
            if (!condition) f.Add(name);
        }

        public static List<string> RunAll()
        {
            var failures = new List<string>();
            LosGeometry(failures);
            LosHeightsAndGate(failures);
            Gate1AOccluders(failures);
            WallClippedStrikeResolution(failures);
            PerBrainPerception(failures);
            SaveFreshWriteReload(failures);
            SaveContinueRule(failures);
            SaveBlockedStates(failures);
            SaveCapturePreserves(failures);
            BossClearedRestore(failures);
            RemnantFlagOnlyOnBossDefeat(failures);
            return failures;
        }

        // ---- line of sight ----

        private static LineOfSightWorld WorldWithWall()
        {
            var world = new LineOfSightWorld();
            // Wall x in [1, 1.6], y in [-2, 2], top 2.2 (crater rim height).
            world.Add(new Occluder("wall", new Rect2(1f, -2f, 0.6f, 4f), 0f, 2.2f));
            return world;
        }

        private static void LosGeometry(List<string> f)
        {
            LineOfSightWorld world = WorldWithWall();
            Check(f, "los clear with no occluder between",
                world.HasLineOfSight(new Vec2(-3f, 0f), 1.1f, new Vec2(0f, 0f), 1.1f));
            LineOfSightResult blocked = world.Query(
                new Vec2(0f, 0f), 1.1f, new Vec2(3f, 0f), 1.1f);
            Check(f, "los blocked by wall", blocked.Blocked
                && blocked.BlockerId == "wall");
            Check(f, "los clip fraction at wall face",
                Math.Abs(blocked.ClipFraction - 1f / 3f) < 0.01f);
            Check(f, "los clear past wall end",
                world.HasLineOfSight(new Vec2(0f, 3f), 1.1f, new Vec2(3f, 3f), 1.1f));
            // Tangent along the wall's north edge (y == 2): a graze, clear.
            Check(f, "los graze along edge is clear",
                world.HasLineOfSight(new Vec2(0f, 2f), 1.1f, new Vec2(3f, 2f), 1.1f));
            // Origin inside the occluder (boss in its own prop): exempt.
            Check(f, "los origin inside occluder exempt",
                world.HasLineOfSight(new Vec2(1.3f, 0f), 1.1f, new Vec2(4f, 0f), 1.1f));
            Check(f, "los target inside occluder exempt",
                world.HasLineOfSight(new Vec2(-2f, 0f), 1.1f, new Vec2(1.3f, 0f), 1.1f));
            Check(f, "los same point clear",
                world.HasLineOfSight(new Vec2(0f, 0f), 1.1f, new Vec2(0f, 0f), 1.1f));
            // Nearest blocker wins the clip fraction.
            world.Add(new Occluder("near", new Rect2(0.4f, -1f, 0.3f, 2f), 0f, 2.2f));
            LineOfSightResult nearest = world.Query(
                new Vec2(0f, 0f), 1.1f, new Vec2(3f, 0f), 1.1f);
            Check(f, "los nearest blocker reported",
                nearest.BlockerId == "near"
                && Math.Abs(nearest.ClipFraction - 0.4f / 3f) < 0.01f);
        }

        private static void LosHeightsAndGate(List<string> f)
        {
            var world = new LineOfSightWorld();
            // Rubble: top 0.9 - below eye line (1.1), above strike (0.75).
            world.Add(new Occluder("rubble", new Rect2(1f, -1f, 1f, 2f), 0f, 0.9f));
            var heights = new HeightField();
            Check(f, "sight passes over low rubble",
                LevelLineOfSight.Sight(world, heights,
                    new Vec2(0f, 0f), new Vec2(3f, 0f)).Clear);
            Check(f, "strike stops on low rubble",
                LevelLineOfSight.StrikeLine(world, heights,
                    new Vec2(0f, 0f), new Vec2(3f, 0f)).Blocked);
            // High ground sees over a retaining wall; same height does not.
            var wallWorld = new LineOfSightWorld();
            wallWorld.Add(new Occluder("retaining",
                new Rect2(1f, -2f, 0.6f, 4f), 0f, 1.6f));
            Check(f, "eye line at wall height blocked",
                !wallWorld.HasLineOfSight(
                    new Vec2(0f, 0f), 1.1f, new Vec2(3f, 0f), 1.1f));
            Check(f, "raised eye line clears retaining wall",
                wallWorld.HasLineOfSight(new Vec2(0f, 0f),
                    ElyraMetrics.HeightBandLift + 1.1f,
                    new Vec2(3f, 0f), ElyraMetrics.HeightBandLift + 1.1f));
            // Disabled occluder (opened resonance gate) is inert.
            Check(f, "gate occluder toggles off",
                wallWorld.SetEnabled("retaining", false)
                && wallWorld.HasLineOfSight(
                    new Vec2(0f, 0f), 1.1f, new Vec2(3f, 0f), 1.1f));
            Check(f, "unknown occluder toggle refused",
                !wallWorld.SetEnabled("nope", false));
        }

        private static void Gate1AOccluders(List<string> f)
        {
            LevelDef level = Gate1ALevel.Build();
            LineOfSightWorld world = LevelLineOfSight.Build(level);
            Check(f, "gate1a wall occludes", world.Find("crater_rim_e") != null);
            Check(f, "gate1a column occludes", world.Find("crater_column_a") != null);
            Check(f, "gate1a resonance gate occludes",
                world.Find(Gate1ALevel.ResonanceGateId) != null);
            Check(f, "gate1a boss prop occludes", world.Find("remnant_boss") != null);
            Check(f, "gate1a banner pole does not occlude",
                world.Find("crater_banner_a") == null);
            Check(f, "gate1a pool does not occlude",
                world.Find("crater_pool_a") == null);
            Check(f, "gate1a marker does not occlude",
                world.Find("marker_nia") == null);

            var heights = new HeightField();
            for (int i = 0; i < level.Terraces.Count; i++)
                heights.AddTerrace(level.Terraces[i]);
            for (int i = 0; i < level.Stairs.Count; i++)
                heights.AddStair(level.Stairs[i]);
            // Sanctuary south wall west segment (x 10..14, y 7.4..8):
            // approach -> terrace through the wall is blocked...
            Check(f, "sanctuary wall blocks sight",
                LevelLineOfSight.Sight(world, heights,
                    new Vec2(12f, 6f), new Vec2(12f, 10f)).Blocked);
            // ...through the stair gap (x 14..16) is clear.
            Check(f, "stair gap sight clear",
                LevelLineOfSight.Sight(world, heights,
                    new Vec2(15f, 6f), new Vec2(15f, 10f)).Clear);
            // Closed resonance gate blocks the causeway mouth; opened, clear.
            Vec2 west = new Vec2(8f, 16f), east = new Vec2(11f, 16f);
            Check(f, "closed gate blocks causeway sight",
                LevelLineOfSight.Sight(world, heights, west, east).Blocked);
            world.SetEnabled(Gate1ALevel.ResonanceGateId, false);
            Check(f, "opened gate clears causeway sight",
                LevelLineOfSight.Sight(world, heights, west, east).Clear);
        }

        private static void WallClippedStrikeResolution(List<string> f)
        {
            // Overlapping + wall = WallStopped, consumed, no damage path.
            var strike = new Strike();
            Check(f, "overlapping strike stopped by wall",
                LevelLineOfSight.ResolveWallClippedStrike(
                    strike, true, false, false) == StrikeOutcome.WallStopped
                && strike.IsConsumed);
            // Whiff behind a wall stays NoOverlap and unconsumed.
            var whiff = new Strike();
            Check(f, "whiff behind wall is NoOverlap",
                LevelLineOfSight.ResolveWallClippedStrike(
                    whiff, false, false, false) == StrikeOutcome.NoOverlap
                && !whiff.IsConsumed);
            // Clear line: dash still consumes, clean hit still lands.
            Check(f, "clear line dash consumes",
                LevelLineOfSight.ResolveWallClippedStrike(
                    new Strike(), true, true, true) == StrikeOutcome.DashConsumed);
            Check(f, "clear line clean hit",
                LevelLineOfSight.ResolveWallClippedStrike(
                    new Strike(), true, false, true) == StrikeOutcome.CleanHit);
            // Boss pool exemption is structural, sweep/slam clippable.
            Check(f, "boss pool exempt from wall clip",
                !BossTelegraph.IsWallClippable(BossAttackKind.Pool));
            Check(f, "boss sweep/slam wall-clippable",
                BossTelegraph.IsWallClippable(BossAttackKind.Sweep)
                && BossTelegraph.IsWallClippable(BossAttackKind.Slam));
        }

        private static void PerBrainPerception(List<string> f)
        {
            // One pack, Elyra east: the brain with clear LOS aggros,
            // the one whose perception reports no LOS stays idle, even
            // though both are in aggro range of the same position.
            var encounter = new EnemyEncounter(1);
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
            Check(f, "per-brain pack spawns", encounter.TrySpawnPack(
                roles, null, homes, false, 1, ElyraStats.MaxHp(1), out error));
            int visibleId = encounter.Enemies[0].Id;
            encounter.Tick(brain => new EnemyPerception
            {
                PlayerPosition = new Vec2(6f, -2f),
                PlayerVisible = brain.Id == visibleId,
            }, null, null);
            Check(f, "visible brain alerts",
                encounter.Enemies[0].State == EnemyState.Alert);
            bool othersIdle = true;
            for (int i = 1; i < encounter.Enemies.Count; i++)
                if (encounter.Enemies[i].State != EnemyState.Idle)
                    othersIdle = false;
            Check(f, "occluded packmates stay idle", othersIdle);
        }

        // ---- save session ----

        private sealed class MemoryFileSystem : ISaveFileSystem
        {
            public readonly Dictionary<string, string> Files =
                new Dictionary<string, string>();
            public bool FailWrites;
            private int _tempCounter;

            public bool Exists(string path) { return Files.ContainsKey(path); }
            public string ReadAllText(string path) { return Files[path]; }
            public string WriteTemp(string destPath, string contents)
            {
                if (FailWrites)
                    throw new InvalidOperationException("simulated IO failure");
                string temp = destPath + ".tmp-" + (_tempCounter++);
                Files[temp] = contents;
                return temp;
            }
            public void Replace(string tempPath, string destPath)
            {
                Files[destPath] = Files[tempPath];
                Files.Remove(tempPath);
            }
            public void Move(string sourcePath, string destPath)
            {
                Files[destPath] = Files[sourcePath];
                Files.Remove(sourcePath);
            }
            public void Delete(string path) { Files.Remove(path); }
        }

        private static SanctuaryService SanctuaryWithRest()
        {
            var sanctuary = new SanctuaryService();
            sanctuary.Register(new SanctuaryDef(
                SanctuaryService.Gate1ASanctuaryId, "western_battlefield",
                new Vec2(16f, 11f)) { Radius = 3f });
            return sanctuary;
        }

        private static void SaveFreshWriteReload(List<string> f)
        {
            var fs = new MemoryFileSystem();
            long now = 100000000L;
            var store = new SaveStore("saves", fs, () => now);
            GameSaveSession session = GameSaveSession.Load(store);
            Check(f, "fresh install is Fresh, writes allowed",
                session.State == SaveSessionState.Fresh && !session.WritesBlocked);

            var sanctuary = SanctuaryWithRest();
            var loop = new CombatLoop(1);
            loop.Unlock(SkillId.Dawnbrand);
            sanctuary.Rest(SanctuaryService.Gate1ASanctuaryId, loop.Health);
            session.CaptureSafeBoundary("gate1a_western_awakening",
                new Vec2(16f, 11f), sanctuary, loop,
                new[] { Gate1ALevel.ResonanceFlag }, false, 120);
            string detail;
            Check(f, "forced autosave writes",
                session.Autosave(true, out detail) == SaveWriteResult.Written);
            Check(f, "unforced autosave throttles",
                session.Autosave(false, out detail) == SaveWriteResult.Throttled);

            GameSaveSession reloaded = GameSaveSession.Load(store);
            Check(f, "reload loads autosave",
                reloaded.State == SaveSessionState.Loaded
                && reloaded.HasLoadedSave);
            Check(f, "reload keeps resonance flag",
                reloaded.HasStoryFlag(Gate1ALevel.ResonanceFlag));
            Check(f, "reload keeps sanctuary + position",
                reloaded.Data.LastSanctuaryId == SanctuaryService.Gate1ASanctuaryId
                && Math.Abs(reloaded.Data.PositionX - 16.0) < 0.001
                && Math.Abs(reloaded.Data.PositionY - 11.0) < 0.001);
            Check(f, "reload keeps playtime",
                reloaded.Data.PlaytimeSeconds == 120);
            var loop2 = new CombatLoop(1);
            reloaded.ApplyUnlocks(loop2);
            Check(f, "reload restores Dawnbrand unlock only",
                loop2.IsUnlocked(SkillId.Dawnbrand)
                && !loop2.IsUnlocked(SkillId.CinderHalo)
                && !loop2.IsUnlocked(SkillId.EclipseRequiem));
        }

        private static void SaveContinueRule(List<string> f)
        {
            var fs = new MemoryFileSystem();
            long now = 200000000L;
            var store = new SaveStore("saves", fs, () => now);
            var older = SaveData.NewGame();
            older.CrystalShards = 10;
            store.SaveAutosave(older, TimeSpan.Zero);
            now += TimeSpan.TicksPerHour;
            var newer = SaveData.NewGame();
            newer.CrystalShards = 99;
            store.SaveManual(GameSaveSession.ContinueManualSlot, newer);
            GameSaveSession session = GameSaveSession.Load(store);
            Check(f, "newest valid save wins (manual)",
                session.HasLoadedSave && session.Data.CrystalShards == 99);

            // Corrupt autosave primary falls back to its backup and the
            // session reports LoadedFromBackup when that is newest.
            var fs2 = new MemoryFileSystem();
            long now2 = 300000000L;
            var store2 = new SaveStore("saves", fs2, () => now2);
            var first = SaveData.NewGame(); first.CrystalShards = 1;
            store2.SaveAutosave(first, TimeSpan.Zero);
            now2 += TimeSpan.TicksPerHour;
            var second = SaveData.NewGame(); second.CrystalShards = 2;
            store2.SaveAutosave(second, TimeSpan.Zero); // backup holds 1
            fs2.Files[store2.AutosavePath] = "{ truncated";
            GameSaveSession fallback = GameSaveSession.Load(store2);
            Check(f, "backup fallback reported + applied",
                fallback.State == SaveSessionState.LoadedFromBackup
                && fallback.Data.CrystalShards == 1);
        }

        private static void SaveBlockedStates(List<string> f)
        {
            // Newer schema anywhere: nothing applied, writes blocked,
            // file untouched - even with an older valid autosave present.
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 400000000L);
            store.SaveAutosave(SaveData.NewGame(), TimeSpan.Zero);
            string payload = "{\"chapter\":3}";
            string newerText = "{\"schemaVersion\":"
                + (SaveData.CurrentSchemaVersion + 1)
                + ",\"checksum\":\"" + SaveSerializer.ChecksumHex(payload)
                + "\",\"payload\":" + payload + "}";
            fs.Files[store.ManualPath(GameSaveSession.ContinueManualSlot)] = newerText;
            GameSaveSession refused = GameSaveSession.Load(store);
            Check(f, "newer version blocks session",
                refused.State == SaveSessionState.BlockedNewerVersion
                && refused.WritesBlocked && !refused.HasLoadedSave);
            string detail;
            Check(f, "blocked session refuses autosave",
                refused.Autosave(true, out detail) == SaveWriteResult.Blocked);
            Check(f, "newer file untouched",
                fs.Files[store.ManualPath(GameSaveSession.ContinueManualSlot)]
                    == newerText);

            // All corrupt: blocked, quarantined by the store, no writes.
            var fs2 = new MemoryFileSystem();
            var store2 = new SaveStore("saves", fs2, () => 500000000L);
            fs2.Files[store2.AutosavePath] = "not json at all";
            GameSaveSession corrupt = GameSaveSession.Load(store2);
            Check(f, "all-corrupt blocks session",
                corrupt.State == SaveSessionState.BlockedCorrupt
                && corrupt.WritesBlocked);
            Check(f, "corrupt session refuses autosave",
                corrupt.Autosave(true, out detail) == SaveWriteResult.Blocked);
            bool quarantined = false;
            foreach (string key in fs2.Files.Keys)
                if (key.Contains(".corrupt-")) quarantined = true;
            Check(f, "corrupt file quarantined not deleted", quarantined);

            // IO failure on write: Failed result, no throw, retry works.
            var fs3 = new MemoryFileSystem();
            var store3 = new SaveStore("saves", fs3, () => 600000000L);
            GameSaveSession session = GameSaveSession.Load(store3);
            fs3.FailWrites = true;
            Check(f, "io failure returns Failed not throw",
                session.Autosave(true, out detail) == SaveWriteResult.Failed);
            fs3.FailWrites = false;
            Check(f, "autosave retries after io failure",
                session.Autosave(true, out detail) == SaveWriteResult.Written);
        }

        private static void SaveCapturePreserves(List<string> f)
        {
            // Loaded data with fields greybox does not own + unknown ids:
            // capture must union/preserve, never reset to slice defaults.
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 700000000L);
            var loaded = SaveData.NewGame();
            loaded.Chapter = 3;
            loaded.PlayerLevel = 9;
            loaded.Experience = 4321;
            loaded.CrystalShards = 77;
            loaded.StoryFlags = new List<string> { "future_flag" };
            loaded.UnlockedSkillIds = new List<string> { "future_skill", "dawnbrand" };
            loaded.CollectedIds = new List<string> { "cache_west_01" };
            store.SaveAutosave(loaded, TimeSpan.Zero);

            GameSaveSession session = GameSaveSession.Load(store);
            var loop = new CombatLoop(1); // greybox slice level
            session.ApplyUnlocks(loop);
            Check(f, "legacy dawnbrand alias unlocks",
                loop.IsUnlocked(SkillId.Dawnbrand));
            session.CaptureSafeBoundary("gate1a_western_awakening",
                new Vec2(16f, 11f), SanctuaryWithRest(), loop,
                new[] { Gate1ALevel.ResonanceFlag }, true, 60);
            Check(f, "capture preserves chapter/xp/shards",
                session.Data.Chapter == 3 && session.Data.Experience == 4321
                && session.Data.CrystalShards == 77);
            Check(f, "capture never downgrades level",
                session.Data.PlayerLevel == 9);
            Check(f, "capture unions flags, keeps unknown",
                session.Data.StoryFlags.Contains("future_flag")
                && session.Data.StoryFlags.Contains(Gate1ALevel.ResonanceFlag));
            Check(f, "capture unions skills, keeps unknown",
                session.Data.UnlockedSkillIds.Contains("future_skill")
                && session.Data.UnlockedSkillIds.Contains("dawnbrand_arc"));
            Check(f, "capture keeps collected ids",
                session.Data.CollectedIds.Contains("cache_west_01"));
            Check(f, "capture records boss cleared", session.IsBossCleared);
            string detail;
            Check(f, "preserved data still writes valid",
                session.Autosave(true, out detail) == SaveWriteResult.Written);
        }

        private static void RemnantFlagOnlyOnBossDefeat(List<string> f)
        {
            // Checkpoint gate the flag opens must exist in West data
            // (blocker + occluder share the id; bootstrap toggles both).
            LevelDef west = WestMapLevel.Build();
            Check(f, "aldenmere checkpoint gate occludes",
                LevelLineOfSight.Build(west)
                    .Find(WestMapLevel.AldenmereCheckpointGateId) != null);

            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 800000000L);
            GameSaveSession session = GameSaveSession.Load(store);
            var loop = new CombatLoop(1);

            // Clearing entry / death there: live flags claiming the
            // flag must not persist it while the boss lives.
            session.CaptureSafeBoundary("west_region_greybox",
                new Vec2(16f, 11f), SanctuaryWithRest(), loop,
                new[] { WestMapLevel.RemnantBrokenFlag,
                        Gate1ALevel.ResonanceFlag }, false, 10);
            Check(f, "remnant_broken not granted before boss defeat",
                !session.HasStoryFlag(WestMapLevel.RemnantBrokenFlag)
                && !session.IsBossCleared);
            Check(f, "other live flags still captured",
                session.HasStoryFlag(Gate1ALevel.ResonanceFlag));

            // Boss defeat: flag + cleared id land together, even if
            // live flags never carried the flag.
            session.CaptureSafeBoundary("west_region_greybox",
                new Vec2(0f, 28f), SanctuaryWithRest(), loop,
                new string[0], true, 20);
            Check(f, "remnant_broken granted on boss defeat",
                session.HasStoryFlag(WestMapLevel.RemnantBrokenFlag)
                && session.IsBossCleared);
            string detail;
            Check(f, "boss-clear autosave writes",
                session.Autosave(true, out detail) == SaveWriteResult.Written);
            GameSaveSession reloaded = GameSaveSession.Load(store);
            Check(f, "remnant_broken survives reload",
                reloaded.HasStoryFlag(WestMapLevel.RemnantBrokenFlag)
                && reloaded.IsBossCleared);

            // Legacy entry-granted flag without a clear: stripped on
            // load, gate stays shut.
            var fs2 = new MemoryFileSystem();
            var store2 = new SaveStore("saves", fs2, () => 900000000L);
            var legacy = SaveData.NewGame();
            legacy.StoryFlags = new List<string>
                { WestMapLevel.RemnantBrokenFlag };
            store2.SaveAutosave(legacy, TimeSpan.Zero);
            GameSaveSession stripped = GameSaveSession.Load(store2);
            Check(f, "legacy entry-granted remnant_broken stripped",
                !stripped.HasStoryFlag(WestMapLevel.RemnantBrokenFlag)
                && !stripped.IsBossCleared);

            // Legacy clear without the flag: flag reconciled in.
            var fs3 = new MemoryFileSystem();
            var store3 = new SaveStore("saves", fs3, () => 950000000L);
            var clearedOnly = SaveData.NewGame();
            clearedOnly.ClearedEncounterIds = new List<string>
                { GameSaveSession.Gate1ABossClearedId };
            store3.SaveAutosave(clearedOnly, TimeSpan.Zero);
            GameSaveSession reconciled = GameSaveSession.Load(store3);
            Check(f, "cleared remnant reconciles remnant_broken in",
                reconciled.HasStoryFlag(WestMapLevel.RemnantBrokenFlag)
                && reconciled.IsBossCleared);
        }

        private static void BossClearedRestore(List<string> f)
        {
            var boss = new BossRemnant(new Vec2(0f, 30f),
                new Rect2(-8f, 22f, 16f, 12f), 1, ElyraStats.MaxHp(1));
            boss.MarkClearedFromSave();
            Check(f, "restored boss starts dead", boss.IsDead && !boss.Engaged);
            double repair, ultimate;
            Check(f, "restored boss reward not re-paid",
                !boss.TryClaimKillReward(out repair, out ultimate));
            boss.ResetEncounter();
            Check(f, "restored boss never revives", boss.IsDead);
            Check(f, "restored boss does not tick strikes",
                !boss.Tick(new Vec2(0f, 28f), true, false, null)
                && boss.LiveTelegraphCount == 0);
        }
    }
}
