// Sanctuary state machine (ticket B): discover, rest (heal + respawn
// point + autosave request), fast-travel gating, death return.
//
// Canon: death returns Elyra to the last sanctuary as a gameplay rule
// only — no in-story explanation, no character references respawning,
// so this file (and anything it triggers) carries no story text.
// Dawnbrand unlocks by sanctuary resonance in Ch.1; resonance itself
// is story/content wiring on top of OnRested, not decided here.
//
// Plain C# (no MonoBehaviour) so it is headless-testable; the scene
// adapter is SanctuaryZone, persistence is Core.Save, teleport/heal
// application is the integrator's (ElyraController.Teleport is the
// hard-cut respawn, HealthState.RestoreFull is the heal).
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Save;

namespace Eclipsia.Gameplay.Sanctuary
{
    /// <summary>Authored sanctuary definition. Stable ID, never a scene path.</summary>
    public sealed class SanctuaryDef
    {
        public string Id;
        public string RegionId;
        /// <summary>Ground-plane respawn/arrival point (foot pivot).</summary>
        public Vec2 RespawnPoint;
        /// <summary>Rest/fast-travel interaction radius in world units.</summary>
        public float Radius = 2.5f;
        /// <summary>False for story sanctuaries that must not be travel targets yet.</summary>
        public bool FastTravelEnabled = true;

        public SanctuaryDef(string id, string regionId, Vec2 respawnPoint)
        {
            Id = id;
            RegionId = regionId;
            RespawnPoint = respawnPoint;
        }
    }

    public enum FastTravelRefusal
    {
        None,
        UnknownSanctuary,
        NotDiscovered,
        TravelDisabledHere,
        SameSanctuary,
        InCombat,
        NotAtSanctuary,
    }

    public sealed class RestResult
    {
        public string SanctuaryId;
        public bool NewlyDiscovered;
        /// <summary>False when the caller held the respawn point at an
        /// earlier sanctuary (QC-03 regression guard); heal/discover
        /// still happened.</summary>
        public bool RespawnMoved = true;
        public double HealedAmount;
        /// <summary>Safe boundary reached: caller should autosave (throttled by SaveStore).</summary>
        public bool AutosaveRequested = true;
    }

    public sealed class FastTravelResult
    {
        public bool Success;
        public FastTravelRefusal Refusal;
        public SanctuaryDef Destination;   // non-null on success
        public double HealedAmount;
        public bool AutosaveRequested;
    }

    public sealed class RespawnPlan
    {
        /// <summary>Null when no sanctuary was ever rested at (fallback spawn used).</summary>
        public string SanctuaryId;
        public Vec2 Position;
        public bool UsedFallbackSpawn;
        public int Deaths;                 // running total, after this death
        public bool AutosaveRequested = true;
    }

    public sealed class SanctuaryService
    {
        /// <summary>Gate 1A zone id in Gate1ALevel; the terrace sanctuary.</summary>
        public const string Gate1ASanctuaryId = "sanctuary";

        private readonly Dictionary<string, SanctuaryDef> _defs =
            new Dictionary<string, SanctuaryDef>();
        private readonly HashSet<string> _discovered = new HashSet<string>();

        public string LastSanctuaryId { get; private set; }
        public int Deaths { get; private set; }
        public int DiscoveredCount { get { return _discovered.Count; } }

        // Presentation/audio hooks. Payload is the sanctuary id only.
        public event Action<string> Discovered;
        public event Action<string> Rested;
        public event Action<string> FastTravelled;
        public event Action<string> Respawned;

        public SanctuaryService()
        {
            LastSanctuaryId = "";
        }

        public void Register(SanctuaryDef def)
        {
            if (def == null) throw new ArgumentNullException("def");
            if (!SaveData.IsValidId(def.Id))
                throw new ArgumentException("sanctuary id is not a stable id: " + def.Id, "def");
            if (_defs.ContainsKey(def.Id))
                throw new InvalidOperationException("duplicate sanctuary id: " + def.Id);
            _defs.Add(def.Id, def);
        }

        public bool TryGet(string id, out SanctuaryDef def)
        {
            def = null;
            return id != null && _defs.TryGetValue(id, out def);
        }

        public bool IsDiscovered(string id)
        {
            return id != null && _discovered.Contains(id);
        }

        /// <summary>First arrival (zone entry). Returns true only when newly discovered.</summary>
        public bool Discover(string id)
        {
            SanctuaryDef def;
            if (!TryGet(id, out def)) return false;
            if (!_discovered.Add(id)) return false;
            if (Discovered != null) Discovered(id);
            return true;
        }

