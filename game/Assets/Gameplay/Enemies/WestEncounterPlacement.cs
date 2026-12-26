// West encounter placement (level design, QC-01/QC-02 2026-12-26).
// Placement only: roles/homes/zones. Enemy art, stats and behaviour live
// in EnemyRole/EnemyBrain/EnemyPricing; this file decides WHERE the
// authored packs stand so the intensity sawtooth is real instead of
// labelled. One line per home, fixed argument order, so
// Tools/validate_west_map.py can parse and prove:
//   Add(packs, "pack_id", "zone_id", EnemyRole.X, x, y);
// Rules the validator enforces (level_design + encounters merge):
// - every pack is a standard pack (threat 8-12, <=6 live, <=2 same
//   answer, <=1 support/summoner) so EncounterComposer accepts it;
// - no home inside its aggro range + 1.5u of spawn or the open-road
//   banner shrine respawn (teach zone must not aggro on spawn, QC-01);
//   the first-sanctuary respawn is sanctuary-zone no-aggro, so its
//   margin is aggro range only (exits west/east stay clear; the south
//   stairs foot is the authored pre-sanctuary combine fight);
// - packs are separated by more than the sum of their aggro ranges, so
//   only one pack's attack-token pool can ever engage at once (Ch.1
//   single-attacker rule stays structural across packs);
// - every combat zone at intensity >= 0.30 holds a pack, except the
//   causeway (authored build beat: gate reveal -> boss, no attrition
//   fight in the 4u corridor) and the clearing (boss arena).
// Teach sequence (spine pack): 1 Swarm east of crater_heart (introduce,
// cannot reach spawn) -> Swarm + 2 FrontLine in approach (develop) ->
// Shield at the stairs foot (combine, flank answer before sanctuary).
// Optional pockets guard their secrets (graves crystal, corruption
// front) and the post-boss vista approach; the banner-road pocket sits
// on the shrine->sanctuary shortcut desire line (risk route, QC-03).
using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Gameplay.Enemies
{
    /// <summary>One authored pack: stable id, owning zone, role+homes.</summary>
    public sealed class WestPack
    {
        public string Id;
        public string ZoneId;
        public readonly List<EnemyRole> Roles = new List<EnemyRole>();
        public readonly List<Vec2> Homes = new List<Vec2>();
    }

    public static class WestEncounterPlacement
    {
        public static List<WestPack> Build()
        {
            var packs = new List<WestPack>();

            // Spine teach/develop/combine (crater 0.15 -> approach 0.35).
            Add(packs, "spine_teach", "crater", EnemyRole.Swarm, 5.2f, 1.8f);
            Add(packs, "spine_teach", "approach", EnemyRole.Swarm, 9.8f, 0.2f);
            Add(packs, "spine_teach", "approach", EnemyRole.FrontLine, 12f, -2.2f);
            Add(packs, "spine_teach", "approach", EnemyRole.FrontLine, 11.8f, 2.2f);
            Add(packs, "spine_teach", "approach", EnemyRole.Shield, 9.2f, 4.2f);

            // Banner road ambush pocket (0.30) on the shortcut desire
            // line south of the east-west leg; Rusher dash answer here.
            Add(packs, "banner_road_ambush", "banner_road", EnemyRole.FrontLine, 34f, 3f);
            Add(packs, "banner_road_ambush", "banner_road", EnemyRole.FrontLine, 32.5f, 5f);
            Add(packs, "banner_road_ambush", "banner_road", EnemyRole.Rusher, 36.5f, 5.5f);
            Add(packs, "banner_road_ambush", "banner_road", EnemyRole.Swarm, 34.8f, 1.8f);
            Add(packs, "banner_road_ambush", "banner_road", EnemyRole.Swarm, 35f, 8.2f);

            // Graves secret guard (0.45): east graves, around the glint
            // crystal; south road through the gates stays the safe line
            // until the east gate.
            Add(packs, "graves_secret_guard", "graves", EnemyRole.Shield, 15f, -33f);
            Add(packs, "graves_secret_guard", "graves", EnemyRole.FrontLine, 12f, -40f);
            Add(packs, "graves_secret_guard", "graves", EnemyRole.Rusher, 17f, -42f);
            Add(packs, "graves_secret_guard", "graves", EnemyRole.Swarm, 15.5f, -41f);
            Add(packs, "graves_secret_guard", "graves", EnemyRole.Swarm, 10f, -35f);

            // Corruption front optional danger (0.75): Caster interrupt
            // answer behind Shield + Swarm screen, pools as cover reads.
            Add(packs, "corruption_front_guard", "corruption_front", EnemyRole.Caster, -45f, 46.5f);
            Add(packs, "corruption_front_guard", "corruption_front", EnemyRole.Shield, -41f, 41f);
            Add(packs, "corruption_front_guard", "corruption_front", EnemyRole.Swarm, -48f, 38f);
            Add(packs, "corruption_front_guard", "corruption_front", EnemyRole.Swarm, -37.5f, 43f);

            // Aldenmere approach (0.55): Bruiser bait answer south of
            // the vista precinct; drop landing (0,36) stays clear so
            // the post-boss exit never aggros on landing.
            Add(packs, "aldenmere_approach_guard", "aldenmere_approach", EnemyRole.Bruiser, 12f, 42f);
            Add(packs, "aldenmere_approach_guard", "aldenmere_approach", EnemyRole.FrontLine, 8f, 44.5f);
            Add(packs, "aldenmere_approach_guard", "aldenmere_approach", EnemyRole.Swarm, 15f, 44f);
            Add(packs, "aldenmere_approach_guard", "aldenmere_approach", EnemyRole.Swarm, 10f, 39.5f);

            return packs;
        }

        private static void Add(List<WestPack> packs, string packId,
                                string zoneId, EnemyRole role, float x, float y)
        {
            WestPack pack = null;
            for (int i = 0; i < packs.Count; i++)
                if (packs[i].Id == packId) { pack = packs[i]; break; }
            if (pack == null)
            {
                pack = new WestPack { Id = packId, ZoneId = zoneId };
                packs.Add(pack);
            }
            pack.Roles.Add(role);
            pack.Homes.Add(new Vec2(x, y));
        }
    }
}
