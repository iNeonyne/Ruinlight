using Eclipsia.Core;

namespace Eclipsia.Data
{
    /// <summary>
    /// Bigger West region greybox (placeholder only: no production art, no
    /// dialogue, no publish/APK). Starts from Gate1ALevel.Build() so the
    /// crater -> sanctuary -> clearing Ch.1 opening, spawn, Dawnbrand
    /// resonance gate and remnant boss keep working exactly, then expands
    /// the ground to 128x128 and authors the West around it: banner road
    /// east to Briarford (SE) and Veywatch Post (E/NE), Millow (W/SW),
    /// Aldenmere approach (N/NE, locked gate vista only — the Gate-Widow
    /// is Ch.2, no boss here), battlefield graves (S, optional secret),
    /// corruption front (NW, optional danger/secret) and connective wilds.
    /// Authored layout, no random scatter: roads are banner pairs + rubble
    /// edges with >= 4u corridors, one tall landmark silhouette per
    /// sub-area, POI roughly every 30s of travel at run 5.2u/s (legs here
    /// are far shorter). Flat band 0 outside the opening (correctness over
    /// height; Briarford terrace deferred).
    ///
    /// Encounter placement lives in Gameplay/Enemies/
    /// WestEncounterPlacement.cs (QC-01/QC-02): teach-safe spine pack,
    /// banner/graves/corruption/aldenmere pockets, validator-proved
    /// spawn/respawn aggro margins and pack separation. Road read is
    /// PlaceholderVisualMap road centrelines (banner pairs + tile
    /// ribbon), not zone-rect checker.
    ///
    /// Scope ledger (eclipsia_game_dev caps): sanctuaries 2 used of West
    /// cap 3/region (first sanctuary + banner road shrine); settlements
    /// 3 used of &lt;=4/region (Briarford, Millow, Veywatch Post); bosses
    /// 1 existing remnant, 0 new; enemy families 0 new; production assets
    /// 0 (greybox placeholder props only; every kind now renders a
    /// placeholder sprite by zone/kind via PlaceholderVisualMap -
    /// houses per settlement, dead trees, purple corruption crystals,
    /// wall/fence segments, zone tiles - still placeholder, not art).
    ///
    /// Exits opened without breaking Ch.1:
    ///  1. Sanctuary east wall -> banner road: wall split around a 4u gap
    ///     with authored stairs down band 1 -> 0 (stairs_sanctuary_east).
    ///  2. Clearing north wall -> Aldenmere road: 4u gap in the band-2
    ///     retaining wall. Physically this is a one-way terrace DROP
    ///     (band 2 -> 0): ascending a band without stairs is impassable
    ///     under the HeightField band rule, so the clearing stays enterable
    ///     only via the causeway stairs behind the resonance gate.
    ///     Graph edge clearing -> aldenmere_approach requires flag
    ///     "remnant_broken", granted ONLY on boss defeat
    ///     (GreyboxBootstrap boss-clear -> ElyraController.
    ///     GrantRemnantBroken; GameSaveSession reconciles it with the
    ///     cleared-remnant save state). No zone grants it: entering the
    ///     clearing grants nothing (Gate1A and WestMap clearing both
    ///     grant ""). The controller enforces no-climb/drop-only band
    ///     changes (height rise without stairs slides along the edge);
    ///     Tools/validate_west_map.py BFS-proves the same band rule.
    ///  4. Aldenmere vista precinct is sealed pre-boss (route audit
    ///     2026-12-26): the approach road stays explorable in Ch.1
    ///     (approach only, Gate-Widow is Ch.2), but the vista itself —
    ///     the post-boss drop's payoff — sits in a walled precinct whose
    ///     only entry is the checkpoint gate "gate_aldenmere_checkpoint",
    ///     keyed to remnant_broken. Without it the vista was reachable
    ///     pre-boss via Veywatch/corruption and the locked city gate
    ///     could simply be walked around to the spires behind it; the
    ///     gate line now runs pylon-to-precinct-wall so the city side
    ///     stays unreachable in Ch.1. Wired: GrantRemnantBroken (boss
    ///     defeat / cleared-save restore) disables the checkpoint
    ///     gate's movement blocker and the bootstrap disables its sight
    ///     blocker, same pattern as the resonance gate; the validator
    ///     BFS-proves sealed pre-boss / open post-boss.
    ///  3. Crater SW rim -> Millow road: rim segments replaced leaving a
    ///     corner breach flanked by rubble/banners.
    /// The Dawnbrand resonance gate remains the only way crater -> boss.
    ///
    /// Authoring format is one line per item, fixed argument order, so
    /// Tools/validate_west_map.py can parse this file + Gate1ALevel.cs and
    /// BFS-prove walkability headlessly (same convention as Gate 1A):
    ///   Prop(level, "id", x, y, w, h, band, blocking, tall, height, "kind")
    ///   Stair(level, "id", x, y, w, h, fromBand, toBand, "x"|"y")
    ///   Zone(level, "id", x, y, w, h, intensity, "beat", "grantsFlag")
    ///   Edge(level, "from", "to", "requiresFlag")
    ///   Poi(level, "id", "Name", "kind", x, y, "zoneId")
    ///   RemoveProp(level, "id")
    /// </summary>
    public static class WestMapLevel
    {
        public const string RegionId = "west";
        public const string RemnantBrokenFlag = "remnant_broken";
        // Vista precinct checkpoint: blocker disabled on remnant_broken
        // (boss defeat), same wiring pattern as Gate1ALevel.ResonanceGateId.
        public const string AldenmereCheckpointGateId = "gate_aldenmere_checkpoint";

