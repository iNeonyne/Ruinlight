// Save wiring into the running game (ticket A): the session that owns
// the working SaveData, decides what "continue" loads, and writes only
// at safe boundaries. Pure C# (no UnityEngine): GreyboxBootstrap passes
// Application.persistentDataPath, gathers live state into a capture,
// and applies the loaded data to Elyra/gate/boss. Persistence itself
// is Core.Save (atomic writes, backup fallback, refuse-newer).
//
// Continue rule: the newest valid save wins between the autosave and
// manual slot 0 (by SavedUtcTicks). Two hard exceptions, both from
// the Core.Save contract:
//   - RefusedNewerVersion anywhere blocks the session's writes and
//     applies nothing. Falling back to an older save and then
//     autosaving over the newer file would destroy the newer build's
//     progress; the player must update the game instead.
//   - NoValidSave (files existed, all corrupt, already quarantined by
//     SaveStore) also blocks writes: the contract is "offer new game",
//     never silently start overwriting. Until a menu exists to make
//     that offer, the greybox runs a fresh in-memory session and says
//     so in the log; nothing on disk is touched.
// A fresh install (NoSave everywhere) is not blocked: first autosave
// at the first safe boundary creates the file.
//
// Capture ownership: a capture overwrites only the fields the caller
// owns (safe-boundary position/region, sanctuary sync, playtime) and
// unions the ID lists (story flags, unlocked skills, cleared
// encounters), so unknown IDs from future content and fields no greybox
// system owns yet (chapter, experience, crystal shards) survive a
// load->save round trip instead of being reset to greybox defaults.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Save;
using Eclipsia.Gameplay.Combat;
using Eclipsia.Gameplay.Sanctuary;

namespace Eclipsia.Gameplay
{
    public enum SaveSessionState
    {
        Fresh,              // no save on disk; new game, writes allowed
        Loaded,             // newest valid save applied
        LoadedFromBackup,   // primary unusable; backup applied, tell the player
        BlockedNewerVersion,// a newer build wrote a save; touch nothing
        BlockedCorrupt,     // saves existed but none valid; offer new game first
    }

    public enum SaveWriteResult
    {
        Written,
        Throttled,  // autosave interval not elapsed; working data still updated
        Blocked,    // session is write-blocked (see SaveSessionState)
        Failed,     // IO/validation failure; previous save on disk intact
    }

    public sealed class GameSaveSession
    {
        /// <summary>Manual slot the greybox continue rule reads. Slot
        /// count/model is still Neonyne's decision (Core.Save README);
        /// this only names the one slot a future menu will write.</summary>
        public const int ContinueManualSlot = 0;

        /// <summary>Stable cleared-encounter id for the Gate 1A remnant.
        /// A kill is permanent across reloads; the reward is not re-paid.</summary>
        public const string Gate1ABossClearedId = "gate1a_remnant_boss";

        private readonly SaveStore _store;
        private long _playtimeCapturedSeconds;

        public SaveSessionState State { get; private set; }
        /// <summary>Player/log-facing explanation of the load outcome.</summary>
        public string Detail { get; private set; }
        /// <summary>Working copy. Mutated only through Capture* methods;
        /// the bootstrap reads it once at load to apply restore state.</summary>
        public SaveData Data { get; private set; }
        public bool WritesBlocked
        {
            get
            {
                return State == SaveSessionState.BlockedNewerVersion
                    || State == SaveSessionState.BlockedCorrupt;
            }
        }
        public bool HasLoadedSave
        {
            get
            {
                return State == SaveSessionState.Loaded
                    || State == SaveSessionState.LoadedFromBackup;
            }
        }

        private GameSaveSession(SaveStore store, SaveSessionState state,
                                string detail, SaveData data)
        {
            _store = store;
            State = state;
            Detail = detail ?? "";
            Data = data ?? SaveData.NewGame();
        }

