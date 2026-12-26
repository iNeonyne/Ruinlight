using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Data
{
    /// <summary>
    /// Pure headless checks for the West region greybox (no UnityEngine):
    /// graph validation, 128x128 bounds, POI count/kinds, zone reachability,
    /// sanctuary/village/boss POIs, props inside bounds, no duplicate ids,
    /// and the Ch.1 opening (zones, flags, spawn, resonance gate, boss)
    /// intact on top of Gate1ALevel. Physical walkability / resonance-gate
    /// sealing is proven by Tools/validate_west_map.py (BFS + band rule).
    /// Returns failure strings; empty list = pass.
    /// </summary>
    public static class WestMapSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            LevelDef level = WestMapLevel.Build();

            if (!string.Equals(WestMapLevel.RegionId, "west"))
                failures.Add("RegionId != west: " + WestMapLevel.RegionId);

            List<string> graphErrors = LevelGraphValidator.Validate(level);
            for (int i = 0; i < graphErrors.Count; i++)
                failures.Add("graph: " + graphErrors[i]);

            Rect2 b = level.GroundBounds;
            if (b.X != -64f || b.Y != -64f || b.W != 128f || b.H != 128f)
                failures.Add("GroundBounds != Rect2(-64,-64,128,128): " +
                             b.X + "," + b.Y + "," + b.W + "," + b.H);

            // POIs: count, kinds, required settlement/sanctuary/boss set.
            if (level.Pois.Count < 14 || level.Pois.Count > 18)
                failures.Add("POI count outside 14..18: " + level.Pois.Count);
            var poiKinds = new HashSet<string>
                { "sanctuary", "village", "boss", "landmark", "secret", "road", "ruin" };
            int sanctuaries = 0, villages = 0, bosses = 0;
            bool bannerShrine = false;
            for (int i = 0; i < level.Pois.Count; i++)
            {
                PoiDef poi = level.Pois[i];
                if (!poiKinds.Contains(poi.Kind))
                    failures.Add("POI kind invalid: " + poi.Id + " " + poi.Kind);
                if (!b.Contains(poi.Position))
                    failures.Add("POI outside bounds: " + poi.Id);
                if (poi.Kind == "sanctuary") sanctuaries++;
                if (poi.Kind == "village") villages++;
                if (poi.Kind == "boss") bosses++;
                if (poi.Id == "sanctuary_banner_road" && poi.Kind == "sanctuary")
                    bannerShrine = true;
            }
            if (sanctuaries != 2)
                failures.Add("sanctuary POIs != 2 (West cap 3/region): " + sanctuaries);
            if (villages != 3)
                failures.Add("village POIs != 3 (cap <=4/region): " + villages);
            if (bosses != 1)
                failures.Add("boss POIs != 1 (no new boss): " + bosses);
            if (!bannerShrine)
                failures.Add("missing sanctuary_banner_road POI");

            // Every zone reachable in the flag-ordered graph (validator
            // already reports unreachable zones; assert the named set too).
            string[] expectedZones =
            {
                "crater", "approach", "sanctuary", "causeway", "clearing",
                "banner_road", "briarford", "millow", "veywatch",
                "aldenmere_approach", "graves", "corruption_front", "west_wilds"
            };
            for (int i = 0; i < expectedZones.Length; i++)
                if (FindZone(level, expectedZones[i]) == null)
                    failures.Add("missing zone: " + expectedZones[i]);
            if (level.Zones.Count != expectedZones.Length)
                failures.Add("zone count != " + expectedZones.Length + ": " + level.Zones.Count);

            // Props inside bounds + no duplicate prop/zone/POI ids.
            var propIds = new HashSet<string>();
            for (int i = 0; i < level.Props.Count; i++)
            {
                PropDef p = level.Props[i];
                if (!propIds.Add(p.Id))
                    failures.Add("duplicate prop id: " + p.Id);
                Rect2 f = p.Footprint;
                if (f.X < b.X || f.Y < b.Y || f.MaxX > b.MaxX || f.MaxY > b.MaxY)
                    failures.Add("prop outside bounds: " + p.Id);
                if (f.W <= 0f || f.H <= 0f)
                    failures.Add("prop footprint not positive: " + p.Id);
            }
            var zoneIds = new HashSet<string>();
            for (int i = 0; i < level.Zones.Count; i++)
                if (!zoneIds.Add(level.Zones[i].Id))
                    failures.Add("duplicate zone id: " + level.Zones[i].Id);
            var poiIds = new HashSet<string>();
            for (int i = 0; i < level.Pois.Count; i++)
                if (!poiIds.Add(level.Pois[i].Id))
                    failures.Add("duplicate POI id: " + level.Pois[i].Id);

            // Ch.1 opening intact: spawn, start/goal, flags, gate, boss.
            if (level.Spawn.X != Gate1ALevel.SpawnX || level.Spawn.Y != Gate1ALevel.SpawnY)
                failures.Add("spawn moved from Gate1A spawn");
            if (level.StartZone != "crater" || level.GoalZone != "clearing")
                failures.Add("start/goal zone changed: " + level.StartZone + "->" + level.GoalZone);
            ZoneDef sanctuary = FindZone(level, "sanctuary");
            if (sanctuary == null || sanctuary.GrantsFlag != Gate1ALevel.ResonanceFlag)
                failures.Add("sanctuary no longer grants dawnbrand_resonance");
            ZoneDef clearing = FindZone(level, "clearing");
            // remnant_broken is granted on boss defeat only
            // (GreyboxBootstrap/ElyraController.GrantRemnantBroken),
            // never on zone entry: no zone may grant it.
            if (clearing == null || clearing.GrantsFlag.Length != 0)
                failures.Add("clearing grants a flag on entry in WestMap");
            for (int i = 0; i < level.Zones.Count; i++)
                if (level.Zones[i].GrantsFlag == WestMapLevel.RemnantBrokenFlag)
                    failures.Add("zone grants remnant_broken on entry: " +
                                 level.Zones[i].Id);
            if (FindProp(level, Gate1ALevel.ResonanceGateId) == null)
                failures.Add("resonance gate prop missing");
            if (FindProp(level, "remnant_boss") == null)
                failures.Add("remnant boss prop missing");
            if (FindProp(level, "shrine") == null)
                failures.Add("first sanctuary shrine prop missing");
            if (!HasEdge(level, "sanctuary", "causeway", Gate1ALevel.ResonanceFlag))
                failures.Add("sanctuary->causeway resonance edge missing");
            if (!HasEdge(level, "clearing", "aldenmere_approach", WestMapLevel.RemnantBrokenFlag))
                failures.Add("clearing->aldenmere_approach remnant_broken edge missing");
            if (HasEdge(level, "aldenmere_approach", "clearing", ""))
                failures.Add("aldenmere_approach->clearing open edge must not exist (one-way drop)");

            // Aldenmere vista precinct sealed pre-boss: checkpoint gate
            // prop present and blocking (GrantRemnantBroken on boss
            // defeat disables its blocker); physical sealing is BFS-proved by
            // Tools/validate_west_map.py.
            PropDef checkpoint = FindProp(level, WestMapLevel.AldenmereCheckpointGateId);
            if (checkpoint == null || !checkpoint.Blocking)
                failures.Add("Aldenmere checkpoint gate missing or non-blocking");
            if (FindProp(level, "gate_aldenmere_vista") == null)
                failures.Add("locked Aldenmere city gate prop missing");

            // Banner-road shrine POI aligned to its prop: rest radius
            // is 3u (GreyboxBootstrap SanctuaryDef), so touching the
            // shrine's west face (foot centre 0.3u west of it) must
            // already rest, and the POI/respawn point must sit just
            // east of the prop, not inside it or 3.3u away on the road.
            PropDef shrineProp = FindProp(level, "shrine_banner_road");
            PoiDef shrinePoi = null;
            for (int i = 0; i < level.Pois.Count; i++)
                if (level.Pois[i].Id == "sanctuary_banner_road")
                    shrinePoi = level.Pois[i];
            if (shrineProp == null || shrinePoi == null)
                failures.Add("banner road shrine prop/POI missing");
            else
            {
                Vec2 westTouch = new Vec2(shrineProp.Footprint.X - 0.3f,
                                          shrineProp.Footprint.Center.Y);
                if ((shrinePoi.Position - westTouch).LengthSquared > 9f)
                    failures.Add("banner shrine west-side touch outside " +
                                 "3u rest radius of its POI");
                if (shrineProp.Footprint.Contains(shrinePoi.Position))
                    failures.Add("banner shrine POI inside shrine prop " +
                                 "(respawn would land in the blocker)");
            }

            // Streaming-seam residency: no prop may span more than one
            // 32u cell in either axis, or its centre-owner cell can sit
            // >1 load ring from a cell it intersects and pop at a seam
            // (boundary walls are authored per-cell for this reason).
            int edgeSegments = 0;
            for (int i = 0; i < level.Props.Count; i++)
            {
                PropDef p = level.Props[i];
                if (p.Footprint.W > 32f || p.Footprint.H > 32f)
                    failures.Add("prop spans >1 streaming cell: " + p.Id);
                if (p.Id.StartsWith("west_edge_")) edgeSegments++;
            }
            if (edgeSegments != 16)
                failures.Add("boundary wall segments != 16: " + edgeSegments);

            // Zone resolution (QC-07): no authored overlap shadows a
            // decision point; smallest containing zone wins.
            ZoneDef atCrater = level.ZoneAt(new Vec2(4f, 0f));
            if (atCrater == null || atCrater.Id != "crater")
                failures.Add("ZoneAt crater interior != crater");
            ZoneDef atApproach = level.ZoneAt(new Vec2(12f, 0f));
            if (atApproach == null || atApproach.Id != "approach")
                failures.Add("ZoneAt approach corridor != approach");
            ZoneDef atVeyGate = level.ZoneAt(new Vec2(42f, 22f));
            if (atVeyGate == null || atVeyGate.Id != "banner_road")
                failures.Add("ZoneAt Veywatch gate approach != banner_road");
            ZoneDef atVeywatch = level.ZoneAt(new Vec2(44f, 30f));
            if (atVeywatch == null || atVeywatch.Id != "veywatch")
                failures.Add("ZoneAt Veywatch interior != veywatch");
            // Return-route / arena signposting props (QC-03/QC-04).
            string[] signposting =
            {
                "signpost_sanct_west", "cause_banner_north",
                "signpost_clear_north_inside", "banner_clear_south_a",
                "banner_clear_south_b", "signpost_clear_south",
                "banner_spine_m_a", "banner_spine_m_b",
                "banner_shortcut_a", "banner_shortcut_b",
            };
            for (int i = 0; i < signposting.Length; i++)
                if (FindProp(level, signposting[i]) == null)
                    failures.Add("signposting prop missing: "
                                 + signposting[i]);

            // Gate1A itself untouched by the WestMap mutation.
            LevelDef gate1a = Gate1ALevel.Build();
            ZoneDef gateClearing = FindZone(gate1a, "clearing");
            if (gateClearing == null || gateClearing.GrantsFlag.Length != 0)
                failures.Add("Gate1A clearing grants flag leaked from WestMap");
            if (gate1a.Pois.Count != 0)
                failures.Add("Gate1A gained POIs");
            if (LevelGraphValidator.Validate(gate1a).Count != 0)
                failures.Add("Gate1A no longer validates");

            return failures;
        }

        private static ZoneDef FindZone(LevelDef level, string id)
        {
            for (int i = 0; i < level.Zones.Count; i++)
                if (level.Zones[i].Id == id) return level.Zones[i];
            return null;
        }

        private static PropDef FindProp(LevelDef level, string id)
        {
            for (int i = 0; i < level.Props.Count; i++)
                if (level.Props[i].Id == id) return level.Props[i];
            return null;
        }

        private static bool HasEdge(LevelDef level, string from, string to, string requiresFlag)
        {
            for (int i = 0; i < level.Edges.Count; i++)
            {
                EdgeDef e = level.Edges[i];
                if (e.From == from && e.To == to && e.RequiresFlag == requiresFlag)
                    return true;
            }
            return false;
        }
    }
}
