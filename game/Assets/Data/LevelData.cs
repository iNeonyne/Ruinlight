using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Data
{
    /// <summary>Authored greybox level data: plain types, stable string IDs.
    /// Story text never lives here; zones carry beat type + intensity only.</summary>
    public sealed class PropDef
    {
        public string Id;
        public Rect2 Footprint;
        public int Band;
        public bool Blocking;
        public bool Tall;
        public float HeightUnits;   // visual height of the grey primitive
        public string Kind;         // wall|column|shrine|banner|pool|rubble|crystal|marker|boss|gate|house|tree|grave|signpost|wagon|bush|well|stall

        public PropDef(string id, Rect2 footprint, int band, bool blocking, bool tall,
                       float heightUnits, string kind)
        {
            Id = id; Footprint = footprint; Band = band; Blocking = blocking;
            Tall = tall; HeightUnits = heightUnits; Kind = kind;
        }
    }

    public sealed class ZoneDef
    {
        public string Id;
        public Rect2 Rect;
        public float Intensity;     // 0..1 pacing sawtooth
        public string BeatType;     // teach|rest|combat|climax
        public string GrantsFlag;   // flag granted on first entry, "" = none

        public ZoneDef(string id, Rect2 rect, float intensity, string beatType, string grantsFlag)
        {
            Id = id; Rect = rect; Intensity = intensity;
            BeatType = beatType; GrantsFlag = grantsFlag;
        }
    }

    public sealed class EdgeDef
    {
        public string From;
        public string To;
        public string RequiresFlag; // "" = open
        public EdgeDef(string from, string to, string requiresFlag)
        {
            From = from; To = to; RequiresFlag = requiresFlag;
        }
    }

    /// <summary>Authored point of interest: stable ID, display name, kind,
    /// ground position and owning zone. Greybox/map data only; discovery,
    /// fast-travel and story state key off Id elsewhere, never off Name.</summary>
    public sealed class PoiDef
    {
        public string Id;
        public string Name;
        public string Kind;         // sanctuary|village|boss|landmark|secret|road|ruin
        public Vec2 Position;
        public string ZoneId;

        public PoiDef(string id, string name, string kind, Vec2 position, string zoneId)
        {
            Id = id; Name = name; Kind = kind; Position = position; ZoneId = zoneId;
        }
    }

    public sealed class LevelDef
    {
        public string Id;
        public Rect2 GroundBounds;
        public Vec2 Spawn;
        public readonly List<PropDef> Props = new List<PropDef>();
        public readonly List<Terrace> Terraces = new List<Terrace>();
        public readonly List<Stair> Stairs = new List<Stair>();
        public readonly List<ZoneDef> Zones = new List<ZoneDef>();
        public readonly List<EdgeDef> Edges = new List<EdgeDef>();
        public readonly List<PoiDef> Pois = new List<PoiDef>();
        public string StartZone;
        public string GoalZone;

        /// <summary>Smallest containing zone wins (same rule as
        /// PlaceholderVisualMap.ZoneIdAt, so gameplay zone and tile
        /// zone can never disagree). Authored rects should not overlap
        /// except the full-bounds west_wilds fallback, which loses to
        /// every real zone by area; validate_west_map.py reports any
        /// other overlap (QC-07).</summary>
        public ZoneDef ZoneAt(Vec2 p)
        {
            ZoneDef best = null;
            float bestArea = float.MaxValue;
            for (int i = 0; i < Zones.Count; i++)
            {
                if (!Zones[i].Rect.Contains(p)) continue;
                float area = Zones[i].Rect.W * Zones[i].Rect.H;
                if (area < bestArea) { bestArea = area; best = Zones[i]; }
            }
            return best;
        }
    }

    /// <summary>
    /// Room-graph validation: reachability tracking held flags in order.
    /// Connectivity alone passes while a key sits behind its own door; this
    /// check fails that soft-lock before art (level_design).
    /// </summary>
    public static class LevelGraphValidator
    {
        public static List<string> Validate(LevelDef level)
        {
            var errors = new List<string>();
            var held = new HashSet<string>();
            var reached = new HashSet<string>();
            bool progressed = true;
            while (progressed)
            {
                progressed = false;
                for (int i = 0; i < level.Zones.Count; i++)
                {
                    ZoneDef z = level.Zones[i];
                    if (reached.Contains(z.Id)) continue;
                    bool enterable = z.Id == level.StartZone;
                    if (!enterable)
                    {
                        for (int e = 0; e < level.Edges.Count; e++)
                        {
                            EdgeDef edge = level.Edges[e];
                            if (edge.To != z.Id) continue;
                            if (!reached.Contains(edge.From)) continue;
                            if (edge.RequiresFlag.Length > 0 && !held.Contains(edge.RequiresFlag)) continue;
                            enterable = true;
                            break;
                        }
                    }
                    if (!enterable) continue;
                    reached.Add(z.Id);
                    progressed = true;
                    if (z.GrantsFlag.Length > 0) held.Add(z.GrantsFlag);
                }
            }
            for (int i = 0; i < level.Zones.Count; i++)
                if (!reached.Contains(level.Zones[i].Id))
                    errors.Add("Zone unreachable (soft-lock?): " + level.Zones[i].Id);
            if (!reached.Contains(level.GoalZone))
                errors.Add("Goal zone unreachable: " + level.GoalZone);

            var ids = new HashSet<string>();
            for (int i = 0; i < level.Props.Count; i++)
                if (!ids.Add(level.Props[i].Id))
                    errors.Add("Duplicate prop id: " + level.Props[i].Id);
            for (int i = 0; i < level.Stairs.Count; i++)
            {
                Stair s = level.Stairs[i];
                if (s.FromBand == s.ToBand)
                    errors.Add("Stair changes no band: " + s.Id);
            }
            // POI checks only when a level authors POIs, so Gate 1A (none
            // yet) keeps validating exactly as before.
            if (level.Pois.Count > 0)
            {
                var zoneIds = new HashSet<string>();
                for (int i = 0; i < level.Zones.Count; i++)
                    zoneIds.Add(level.Zones[i].Id);
                var poiIds = new HashSet<string>();
                for (int i = 0; i < level.Pois.Count; i++)
                {
                    PoiDef poi = level.Pois[i];
                    if (!poiIds.Add(poi.Id))
                        errors.Add("Duplicate POI id: " + poi.Id);
                    if (!zoneIds.Contains(poi.ZoneId))
                        errors.Add("POI zone does not exist: " + poi.Id + " -> " + poi.ZoneId);
                }
            }
            return errors;
        }
    }
}