        /// <summary>
        /// Load-or-new for bootstrap. Never throws on save content or IO
        /// read failure: every outcome is a state the caller can log and
        /// play from. (SaveStore itself quarantines corrupt files and
        /// refuses newer schemas; this layer adds the continue rule.)
        /// </summary>
        public static GameSaveSession Load(SaveStore store)
        {
            if (store == null) throw new ArgumentNullException("store");
            SaveLoadResult autosave = SafeLoad(store.LoadAutosave);
            SaveLoadResult manual = SafeLoad(
                () => store.LoadManual(ContinueManualSlot));

            // A newer-schema file anywhere freezes everything (header).
            if (autosave.Status == SaveLoadStatus.RefusedNewerVersion)
                return Blocked(store, SaveSessionState.BlockedNewerVersion,
                    "autosave: " + autosave.Detail);
            if (manual.Status == SaveLoadStatus.RefusedNewerVersion)
                return Blocked(store, SaveSessionState.BlockedNewerVersion,
                    "manual slot " + ContinueManualSlot + ": " + manual.Detail);

            SaveLoadResult newest = NewestValid(autosave, manual);
            if (newest != null)
            {
                bool fromBackup =
                    newest.Status == SaveLoadStatus.LoadedFromBackup;
                return new GameSaveSession(store,
                    fromBackup ? SaveSessionState.LoadedFromBackup
                               : SaveSessionState.Loaded,
                    newest.Detail, newest.Data.Clone());
            }

            if (autosave.Status == SaveLoadStatus.NoValidSave
                || manual.Status == SaveLoadStatus.NoValidSave)
            {
                string detail = autosave.Status == SaveLoadStatus.NoValidSave
                    ? "autosave: " + autosave.Detail
                    : "manual slot " + ContinueManualSlot + ": " + manual.Detail;
                return Blocked(store, SaveSessionState.BlockedCorrupt, detail);
            }

            return new GameSaveSession(store, SaveSessionState.Fresh,
                "no save on disk; new game", SaveData.NewGame());
        }

        /// <summary>Session that never reads or writes disk (editor
        /// edit-mode screenshot runs must stay deterministic and must
        /// not pollute the player's saves).</summary>
        public static GameSaveSession Disabled(string reason)
        {
            return new GameSaveSession(null, SaveSessionState.BlockedCorrupt,
                reason, SaveData.NewGame());
        }

        private static GameSaveSession Blocked(SaveStore store,
            SaveSessionState state, string detail)
        {
            return new GameSaveSession(store, state, detail, SaveData.NewGame());
        }

        private static SaveLoadResult SafeLoad(Func<SaveLoadResult> load)
        {
            try { return load(); }
            catch (Exception e)
            {
                // An unreadable store (permissions, IO) must not crash
                // boot; treat as corrupt so writes stay blocked rather
                // than overwriting whatever is actually there.
                return new SaveLoadResult
                {
                    Status = SaveLoadStatus.NoValidSave,
                    Detail = "read failed: " + e.Message,
                };
            }
        }

        private static SaveLoadResult NewestValid(SaveLoadResult a, SaveLoadResult b)
        {
            bool aValid = a.Data != null;
            bool bValid = b.Data != null;
            if (aValid && bValid)
                return a.Data.SavedUtcTicks >= b.Data.SavedUtcTicks ? a : b;
            if (aValid) return a;
            if (bValid) return b;
            return null;
        }

        // ---- capture: live state -> working data (union, never reset) ----

        /// <summary>
        /// Fold one safe boundary into the working data. Position must
        /// be a safe respawn point (sanctuary/shrine/post-boss), never a
        /// mid-combat spot: restore teleports Elyra exactly here.
        /// </summary>
        public void CaptureSafeBoundary(string regionId, Vec2 safePosition,
            SanctuaryService sanctuary, CombatLoop loop,
            IEnumerable<string> liveStoryFlags, bool bossCleared,
            long sessionPlaytimeSeconds)
        {
            if (!string.IsNullOrEmpty(regionId)) Data.CurrentRegionId = regionId;
            Data.PositionX = safePosition.X;
            Data.PositionY = safePosition.Y;
            if (sanctuary != null) sanctuary.ApplyToSave(Data);
            if (loop != null)
            {
                // Greybox owns level only upward: never downgrade a
                // loaded level to the slice default.
                if (loop.Level > Data.PlayerLevel) Data.PlayerLevel = loop.Level;
                UnionInto(Data.UnlockedSkillIds, UnlockedSkillSaveIds(loop));
            }
            UnionInto(Data.StoryFlags, liveStoryFlags);
            if (bossCleared) UnionInto(Data.ClearedEncounterIds,
                new[] { Gate1ABossClearedId });
            if (sessionPlaytimeSeconds > _playtimeCapturedSeconds)
            {
                Data.PlaytimeSeconds +=
                    sessionPlaytimeSeconds - _playtimeCapturedSeconds;
                _playtimeCapturedSeconds = sessionPlaytimeSeconds;
            }
        }

