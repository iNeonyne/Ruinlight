using Eclipsia.Core;

namespace Eclipsia.Data
{
    /// <summary>
    /// Gate 1A greybox: Western Awakening Battlefield opening, authored
    /// S-curve — crater (SW, band 0, teach) -> approach corridor east ->
    /// sanctuary terrace (E, band 1, breather + Dawnbrand resonance) ->
    /// causeway west -> clearing (NW, band 2, climax / remnant arena).
    /// One landmark: the golden shrine on the sanctuary terrace, framed from
    /// the crater exit and the approach corridor. No random scatter: every
    /// prop below either guides, blocks, landmarks, or teaches height.
    ///
    /// Authoring format is deliberately one line per item with fixed argument
    /// order so Tools/validate_greybox.py can parse geometry and BFS-prove
    /// spawn -> sanctuary -> clearing walkability headlessly.
    ///   Prop("id", x, y, w, h, band, blocking, tall, heightUnits, "kind")
    ///   Terrace("id", x, y, w, h, band)
    ///   Stair("id", x, y, w, h, fromBand, toBand, "x"|"y")  // ascent Min->Max side
    ///   Zone("id", x, y, w, h, intensity, "beat", "grantsFlag")
    ///   Edge("from", "to", "requiresFlag")
    /// </summary>
    public static class Gate1ALevel
    {
        public const float SpawnX = -3f;
        public const float SpawnY = -3f;
        public const string ResonanceFlag = "dawnbrand_resonance";
        public const string ResonanceGateId = "gate_resonance";

