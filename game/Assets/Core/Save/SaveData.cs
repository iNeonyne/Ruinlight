// Plain-data save payload (ticket B: sanctuary + save).
// Rules (eclipsia_game_dev ui-systems-specs, Save integrity):
//  - plain data only: stable string IDs, numbers, flags; never live
//    objects, scene references or node paths (renames break them).
//  - validated after parse/migration, BEFORE touching live state; a
//    corrupt or tampered file must not half-apply a world.
//  - no UnityEngine here (Eclipsia.Core is noEngineReferences) so the
//    whole save path is headless-testable.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Save
{
    /// <summary>
    /// One save slot's payload. Field set is the Phase 1A slice; adding a
    /// field is backward compatible (missing = default on load), removing
    /// or remeaning one requires a schema-version bump + migration step
    /// in <see cref="SaveSerializer"/>.
    /// </summary>
    public sealed class SaveData
    {
        /// <summary>Current on-disk schema. Integer from the first build.</summary>
        public const int CurrentSchemaVersion = 1;

        // Sane-range bounds. Bounds validation is the real tamper defence:
        // even a perfectly checksummed impossible save is refused here.
        public const int MinChapter = 1;
        public const int MaxChapter = 20;          // outline is 12; headroom, not canon
        public const int MinPlayerLevel = 1;
        public const int MaxPlayerLevel = 50;      // matches ElyraStats.LevelCap
        public const long MaxExperience = 100000000L;
        public const long MaxCrystalShards = 100000000L;
        public const int MaxIdListLength = 4096;
        public const int MaxIdLength = 96;
        public const double MaxCoordinate = 100000.0;
        public const long MaxPlaytimeSeconds = 315576000L; // 10 years
        public const int MaxDeaths = 1000000;

        public int SchemaVersion = CurrentSchemaVersion;

        // Progress.
        public int Chapter = 1;
        public int PlayerLevel = 1;
        public long Experience;
        public long CrystalShards;                 // crystal progression currency; no gear (canon)
        /// <summary>Chapter 1 objective-chain step (Chapter1Slice.CurrentStepId);
        /// "" = no step persisted yet (fresh/legacy save, chain starts over).
        /// Additive field: older saves load with "", older builds ignore it.</summary>
        public string CurrentStepId = "";

        // Difficulty (integrator wiring of Ticket B presets). Preset label
        // is derived from the sliders on load; both are stored so a Custom
        // mix round-trips exactly and the settings UI can show its label
        // without re-deriving. "" / 1.0 defaults = Standard (authored).
        public string DifficultyPresetId = "";     // story|standard|hard|custom|""
        public double DifficultyDamageTaken = 1.0;
        public double DifficultyDamageDealt = 1.0;
        public double DifficultyEnemyHp = 1.0;
        public double DifficultyWindup = 1.0;
        public double DifficultyEnemyRecovery = 1.0;
        public double DifficultySoftAim = 1.0;
        public int DifficultyAttackTokenDelta;

        // Sanctuary / respawn state (owned by Gameplay.Sanctuary, stored here).
        public string LastSanctuaryId = "";         // "" = none rested at yet
        public List<string> DiscoveredSanctuaryIds = new List<string>();
        public int Deaths;

        // Where Elyra was at the last safe boundary (sanctuary arrival /
        // region transition). Never a mid-combat position: autosave only
        // happens at safe boundaries, so this is always a safe respawn.
        public string CurrentRegionId = "";
        public double PositionX;
        public double PositionY;

        // Stable-ID world/story delta. Collected/cleansed/discovered never
        // respawn on cell reload (open-world delta persistence rule).
        public List<string> StoryFlags = new List<string>();
        public List<string> CollectedIds = new List<string>();
        public List<string> ClearedEncounterIds = new List<string>();
        public List<string> UnlockedSkillIds = new List<string>();

        public long PlaytimeSeconds;
        public long SavedUtcTicks;                 // set by SaveStore at write time

        public static SaveData NewGame()
        {
            return new SaveData();
        }

        public SaveData Clone()
        {
            return new SaveData
            {
                SchemaVersion = SchemaVersion,
                Chapter = Chapter,
                PlayerLevel = PlayerLevel,
                Experience = Experience,
                CrystalShards = CrystalShards,
                CurrentStepId = CurrentStepId ?? "",
                DifficultyPresetId = DifficultyPresetId ?? "",
                DifficultyDamageTaken = DifficultyDamageTaken,
                DifficultyDamageDealt = DifficultyDamageDealt,
                DifficultyEnemyHp = DifficultyEnemyHp,
                DifficultyWindup = DifficultyWindup,
                DifficultyEnemyRecovery = DifficultyEnemyRecovery,
                DifficultySoftAim = DifficultySoftAim,
                DifficultyAttackTokenDelta = DifficultyAttackTokenDelta,
                LastSanctuaryId = LastSanctuaryId ?? "",
                DiscoveredSanctuaryIds = Copy(DiscoveredSanctuaryIds),
                Deaths = Deaths,
                CurrentRegionId = CurrentRegionId ?? "",
                PositionX = PositionX,
                PositionY = PositionY,
                StoryFlags = Copy(StoryFlags),
                CollectedIds = Copy(CollectedIds),
                ClearedEncounterIds = Copy(ClearedEncounterIds),
                UnlockedSkillIds = Copy(UnlockedSkillIds),
                PlaytimeSeconds = PlaytimeSeconds,
                SavedUtcTicks = SavedUtcTicks,
            };
        }

        private static List<string> Copy(List<string> source)
        {
            return source == null ? new List<string>() : new List<string>(source);
        }

        /// <summary>
        /// Stable IDs are lowercase snake_case so renames are visible in
        /// diffs and IDs survive localisation. "" is allowed only where
        /// the field documents it (LastSanctuaryId / CurrentRegionId).
        /// </summary>
        public static bool IsValidId(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length > MaxIdLength) return false;
            for (int i = 0; i < id.Length; i++)
            {
                char c = id[i];
                bool ok = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '_' || c == '.' || c == '-';
                if (!ok) return false;
            }
            return id[0] >= 'a' && id[0] <= 'z';
        }

        /// <summary>Appends one message per violated bound; empty = safe to apply.</summary>
        public void Validate(List<string> errors)
        {
            if (errors == null) throw new ArgumentNullException("errors");
            if (SchemaVersion < 0 || SchemaVersion > CurrentSchemaVersion)
                errors.Add("schemaVersion out of range: " + SchemaVersion);
            if (Chapter < MinChapter || Chapter > MaxChapter)
                errors.Add("chapter out of range: " + Chapter);
            if (PlayerLevel < MinPlayerLevel || PlayerLevel > MaxPlayerLevel)
                errors.Add("playerLevel out of range: " + PlayerLevel);
            if (Experience < 0 || Experience > MaxExperience)
                errors.Add("experience out of range: " + Experience);
            if (CrystalShards < 0 || CrystalShards > MaxCrystalShards)
                errors.Add("crystalShards out of range: " + CrystalShards);
            if (Deaths < 0 || Deaths > MaxDeaths)
                errors.Add("deaths out of range: " + Deaths);
            if (PlaytimeSeconds < 0 || PlaytimeSeconds > MaxPlaytimeSeconds)
                errors.Add("playtimeSeconds out of range: " + PlaytimeSeconds);
            if (double.IsNaN(PositionX) || double.IsInfinity(PositionX) || Math.Abs(PositionX) > MaxCoordinate)
                errors.Add("positionX out of range: " + PositionX);
            if (double.IsNaN(PositionY) || double.IsInfinity(PositionY) || Math.Abs(PositionY) > MaxCoordinate)
                errors.Add("positionY out of range: " + PositionY);
            if (!string.IsNullOrEmpty(LastSanctuaryId) && !IsValidId(LastSanctuaryId))
                errors.Add("lastSanctuaryId is not a stable id: " + LastSanctuaryId);
            if (!string.IsNullOrEmpty(CurrentRegionId) && !IsValidId(CurrentRegionId))
                errors.Add("currentRegionId is not a stable id: " + CurrentRegionId);
            if (!string.IsNullOrEmpty(CurrentStepId) && !IsValidId(CurrentStepId))
                errors.Add("currentStepId is not a stable id: " + CurrentStepId);
            if (!string.IsNullOrEmpty(DifficultyPresetId)
                && DifficultyPresetId != "story" && DifficultyPresetId != "standard"
                && DifficultyPresetId != "hard" && DifficultyPresetId != "custom")
                errors.Add("difficultyPresetId unknown: " + DifficultyPresetId);
            // Slider bounds mirror DifficultyRules legal ranges (kept as
            // literals here so Core.Save stays decoupled; the fairness
            // clamps re-apply on load regardless, this refuses tampering).
            ValidateSlider(errors, "difficultyDamageTaken", DifficultyDamageTaken, 0.40, 1.50);
            ValidateSlider(errors, "difficultyDamageDealt", DifficultyDamageDealt, 0.70, 1.40);
            ValidateSlider(errors, "difficultyEnemyHp", DifficultyEnemyHp, 0.70, 1.40);
            ValidateSlider(errors, "difficultyWindup", DifficultyWindup, 0.85, 1.60);
            ValidateSlider(errors, "difficultyEnemyRecovery", DifficultyEnemyRecovery, 0.80, 1.40);
            ValidateSlider(errors, "difficultySoftAim", DifficultySoftAim, 0.75, 1.40);
            if (DifficultyAttackTokenDelta < 0 || DifficultyAttackTokenDelta > 1)
                errors.Add("difficultyAttackTokenDelta out of range: "
                    + DifficultyAttackTokenDelta);
            ValidateIds(errors, "discoveredSanctuaryIds", DiscoveredSanctuaryIds);
            ValidateIds(errors, "storyFlags", StoryFlags);
            ValidateIds(errors, "collectedIds", CollectedIds);
            ValidateIds(errors, "clearedEncounterIds", ClearedEncounterIds);
            ValidateIds(errors, "unlockedSkillIds", UnlockedSkillIds);
        }

        private static void ValidateSlider(List<string> errors, string field,
            double value, double min, double max)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)
                || value < min - 1e-9 || value > max + 1e-9)
                errors.Add(field + " out of range: " + value);
        }

        private static void ValidateIds(List<string> errors, string field, List<string> ids)
        {
            if (ids == null) { errors.Add(field + " is null"); return; }
            if (ids.Count > MaxIdListLength)
                errors.Add(field + " too long: " + ids.Count);
            var seen = new HashSet<string>();
            for (int i = 0; i < ids.Count; i++)
            {
                if (!IsValidId(ids[i]))
                    errors.Add(field + "[" + i + "] is not a stable id: " + ids[i]);
                else if (!seen.Add(ids[i]))
                    errors.Add(field + " has duplicate id: " + ids[i]);
            }
        }

        public bool IsValid()
        {
            var errors = new List<string>();
            Validate(errors);
            return errors.Count == 0;
        }
    }
}