        private static void UnionInto(List<string> target, IEnumerable<string> ids)
        {
            if (target == null || ids == null) return;
            foreach (string id in ids)
            {
                if (string.IsNullOrEmpty(id)) continue;
                if (!target.Contains(id)) target.Add(id);
            }
            target.Sort(StringComparer.Ordinal); // deterministic files/diffs
        }

        // ---- skill id mapping: stable save ids, never enum ordinals ----

        public static string SkillSaveId(SkillId skill)
        {
            switch (skill)
            {
                case SkillId.Dawnbrand: return "dawnbrand_arc";
                case SkillId.CinderHalo: return "cinder_halo";
                case SkillId.UmbralLance: return "umbral_lance";
                case SkillId.EclipseRequiem: return "eclipse_requiem";
                default: return null; // basic chain is always available, never saved
            }
        }

        public static bool TryParseSkillSaveId(string id, out SkillId skill)
        {
            switch (id)
            {
                case "dawnbrand_arc": skill = SkillId.Dawnbrand; return true;
                // Legacy alias from the kept v0 save fixture; accepting
                // it keeps a migrated unlock instead of dropping it.
                case "dawnbrand": skill = SkillId.Dawnbrand; return true;
                case "cinder_halo": skill = SkillId.CinderHalo; return true;
                case "umbral_lance": skill = SkillId.UmbralLance; return true;
                case "eclipse_requiem": skill = SkillId.EclipseRequiem; return true;
                default: skill = SkillId.BasicChain; return false;
            }
        }

        private static List<string> UnlockedSkillSaveIds(CombatLoop loop)
        {
            var ids = new List<string>();
            SkillId[] skills =
            {
                SkillId.Dawnbrand, SkillId.CinderHalo,
                SkillId.UmbralLance, SkillId.EclipseRequiem,
            };
            for (int i = 0; i < skills.Length; i++)
                if (loop.IsUnlocked(skills[i])) ids.Add(SkillSaveId(skills[i]));
            return ids;
        }

        /// <summary>Apply saved unlocks to a fresh loop. Unknown ids are
        /// kept in Data (future content) and simply not applied here.</summary>
        public void ApplyUnlocks(CombatLoop loop)
        {
            if (loop == null) return;
            for (int i = 0; i < Data.UnlockedSkillIds.Count; i++)
            {
                SkillId skill;
                if (TryParseSkillSaveId(Data.UnlockedSkillIds[i], out skill))
                    loop.Unlock(skill);
            }
        }

        public bool HasStoryFlag(string flag)
        {
            return flag != null && Data.StoryFlags.Contains(flag);
        }

        public bool IsBossCleared
        {
            get { return Data.ClearedEncounterIds.Contains(Gate1ABossClearedId); }
        }

        // ---- writes: safe boundaries only, caller guarantees the moment ----

        /// <summary>
        /// Autosave the working data. <paramref name="force"/> bypasses
        /// the 30 s throttle for boundaries the player must not lose
        /// (sanctuary rest, death respawn, resonance, boss clear);
        /// unforced calls respect SaveStore's throttle. Never throws:
        /// a failed write leaves the previous save intact and the game
        /// running, and the next boundary retries with newer data.
        /// </summary>
        public SaveWriteResult Autosave(bool force, out string detail)
        {
            if (WritesBlocked || _store == null)
            {
                detail = Detail;
                return SaveWriteResult.Blocked;
            }
            try
            {
                bool written = _store.SaveAutosave(Data.Clone(),
                    force ? TimeSpan.Zero : (TimeSpan?)null);
                detail = written ? "autosave written" : "autosave throttled";
                return written ? SaveWriteResult.Written
                               : SaveWriteResult.Throttled;
            }
            catch (Exception e)
            {
                detail = "autosave failed (previous save intact): " + e.Message;
                return SaveWriteResult.Failed;
            }
        }

        /// <summary>Manual-slot write for a future menu; same failure
        /// contract as Autosave. Not called by the greybox bootstrap.</summary>
        public SaveWriteResult SaveManual(int slot, out string detail)
        {
            if (WritesBlocked || _store == null)
            {
                detail = Detail;
                return SaveWriteResult.Blocked;
            }
            try
            {
                _store.SaveManual(slot, Data.Clone());
                detail = "manual save written to slot " + slot;
                return SaveWriteResult.Written;
            }
            catch (Exception e)
            {
                detail = "manual save failed (previous save intact): " + e.Message;
                return SaveWriteResult.Failed;
            }
        }
    }
}
