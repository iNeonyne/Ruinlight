using System;
using System.Collections.Generic;
using System.Text;

namespace Eclipsia.Core.Streaming
{
    /// <summary>What changed in the world. Only changes are saved, never
    /// whole cell state (level_design: delta persistence).</summary>
    public enum DeltaKind
    {
        Collected = 0,   // pickup taken; must never respawn on cell reload
        Cleansed = 1,    // corruption pool/shrine cleansed
        Opened = 2,      // door/gate/chest opened
        Defeated = 3,    // authored encounter/boss defeated (not respawning trash)
        Discovered = 4,  // POI/landmark discovered (map reveal)
    }

    /// <summary>One persisted change, keyed by the entity's stable ID.
    /// Value is a small payload (e.g. opened-door stage, cleansed tier);
    /// 0 for plain boolean changes.</summary>
    public struct WorldDelta
    {
        public string EntityId;
        public CellCoord Cell;
        public DeltaKind Kind;
        public int Value;

        public WorldDelta(string entityId, CellCoord cell, DeltaKind kind, int value)
        {
            EntityId = entityId;
            Cell = cell;
            Kind = kind;
            Value = value;
        }
    }

    /// <summary>
    /// Delta persistence store: stable-ID changes that survive cell
    /// eviction, fast travel and save/load. The streaming manager refuses
    /// to evict a cell with unflushed deltas, so a collected reward can
    /// never respawn because its cell reloaded before the save caught up.
    ///
    /// Serialisation is a deterministic line format (sorted by entity ID)
    /// so saves diff cleanly and tests can compare bytes:
    ///   eclipsia-deltas v1
    ///   &lt;entityId&gt;|&lt;cellX&gt;,&lt;cellY&gt;|&lt;kind&gt;|&lt;value&gt;
    /// Entity IDs are restricted to [a-z0-9_./-] so the format needs no
    /// escaping; authored IDs already follow that shape.
    /// </summary>
    public sealed class WorldDeltaStore
    {
        public const int FormatVersion = 1;
        private const string HeaderPrefix = "eclipsia-deltas v";

        private readonly Dictionary<string, WorldDelta> _deltas =
            new Dictionary<string, WorldDelta>();
        private readonly HashSet<string> _dirty = new HashSet<string>();

        public int Count { get { return _deltas.Count; } }
        public int DirtyCount { get { return _dirty.Count; } }

        public static bool IsValidEntityId(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length > 128) return false;
            for (int i = 0; i < id.Length; i++)
            {
                char c = id[i];
                bool ok = (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')
                    || c == '_' || c == '.' || c == '/' || c == '-';
                if (!ok) return false;
            }
            return true;
        }

        /// <summary>Record (or overwrite) a change. Marks it dirty until
        /// the next Flush. Returns false for an invalid entity ID instead
        /// of silently saving something unparseable.</summary>
        public bool Record(string entityId, CellCoord cell, DeltaKind kind, int value)
        {
            if (!IsValidEntityId(entityId)) return false;
            _deltas[entityId] = new WorldDelta(entityId, cell, kind, value);
            _dirty.Add(entityId);
            return true;
        }

        public bool TryGet(string entityId, out WorldDelta delta)
        {
            return _deltas.TryGetValue(entityId, out delta);
        }

        public bool Has(string entityId, DeltaKind kind)
        {
            WorldDelta d;
            return _deltas.TryGetValue(entityId, out d) && d.Kind == kind;
        }

        /// <summary>All deltas belonging to a cell, sorted by entity ID.
        /// Called when a cell activates so its content applies changes
        /// before the player can see/interact with it.</summary>
        public List<WorldDelta> ForCell(CellCoord cell)
        {
            var result = new List<WorldDelta>();
            foreach (KeyValuePair<string, WorldDelta> pair in _deltas)
                if (pair.Value.Cell == cell) result.Add(pair.Value);
            result.Sort(delegate(WorldDelta a, WorldDelta b)
            {
                return string.CompareOrdinal(a.EntityId, b.EntityId);
            });
            return result;
        }

        /// <summary>True while any delta for this cell is unflushed.
        /// The manager pins such cells instead of evicting them.</summary>
        public bool HasUnflushedForCell(CellCoord cell)
        {
            foreach (string id in _dirty)
            {
                WorldDelta d;
                if (_deltas.TryGetValue(id, out d) && d.Cell == cell) return true;
            }
            return false;
        }

        /// <summary>Serialise everything and clear the dirty set. The
        /// caller owns durable writing (atomic write + backup is the save
        /// system's job); this only produces the bytes and the bookkeeping
        /// that lets cells evict again.</summary>
        public string Flush()
        {
            string text = Serialize();
            _dirty.Clear();
            return text;
        }

        public string Serialize()
        {
            var ids = new List<string>(_deltas.Keys);
            ids.Sort(StringComparer.Ordinal);
            var sb = new StringBuilder();
            sb.Append(HeaderPrefix).Append(FormatVersion).Append('\n');
            foreach (string id in ids)
            {
                WorldDelta d = _deltas[id];
                sb.Append(d.EntityId).Append('|')
                  .Append(d.Cell.X).Append(',').Append(d.Cell.Y).Append('|')
                  .Append((int)d.Kind).Append('|')
                  .Append(d.Value).Append('\n');
            }
            return sb.ToString();
        }

        /// <summary>Replace contents from serialised text. Refuses a newer
        /// format version rather than guessing (save rule: refuse-newer).
        /// Unknown delta kinds are kept as raw values so an older build
        /// round-trips a newer save's lines it does not understand only
        /// within the same format version; malformed lines fail the load
        /// with the line number, never a partial silent apply.</summary>
        public bool TryDeserialize(string text, out string error)
        {
            error = null;
            if (text == null) { error = "null delta text"; return false; }
            string[] lines = text.Split('\n');
            if (lines.Length == 0 || !lines[0].StartsWith(HeaderPrefix))
            {
                error = "missing delta header";
                return false;
            }
            int version;
            if (!int.TryParse(lines[0].Substring(HeaderPrefix.Length).Trim(), out version))
            {
                error = "unparseable delta version";
                return false;
            }
            if (version > FormatVersion)
            {
                error = "delta format v" + version + " is newer than supported v" + FormatVersion;
                return false;
            }

            var parsed = new Dictionary<string, WorldDelta>();
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.Length == 0) continue;
                string[] parts = line.Split('|');
                if (parts.Length != 4)
                {
                    error = "malformed delta at line " + (i + 1);
                    return false;
                }
                if (!IsValidEntityId(parts[0]))
                {
                    error = "invalid entity id at line " + (i + 1);
                    return false;
                }
                string[] cellParts = parts[1].Split(',');
                int cx, cy, kind, value;
                if (cellParts.Length != 2
                    || !int.TryParse(cellParts[0], out cx)
                    || !int.TryParse(cellParts[1], out cy)
                    || !int.TryParse(parts[2], out kind)
                    || !int.TryParse(parts[3], out value))
                {
                    error = "unparseable delta numbers at line " + (i + 1);
                    return false;
                }
                parsed[parts[0]] = new WorldDelta(
                    parts[0], new CellCoord(cx, cy), (DeltaKind)kind, value);
            }

            _deltas.Clear();
            foreach (KeyValuePair<string, WorldDelta> pair in parsed)
                _deltas[pair.Key] = pair.Value;
            _dirty.Clear();
            return true;
        }
    }
}
