using System;
using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Data
{
    /// <summary>
    /// Modular architecture kit (bible-gap ticket 2/5, 2026-12-26):
    /// prefab-equivalent piece definitions + placement / sorting /
    /// collision contract for pillars, stairs, doors, windows, roofs,
    /// floors, bridges, towers and ruined variants. Pure data + rules
    /// (no UnityEngine), mirroring the canonical manifest at
    /// Assets/Presentation/Production/Environment/ArchitectureKit/
    /// architecture_kit_manifest.json — Tools/validate_architecture_kit.py
    /// cross-checks the two so they cannot drift.
    ///
    /// WALLS ARE NOT DEFINED HERE. Wall runs / wall-connection pieces
    /// are owned by the separate modular-walls ticket; this kit only
    /// declares the socket contract wall pieces must mate with
    /// (SocketKind.WallRun / WallCorner, module grid below).
    ///
    /// Identity (doc 04 §4, hard): white = crystals only; purple =
    /// corruption (black-violet, cracked/glowing) or Elyra lining —
    /// never roofs/curtains/accents; red = telegraphs/gems/heraldic
    /// cross, muted brick roof material only within QC limits; navy =
    /// church banners/signage only, never roofs/walls/awnings. HD
    /// detailed-pixel tier: PPU 128, foot pivot (0.5, 0.02), binary
    /// alpha, point filter, no compression, declared world height per
    /// piece kind, effective density 110-240 px/unit. No placeholders:
    /// a piece without finished art is Status "art_needed" with a full
    /// art spec and NO sprite — placement of it fails loudly, exactly
    /// like the candidate-integration missing-art rule.
    ///
    /// Module grid: 1 ground unit = 1 module. Placement origins snap
    /// to 0.5u; footprint sizes are authored in 0.1u steps to the
    /// measured visual base (ProductionArt rule). door/stair clear width >= 1.2u (2x foot width,
    /// level_design metrics: Elyra foot 0.60x0.36, body 1.0x1.5).
    /// One height band = ElyraMetrics.HeightBandLift (0.85u render
    /// lift); stairs change exactly one band per flight.
    /// </summary>
    public enum ArchCategory
    {
        Pillar, Stairs, Door, Window, Roof, Floor, Bridge, Tower,
        Arch, Balustrade, House, WallSocketRef
    }

    public enum ArchCondition { Intact, Ruined, Corrupted }

    /// <summary>How a piece collides. Footprint is the ONLY collision
    /// shape (never sprite bounds); see CollisionWorld.Blocker.</summary>
    public enum ArchCollision
    {
        BlockingTall,   // blocks every height band (pillar, tower, house)
        BlockingBand,   // blocks only its own band (balustrade, low ruin)
        Walkable,       // floor / bridge deck / stair flight: no blocker
        PassThrough,    // arch / open door / gate: frame blocks, opening free
        Overhead,       // roof / window: no ground blocker, occluder rules
        None            // socket reference only
    }

    /// <summary>Sorting role. All ground-anchored pieces sort by
    /// IsoMath.SortingOrder(footprint centre, band) — the same key
    /// GreyboxLevelBuilder uses for props. Floors sit under actors;
    /// roofs/overhead pieces sort by their supporting wall line and
    /// must fade when Elyra is behind/under them (doc 04 §7).</summary>
    public enum ArchSorting { FootY, GroundDecal, OverheadFade, Background }

    /// <summary>Connection points. A socket mates only with the same
    /// kind on the facing edge (validator + CanMate enforce this);
    /// WallRun/WallCorner are the contract surface for the walls
    /// ticket — this kit never redefines wall geometry.</summary>
    public enum SocketKind
    {
        None, WallRun, WallCorner, PillarTop, PillarBase, StairTop,
        StairBottom, DoorOpening, WindowOpening, RoofEave, RoofRidge,
        BridgeEnd, TowerTop, FloorEdge
    }

    public sealed class ArchSocket
    {
        public SocketKind Kind;
        public string Edge;        // n|s|e|w|top|bottom
        public float OffsetUnits;  // along the edge from footprint min corner
        public ArchSocket(SocketKind kind, string edge, float offset)
        { Kind = kind; Edge = edge; OffsetUnits = offset; }
    }

    public sealed class ArchPiece
    {
        public string Id;
        public string Kingdom;     // west|south|east|north|center|shared
        public ArchCategory Category;
        public ArchCondition Condition;
        /// <summary>candidate | final | art_needed | external (walls).
        /// Maker status only; final requires independent QC (doc 04 §1).</summary>
        public string Status;
        public float FootprintW;   // ground units, 0.5u snapped
        public float FootprintH;
        public float DeclaredHeightUnits; // above foot pivot, HD tier
        public int PpuTier;               // 128 HD props; 48 only if declared
        public ArchCollision Collision;
        public ArchSorting Sorting;
        /// <summary>Resources/Production file (no extension) when art
        /// exists and is wired; "" for art_needed/external. Source of
        /// truth PNG lives under Presentation/Production/Environment/;
        /// the Resources copy must stay byte-identical (validator).</summary>
        public string ArtFile;
        public int ArtWidthPx;     // 0 when no art yet
        public int ArtHeightPx;
        public float HeightAbovePivotPx; // measured alpha content, pivot 0.02
        public readonly List<ArchSocket> Sockets = new List<ArchSocket>();
        public string Notes;

        public float EffectiveDensityPxPerUnit
        {
            get
            {
                // Ground tiles: density is px per footprint unit
                // (256px over a 2u diamond = 128), not per height.
                if (Category == ArchCategory.Floor)
                    return FootprintW > 0f ? ArtWidthPx / FootprintW : 0f;
                return DeclaredHeightUnits > 0f
                    ? HeightAbovePivotPx / DeclaredHeightUnits : 0f;
            }
        }
    }

    /// <summary>Per-kingdom architectural identity. West is fully
    /// kitted (Chapter 1); other kingdoms carry identity + spec-only
    /// anchor pieces until their chapters author art (concept first,
    /// doc 04 §10: one shared Threnos root, then divergence; mixed
    /// populations everywhere, never species-exclusive styling).</summary>
    public sealed class KingdomStyle
    {
        public string Id;
        public string Capital;
        public string Materials;
        public string Silhouette;
        public string Accents;
        public string Forbidden;
    }

    public static class ArchitectureKit
    {
        public const float ModuleUnits = 1.0f;
        public const float SnapUnits = 0.5f;
        public const float MinClearWidthUnits = 1.2f; // door/stair, 2x foot width
        public const int HdPpu = 128;
        public const float MinDensity = 110f;  // doc 04 §6 HD band
        public const float MaxDensity = 240f;

        public static readonly KingdomStyle[] Kingdoms =
        {
            new KingdomStyle { Id = "west", Capital = "Aldenmere (ruined, no king)",
                Materials = "white marble + warm cracked stone, timber-and-plaster village houses, muted brick/terracotta roof planes",
                Silhouette = "classical Threnos echo: columns, arches, gabled roofs, square watchtowers; battlefield ruins overgrown",
                Accents = "navy church banners with red cross (<=1 per village prop), gold only on sanctuary fittings, white crystal clusters",
                Forbidden = "purple roofs/cloth (reads corruption), navy roofs/walls, bright red decoration" },
            new KingdomStyle { Id = "south", Capital = "Kharum Gathering (no throne, no permanent capital)",
                Materials = "hide, woven reed, carved bone/wood, communal clay pots; seasonal, demountable",
                Silhouette = "low wide tents and story-fire circles, hunt-law posts; nothing monumental or permanent",
                Accents = "ochre/umber earth pigments, white crystal only as sanctuary crystal",
                Forbidden = "stone capitals/thrones, purple dye masses, navy church heraldry as decoration" },
            new KingdomStyle { Id = "east", Capital = "Karadun (terraced forge-city of guilds)",
                Materials = "dark basalt + dwarf-cut stone, iron/brass forge fittings, lift towers",
                Silhouette = "terraced tiers, squat buttressed towers, high gate toward dragon peaks (negotiated, never ruled)",
                Accents = "forge ember-orange glow in openings only, guild marks carved not painted bright",
                Forbidden = "white-marble classical orders (West/Threnos), purple crystal, red roofs" },
            new KingdomStyle { Id = "north", Capital = "Lirathen (frozen-lake archive-city)",
                Materials = "pale ice-stone, silvered timber, frost-etched glass; memory-keeper archives",
                Silhouette = "tall narrow spires and steep roofs shedding snow, arched archive windows",
                Accents = "pale silver-blue ice light (never on Elyra), white crystal sanctuary forms",
                Forbidden = "warm brick/terracotta, navy banners as decoration, purple ice (corruption only)" },
            new KingdomStyle { Id = "center", Capital = "Threnos (unclaimed ruin; ending: memorial garden)",
                Materials = "shared root: white marble, gold pantheon-shrine fittings, common road/bridge/sanctuary forms",
                Silhouette = "grandest classical orders, broken by the sacrifice; Garden Rows reclaiming it",
                Accents = "gold shrine fittings, white crystals; corruption black-violet where the entity touched it",
                Forbidden = "restored divine empire styling, faction team colours, purple crystal" },
        };

        private static ArchPiece P(string id, string kingdom, ArchCategory cat,
            ArchCondition cond, string status, float fw, float fh, float height,
            ArchCollision col, ArchSorting sort, string art, int aw, int ah,
            float hap, string notes, params ArchSocket[] sockets)
        {
            var p = new ArchPiece
            {
                Id = id, Kingdom = kingdom, Category = cat, Condition = cond,
                Status = status, FootprintW = fw, FootprintH = fh,
                DeclaredHeightUnits = height, PpuTier = HdPpu, Collision = col,
                Sorting = sort, ArtFile = art, ArtWidthPx = aw, ArtHeightPx = ah,
                HeightAbovePivotPx = hap, Notes = notes
            };
            p.Sockets.AddRange(sockets);
            return p;
        }

        private static ArchSocket S(SocketKind k, string edge, float off)
        { return new ArchSocket(k, edge, off); }

        /// <summary>West kit (Chapter 1) wired to existing HD art where
        /// present; missing pieces are art_needed specs, never
        /// placeholder sprites. Declared heights for wired pieces match
        /// ProductionArt's HD scale table where a key already exists
        /// (column 3.0, gate 3.2, briarford house 4.0); new declarations
        /// keep effective density inside 110-240 px/unit.</summary>
        public static readonly ArchPiece[] Pieces =
        {
            // ---- Pillars ----
            P("west_pillar_marble", "west", ArchCategory.Pillar, ArchCondition.Intact,
              "final", 0.8f, 0.8f, 3.0f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "marble_column_hd", 204, 544, 512f,
              "HD-10 final kind. Capital mates arch/roof-eave runs.",
              S(SocketKind.PillarBase, "bottom", 0.4f), S(SocketKind.PillarTop, "top", 0.4f)),
            P("west_pillar_marble_broken", "west", ArchCategory.Pillar, ArchCondition.Ruined,
              "candidate", 1.2f, 0.9f, 1.6f, ArchCollision.BlockingBand, ArchSorting.FootY,
              "marble_column_broken_hd", 404, 402, 382f,
              "Ruined variant: fallen drum at base widens footprint; climbable-height ruin, blocks own band only.",
              S(SocketKind.PillarBase, "bottom", 0.6f)),
            P("west_pillar_marble_corrupted", "west", ArchCategory.Pillar, ArchCondition.Corrupted,
              "art_needed", 0.8f, 0.8f, 3.0f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "", 0, 0, 0f,
              "Spec: marble_column_hd silhouette, black-violet corruption cracks/pool at base, NO purple crystal; canvas 204x544 @128, binary alpha.",
              S(SocketKind.PillarBase, "bottom", 0.4f), S(SocketKind.PillarTop, "top", 0.4f)),

            // ---- Stairs (one band per flight; Stair data in CollisionWorld) ----
            P("west_stairs_terrace", "west", ArchCategory.Stairs, ArchCondition.Intact,
              "candidate", 2.0f, 2.0f, 1.9f, ArchCollision.Walkable, ArchSorting.FootY,
              "terrace_stairs_hd", 403, 442, 367f,
              "Sanctuary terrace flight, +1 band. Placement must also author a Core Stair rect (From/To band, axis) — visual alone never lifts Elyra.",
              S(SocketKind.StairBottom, "s", 1.0f), S(SocketKind.StairTop, "n", 1.0f)),
            P("west_stairs_terrace_ne", "west", ArchCategory.Stairs, ArchCondition.Intact,
              "candidate", 2.0f, 2.0f, 1.9f, ArchCollision.Walkable, ArchSorting.FootY,
              "terrace_stairs_ne_hd", 403, 442, 367f,
              "NE-running mirror flight; same Stair-data rule.",
              S(SocketKind.StairBottom, "w", 1.0f), S(SocketKind.StairTop, "e", 1.0f)),
            P("west_stairs_ruined", "west", ArchCategory.Stairs, ArchCondition.Ruined,
              "art_needed", 2.0f, 2.0f, 1.9f, ArchCollision.Walkable, ArchSorting.FootY,
              "", 0, 0, 0f,
              "Spec: cracked/missing treads + vines, still traversable read (what looks walkable is walkable); canvas 403x442 @128. A blocked ruined flight must read blocked (rubble) and use BlockingBand instead — never invisible collision.",
              S(SocketKind.StairBottom, "s", 1.0f), S(SocketKind.StairTop, "n", 1.0f)),

            // ---- Doors / gates ----
            P("west_door_house_closed", "west", ArchCategory.Door, ArchCondition.Intact,
              "candidate", 1.0f, 0.5f, 2.2f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "alba_door_closed_hd", 246, 442, 421f,
              "Interior/exterior house door, closed state. Clear width 1.0u opening inside 1.2u frame module.",
              S(SocketKind.DoorOpening, "s", 0.5f), S(SocketKind.WallRun, "e", 0.25f), S(SocketKind.WallRun, "w", 0.25f)),
            P("west_door_house_open", "west", ArchCategory.Door, ArchCondition.Intact,
              "candidate", 1.0f, 0.5f, 2.2f, ArchCollision.PassThrough, ArchSorting.FootY,
              "alba_door_open_hd", 258, 442, 421f,
              "Open state of the same door; opening free, frame edges block via wall sockets.",
              S(SocketKind.DoorOpening, "s", 0.5f), S(SocketKind.WallRun, "e", 0.25f), S(SocketKind.WallRun, "w", 0.25f)),
            P("west_gate_marble_arch", "west", ArchCategory.Arch, ArchCondition.Intact,
              "final", 2.0f, 0.8f, 3.2f, ArchCollision.PassThrough, ArchSorting.FootY,
              "marble_gate_hd", 385, 544, 511f,
              "HD-10 final kind. Pass-through arch; resonance/checkpoint gating is a separate toggleable Blocker, never baked into the piece.",
              S(SocketKind.DoorOpening, "s", 1.0f), S(SocketKind.WallRun, "e", 0.4f), S(SocketKind.WallRun, "w", 0.4f)),
            P("west_gate_fence", "west", ArchCategory.Door, ArchCondition.Intact,
              "candidate", 1.5f, 0.5f, 1.6f, ArchCollision.PassThrough, ArchSorting.FootY,
              "fence_gate_hd", 351, 362, 289f,
              "Village fence gate; mates fence/wall runs at both posts.",
              S(SocketKind.DoorOpening, "s", 0.75f), S(SocketKind.WallRun, "e", 0.25f), S(SocketKind.WallRun, "w", 0.25f)),
            P("west_door_church_navy", "west", ArchCategory.Door, ArchCondition.Intact,
              "art_needed", 1.5f, 0.5f, 2.6f, ArchCollision.PassThrough, ArchSorting.FootY,
              "", 0, 0, 0f,
              "Spec: arched church door, navy panel + small red-cross heraldry only (navy <=10% opaque, red cross <=2%); canvas ~320x512 @128. Navy is signage, not a wall/roof colour.",
              S(SocketKind.DoorOpening, "s", 0.75f), S(SocketKind.WallRun, "e", 0.25f), S(SocketKind.WallRun, "w", 0.25f)),

            // ---- Windows (overhead: no ground blocker) ----
            P("west_window_shuttered", "west", ArchCategory.Window, ArchCondition.Intact,
              "art_needed", 1.0f, 0.5f, 1.4f, ArchCollision.Overhead, ArchSorting.OverheadFade,
              "", 0, 0, 0f,
              "Spec: timber shutters, warm interior glow slit (gold motes language, no red/purple glow); mounts on wall run at sill 1.2u; canvas ~256x320 @128. Night variant reuses night_window_pool_hd light pool as ground decal, not a second window.",
              S(SocketKind.WindowOpening, "s", 0.5f), S(SocketKind.WallRun, "n", 0.25f)),
            P("west_window_arched_church", "west", ArchCategory.Window, ArchCondition.Intact,
              "art_needed", 1.0f, 0.5f, 2.2f, ArchCollision.Overhead, ArchSorting.OverheadFade,
              "", 0, 0, 0f,
              "Spec: tall arched marble window, pale white-gold glass (Radiance language), thin navy tracery accent only; canvas ~256x512 @128.",
              S(SocketKind.WindowOpening, "s", 0.5f), S(SocketKind.WallRun, "n", 0.25f)),
            P("west_window_ruined", "west", ArchCategory.Window, ArchCondition.Ruined,
              "art_needed", 1.0f, 0.5f, 1.4f, ArchCollision.Overhead, ArchSorting.OverheadFade,
              "", 0, 0, 0f,
              "Spec: broken shutters/frame, vines through opening, dark interior (no glow = uninhabited read); canvas ~256x320 @128.",
              S(SocketKind.WindowOpening, "s", 0.5f), S(SocketKind.WallRun, "n", 0.25f)),

            // ---- Roofs (overhead fade; rooftop treatment was a doc 07 gap — this is the kit contract, art still owed) ----
            P("west_roof_gable", "west", ArchCategory.Roof, ArchCondition.Intact,
              "art_needed", 3.0f, 2.0f, 1.6f, ArchCollision.Overhead, ArchSorting.OverheadFade,
              "", 0, 0, 0f,
              "Spec: muted brick/terracotta tile planes only (<=35% opaque, never coral/telegraph red, doc 04 §4), ridge along long axis, eave overhang reads thickness; canvas ~640x512 @128, 3x2 module.",
              S(SocketKind.RoofEave, "s", 1.5f), S(SocketKind.RoofEave, "n", 1.5f), S(SocketKind.RoofRidge, "top", 1.5f)),
            P("west_roof_hip_tower", "west", ArchCategory.Roof, ArchCondition.Intact,
              "art_needed", 2.0f, 2.0f, 1.8f, ArchCollision.Overhead, ArchSorting.OverheadFade,
              "", 0, 0, 0f,
              "Spec: steep hip roof for square tower top (2x2 module), same brick limits; canvas ~512x512 @128.",
              S(SocketKind.TowerTop, "bottom", 1.0f), S(SocketKind.RoofRidge, "top", 1.0f)),
            P("west_roof_collapsed", "west", ArchCategory.Roof, ArchCondition.Ruined,
              "art_needed", 3.0f, 2.0f, 1.2f, ArchCollision.Overhead, ArchSorting.OverheadFade,
              "", 0, 0, 0f,
              "Spec: caved-in gable, exposed rafters, vines; interior visible = ruined read; canvas ~640x512 @128.",
              S(SocketKind.RoofEave, "s", 1.5f), S(SocketKind.RoofEave, "n", 1.5f)),

            // ---- Floors (walkable ground; sorting under actors) ----
            P("west_floor_floorboards", "west", ArchCategory.Floor, ArchCondition.Intact,
              "candidate", 2.0f, 1.0f, 0.5f, ArchCollision.Walkable, ArchSorting.GroundDecal,
              "tile_hd_floorboards", 256, 128, 123f,
              "Interior floor tile, 2:1 diamond; repeats on FloorEdge sockets. Tile-tier exception declared HD in manifest (doc 04 §6: tiles are PPU48 tier unless declared — this one is declared, density checked).",
              S(SocketKind.FloorEdge, "e", 0.5f), S(SocketKind.FloorEdge, "w", 0.5f), S(SocketKind.FloorEdge, "n", 1.0f), S(SocketKind.FloorEdge, "s", 1.0f)),
            P("west_floor_marble_sanctuary", "west", ArchCategory.Floor, ArchCondition.Intact,
              "art_needed", 2.0f, 1.0f, 0.5f, ArchCollision.Walkable, ArchSorting.GroundDecal,
              "", 0, 0, 0f,
              "Spec: HD white-marble sanctuary floor diamond matching shrine, gold inlay line only; canvas 256x128 @128. PPU48 tile_sanctuary_floor stays the rejected-tier fallback until this lands — do not mix tiers in one room.",
              S(SocketKind.FloorEdge, "e", 0.5f), S(SocketKind.FloorEdge, "w", 0.5f), S(SocketKind.FloorEdge, "n", 1.0f), S(SocketKind.FloorEdge, "s", 1.0f)),
            P("west_floor_cracked_ruin", "west", ArchCategory.Floor, ArchCondition.Ruined,
              "art_needed", 2.0f, 1.0f, 0.5f, ArchCollision.Walkable, ArchSorting.GroundDecal,
              "", 0, 0, 0f,
              "Spec: cracked marble, grass in seams, one corruption-stained variant edge (black-violet, pool language); canvas 256x128 @128.",
              S(SocketKind.FloorEdge, "e", 0.5f), S(SocketKind.FloorEdge, "w", 0.5f), S(SocketKind.FloorEdge, "n", 1.0f), S(SocketKind.FloorEdge, "s", 1.0f)),

            // ---- Bridges (deck walkable at its band; rails block band) ----
            P("west_bridge_stone_arch", "west", ArchCategory.Bridge, ArchCondition.Intact,
              "art_needed", 4.0f, 2.0f, 1.9f, ArchCollision.Walkable, ArchSorting.FootY,
              "", 0, 0, 0f,
              "Spec: Threnos-root stone arch bridge, 4u span x 2u deck (>=1.2u clear), balustrade rails as separate BlockingBand strips; deck band = terrace band at both ends, Stair/terrace data carries height; canvas ~768x512 @128.",
              S(SocketKind.BridgeEnd, "w", 1.0f), S(SocketKind.BridgeEnd, "e", 1.0f)),
            P("west_bridge_plank_ruined", "west", ArchCategory.Bridge, ArchCondition.Ruined,
              "art_needed", 3.0f, 1.5f, 1.2f, ArchCollision.Walkable, ArchSorting.FootY,
              "", 0, 0, 0f,
              "Spec: sagging plank span, rope rail one side; missing-plank gap must read before committing (deny visually, never invisible fall); canvas ~640x448 @128.",
              S(SocketKind.BridgeEnd, "w", 0.75f), S(SocketKind.BridgeEnd, "e", 0.75f)),

            // ---- Towers ----
            P("west_tower_watch", "west", ArchCategory.Tower, ArchCondition.Intact,
              "candidate", 2.0f, 2.0f, 4.3f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "veywatch_tower_hd", 361, 522, 500f,
              "Veywatch watchtower landmark (one landmark per area). TowerTop mates west_roof_hip_tower when roof art lands.",
              S(SocketKind.TowerTop, "top", 1.0f), S(SocketKind.WallRun, "s", 1.0f)),
            P("west_tower_ruined", "west", ArchCategory.Tower, ArchCondition.Ruined,
              "art_needed", 2.0f, 2.0f, 3.4f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "", 0, 0, 0f,
              "Spec: broken crown, exposed stair core, vines, navy banner remnant optional (<=10% navy); canvas ~384x512 @128. Battlefield landmark, background silhouette variant allowed at lower contrast.",
              S(SocketKind.TowerTop, "top", 1.0f), S(SocketKind.WallRun, "s", 1.0f)),

            // ---- Balustrade / terrace edge ----
            P("west_balustrade_broken", "west", ArchCategory.Balustrade, ArchCondition.Ruined,
              "candidate", 2.0f, 0.5f, 1.1f, ArchCollision.BlockingBand, ArchSorting.FootY,
              "terrace_balustrade_broken_hd", 314, 322, 233f,
              "Terrace edge rail; broken gap in art must align with a real gap in the blocker (split footprint), never invisible wall.",
              S(SocketKind.WallRun, "e", 0.25f), S(SocketKind.WallRun, "w", 0.25f)),
            P("west_balustrade_intact", "west", ArchCategory.Balustrade, ArchCondition.Intact,
              "art_needed", 2.0f, 0.5f, 1.1f, ArchCollision.BlockingBand, ArchSorting.FootY,
              "", 0, 0, 0f,
              "Spec: unbroken twin of terrace_balustrade_broken_hd, same canvas 314x322 @128 and palette.",
              S(SocketKind.WallRun, "e", 0.25f), S(SocketKind.WallRun, "w", 0.25f)),

            // ---- Houses (composite landmarks; kit pieces dress them) ----
            P("west_house_briarford", "west", ArchCategory.House, ArchCondition.Intact,
              "final", 3.0f, 1.7f, 4.0f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "briarford_house_hd", 472, 512, 496f,
              "HD-10 final kind; footprint matches ProductionArt authored 3.0x1.7.",
              S(SocketKind.DoorOpening, "s", 1.5f), S(SocketKind.RoofEave, "top", 1.5f)),
            P("west_house_alba", "west", ArchCategory.House, ArchCondition.Intact,
              "candidate", 3.0f, 1.7f, 3.8f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "alba_house_hd", 545, 482, 460f,
              "Alba's house; interior door/floor pieces above belong to this composite.",
              S(SocketKind.DoorOpening, "s", 1.5f), S(SocketKind.RoofEave, "top", 1.5f)),
            P("west_house_briarford_b", "west", ArchCategory.House, ArchCondition.Intact,
              "candidate", 3.0f, 1.7f, 3.8f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "briarford_house_b_hd", 504, 482, 460f,
              "Village house variant B (silhouette variety, same family).",
              S(SocketKind.DoorOpening, "s", 1.5f), S(SocketKind.RoofEave, "top", 1.5f)),
            P("west_mill_millow", "west", ArchCategory.House, ArchCondition.Intact,
              "candidate", 3.0f, 1.7f, 4.0f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "millow_mill_hd", 476, 502, 480f,
              "Millow mill landmark.",
              S(SocketKind.DoorOpening, "s", 1.5f), S(SocketKind.RoofEave, "top", 1.5f)),
            P("west_silo_millow", "west", ArchCategory.Tower, ArchCondition.Intact,
              "candidate", 1.5f, 1.5f, 4.0f, ArchCollision.BlockingTall, ArchSorting.FootY,
              "millow_silo_hd", 339, 502, 480f,
              "Silo: round tower-category store; no TowerTop roof socket (domed cap baked).",
              S(SocketKind.WallRun, "s", 0.75f)),

            // ---- Wall socket reference (external: modular-walls ticket) ----
            P("shared_wall_run_socket", "shared", ArchCategory.WallSocketRef, ArchCondition.Intact,
              "external", 2.0f, 0.5f, 1.55f, ArchCollision.None, ArchSorting.FootY,
              "", 0, 0, 0f,
              "CONTRACT ONLY: wall runs are 2.0u modules, 0.5u thick footprint, declared height 1.55u (marble_wall_hd scale table), sockets at both ends + corner. Geometry/art owned by modular-walls ticket; kit pieces mate via WallRun/WallCorner and must not redefine walls.",
              S(SocketKind.WallRun, "e", 0.25f), S(SocketKind.WallRun, "w", 0.25f), S(SocketKind.WallCorner, "e", 0.25f), S(SocketKind.WallCorner, "w", 0.25f)),
        };

        public static ArchPiece Find(string id)
        {
            for (int i = 0; i < Pieces.Length; i++)
                if (Pieces[i].Id == id) return Pieces[i];
            return null;
        }

        /// <summary>Snap a ground coordinate to the kit grid (0.5u).</summary>
        public static float Snap(float v)
        { return (float)Math.Round(v / SnapUnits) * SnapUnits; }

        /// <summary>Footprint rect for a placement whose footprint
        /// min corner sits at (x, y); rotated swaps W/H (NE runs).</summary>
        public static Rect2 FootprintAt(ArchPiece piece, float x, float y, bool rotated)
        {
            float w = rotated ? piece.FootprintH : piece.FootprintW;
            float h = rotated ? piece.FootprintW : piece.FootprintH;
            return new Rect2(Snap(x), Snap(y), w, h);
        }

        /// <summary>Collision contract: the Blocker a placement adds,
        /// or null for walkable/pass-through/overhead pieces. Stairs
        /// and bridge decks additionally need Core Stair/Terrace data
        /// authored by the level — the kit never fakes height.</summary>
        public static Blocker BlockerFor(string placementId, ArchPiece piece,
                                         float x, float y, bool rotated, int band)
        {
            if (piece.Collision != ArchCollision.BlockingTall &&
                piece.Collision != ArchCollision.BlockingBand)
                return null;
            return new Blocker(placementId, FootprintAt(piece, x, y, rotated),
                               band, piece.Collision == ArchCollision.BlockingTall);
        }

        /// <summary>Sorting contract: same foot-Y key as props/actors.
        /// GroundDecal floors sort 300 under the foot-Y key (under
        /// actors, over terrain); OverheadFade pieces sort by their
        /// footprint centre and fade when Elyra is behind them.</summary>
        public static int SortingOrderFor(ArchPiece piece, float x, float y,
                                          bool rotated, int band)
        {
            Rect2 fp = FootprintAt(piece, x, y, rotated);
            var centre = new Vec2(fp.X + fp.W * 0.5f, fp.Y + fp.H * 0.5f);
            int order = IsoMath.SortingOrder(centre, band);
            if (piece.Sorting == ArchSorting.GroundDecal) order -= 300;
            if (piece.Sorting == ArchSorting.Background) order = -950;
            return order;
        }

        /// <summary>Two sockets mate iff same kind on facing edges
        /// (n&lt;-&gt;s, e&lt;-&gt;w, top&lt;-&gt;bottom).</summary>
        public static bool CanMate(ArchSocket a, ArchSocket b)
        {
            if (a.Kind == SocketKind.None || a.Kind != b.Kind) return false;
            return (a.Edge == "n" && b.Edge == "s") ||
                   (a.Edge == "s" && b.Edge == "n") ||
                   (a.Edge == "e" && b.Edge == "w") ||
                   (a.Edge == "w" && b.Edge == "e") ||
                   (a.Edge == "top" && b.Edge == "bottom") ||
                   (a.Edge == "bottom" && b.Edge == "top");
        }

        /// <summary>Kit self-validation (also mirrored by the Python
        /// validator against the manifest + files on disk).</summary>
        public static List<string> Validate()
        {
            var errors = new List<string>();
            var ids = new HashSet<string>();
            var categories = new HashSet<ArchCategory>();
            bool hasRuined = false, hasCorrupted = false;
            for (int i = 0; i < Pieces.Length; i++)
            {
                ArchPiece p = Pieces[i];
                if (!ids.Add(p.Id)) errors.Add("duplicate id " + p.Id);
                categories.Add(p.Category);
                if (p.Condition == ArchCondition.Ruined) hasRuined = true;
                if (p.Condition == ArchCondition.Corrupted) hasCorrupted = true;
                if (p.Status != "candidate" && p.Status != "final" &&
                    p.Status != "art_needed" && p.Status != "external")
                    errors.Add(p.Id + ": bad status " + p.Status);
                // Placement ORIGINS snap to 0.5u; footprint sizes are
                // authored to the measured visual base (house 3.0x1.7,
                // pillar 0.8) in 0.1u steps so Elyra never bumps air.
                if (Math.Abs(p.FootprintW * 10f - Math.Round(p.FootprintW * 10f)) > 0.01f ||
                    Math.Abs(p.FootprintH * 10f - Math.Round(p.FootprintH * 10f)) > 0.01f)
                    errors.Add(p.Id + ": footprint not in 0.1u authored steps");
                if (p.PpuTier != HdPpu)
                    errors.Add(p.Id + ": kit pieces are HD tier 128, got " + p.PpuTier);
                bool wired = p.Status == "candidate" || p.Status == "final";
                if (wired && (p.ArtFile.Length == 0 || p.ArtWidthPx <= 0))
                    errors.Add(p.Id + ": wired status without art file");
                if (!wired && p.ArtFile.Length != 0)
                    errors.Add(p.Id + ": art_needed/external must carry no sprite (no placeholder)");
                if (wired && (p.EffectiveDensityPxPerUnit < MinDensity ||
                              p.EffectiveDensityPxPerUnit > MaxDensity))
                    errors.Add(p.Id + ": density " +
                        p.EffectiveDensityPxPerUnit.ToString("0") +
                        " outside 110-240 px/unit");
                if ((p.Category == ArchCategory.Door ||
                     p.Category == ArchCategory.Stairs ||
                     p.Category == ArchCategory.Bridge) &&
                    Math.Min(p.FootprintW, p.FootprintH) < 0.5f)
                    errors.Add(p.Id + ": passage footprint too thin");
                if (p.Sockets.Count == 0)
                    errors.Add(p.Id + ": no sockets declared");
            }
            ArchCategory[] required =
            {
                ArchCategory.Pillar, ArchCategory.Stairs, ArchCategory.Door,
                ArchCategory.Window, ArchCategory.Roof, ArchCategory.Floor,
                ArchCategory.Bridge, ArchCategory.Tower
            };
            for (int i = 0; i < required.Length; i++)
                if (!categories.Contains(required[i]))
                    errors.Add("kit missing category " + required[i]);
            if (!hasRuined) errors.Add("kit missing ruined variants");
            if (!hasCorrupted) errors.Add("kit missing corrupted variant");
            if (Kingdoms.Length != 5)
                errors.Add("kingdom styles != 5 (west/south/east/north/center)");
            return errors;
        }
    }
}