        public static LevelDef Build()
        {
            LevelDef level = Gate1ALevel.Build();
            level.Id = "west_region_greybox";
            level.GroundBounds = new Rect2(-64f, -64f, 128f, 128f);
            // Spawn, StartZone (crater) and GoalZone (clearing) unchanged.

            // ---- Open the enclosed opening (see header) ----
            RemoveProp(level, "sanct_wall_e");
            RemoveProp(level, "clear_wall_n");
            RemoveProp(level, "crater_rim_s");
            RemoveProp(level, "crater_rim_w");
            // No SetGrantsFlag: remnant_broken is boss-defeat only.

            // Reverse graph edges for the opening (physically two-way;
            // causeway return still passes the resonance gate).
            Edge(level, "approach", "crater", "");
            Edge(level, "sanctuary", "approach", "");
            Edge(level, "causeway", "sanctuary", "dawnbrand_resonance");
            Edge(level, "clearing", "causeway", "");

            // ---- Zones + intensity sawtooth (rest villages between roads,
            // optional corruption peak NW; west_wilds added last so its
            // full-bounds rect is the ZoneAt fallback for connective wilds)
            Zone(level, "banner_road", 22f, -20f, 30f, 44f, 0.30f, "combat", "");
            Zone(level, "briarford", 32f, -44f, 22f, 22f, 0.10f, "rest", "");
            Zone(level, "millow", -54f, -42f, 24f, 24f, 0.15f, "rest", "");
            Zone(level, "veywatch", 34f, 24f, 22f, 18f, 0.20f, "rest", ""); // starts at south fence y=24: no banner_road overlap (QC-07)
            Zone(level, "aldenmere_approach", -16f, 38f, 50f, 24f, 0.55f, "combat", "");
            Zone(level, "graves", -8f, -48f, 28f, 20f, 0.45f, "combat", "");
            Zone(level, "corruption_front", -58f, 26f, 32f, 32f, 0.75f, "combat", "");
            Zone(level, "west_wilds", -64f, -64f, 128f, 128f, 0.25f, "combat", ""); // connective traversal; authored pockets live in the named combat zones (QC-02)

            // ---- Edges: both ways unless gated / one-way drop ----
            Edge(level, "sanctuary", "banner_road", "");
            Edge(level, "banner_road", "sanctuary", "");
            Edge(level, "banner_road", "briarford", "");
            Edge(level, "briarford", "banner_road", "");
            Edge(level, "banner_road", "veywatch", "");
            Edge(level, "veywatch", "banner_road", "");
            Edge(level, "veywatch", "aldenmere_approach", "");
            Edge(level, "aldenmere_approach", "veywatch", "");
            Edge(level, "clearing", "aldenmere_approach", "remnant_broken");
            Edge(level, "crater", "west_wilds", "");
            Edge(level, "west_wilds", "crater", "");
            Edge(level, "approach", "west_wilds", "");
            Edge(level, "west_wilds", "approach", "");
            Edge(level, "west_wilds", "banner_road", "");
            Edge(level, "banner_road", "west_wilds", "");
            Edge(level, "west_wilds", "millow", "");
            Edge(level, "millow", "west_wilds", "");
            Edge(level, "west_wilds", "briarford", "");
            Edge(level, "briarford", "west_wilds", "");
            Edge(level, "west_wilds", "veywatch", "");
            Edge(level, "veywatch", "west_wilds", "");
            Edge(level, "west_wilds", "aldenmere_approach", "");
            Edge(level, "aldenmere_approach", "west_wilds", "");
            Edge(level, "west_wilds", "graves", "");
            Edge(level, "graves", "west_wilds", "");
            Edge(level, "west_wilds", "corruption_front", "");
            Edge(level, "corruption_front", "west_wilds", "");
            Edge(level, "millow", "graves", "");
            Edge(level, "graves", "millow", "");
            Edge(level, "graves", "briarford", "");
            Edge(level, "briarford", "graves", "");
            Edge(level, "millow", "corruption_front", "");
            Edge(level, "corruption_front", "millow", "");
            Edge(level, "corruption_front", "aldenmere_approach", "");
            Edge(level, "aldenmere_approach", "corruption_front", "");

            // ---- POIs (17): opening, settlements, shrine, secrets, roads
            Poi(level, "awakening_crater", "Awakening Crater", "landmark", 2f, -3f, "crater");
            Poi(level, "sanctuary_awakening", "First Sanctuary", "sanctuary", 16f, 12f, "sanctuary");
            Poi(level, "remnant_clearing", "Remnant Clearing", "boss", 0f, 27f, "clearing");
            Poi(level, "banner_road_east", "Banner Road East", "road", 34f, 13f, "banner_road");
            Poi(level, "sanctuary_banner_road", "Banner Road Shrine", "sanctuary", 38.15f, -6.2f, "banner_road"); // aligned to shrine prop east face: west-side touch (35.2,-6.2) is within the 3u rest radius; respawn just east of the prop
            Poi(level, "banner_road_south", "Banner Road South", "road", 42f, -16f, "banner_road");
            Poi(level, "briarford", "Briarford", "village", 42f, -30f, "briarford");
            Poi(level, "veywatch_road", "Veywatch Road", "road", 42f, 22f, "banner_road");
            Poi(level, "veywatch_post", "Veywatch Post", "village", 44f, 30f, "veywatch");
            Poi(level, "millow_road", "Millow Road", "road", -24f, -18f, "west_wilds");
            Poi(level, "millow", "Millow", "village", -42f, -30f, "millow");
            Poi(level, "south_graves_road", "South Graves Road", "road", -18f, -38f, "west_wilds");
            Poi(level, "graves_secret", "Battlefield Graves", "secret", 6f, -38f, "graves");
            Poi(level, "west_wilds_spire", "West Wilds Ruin Spire", "ruin", -30f, 8f, "west_wilds");
            Poi(level, "corruption_front_secret", "Corruption Front", "secret", -44f, 42f, "corruption_front");
            Poi(level, "aldenmere_road", "Aldenmere Road", "road", 0f, 44f, "aldenmere_approach");
            Poi(level, "aldenmere_gate_vista", "Aldenmere Gate Vista", "landmark", 16f, 50f, "aldenmere_approach");

            // ---- Region edge: boundary walls/cliffs, no gaps, authored
            // as one segment per 32u streaming cell. A single 128u wall
            // is owned by its centre cell (CellPartition centre rule), so
            // at a map corner its owner sits >1 load ring away and the
            // wall visual would pop out while still in camera view;
            // per-cell segments keep every segment's owner within the
            // load ring of any cell it intersects (validator-proved).
            Prop(level, "west_edge_n_0", -64f, 63f, 32f, 1f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_n_1", -32f, 63f, 32f, 1f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_n_2", 0f, 63f, 32f, 1f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_n_3", 32f, 63f, 32f, 1f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_s_0", -64f, -64f, 32f, 1f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_s_1", -32f, -64f, 32f, 1f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_s_2", 0f, -64f, 32f, 1f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_s_3", 32f, -64f, 32f, 1f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_w_0", -64f, -63f, 1f, 31.5f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_w_1", -64f, -31.5f, 1f, 31.5f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_w_2", -64f, 0f, 1f, 31.5f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_w_3", -64f, 31.5f, 1f, 31.5f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_e_0", 63f, -63f, 1f, 31.5f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_e_1", 63f, -31.5f, 1f, 31.5f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_e_2", 63f, 0f, 1f, 31.5f, 0, true, true, 3.5f, "wall");
            Prop(level, "west_edge_e_3", 63f, 31.5f, 1f, 31.5f, 0, true, true, 3.5f, "wall");

            // ---- Exit 1: sanctuary east gap + stairs down to banner road
            Stair(level, "stairs_sanctuary_east", 22.6f, 11f, 4f, 4f, 1, 0, "x");
            Prop(level, "sanct_wall_e_south", 22f, 8f, 0.6f, 3f, 0, true, true, 1.6f, "wall");
            Prop(level, "sanct_wall_e_north", 22f, 15f, 0.6f, 3f, 0, true, true, 1.6f, "wall");
            Prop(level, "stairs_sanct_e_side_s", 22.6f, 10.4f, 4f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "stairs_sanct_e_side_n", 22.6f, 15f, 4f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "banner_sanct_east_a", 27.2f, 10.2f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_sanct_east_b", 27.2f, 15.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            // Causeway decision point read from the terrace: signpost at
            // the west mouth + north mate for the causeway banner, so
            // sanctuary->causeway->boss and the post-boss return both
            // read as a banner pair, not a single flag.
            Prop(level, "signpost_sanct_west", 11.2f, 13.6f, 0.3f, 0.3f, 1, true, true, 1.9f, "signpost");
            Prop(level, "cause_banner_north", 7.5f, 17.2f, 0.3f, 0.3f, 1, true, true, 2.8f, "banner");

            // ---- Exit 2: clearing north gap (one-way band-2 drop) ----
            Prop(level, "clear_wall_n_west", -8f, 34f, 6f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "clear_wall_n_east", 2f, 34f, 6f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "banner_clear_north_a", -3.2f, 35.6f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_clear_north_b", 2.9f, 35.6f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_clear_north", 4f, 36.2f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            // Arena reads from inside (QC-04): signpost west of the
            // north gap telegraphs the one-way drop before commitment;
            // banner pair flanking the stair crest + SE signpost mark
            // the south return (post-boss route to sanctuary/Briarford)
            // so the drop is not the only legible exit.
            Prop(level, "signpost_clear_north_inside", -3.2f, 32.8f, 0.3f, 0.3f, 2, true, true, 1.9f, "signpost");
            Prop(level, "banner_clear_south_a", -1.8f, 23.2f, 0.3f, 0.3f, 2, true, true, 2.8f, "banner");
            Prop(level, "banner_clear_south_b", 3.8f, 23.2f, 0.3f, 0.3f, 2, true, true, 2.8f, "banner");
            Prop(level, "signpost_clear_south", 6.2f, 23f, 0.3f, 0.3f, 2, true, true, 1.9f, "signpost");

            // ---- Exit 3: crater SW rim breach -> Millow road ----
            Prop(level, "crater_rim_s_east", -3f, -8f, 11f, 1f, 0, true, false, 2.2f, "wall");
            Prop(level, "crater_rim_w_north", -8f, -3f, 1f, 9f, 0, true, false, 2.2f, "wall");
            Prop(level, "rubble_crater_sw_a", -3.6f, -9.6f, 1.8f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_crater_sw_b", -9.6f, -3.6f, 1f, 1.8f, 0, true, false, 0.9f, "rubble");
            Prop(level, "banner_crater_sw_a", -6.2f, -11f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_crater_sw_b", -11f, -6.2f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_crater_sw", -12.5f, -9.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");

            // ---- Banner road: east-west leg (y=13) to the north-south
            // spine (x=42, Briarford <-> Veywatch), banner pairs + rubble
            Prop(level, "banner_road_e_a", 31f, 10.4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_road_e_b", 31f, 15.4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_road_e_c", 37f, 10.4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_road_e_d", 37f, 15.4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "rubble_road_e_a", 34f, 16.6f, 2f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_road_e_b", 34f, 9.4f, 2f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "signpost_banner_fork", 39.2f, 16.4f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "tree_road_e_a", 29f, 18.5f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_road_e_b", 36f, 7.5f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "bush_banner_road", 33.65f, 18.9f, 0.9f, 0.6f, 0, true, false, 1.15f, "bush");
            Prop(level, "banner_spine_n_a", 39f, 18f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_spine_n_b", 45f, 18f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_spine_mid_a", 39f, 6f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_spine_mid_b", 45f, 6f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_spine_m_a", 39f, -4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_spine_m_b", 45f, -4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_spine_s_a", 39f, -14f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_spine_s_b", 45f, -14f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "rubble_spine_a", 45.6f, -2f, 1f, 2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_spine_b", 38.4f, -20f, 1f, 2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "tree_spine_a", 47f, 10f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_spine_b", 37f, 0f, 0.8f, 0.8f, 0, true, true, 3f, "tree");

            // ---- Banner road shrine (2nd sanctuary, greybox only) ----
            Prop(level, "shrine_banner_road", 35.5f, -7f, 2.4f, 1.6f, 0, true, true, 4f, "shrine");
            Prop(level, "column_shrine_road_a", 35.5f, -3.8f, 0.7f, 0.7f, 0, true, true, 3f, "column");
            Prop(level, "column_shrine_road_b", 35.5f, -9.2f, 0.7f, 0.7f, 0, true, true, 3f, "column");
            Prop(level, "banner_shrine_road_a", 38.6f, -9.4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_shrine_road_b", 38.6f, -3.2f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_shrine_road", 44.6f, -8.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            // Shortcut desire line shrine -> sanctuary east stairs
            // (QC-03 runback legibility): banner pair at its midpoint.
            // The banner-road ambush pocket guards this line by design.
            Prop(level, "banner_shortcut_a", 35.2f, 5.2f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_shortcut_b", 30.6f, 2.1f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");

            // ---- Briarford (SE village, rest; Sister Alba first-meal
            // place — marker only, no dialogue). Landmark: banner tower.
            Prop(level, "briar_fence_n_w", 33f, -22.5f, 7f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "briar_fence_n_e", 44f, -22.5f, 9f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "briar_fence_w_n", 32.5f, -36f, 0.5f, 13.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "briar_fence_w_s", 32.5f, -44f, 0.5f, 4f, 0, true, false, 1.1f, "wall");
            Prop(level, "briar_fence_e", 53f, -44f, 0.5f, 21.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "briar_fence_s", 33f, -44.5f, 20f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "house_briar_a", 34.75f, -34.35f, 3f, 1.7f, 0, true, true, 4f, "house"); // HD house visual base ~3.7u wide; footprint shrunk centre-preserved (was 4.5x3, bumping into air)
            Prop(level, "house_briar_b", 34.5f, -28.35f, 3f, 1.7f, 0, true, true, 4f, "house");
            Prop(level, "house_briar_c", 48f, -35.1f, 3f, 1.7f, 0, true, true, 4f, "house");
            Prop(level, "house_briar_d", 47.75f, -28.35f, 3f, 1.7f, 0, true, true, 4f, "house");
            Prop(level, "house_briar_e", 37f, -42.45f, 3f, 1.7f, 0, true, true, 4f, "house");
            Prop(level, "house_briar_f", 46f, -42.45f, 3f, 1.7f, 0, true, true, 4f, "house");
            Prop(level, "column_briar_tower", 37f, -25f, 1f, 1f, 0, true, true, 6f, "column");
            Prop(level, "marker_alba", 44.5f, -27.5f, 0.5f, 0.5f, 0, false, false, 1.3f, "marker");
            Prop(level, "signpost_briarford", 39.2f, -24f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "rubble_briar_stall_a", 45.2f, -33.6f, 2.2f, 1.2f, 0, true, true, 3.2f, "stall"); // id kept stable; kind stall (HD 3.2u, visual base ~2.7u wide)
            Prop(level, "rubble_briar_stall_b", 38.7f, -33.6f, 2.2f, 1.2f, 0, true, true, 3.2f, "stall");
            Prop(level, "tree_briar_a", 50f, -25f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_briar_b", 35f, -41.5f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            // Ch1 HD PASS props (declared scale table in
            // ProductionArt; Elyra 1.5u): village well on the plaza
            // street centre (bypass both sides), briar bush by the
            // gate signpost. Footprints are their collision.
            Prop(level, "well_briarford", 38.7f, -30.5f, 1.6f, 1.2f, 0, true, true, 2.8f, "well"); // HD well visual ~2.1u wide; centre-preserved shrink (was 1.8x1.8)
            Prop(level, "bush_briarford_gate", 36.35f, -23.7f, 0.9f, 0.6f, 0, true, false, 1.15f, "bush"); // bush declared 1.15u (below Elyra 1.5u), visual ~1.1u wide
            Prop(level, "banner_briar_gate_a", 39.4f, -21f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_briar_gate_b", 44.4f, -21f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");

            // ---- Veywatch Post (E/NE church post; Captain Vey marker
            // only). Landmark: watch tower column + shrine.
            Prop(level, "vey_fence_s_w", 36f, 24f, 4f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "vey_fence_s_e", 44f, 24f, 8f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "vey_fence_w_s", 35.5f, 24f, 0.5f, 8f, 0, true, false, 1.1f, "wall");
            Prop(level, "vey_fence_w_n", 35.5f, 36f, 0.5f, 5f, 0, true, false, 1.1f, "wall");
            Prop(level, "vey_fence_n", 36f, 41f, 16f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "vey_fence_e", 52f, 24f, 0.5f, 17f, 0, true, false, 1.1f, "wall");
            Prop(level, "house_vey_a", 48.9f, 26f, 1.7f, 3f, 0, true, true, 3.2f, "house"); // env house visual ~3.2u wide; centre-preserved shrink, authored orientation kept
            Prop(level, "house_vey_b", 39.2f, 37.75f, 2.6f, 1.5f, 0, true, true, 3.2f, "house");
            Prop(level, "house_vey_c", 46.2f, 38.15f, 2.6f, 1.5f, 0, true, true, 3.2f, "house");
            Prop(level, "shrine_veywatch", 46.5f, 32.5f, 2f, 1.4f, 0, true, true, 3.5f, "shrine");
            Prop(level, "column_veywatch_tower", 49.5f, 35.5f, 1.2f, 1.2f, 0, true, true, 6.5f, "column");
            Prop(level, "marker_vey", 44.8f, 28.5f, 0.5f, 0.5f, 0, false, false, 1.5f, "marker");
            Prop(level, "banner_vey_gate_a", 39.4f, 22.8f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_vey_gate_b", 44.4f, 22.8f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_veywatch", 39f, 27f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "tree_vey_a", 37f, 26f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_vey_b", 50f, 30.5f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "rubble_vey_a", 41f, 33f, 1.6f, 1f, 0, true, false, 0.9f, "rubble");
            // Veywatch -> Aldenmere approach road (west-northwest)
            Prop(level, "banner_vey_road_a", 31f, 33f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_vey_road_b", 29f, 38.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_vey_road_c", 23f, 40f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_vey_road_d", 21f, 45.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_vey_road", 27f, 35.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "rubble_vey_road", 25f, 37f, 1.8f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "tree_vey_road", 33f, 42f, 0.8f, 0.8f, 0, true, true, 3f, "tree");

            // ---- Millow road (crater SW -> Millow east gate) ----
            Prop(level, "banner_millow_road_a", -15f, -9.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_millow_road_b", -17.5f, -15.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_millow_road_c", -22f, -14.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_millow_road_d", -25f, -19.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_millow_road_e", -29f, -20.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_millow_road_f", -29f, -27.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_millow_road", -21f, -20.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "rubble_millow_road_a", -18f, -11f, 1.8f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_millow_road_b", -27f, -16f, 1.8f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "tree_millow_road_a", -13f, -18f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_millow_road_b", -26f, -11f, 0.8f, 0.8f, 0, true, true, 3f, "tree");

            // ---- Millow (W/SW village; Tomas Reed local, marker only).
            // Landmark: mill tower column. Gates: east (crater + graves
            // roads), north (corruption road).
            Prop(level, "millow_fence_n_w", -53f, -19.5f, 9f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "millow_fence_n_e", -40f, -19.5f, 9f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "millow_fence_s", -53f, -41.5f, 22f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "millow_fence_w", -53.5f, -41f, 0.5f, 22f, 0, true, false, 1.1f, "wall");
            Prop(level, "millow_fence_e_s", -30.5f, -41f, 0.5f, 1f, 0, true, false, 1.1f, "wall");
            Prop(level, "millow_fence_e_mid", -30.5f, -36f, 0.5f, 10f, 0, true, false, 1.1f, "wall");
            Prop(level, "millow_fence_e_n", -30.5f, -22f, 0.5f, 3f, 0, true, false, 1.1f, "wall");
            Prop(level, "house_millow_a", -50.25f, -35.1f, 3f, 1.7f, 0, true, true, 3.2f, "house"); // env house visual ~3.8u wide; centre-preserved shrink
            Prop(level, "house_millow_b", -50.5f, -28.1f, 3f, 1.7f, 0, true, true, 3.2f, "house");
            Prop(level, "house_millow_c", -50.25f, -23.35f, 3f, 1.7f, 0, true, true, 3.2f, "house");
            Prop(level, "house_millow_d", -36.5f, -22.45f, 3f, 1.7f, 0, true, true, 3.2f, "house");
            Prop(level, "column_millow_tower", -47f, -22.5f, 1.2f, 1.2f, 0, true, true, 6.5f, "column");
            Prop(level, "marker_tomas", -39.5f, -28.5f, 0.5f, 0.5f, 0, false, false, 1.4f, "marker");
            Prop(level, "signpost_millow", -33f, -27.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "rubble_millow_stall_a", -44.3f, -33.6f, 2.2f, 1.2f, 0, true, true, 3.2f, "stall");
            Prop(level, "rubble_millow_stall_b", -38.3f, -33.6f, 2.2f, 1.2f, 0, true, true, 3.2f, "stall");
            Prop(level, "tree_millow_a", -34f, -39f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_millow_b", -49f, -20.5f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "banner_millow_gate_a", -44.6f, -17.8f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_millow_gate_b", -39.8f, -17.8f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");

            // ---- South road (Millow -> graves -> Briarford, y=-38) ----
            Prop(level, "banner_south_road_a", -24f, -35f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_south_road_b", -24f, -41f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_south_road_c", -12f, -35f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_south_road_d", -12f, -41f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_south_road_e", 24f, -35f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_south_road_f", 24f, -41f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_south_road", -17f, -34.8f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "tree_south_road_a", -28f, -33f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_south_road_b", 28f, -42.5f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "bush_south_road", 20.15f, -34.4f, 0.9f, 0.6f, 0, true, false, 1.15f, "bush");

            // ---- Battlefield graves (S, optional secret). Landmark:
            // graves shrine; secret glint crystal east of the road.
            Prop(level, "graves_fence_n", -6f, -28.5f, 24f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "graves_fence_s", -6f, -47.5f, 24f, 0.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "graves_fence_w_n", -6.5f, -36f, 0.5f, 7.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "graves_fence_w_s", -6.5f, -47f, 0.5f, 7f, 0, true, false, 1.1f, "wall");
            Prop(level, "graves_fence_e_n", 18f, -36f, 0.5f, 7.5f, 0, true, false, 1.1f, "wall");
            Prop(level, "graves_fence_e_s", 18f, -47f, 0.5f, 7f, 0, true, false, 1.1f, "wall");
            Prop(level, "grave_a", 0f, -33f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_b", 3f, -33f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_c", 9f, -33f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_d", 12f, -33f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_e", 1.5f, -30.5f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_f", 10.5f, -30.5f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_g", 0f, -44f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_h", 4f, -44f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_i", 8f, -44f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_j", 12f, -44f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "grave_k", 2f, -41.5f, 0.6f, 1f, 0, true, false, 0.8f, "grave");
            Prop(level, "shrine_graves", 5.2f, -33f, 1.6f, 1.2f, 0, true, true, 3f, "shrine");
            Prop(level, "crystal_graves_secret", 13.65f, -36.65f, 0.4f, 0.4f, 0, true, false, 0.7f, "crystal"); // secret glint: small crystal key 0.7u, not the 2.4u landmark cluster
            Prop(level, "marker_graves_secret", 6f, -35.8f, 0.5f, 0.5f, 0, false, false, 0.7f, "marker"); // secret glint marker, same small 0.7u crystal
            Prop(level, "tree_graves_a", -4f, -31f, 0.8f, 0.8f, 0, true, true, 3.6f, "tree");
            Prop(level, "tree_graves_b", 16f, -44.5f, 0.8f, 0.8f, 0, true, true, 3.6f, "tree");
            Prop(level, "signpost_graves_w", -8f, -34.8f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "signpost_graves_e", 20f, -34.8f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            // War wagon HD landmark: abandoned supply wagon in the
            // open south-centre of the graves field (off the road
            // line, clear of grave rows/shrine/secret crystal).
            Prop(level, "wagon_graves", 8.3f, -41.55f, 2.4f, 1.3f, 0, true, true, 3.2f, "wagon"); // HD wagon visual ~3.1u wide; centre-preserved shrink (was 3x1.8)

            // ---- North road (Millow -> corruption front, x=-42) ----
            Prop(level, "banner_north_road_a", -45.5f, -8f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_north_road_b", -38.8f, -8f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_north_road_c", -45.5f, 4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_north_road_d", -38.8f, 4f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_north_road_e", -45.5f, 16f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_north_road_f", -38.8f, 16f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_north_road_g", -45.5f, 28f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_north_road_h", -38.8f, 28f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_north_road", -38.5f, -13f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "rubble_north_road_a", -46f, 10f, 1f, 2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_north_road_b", -37.5f, 22f, 1f, 2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "tree_north_road_a", -48f, -2f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_north_road_b", -35f, 10f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_north_road_c", -49f, 20f, 0.8f, 0.8f, 0, true, true, 3f, "tree");

            // ---- Corruption front (NW, optional danger/secret; pools
            // are hazard visual only). Landmark: corrupted spire column.
            Prop(level, "pool_corruption_a", -50f, 39f, 4f, 3f, 0, false, false, 0.05f, "pool");
            Prop(level, "pool_corruption_b", -41f, 44.5f, 4f, 3f, 0, false, false, 0.05f, "pool");
            Prop(level, "pool_corruption_c", -39f, 36f, 3f, 2f, 0, false, false, 0.05f, "pool");
            Prop(level, "pool_corruption_d", -52f, 46f, 3f, 2.5f, 0, false, false, 0.05f, "pool");
            Prop(level, "crystal_corruption_a", -47f, 45f, 0.8f, 0.8f, 0, true, true, 2.6f, "crystal");
            Prop(level, "crystal_corruption_b", -40f, 40f, 0.8f, 0.8f, 0, true, true, 2.6f, "crystal");
            Prop(level, "crystal_corruption_c", -51f, 35f, 0.8f, 0.8f, 0, true, true, 2.6f, "crystal");
            Prop(level, "column_corruption_spire", -44.7f, 48f, 1.4f, 1.4f, 0, true, true, 7f, "column");
            Prop(level, "rubble_corruption_a", -48f, 33f, 2.5f, 1.2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_corruption_b", -36f, 42f, 1.2f, 2.5f, 0, true, false, 0.9f, "rubble");
            Prop(level, "tree_corruption_a", -53f, 41f, 0.8f, 0.8f, 0, true, true, 3.6f, "tree");
            Prop(level, "tree_corruption_b", -35f, 50f, 0.8f, 0.8f, 0, true, true, 3.6f, "tree");
            Prop(level, "signpost_corruption", -38f, 33.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");

            // ---- Aldenmere approach (N/NE): north road from corruption
            // front + clearing drop, locked gate vista (approach only,
            // Gate-Widow is Ch.2 — no boss). Landmark: gate pylons/spires.
            Prop(level, "banner_alden_road_a", -30f, 41f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_alden_road_b", -30f, 47f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_alden_road_c", -20f, 41f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_alden_road_d", -20f, 47f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_alden_road_e", -10f, 41f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_alden_road_f", -10f, 47f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_alden_road_w", -17f, 48.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "rubble_alden_road_a", -25f, 48f, 2f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_alden_road_b", -14f, 39.5f, 2f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "tree_alden_road_a", -24f, 52f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_alden_road_b", -6f, 50f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "banner_clear_road_a", -3f, 40f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_clear_road_b", 2.7f, 40f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_vista_road_a", 7f, 45.5f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_vista_road_b", 13f, 45.8f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "signpost_alden_vista", 12f, 47.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "column_alden_ruin_a", 5f, 52f, 0.9f, 0.9f, 0, true, true, 4.5f, "column");
            Prop(level, "column_alden_ruin_b", 24f, 50f, 0.9f, 0.9f, 0, true, true, 5f, "column");
            // Vista precinct cordon (see header exit 4): marble walls
            // x4..28 / y48..north edge, checkpoint gate is the only
            // entry; city gate line runs pylon-to-wall so the locked
            // gate cannot be walked around. Signpost stays outside.
            Prop(level, "vista_wall_s_west", 4f, 48f, 10f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "vista_wall_s_east", 18f, 48f, 10f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "vista_wall_w", 4f, 48f, 0.6f, 15f, 0, true, true, 1.6f, "wall");
            Prop(level, "vista_wall_e", 27.4f, 48f, 0.6f, 15f, 0, true, true, 1.6f, "wall");
            Prop(level, "gate_aldenmere_checkpoint", 14f, 48f, 4f, 0.6f, 0, true, true, 2.6f, "gate");
            Prop(level, "vista_gate_wall_west", 4.6f, 54f, 6.2f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "vista_gate_wall_east", 21.2f, 54f, 6.2f, 0.6f, 0, true, true, 1.6f, "wall");
            Prop(level, "gate_aldenmere_vista", 12f, 54f, 8f, 0.8f, 0, true, true, 3f, "gate");
            Prop(level, "column_vista_pylon_w", 10.8f, 53.5f, 1f, 1f, 0, true, true, 6f, "column");
            Prop(level, "column_vista_pylon_e", 20.2f, 53.5f, 1f, 1f, 0, true, true, 6f, "column");
            Prop(level, "column_vista_spire_a", 14f, 58f, 1.2f, 1.2f, 0, true, true, 7f, "column");
            Prop(level, "column_vista_spire_b", 18f, 59f, 1.2f, 1.2f, 0, true, true, 8f, "column");
            Prop(level, "column_vista_spire_c", 11f, 60f, 0.9f, 0.9f, 0, true, true, 5.5f, "column");
            Prop(level, "rubble_vista_a", 13f, 52f, 1.8f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_vista_b", 19f, 51.5f, 1.8f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "banner_vista_a", 13.2f, 49f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");
            Prop(level, "banner_vista_b", 18.6f, 49f, 0.3f, 0.3f, 0, true, true, 2.8f, "banner");

            // ---- West wilds: ruin spire landmark + authored clusters
            // (trees/ruins/pools off-road; no random scatter) ----
            Prop(level, "column_wilds_spire", -32.7f, 9.3f, 1.4f, 1.4f, 0, true, true, 7f, "column");
            Prop(level, "column_wilds_ruin_a", -28f, 13f, 0.9f, 0.9f, 0, true, true, 4f, "column");
            Prop(level, "column_wilds_ruin_b", -35.5f, 5f, 0.9f, 0.9f, 0, true, true, 3.2f, "column");
            Prop(level, "column_wilds_ruin_c", -30f, 16f, 0.8f, 0.8f, 0, true, true, 2.4f, "column");
            Prop(level, "rubble_wilds_ruin_a", -34f, 13f, 2f, 1.2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_wilds_ruin_b", -27f, 6f, 1.8f, 1f, 0, true, false, 0.9f, "rubble");
            Prop(level, "signpost_wilds_spire", -28.5f, 10.5f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");
            Prop(level, "tree_wilds_a", -20f, 28f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_b", -23f, 24f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_c", -17f, 22f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_d", -28f, -34f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_e", -20f, -28f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_f", 16f, -18f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_g", 24f, -8f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_h", 28f, 28f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_i", 54f, -14f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_j", 56f, 8f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_k", 0f, -56f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_l", 28f, -54f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_m", -24f, -54f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_n", 54f, 46f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_o", -56f, -20f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "tree_wilds_p", -56f, 14f, 0.8f, 0.8f, 0, true, true, 3f, "tree");
            Prop(level, "rubble_wilds_a", 18f, -26f, 2.2f, 1.2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_wilds_b", 52f, 18f, 2f, 1.2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_wilds_c", -14f, -52f, 2.4f, 1.2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "rubble_wilds_d", 34f, 54f, 2f, 1.2f, 0, true, false, 0.9f, "rubble");
            Prop(level, "pool_wilds_a", -18f, 34f, 2.6f, 1.8f, 0, false, false, 0.05f, "pool");
            Prop(level, "pool_wilds_b", 54f, -34f, 2.4f, 1.6f, 0, false, false, 0.05f, "pool");
            Prop(level, "pool_wilds_c", -34f, -52f, 3f, 2f, 0, false, false, 0.05f, "pool");
            Prop(level, "column_wilds_east_ruin", 55f, 44f, 1f, 1f, 0, true, true, 5f, "column");
            Prop(level, "column_wilds_south_ruin", 12f, -55f, 0.9f, 0.9f, 0, true, true, 4f, "column");
            Prop(level, "crystal_wilds_a", -55f, -44f, 0.8f, 0.8f, 0, true, true, 2.4f, "crystal"); // landmark cluster, declared 2.4u
            Prop(level, "signpost_wilds_east", 50f, -2f, 0.3f, 0.3f, 0, true, true, 1.9f, "signpost");

            return level;
        }

        private static void Prop(LevelDef level, string id, float x, float y, float w, float h,
                                 int band, bool blocking, bool tall, float heightUnits, string kind)
        {
            level.Props.Add(new PropDef(id, new Rect2(x, y, w, h), band, blocking, tall, heightUnits, kind));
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

        private static void Poi(LevelDef level, string id, string name, string kind,
                                float x, float y, string zoneId)
        {
            level.Pois.Add(new PoiDef(id, name, kind, new Vec2(x, y), zoneId));
        }

        private static void RemoveProp(LevelDef level, string id)
        {
            level.Props.RemoveAll(p => p.Id == id);
        }

    }
}
