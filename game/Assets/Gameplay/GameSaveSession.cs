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
using Eclipsia.Core.Difficulty;
using Eclipsia.Core.Save;
using Eclipsia.Data;
using Eclipsia.Gameplay.Combat;
using Eclipsia.Gameplay.Content;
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
                SaveData data = newest.Data.Clone();
                ReconcileRemnantFlag(data);
                return new GameSaveSession(store,
                    fromBackup ? SaveSessionState.LoadedFromBackup
                               : SaveSessionState.Loaded,
                    newest.Detail, data);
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
            // remnant_broken is granted on boss DEFEAT only, never on
            // clearing-zone entry (the West graph's GrantsFlag is a
            // reachability annotation, not a runtime grant). Filter it
            // out of live flags until the clear is a fact, so entering
            // the arena, dying there, or a legacy entry-granted flag
            // can never open the Aldenmere checkpoint gate early. A
            // previously cleared remnant stays cleared even if a later
            // capture passes bossCleared=false.
            bool remnantBroken = bossCleared || IsBossCleared;
            if (liveStoryFlags != null)
            {
                var filtered = new List<string>();
                foreach (string flag in liveStoryFlags)
                    if (flag != WestMapLevel.RemnantBrokenFlag)
                        filtered.Add(flag);
                UnionInto(Data.StoryFlags, filtered);
            }
            if (remnantBroken)
            {
                UnionInto(Data.ClearedEncounterIds,
                    new[] { Gate1ABossClearedId });
                UnionInto(Data.StoryFlags,
                    new[] { WestMapLevel.RemnantBrokenFlag });
            }
            else
            {
                Data.StoryFlags.Remove(WestMapLevel.RemnantBrokenFlag);
            }
            if (sessionPlaytimeSeconds > _playtimeCapturedSeconds)
            {
                Data.PlaytimeSeconds +=
                    sessionPlaytimeSeconds - _playtimeCapturedSeconds;
                _playtimeCapturedSeconds = sessionPlaytimeSeconds;
            }
        }

        /// <summary>
        /// Fold the Chapter 1 chain step + difficulty selection into the
        /// working data (integrator wiring of Ticket B). Called by the
        /// bootstrap at the same safe boundaries as CaptureSafeBoundary,
        /// before Autosave. The step only ever moves forward: a capture
        /// behind the stored step (stale chain after a restore race)
        /// never regresses persisted progress. Difficulty stores the
        /// ACTIVE sliders + derived label; a pending change is not
        /// persisted until it applies at an encounter boundary.
        /// </summary>
        public void CaptureProgress(Chapter1Slice chapter1,
            DifficultySelection difficulty)
        {
            if (chapter1 != null)
            {
                Chapter1Step stored = Chapter1Content.StepById(Data.CurrentStepId);
                int storedIndex = stored == null
                    ? -1 : Array.IndexOf(Chapter1Content.Steps, stored);
                if (chapter1.CurrentStepIndex >= storedIndex)
                    Data.CurrentStepId = chapter1.CurrentStepId;
                if (chapter1.CurrentStepIndex > 0 && Data.Chapter < 1)
                    Data.Chapter = 1;
            }
            if (difficulty != null)
            {
                DifficultySliders s = difficulty.Active;
                Data.DifficultyPresetId = DifficultyPresetSaveId(
                    difficulty.ActiveLabel);
                Data.DifficultyDamageTaken = s.DamageTaken;
                Data.DifficultyDamageDealt = s.DamageDealt;
                Data.DifficultyEnemyHp = s.EnemyHp;
                Data.DifficultyWindup = s.Windup;
                Data.DifficultyEnemyRecovery = s.EnemyRecovery;
                Data.DifficultySoftAim = s.SoftAim;
                Data.DifficultyAttackTokenDelta = s.AttackTokenDelta;
            }
        }

        /// <summary>
        /// Restore the chain from the persisted step, reconciled against
        /// harder facts in the same save: a cleared remnant means the
        /// slice is complete and a Dawnbrand unlock means resonance
        /// already happened, even if the stored step lags (legacy save
        /// written before step persistence, or a boundary race). The
        /// chain never restores behind those facts. Returns the step id
        /// the chain now sits on.
        /// </summary>
        public string RestoreChapter1(Chapter1Slice chapter1)
        {
            if (chapter1 == null) return "";
            if (HasLoadedSave && !string.IsNullOrEmpty(Data.CurrentStepId))
                chapter1.TryRestoreStepId(Data.CurrentStepId);
            if (IsBossCleared)
                chapter1.TryRestoreStepId("ch1_slice_complete");
            else if (chapter1.CurrentStepIndex <= DawnbrandStepIndex()
                     && HasDawnbrandUnlock())
                chapter1.TryRestoreStepId("ch1_causeway");
            return chapter1.CurrentStepId;
        }

        private static int DawnbrandStepIndex()
        {
            for (int i = 0; i < Chapter1Content.Steps.Length; i++)
                if (Chapter1Content.Steps[i].UnlocksSkill == SkillId.Dawnbrand)
                    return i;
            return int.MaxValue;
        }

        private bool HasDawnbrandUnlock()
        {
            for (int i = 0; i < Data.UnlockedSkillIds.Count; i++)
            {
                SkillId skill;
                if (TryParseSkillSaveId(Data.UnlockedSkillIds[i], out skill)
                    && skill == SkillId.Dawnbrand)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// Difficulty selection restored from the save: stored sliders
        /// (clamped by DifficultySelection), label derived from them.
        /// Fresh/legacy/blocked sessions get the Standard default; a
        /// stored preset id with default sliders (hand-edited) still
        /// honours the named preset bundle.
        /// </summary>
        public DifficultySelection RestoreDifficulty()
        {
            if (!HasLoadedSave) return new DifficultySelection();
            var sliders = new DifficultySliders
            {
                DamageTaken = Data.DifficultyDamageTaken,
                DamageDealt = Data.DifficultyDamageDealt,
                EnemyHp = Data.DifficultyEnemyHp,
                Windup = Data.DifficultyWindup,
                EnemyRecovery = Data.DifficultyEnemyRecovery,
                SoftAim = Data.DifficultySoftAim,
                AttackTokenDelta = Data.DifficultyAttackTokenDelta,
            };
            DifficultyPreset named;
            if (TryParseDifficultyPresetId(Data.DifficultyPresetId, out named)
                && named != DifficultyPreset.Custom
                && sliders.NearlyEquals(
                    DifficultyPresets.For(DifficultyPreset.Standard))
                && named != DifficultyPreset.Standard)
                sliders = DifficultyPresets.For(named);
            return new DifficultySelection(sliders);
        }

        public static string DifficultyPresetSaveId(DifficultyPreset preset)
        {
            switch (preset)
            {
                case DifficultyPreset.Story: return "story";
                case DifficultyPreset.Hard: return "hard";
                case DifficultyPreset.Custom: return "custom";
                default: return "standard";
            }
        }

        public static bool TryParseDifficultyPresetId(string id,
            out DifficultyPreset preset)
        {
            switch (id)
            {
                case "story": preset = DifficultyPreset.Story; return true;
                case "standard": preset = DifficultyPreset.Standard; return true;
                case "hard": preset = DifficultyPreset.Hard; return true;
                case "custom": preset = DifficultyPreset.Custom; return true;
                default: preset = DifficultyPreset.Standard; return false;
            }
        }

        /// <summary>
        /// remnant_broken &lt;=&gt; remnant cleared, in both directions:
        /// a cleared remnant always carries the flag (legacy saves
        /// written before the flag existed), and the flag without a
        /// clear is stripped (legacy entry-grant bug / hand-edited
        /// save) so the checkpoint gate never opens pre-boss.
        /// </summary>
        private static void ReconcileRemnantFlag(SaveData data)
        {
            if (data == null) return;
            if (data.ClearedEncounterIds.Contains(Gate1ABossClearedId))
            {
                if (!data.StoryFlags.Contains(WestMapLevel.RemnantBrokenFlag))
                {
                    data.StoryFlags.Add(WestMapLevel.RemnantBrokenFlag);
                    data.StoryFlags.Sort(StringComparer.Ordinal);
                }
            }
            else
            {
                data.StoryFlags.Remove(WestMapLevel.RemnantBrokenFlag);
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
            // CF-2 crystal forms: stable form/skill ids ride the same
            // list (dots are legal stable-id characters). Legacy ids
            // above stay for old saves/readers; union never drops ids.
            for (int f = 0; f < CrystalFormCatalog.FormCount; f++)
            {
                var form = (FormId)f;
                if (form != FormId.DualBlades
                    && loop.Verb.Forms.IsUnlocked(form))
                    ids.Add(CrystalFormCatalog.StableId(form));
                for (int slot = 1; slot <= CrystalFormCatalog.SkillsPerForm; slot++)
                {
                    FormSkillId skill = CrystalFormCatalog.GetSkill(form, slot).Id;
                    if (loop.Verb.Unlocks.IsSkillUnlocked(skill)
                        && !ids.Contains(CrystalFormCatalog.StableId(skill)))
                        ids.Add(CrystalFormCatalog.StableId(skill));
                }
            }
            if (loop.Verb.Unlocks.UltimatesUnlocked)
                ids.Add("ult.eclipse_requiem");
            return ids;
        }

        /// <summary>Apply saved unlocks to a fresh loop. Unknown ids are
        /// kept in Data (future content) and simply not applied here.
        /// Form ids unlock form + Skill 1; skill ids unlock that skill;
        /// legacy ids keep their pre-CF-2 meaning.</summary>
        public void ApplyUnlocks(CombatLoop loop)
        {
            if (loop == null) return;
            for (int i = 0; i < Data.UnlockedSkillIds.Count; i++)
            {
                string id = Data.UnlockedSkillIds[i];
                SkillId skill;
                FormId form;
                FormSkillId formSkill;
                if (id == "ult.eclipse_requiem")
                    loop.UnlockUltimates();
                else if (CrystalFormCatalog.TryParseFormId(id, out form))
                    loop.UnlockForm(form);
                else if (CrystalFormCatalog.TryParseFormSkillId(id, out formSkill))
                    loop.UnlockFormSkill(formSkill);
                else if (TryParseSkillSaveId(id, out skill))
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