        public static LevelDef Build()
        {
            var level = new LevelDef
            {
                Id = "gate1a_western_awakening",
                GroundBounds = new Rect2(-10f, -10f, 34f, 46f),
                Spawn = new Vec2(SpawnX, SpawnY),
                StartZone = "crater",
                GoalZone = "clearing"
            };

            // ---- Zones + pacing sawtooth (teach -> rest -> build -> climax) ----
            Zone(level, "crater", -8f, -8f, 16f, 14f, 0.15f, "teach", "");
            Zone(level, "approach", 8f, -4f, 8f, 11f, 0.35f, "combat", ""); // starts at crater rim x=8: no crater overlap (QC-07)
            Zone(level, "sanctuary", 10f, 8f, 12f, 10f, 0.10f, "rest", ResonanceFlag);
            Zone(level, "causeway", 0f, 14f, 10f, 4f, 0.50f, "combat", "");
            Zone(level, "clearing", -8f, 22f, 16f, 12f, 0.90f, "climax", "");

            Edge(level, "crater", "approach", "");
            Edge(level, "approach", "sanctuary", "");
            Edge(level, "sanctuary", "causeway", ResonanceFlag);
            Edge(level, "causeway", "clearing", "");

            // ---- Terraces / height bands ----
            Terrace(level, "terrace_sanctuary", 10f, 8f, 12f, 10f, 1);
            Terrace(level, "terrace_causeway", 0f, 14f, 10f, 4f, 1);
            Terrace(level, "terrace_clearing", -8f, 22f, 16f, 12f, 2);

            // ---- Stairs: only legal band changes ----
            Stair(level, "stairs_sanctuary", 14f, 4f, 2f, 4f, 0, 1, "y");
            Stair(level, "stairs_clearing", 0f, 18f, 2.4f, 4f, 1, 2, "y");

            // ---- Crater rim (band 0), NE gap is the only exit ----
            Prop(level, "crater_rim_s", -8f, -8f, 16f, 1f, 0, true, false, 2.2f, "wall");
            Prop(level, "crater_rim_w", -8f, -8f, 1f, 14f, 0, true, false, 2.2f, "wall");
            Prop(level, "crater_rim_nw", -8f, 5f, 10f, 1f, 0, true, false, 2.2f, "wall");
            Prop(level, "crater_rim_e", 7f, -8f, 1f, 10f, 0, true, false, 2.2f, "wall");
            Prop(level, "crater_heart", -0.6f, -0.6f, 1.2f, 1.2f, 0, true, true, 2.4f, "crystal"); // landmark cluster, declared 2.4u
            Prop(level, "crater_column_a", -5f, 2f, 0.8f, 0.8f, 0, true, true, 3.0f, "column");
            Prop(level, "crater_column_b", 3f, -5f, 0.8f, 0.8f, 0, true, true, 2.2f, "column");
            Prop(level, "crater_banner_a", 1.6f, 4.2f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "crater_banner_b", 5.4f, 4.2f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "crater_pool_a", -4.5f, -5.5f, 2.4f, 1.6f, 0, false, false, 0.05f, "pool");
            Prop(level, "crater_pool_b", 3.5f, 0.5f, 2.0f, 1.4f, 0, false, false, 0.05f, "pool");

            // ---- Approach corridor: guides east, then north to the stairs ----
            Prop(level, "approach_rubble_s", 9f, -2f, 2.5f, 1.2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "approach_rubble_n", 10f, 6.2f, 2f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "approach_column", 12f, 1f, 0.8f, 0.8f, 0, true, true, 3.0f, "column");
            Prop(level, "approach_banner", 13.2f, 3.2f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "approach_pool", 8.5f, 2.5f, 1.8f, 1.2f, 0, false, false, 0.05f, "pool");

            // ---- Sanctuary terrace retaining walls (tall: block both bands) ----
            Prop(level, "sanct_wall_s_west", 10f, 7.4f, 4f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "sanct_wall_s_east", 16f, 7.4f, 6f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "sanct_wall_e", 22f, 8f, 0.6f, 10f, 0, true, true, 1.6f, "wall");
            Prop(level, "sanct_wall_n", 10f, 18f, 12f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "sanct_wall_w", 9.4f, 8f, 0.6f, 6f, 0, true, true, 1.6f, "wall");
            Prop(level, "stairs_sanct_side_w", 13.4f, 4f, 0.6f, 4f, 0, true, true, 1.6f, "wall");
            Prop(level, "stairs_sanct_side_e", 16f, 4f, 0.6f, 4f, 0, true, true, 1.6f, "wall");

            // ---- Sanctuary interior: shrine is THE landmark ----
            Prop(level, "shrine", 17f, 14f, 2.4f, 1.6f, 1, true, true, 4.0f, "shrine");
            Prop(level, "sanct_column_sw", 12f, 10f, 0.7f, 0.7f, 1, true, true, 3.0f, "column");
            Prop(level, "sanct_column_se", 20f, 10f, 0.7f, 0.7f, 1, true, true, 3.0f, "column");
            Prop(level, "sanct_column_nw", 12f, 16f, 0.7f, 0.7f, 1, true, true, 3.0f, "column");
            Prop(level, "sanct_column_ne", 20f, 16f, 0.7f, 0.7f, 1, true, true, 3.0f, "column");
            Prop(level, "sanct_banner_a", 15.2f, 12.5f, 0.3f, 0.3f, 1, true, true, 2.8f, "banner");
            Prop(level, "sanct_banner_b", 19.6f, 12.5f, 0.3f, 0.3f, 1, true, true, 2.8f, "banner");
            Prop(level, "marker_nia", 15.5f, 10.5f, 0.5f, 0.5f, 1, false, false, 1.3f, "marker");
            Prop(level, "marker_maren", 18.5f, 10.5f, 0.5f, 0.5f, 1, false, false, 1.5f, "marker");

            // ---- Causeway (band 1) + resonance gate at its east mouth ----
            Prop(level, "cause_wall_s", 0f, 13.4f, 10f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "cause_wall_n", 2.4f, 18f, 7.6f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "cause_wall_w", -0.6f, 14f, 0.6f, 4f, 0, true, true, 1.6f, "wall");
            Prop(level, ResonanceGateId, 9.4f, 14f, 0.6f, 4f, 1, true, true, 2.6f, "gate");
            Prop(level, "cause_column", 5f, 15.6f, 0.7f, 0.7f, 1, true, true, 2.6f, "column");
            Prop(level, "cause_banner", 7.5f, 14.4f, 0.3f, 0.3f, 1, true, true, 2.8f, "banner");

            // ---- Clearing terrace (band 2) retaining walls ----
            Prop(level, "clear_wall_s_west", -8f, 21.4f, 8f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "clear_wall_s_east", 2.4f, 21.4f, 5.6f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "clear_wall_w", -8.6f, 22f, 0.6f, 12f, 0, true, true, 1.6f, "wall");
            Prop(level, "clear_wall_e", 8f, 22f, 0.6f, 12f, 0, true, true, 1.6f, "wall");
            Prop(level, "clear_wall_n", -8f, 34f, 16f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "stairs_clear_side_w", -0.6f, 18f, 0.6f, 4f, 0, true, true, 1.6f, "wall");
            Prop(level, "stairs_clear_side_e", 2.4f, 18f, 0.6f, 4f, 0, true, true, 1.6f, "wall");

            // ---- Clearing arena: corrupted battlefield remnant placeholder ----
            Prop(level, "remnant_boss", -1f, 29.5f, 2f, 2f, 2, true, true, 3.2f, "boss"); // home (0,30.5): stair-crest read, QC-04
            Prop(level, "clear_pillar_sw", -6f, 24f, 0.8f, 0.8f, 2, true, true, 3.0f, "column");
            Prop(level, "clear_pillar_se", 5.2f, 24f, 0.8f, 0.8f, 2, true, true, 3.0f, "column");
            Prop(level, "clear_pillar_nw", -6f, 32f, 0.8f, 0.8f, 2, true, true, 3.0f, "column");
            Prop(level, "clear_pillar_ne", 5.2f, 32f, 0.8f, 0.8f, 2, true, true, 3.0f, "column");
            Prop(level, "clear_pool_a", -4.5f, 27f, 2.4f, 1.6f, 2, false, false, 0.05f, "pool");
            Prop(level, "clear_pool_b", 3f, 27.5f, 2.2f, 1.5f, 2, false, false, 0.05f, "pool");

            return level;
        }

        private static void Prop(LevelDef level, string id, float x, float y, float w, float h,
                                 int band, bool blocking, bool tall, float heightUnits, string kind)
        {
            level.Props.Add(new PropDef(id, new Rect2(x, y, w, h), band, blocking, tall, heightUnits, kind));
        }

        private static void Terrace(LevelDef level, string id, float x, float y, float w, float h, int band)
        {
            level.Terraces.Add(new Terrace(id, new Rect2(x, y, w, h), band));
        }

        private static void Stair(LevelDef level, string id, float x, float y, float w, float h,
                                  int fromBand, int toBand, string axis)
        {
            level.Stairs.Add(new Stair(id, new Rect2(x, y, w, h), fromBand, toBand, axis == "x"));
        }

        private static void Zone(LevelDef level, string id, float x, float y, float w, float h,
                                 float intensity, string beat, string grantsFlag)
        {
            level.Zones.Add(new ZoneDef(id, new Rect2(x, y, w, h), intensity, beat, grantsFlag));
        }

        private static void Edge(LevelDef level, string from, string to, string requiresFlag)
        {
            level.Edges.Add(new EdgeDef(from, to, requiresFlag));
        }
    }
}
