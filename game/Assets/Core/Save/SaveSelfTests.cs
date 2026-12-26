// Framework-free self-tests for the save core. Call RunAll() from an
// EditMode test, a debug menu, or any headless harness; empty = pass.
// Covers the spec test list: round-trip, truncated primary proving
// backup fallback, newer-version refusal, kept fixture per shipped
// schema version through the migration chain, checksum tamper,
// bounds validation, autosave/manual separation, crash mid-write.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Save
{
    public static class SaveSelfTests
    {
        // Kept fixture: schema v0 as written by the pre-release build.
        // Never edit; add a new fixture per future schema version.
        private const string FixtureV0Payload =
            "{\"chapter\":2,\"playerLevel\":5,\"experience\":1200,\"crystalShards\":40," +
            "\"lastSanctuaryId\":\"sanctuary\",\"currentRegionId\":\"western_battlefield\"," +
            "\"positionX\":16,\"positionY\":13,\"storyFlags\":[\"met_nia\"]," +
            "\"collectedIds\":[],\"unlockedSkillIds\":[\"dawnbrand\"]," +
            "\"playtimeSeconds\":3600,\"savedUtcTicks\":638000000000000000}";

        public static List<string> RunAll()
        {
            var failures = new List<string>();

            RoundTrip(failures);
            TruncatedPrimaryFallsBackToBackup(failures);
            NewerVersionRefusedUntouched(failures);
            V0FixtureMigrates(failures);
            TamperedPayloadDetected(failures);
            ImpossibleValuesRefused(failures);
            AutosaveNeverClobbersManual(failures);
            AutosaveThrottled(failures);
            CrashMidWriteKeepsOldSave(failures);
            UnknownFieldsIgnored(failures);
            NoSaveAndAllCorrupt(failures);
            InvalidDataNotWritten(failures);

            return failures;
        }

        private static SaveData Sample()
        {
            return new SaveData
            {
                Chapter = 2,
                PlayerLevel = 7,
                Experience = 5432,
                CrystalShards = 123,
                LastSanctuaryId = "sanctuary",
                DiscoveredSanctuaryIds = new List<string> { "sanctuary", "millow_shrine" },
                Deaths = 3,
                CurrentRegionId = "western_battlefield",
                PositionX = 16.25,
                PositionY = -3.5,
                StoryFlags = new List<string> { "met_nia", "dawnbrand_resonance" },
                CollectedIds = new List<string> { "cache_west_01" },
                ClearedEncounterIds = new List<string> { "pack_approach_01" },
                UnlockedSkillIds = new List<string> { "dawnbrand" },
                PlaytimeSeconds = 7200,
            };
        }

        private static void RoundTrip(List<string> f)
        {
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 638000000000000000L);
            store.SaveManual(0, Sample());
            SaveLoadResult loaded = store.LoadManual(0);
            Check(f, "roundtrip status", loaded.Status == SaveLoadStatus.Loaded);
            if (loaded.Data == null) { f.Add("roundtrip data null"); return; }
            Check(f, "roundtrip chapter", loaded.Data.Chapter == 2);
            Check(f, "roundtrip level", loaded.Data.PlayerLevel == 7);
            Check(f, "roundtrip shards", loaded.Data.CrystalShards == 123);
            Check(f, "roundtrip sanctuary", loaded.Data.LastSanctuaryId == "sanctuary");
            Check(f, "roundtrip discovered", loaded.Data.DiscoveredSanctuaryIds.Count == 2);
            Check(f, "roundtrip deaths", loaded.Data.Deaths == 3);
            Check(f, "roundtrip position", Math.Abs(loaded.Data.PositionX - 16.25) < 1e-9 &&
                                           Math.Abs(loaded.Data.PositionY + 3.5) < 1e-9);
            Check(f, "roundtrip flags", loaded.Data.StoryFlags.Count == 2);
            Check(f, "roundtrip ticks exact", loaded.Data.SavedUtcTicks == 638000000000000000L);
            Check(f, "roundtrip schema", loaded.Data.SchemaVersion == SaveData.CurrentSchemaVersion);
        }

        private static void TruncatedPrimaryFallsBackToBackup(List<string> f)
        {
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 1000L);
            SaveData first = Sample(); first.CrystalShards = 10;
            store.SaveManual(0, first);
            SaveData second = Sample(); second.CrystalShards = 99;
            store.SaveManual(0, second); // backup now holds shards=10

            string primary = store.ManualPath(0);
            fs.Files[primary] = fs.Files[primary].Substring(0, 40); // torn write
            SaveLoadResult loaded = store.LoadManual(0);
            Check(f, "truncated falls back", loaded.Status == SaveLoadStatus.LoadedFromBackup);
            Check(f, "backup is previous save", loaded.Data != null && loaded.Data.CrystalShards == 10);
            Check(f, "corrupt primary quarantined not deleted", fs.AnyKeyContains(".corrupt-"));
        }

        private static void NewerVersionRefusedUntouched(List<string> f)
        {
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 1000L);
            string payload = "{\"chapter\":3}";
            string text = "{\"schemaVersion\":" + (SaveData.CurrentSchemaVersion + 1) +
                          ",\"checksum\":\"" + SaveSerializer.ChecksumHex(payload) +
                          "\",\"payload\":" + payload + "}";
            fs.Files[store.ManualPath(0)] = text;
            SaveLoadResult loaded = store.LoadManual(0);
            Check(f, "newer refused", loaded.Status == SaveLoadStatus.RefusedNewerVersion);
            Check(f, "newer file untouched", fs.Files.ContainsKey(store.ManualPath(0)) &&
                                              fs.Files[store.ManualPath(0)] == text);
            Check(f, "newer not quarantined", !fs.AnyKeyContains(".corrupt-"));
        }

        private static void V0FixtureMigrates(List<string> f)
        {
            string text = "{\"schemaVersion\":0,\"checksum\":\"" +
                          SaveSerializer.ChecksumHex(FixtureV0Payload) +
                          "\",\"payload\":" + FixtureV0Payload + "}";
            SaveParseResult parsed = SaveSerializer.Deserialize(text);
            Check(f, "v0 fixture parses", parsed.Status == SaveParseStatus.Ok);
            Check(f, "v0 fixture migrated flag", parsed.WasMigrated);
            if (parsed.Data == null) return;
            Check(f, "v0 migrated to current", parsed.Data.SchemaVersion == SaveData.CurrentSchemaVersion);
            Check(f, "v0 fields kept", parsed.Data.Chapter == 2 && parsed.Data.PlayerLevel == 5 &&
                                       parsed.Data.LastSanctuaryId == "sanctuary");
            Check(f, "v0 new fields default", parsed.Data.Deaths == 0 &&
                                              parsed.Data.DiscoveredSanctuaryIds.Count == 0 &&
                                              parsed.Data.ClearedEncounterIds.Count == 0);
        }

        private static void TamperedPayloadDetected(List<string> f)
        {
            string text = SaveSerializer.Serialize(Sample());
            string tampered = text.Replace("\"crystalShards\":123", "\"crystalShards\":99999");
            Check(f, "tamper actually changed text", tampered != text);
            SaveParseResult parsed = SaveSerializer.Deserialize(tampered);
            Check(f, "tamper detected as corrupt", parsed.Status == SaveParseStatus.Corrupt);
        }

        private static void ImpossibleValuesRefused(List<string> f)
        {
            // Even with a valid checksum, out-of-bounds values are refused.
            SaveData bad = Sample(); bad.PlayerLevel = 9999;
            Check(f, "level 9999 refused", SaveSerializer.Deserialize(SaveSerializer.Serialize(bad)).Status == SaveParseStatus.Corrupt);
            bad = Sample(); bad.Chapter = 0;
            Check(f, "chapter 0 refused", SaveSerializer.Deserialize(SaveSerializer.Serialize(bad)).Status == SaveParseStatus.Corrupt);
            bad = Sample(); bad.LastSanctuaryId = "Scene/Path With Spaces";
            Check(f, "non-stable id refused", SaveSerializer.Deserialize(SaveSerializer.Serialize(bad)).Status == SaveParseStatus.Corrupt);
            bad = Sample(); bad.StoryFlags = new List<string> { "met_nia", "met_nia" };
            Check(f, "duplicate flag refused", SaveSerializer.Deserialize(SaveSerializer.Serialize(bad)).Status == SaveParseStatus.Corrupt);
            bad = Sample(); bad.PositionX = double.NaN;
            Check(f, "NaN position refused", !bad.IsValid());
        }

        private static void AutosaveNeverClobbersManual(List<string> f)
        {
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 5000L);
            SaveData manual = Sample(); manual.CrystalShards = 1;
            store.SaveManual(0, manual);
            SaveData auto = Sample(); auto.CrystalShards = 2;
            Check(f, "autosave written", store.SaveAutosave(auto, TimeSpan.Zero));
            Check(f, "manual intact after autosave",
                store.LoadManual(0).Data.CrystalShards == 1);
            Check(f, "autosave separate", store.LoadAutosave().Data.CrystalShards == 2);
        }

        private static void AutosaveThrottled(List<string> f)
        {
            var fs = new MemoryFileSystem();
            long now = 100000000L;
            var store = new SaveStore("saves", fs, () => now);
            Check(f, "first autosave goes through", store.SaveAutosave(Sample()));
            Check(f, "immediate second autosave throttled", !store.SaveAutosave(Sample()));
            now += TimeSpan.FromSeconds(31).Ticks;
            Check(f, "autosave after interval goes through", store.SaveAutosave(Sample()));
        }

        private static void CrashMidWriteKeepsOldSave(List<string> f)
        {
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 7000L);
            SaveData first = Sample(); first.CrystalShards = 10;
            store.SaveManual(0, first);

            fs.FailNextReplace = true; // crash at the rename step
            SaveData second = Sample(); second.CrystalShards = 99;
            bool threw = false;
            try { store.SaveManual(0, second); } catch { threw = true; }
            Check(f, "crash surfaces as exception", threw);
            SaveLoadResult loaded = store.LoadManual(0);
            Check(f, "old save survives crash mid-write",
                loaded.Data != null && loaded.Data.CrystalShards == 10);
        }

        private static void UnknownFieldsIgnored(List<string> f)
        {
            string payload = "{\"chapter\":2,\"futureField\":{\"nested\":[1,2,3]}," +
                             "\"playerLevel\":4,\"anotherFuture\":\"x\"}";
            string text = "{\"schemaVersion\":" + SaveData.CurrentSchemaVersion +
                          ",\"checksum\":\"" + SaveSerializer.ChecksumHex(payload) +
                          "\",\"payload\":" + payload + "}";
            SaveParseResult parsed = SaveSerializer.Deserialize(text);
            Check(f, "unknown fields ignored", parsed.Status == SaveParseStatus.Ok &&
                                               parsed.Data.Chapter == 2 && parsed.Data.PlayerLevel == 4);
        }

        private static void NoSaveAndAllCorrupt(List<string> f)
        {
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 9000L);
            Check(f, "empty store is NoSave", store.LoadManual(1).Status == SaveLoadStatus.NoSave);
            fs.Files[store.ManualPath(1)] = "not json at all";
            fs.Files[store.ManualPath(1) + ".bak"] = "{\"schemaVersion\":1}";
            SaveLoadResult loaded = store.LoadManual(1);
            Check(f, "all corrupt is NoValidSave", loaded.Status == SaveLoadStatus.NoValidSave);
            Check(f, "corrupt files preserved", fs.AnyKeyContains(".corrupt-"));
        }

        private static void InvalidDataNotWritten(List<string> f)
        {
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs, () => 11000L);
            SaveData bad = Sample(); bad.CrystalShards = -5;
            bool threw = false;
            try { store.SaveManual(0, bad); } catch (InvalidOperationException) { threw = true; }
            Check(f, "invalid save refused at write", threw);
            Check(f, "nothing written for invalid save", fs.Files.Count == 0);
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        /// <summary>In-memory ISaveFileSystem with one-shot fault injection.</summary>
        private sealed class MemoryFileSystem : ISaveFileSystem
        {
            public readonly Dictionary<string, string> Files = new Dictionary<string, string>();
            public bool FailNextReplace;
            private int _tempCounter;

            public bool AnyKeyContains(string fragment)
            {
                foreach (string key in Files.Keys)
                    if (key.Contains(fragment)) return true;
                return false;
            }

            public bool Exists(string path) { return Files.ContainsKey(path); }
            public string ReadAllText(string path) { return Files[path]; }

            public string WriteTemp(string destPath, string contents)
            {
                string temp = destPath + ".tmp-" + (_tempCounter++);
                Files[temp] = contents;
                return temp;
            }

            public void Replace(string tempPath, string destPath)
            {
                if (FailNextReplace)
                {
                    FailNextReplace = false;
                    throw new InvalidOperationException("simulated crash at rename");
                }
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
    }
}