        /// <summary>
        /// Rest at a sanctuary: discover it, make it the respawn point,
        /// heal to full (shield cleared — RestoreFull semantics).
        /// Returns null for an unknown id; caller shows nothing.
        /// </summary>
        /// <param name="moveRespawn">False = heal + discover only, keep
        /// the current respawn point. Level rule (QC-03): resting at a
        /// farther sanctuary must not silently lengthen the current
        /// objective's death runback; the caller decides, this service
        /// just honours it. Ignored when no respawn point exists yet
        /// (first rest always sets it).</param>
        public RestResult Rest(string id, HealthState health,
                               bool moveRespawn = true)
        {
            SanctuaryDef def;
            if (!TryGet(id, out def)) return null;
            bool newly = Discover(id);
            bool moved = moveRespawn || LastSanctuaryId.Length == 0;
            if (moved) LastSanctuaryId = id;
            double healed = HealFull(health);
            if (Rested != null) Rested(id);
            return new RestResult
            {
                SanctuaryId = id,
                NewlyDiscovered = newly,
                RespawnMoved = moved,
                HealedAmount = healed,
            };
        }

        /// <summary>
        /// Fast travel is sanctuary-to-sanctuary only, to a discovered
        /// and travel-enabled destination, never in combat. Arrival
        /// counts as rest (heal + respawn point + autosave) —
        /// ASSUMPTION, flagged for playtest; change here only.
        /// </summary>
        public FastTravelResult TryFastTravel(string fromSanctuaryId, string toSanctuaryId,
                                              bool inCombat, HealthState health)
        {
            var result = new FastTravelResult { Refusal = FastTravelRefusal.None };
            SanctuaryDef from, to;
            if (!TryGet(toSanctuaryId, out to))
            { result.Refusal = FastTravelRefusal.UnknownSanctuary; return result; }
            if (!TryGet(fromSanctuaryId, out from) || !IsDiscovered(fromSanctuaryId))
            { result.Refusal = FastTravelRefusal.NotAtSanctuary; return result; }
            if (inCombat)
            { result.Refusal = FastTravelRefusal.InCombat; return result; }
            if (fromSanctuaryId == toSanctuaryId)
            { result.Refusal = FastTravelRefusal.SameSanctuary; return result; }
            if (!IsDiscovered(toSanctuaryId))
            { result.Refusal = FastTravelRefusal.NotDiscovered; return result; }
            if (!to.FastTravelEnabled)
            { result.Refusal = FastTravelRefusal.TravelDisabledHere; return result; }

            LastSanctuaryId = toSanctuaryId;
            result.Success = true;
            result.Destination = to;
            result.HealedAmount = HealFull(health);
            result.AutosaveRequested = true;
            if (FastTravelled != null) FastTravelled(toSanctuaryId);
            return result;
        }

        /// <summary>
        /// Death return: full heal at the last rested sanctuary, or the
        /// level spawn if none yet. No currency/progress penalty —
        /// ASSUMPTION (no canon penalty decided); add one here only,
        /// with a Neonyne decision recorded.
        /// Caller hard-cuts Elyra to plan.Position (no interpolation
        /// smear, camera snaps) and autosaves at the safe boundary.
        /// </summary>
        public RespawnPlan OnDeath(HealthState health, Vec2 fallbackSpawn)
        {
            Deaths++;
            HealFull(health);
            SanctuaryDef def;
            var plan = new RespawnPlan { Deaths = Deaths };
            if (TryGet(LastSanctuaryId, out def))
            {
                plan.SanctuaryId = def.Id;
                plan.Position = def.RespawnPoint;
                plan.UsedFallbackSpawn = false;
            }
            else
            {
                plan.SanctuaryId = null;
                plan.Position = fallbackSpawn;
                plan.UsedFallbackSpawn = true;
            }
            if (Respawned != null) Respawned(plan.SanctuaryId ?? "");
            return plan;
        }

        private static double HealFull(HealthState health)
        {
            if (health == null) return 0.0;
            double before = health.CurrentHp;
            health.RestoreFull(); // also revives from 0 HP and clears shield
            return health.CurrentHp - before;
        }

        // ---- save sync: only stable IDs + counters cross the boundary ----

        public void ApplyToSave(SaveData data)
        {
            if (data == null) throw new ArgumentNullException("data");
            data.LastSanctuaryId = LastSanctuaryId ?? "";
            data.Deaths = Deaths;
            var ids = new List<string>(_discovered);
            ids.Sort(StringComparer.Ordinal); // deterministic files/diffs
            data.DiscoveredSanctuaryIds = ids;
        }

        /// <summary>
        /// Restores from a validated save. Discovered IDs with no
        /// registered def (future/removed content) are kept so progress
        /// is not silently erased; an unregistered LastSanctuaryId is
        /// kept too and OnDeath falls back until the def exists.
        /// </summary>
        public void LoadFromSave(SaveData data)
        {
            if (data == null) throw new ArgumentNullException("data");
            _discovered.Clear();
            if (data.DiscoveredSanctuaryIds != null)
                for (int i = 0; i < data.DiscoveredSanctuaryIds.Count; i++)
                    _discovered.Add(data.DiscoveredSanctuaryIds[i]);
            LastSanctuaryId = data.LastSanctuaryId ?? "";
            Deaths = data.Deaths;
        }
    }
}
