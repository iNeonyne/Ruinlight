// Atomic, versioned save files (ticket B).
//
// Write protocol (never overwrite the only copy in place):
//   1. serialize + checksum, write to a temp file in the SAME folder,
//      flush to disk;
//   2. rotate the current primary to backup (temp + rename);
//   3. rename temp over primary (atomic on Android/Linux filesystems).
// A crash at any point leaves either the old primary, the new primary,
// or a valid backup — never a torn only-copy.
//
// Load protocol: primary, then backup (caller tells the player when it
// fell back). A corrupt file is quarantined (renamed aside, never
// deleted) for support diagnosis. A newer-schema file is refused with
// everything left exactly as found — no fallback, no quarantine: the
// player probably just needs the newer build back.
//
// Autosave is its own file so it can never clobber a manual save, and
// is throttled; callers only request it at safe boundaries (sanctuary
// arrival/rest, fast-travel arrival, death respawn, region transition),
// never mid-combat or mid-telegraph. Slot count/model is still
// Neonyne's decision; this only provides indexed manual slots.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Eclipsia.Core.Save
{
    /// <summary>
    /// Filesystem seam so tests can fault-inject crashes mid-write.
    /// Replace must be an atomic rename within one directory.
    /// </summary>
    public interface ISaveFileSystem
    {
        bool Exists(string path);
        string ReadAllText(string path);
        /// <summary>Write full contents to a fresh temp path beside destPath, flushed. Returns temp path.</summary>
        string WriteTemp(string destPath, string contents);
        /// <summary>Atomically move tempPath over destPath (rename).</summary>
        void Replace(string tempPath, string destPath);
        void Move(string sourcePath, string destPath);
        void Delete(string path);
    }

    public sealed class DiskSaveFileSystem : ISaveFileSystem
    {
        public bool Exists(string path) { return File.Exists(path); }

        public string ReadAllText(string path)
        {
            return File.ReadAllText(path, Encoding.UTF8);
        }

        public string WriteTemp(string destPath, string contents)
        {
            string dir = Path.GetDirectoryName(destPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            string temp = destPath + ".tmp-" + Guid.NewGuid().ToString("N");
            byte[] bytes = Encoding.UTF8.GetBytes(contents);
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true); // to disk, not just to the OS buffer
            }
            return temp;
        }

        public void Replace(string tempPath, string destPath)
        {
            // File.Replace needs an existing destination; Move is the
            // first-save path. Both are same-directory renames.
            if (File.Exists(destPath)) File.Replace(tempPath, destPath, null);
            else File.Move(tempPath, destPath);
        }

        public void Move(string sourcePath, string destPath)
        {
            if (File.Exists(destPath)) File.Delete(destPath);
            File.Move(sourcePath, destPath);
        }

        public void Delete(string path)
        {
            if (File.Exists(path)) File.Delete(path);
        }
    }

    public enum SaveLoadStatus
    {
        Loaded,             // primary was good
        LoadedFromBackup,   // primary corrupt/missing; tell the player
        NoSave,             // nothing on disk (fresh install / new game)
        NoValidSave,        // files existed but all corrupt (quarantined, preserved)
        RefusedNewerVersion // newer build wrote this; touch nothing
    }

    public sealed class SaveLoadResult
    {
        public SaveLoadStatus Status;
        public SaveData Data;          // non-null on Loaded / LoadedFromBackup
        public bool WasMigrated;
        public string Detail = "";     // for logs / player-facing fallback notice
    }

    public sealed class SaveStore
    {
        public const int MaxManualSlots = 8;
        public static readonly TimeSpan DefaultAutosaveMinInterval = TimeSpan.FromSeconds(30);

        private readonly ISaveFileSystem _fs;
        private readonly string _directory;
        private readonly Func<long> _utcTicksNow;
        private long _lastAutosaveTicks = long.MinValue;

        /// <param name="directory">Gameplay passes Application.persistentDataPath + "/saves".</param>
        public SaveStore(string directory, ISaveFileSystem fileSystem = null, Func<long> utcTicksNow = null)
        {
            if (string.IsNullOrEmpty(directory)) throw new ArgumentException("directory required", "directory");
            _directory = directory;
            _fs = fileSystem ?? new DiskSaveFileSystem();
            _utcTicksNow = utcTicksNow ?? (() => DateTime.UtcNow.Ticks);
        }

        public string ManualPath(int slot)
        {
            CheckSlot(slot);
            return Path.Combine(_directory, "save_slot" + slot + ".json");
        }

        public string AutosavePath
        {
            get { return Path.Combine(_directory, "autosave.json"); }
        }

        private static string BackupPath(string primary) { return primary + ".bak"; }

        private static void CheckSlot(int slot)
        {
            if (slot < 0 || slot >= MaxManualSlots)
                throw new ArgumentOutOfRangeException("slot", "slot must be 0.." + (MaxManualSlots - 1));
        }

        /// <summary>Validates, stamps, then atomically writes. Throws on invalid data or IO failure; previous save stays intact.</summary>
        public void SaveManual(int slot, SaveData data)
        {
            WriteAtomic(ManualPath(slot), data);
        }

        /// <summary>
        /// Throttled autosave to its own file. Returns false when skipped
        /// by the throttle (not an error). Caller guarantees a safe
        /// boundary; this class cannot see combat state.
        /// </summary>
        public bool SaveAutosave(SaveData data, TimeSpan? minInterval = null)
        {
            long now = _utcTicksNow();
            long interval = (minInterval ?? DefaultAutosaveMinInterval).Ticks;
            if (_lastAutosaveTicks != long.MinValue && now - _lastAutosaveTicks < interval)
                return false;
            WriteAtomic(AutosavePath, data);
            _lastAutosaveTicks = now;
            return true;
        }

        public SaveLoadResult LoadManual(int slot) { return Load(ManualPath(slot)); }
        public SaveLoadResult LoadAutosave() { return Load(AutosavePath); }

        public bool HasManualSave(int slot)
        {
            string p = ManualPath(slot);
            return _fs.Exists(p) || _fs.Exists(BackupPath(p));
        }

        private void WriteAtomic(string primaryPath, SaveData data)
        {
            if (data == null) throw new ArgumentNullException("data");
            var errors = new List<string>();
            data.Validate(errors);
            if (errors.Count > 0)
                throw new InvalidOperationException("refusing to write invalid save: " +
                                                    string.Join("; ", errors.ToArray()));

            SaveData stamped = data.Clone();
            stamped.SchemaVersion = SaveData.CurrentSchemaVersion;
            stamped.SavedUtcTicks = _utcTicksNow();
            string text = SaveSerializer.Serialize(stamped);

            string temp = _fs.WriteTemp(primaryPath, text);
            try
            {
                if (_fs.Exists(primaryPath))
                {
                    // Rotate last-good to backup before replacing primary.
                    string backupTemp = _fs.WriteTemp(BackupPath(primaryPath), _fs.ReadAllText(primaryPath));
                    try { _fs.Replace(backupTemp, BackupPath(primaryPath)); }
                    catch { TryDelete(backupTemp); throw; }
                }
                _fs.Replace(temp, primaryPath);
                temp = null;
            }
            finally
            {
                if (temp != null) TryDelete(temp);
            }
            data.SavedUtcTicks = stamped.SavedUtcTicks;
        }

        private SaveLoadResult Load(string primaryPath)
        {
            string backupPath = BackupPath(primaryPath);
            bool primaryExists = _fs.Exists(primaryPath);
            bool backupExists = _fs.Exists(backupPath);
            if (!primaryExists && !backupExists)
                return new SaveLoadResult { Status = SaveLoadStatus.NoSave, Detail = "no save file" };

            string primaryError = "missing";
            if (primaryExists)
            {
                SaveParseResult parsed = TryParse(primaryPath, out primaryError);
                if (parsed != null && parsed.Status == SaveParseStatus.Ok)
                    return Loaded(parsed, SaveLoadStatus.Loaded, "");
                if (parsed != null && parsed.Status == SaveParseStatus.NewerVersion)
                    return Refused(parsed);
                Quarantine(primaryPath);
            }

            if (backupExists)
            {
                string backupError;
                SaveParseResult parsed = TryParse(backupPath, out backupError);
                if (parsed != null && parsed.Status == SaveParseStatus.Ok)
                    return Loaded(parsed, SaveLoadStatus.LoadedFromBackup,
                        "primary unusable (" + primaryError + "); restored backup");
                if (parsed != null && parsed.Status == SaveParseStatus.NewerVersion)
                    return Refused(parsed);
                Quarantine(backupPath);
                return new SaveLoadResult
                {
                    Status = SaveLoadStatus.NoValidSave,
                    Detail = "primary: " + primaryError + "; backup: " + backupError +
                             " (both quarantined, not deleted)",
                };
            }

            return new SaveLoadResult
            {
                Status = SaveLoadStatus.NoValidSave,
                Detail = "primary unusable (" + primaryError + "), no backup (quarantined, not deleted)",
            };
        }

        private SaveParseResult TryParse(string path, out string error)
        {
            try
            {
                SaveParseResult parsed = SaveSerializer.Deserialize(_fs.ReadAllText(path));
                error = parsed.Error;
                return parsed;
            }
            catch (Exception e)
            {
                error = "read failed: " + e.Message;
                return null;
            }
        }

        private static SaveLoadResult Loaded(SaveParseResult parsed, SaveLoadStatus status, string detail)
        {
            return new SaveLoadResult
            {
                Status = status,
                Data = parsed.Data,
                WasMigrated = parsed.WasMigrated,
                Detail = detail,
            };
        }

        private static SaveLoadResult Refused(SaveParseResult parsed)
        {
            return new SaveLoadResult
            {
                Status = SaveLoadStatus.RefusedNewerVersion,
                Detail = parsed.Error + "; update the game to load this save",
            };
        }

        private void Quarantine(string path)
        {
            try { _fs.Move(path, path + ".corrupt-" + _utcTicksNow()); }
            catch { /* quarantine is best-effort; never mask the load result */ }
        }

        private void TryDelete(string path)
        {
            try { _fs.Delete(path); } catch { /* leftover temp is harmless */ }
        }
    }
}
