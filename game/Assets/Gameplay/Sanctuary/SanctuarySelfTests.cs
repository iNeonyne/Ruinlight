// Framework-free self-tests for sanctuary rules. Call RunAll() from an
// EditMode test, a debug menu, or any headless harness; empty = pass.
// Covers: discover-once, rest heal/respawn-point, fast-travel gating
// matrix, death return (sanctuary + fallback), save sync round-trip.
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Save;

namespace Eclipsia.Gameplay.Sanctuary
{
    public static class SanctuarySelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            DiscoverOnce(failures);
            RestHealsAndSetsRespawn(failures);
            FastTravelGating(failures);
            DeathReturnsToLastSanctuary(failures);
            DeathBeforeAnySanctuaryUsesFallback(failures);
            SaveSyncRoundTrip(failures);
            UnknownIdsAreSafe(failures);
            RestCanHoldRespawn(failures);
            return failures;
        }

        private static SanctuaryService TwoSanctuaries()
        {
            var service = new SanctuaryService();
            service.Register(new SanctuaryDef("sanctuary", "western_battlefield", new Vec2(16f, 13f)));
            service.Register(new SanctuaryDef("millow_shrine", "western_battlefield", new Vec2(40f, 8f)));
            service.Register(new SanctuaryDef("sealed_shrine", "western_battlefield", new Vec2(60f, 8f))
            {
                FastTravelEnabled = false,
            });
            return service;
        }

        private static void DiscoverOnce(List<string> f)
        {
            SanctuaryService s = TwoSanctuaries();
            int events = 0;
            s.Discovered += id => events++;
            Check(f, "first discover true", s.Discover("sanctuary"));
            Check(f, "second discover false", !s.Discover("sanctuary"));
            Check(f, "discover event once", events == 1);
            Check(f, "is discovered", s.IsDiscovered("sanctuary"));
            Check(f, "other not discovered", !s.IsDiscovered("millow_shrine"));
        }

        private static void RestHealsAndSetsRespawn(List<string> f)
        {
            SanctuaryService s = TwoSanctuaries();
            var health = new HealthState(1000);
            health.AddShield(100);
            health.ApplyDamage(450); // shield eats 100, HP 1000 -> 650
            RestResult rest = s.Rest("sanctuary", health);
            Check(f, "rest result", rest != null && rest.SanctuaryId == "sanctuary");
            Check(f, "rest newly discovered", rest != null && rest.NewlyDiscovered);
            Check(f, "rest heals to full", health.CurrentHp == 1000);
            Check(f, "rest clears shield", health.ShieldHp == 0);
            Check(f, "rest healed amount", rest != null && rest.HealedAmount == 350);
            Check(f, "rest sets respawn point", s.LastSanctuaryId == "sanctuary");
            Check(f, "rest requests autosave", rest != null && rest.AutosaveRequested);
            RestResult again = s.Rest("sanctuary", health);
            Check(f, "re-rest not newly discovered", again != null && !again.NewlyDiscovered);
        }

        private static void FastTravelGating(List<string> f)
        {
            SanctuaryService s = TwoSanctuaries();
            var health = new HealthState(1000);
            s.Rest("sanctuary", health);

            Check(f, "travel to undiscovered refused",
                s.TryFastTravel("sanctuary", "millow_shrine", false, health).Refusal ==
                FastTravelRefusal.NotDiscovered);
            Check(f, "travel to unknown refused",
                s.TryFastTravel("sanctuary", "nowhere", false, health).Refusal ==
                FastTravelRefusal.UnknownSanctuary);
            Check(f, "travel from nowhere refused",
                s.TryFastTravel("", "sanctuary", false, health).Refusal ==
                FastTravelRefusal.NotAtSanctuary);
            Check(f, "travel to self refused",
                s.TryFastTravel("sanctuary", "sanctuary", false, health).Refusal ==
                FastTravelRefusal.SameSanctuary);

            s.Discover("millow_shrine");
            s.Discover("sealed_shrine");
            Check(f, "travel in combat refused",
                s.TryFastTravel("sanctuary", "millow_shrine", true, health).Refusal ==
                FastTravelRefusal.InCombat);
            Check(f, "travel to sealed shrine refused",
                s.TryFastTravel("sanctuary", "sealed_shrine", false, health).Refusal ==
                FastTravelRefusal.TravelDisabledHere);

            health.ApplyDamage(400);
            FastTravelResult ok = s.TryFastTravel("sanctuary", "millow_shrine", false, health);
            Check(f, "travel succeeds", ok.Success && ok.Destination != null &&
                                        ok.Destination.Id == "millow_shrine");
            Check(f, "travel arrival heals", health.CurrentHp == 1000);
            Check(f, "travel moves respawn point", s.LastSanctuaryId == "millow_shrine");
            Check(f, "travel requests autosave", ok.AutosaveRequested);
        }

        private static void DeathReturnsToLastSanctuary(List<string> f)
        {
            SanctuaryService s = TwoSanctuaries();
            var health = new HealthState(1000);
            s.Rest("sanctuary", health);
            s.Discover("millow_shrine");
            s.TryFastTravel("sanctuary", "millow_shrine", false, health);

            health.ApplyDamage(5000); // dead
            Check(f, "dead before respawn", health.IsDead);
            RespawnPlan plan = s.OnDeath(health, new Vec2(-3f, -3f));
            Check(f, "respawn at last sanctuary", plan.SanctuaryId == "millow_shrine" &&
                                                  !plan.UsedFallbackSpawn);
            Check(f, "respawn position", plan.Position.Equals(new Vec2(40f, 8f)));
            Check(f, "respawn revives full", health.CurrentHp == 1000 && !health.IsDead);
            Check(f, "death counted", plan.Deaths == 1 && s.Deaths == 1);
            Check(f, "respawn requests autosave", plan.AutosaveRequested);
        }

        private static void DeathBeforeAnySanctuaryUsesFallback(List<string> f)
        {
            SanctuaryService s = TwoSanctuaries();
            var health = new HealthState(1000);
            health.ApplyDamage(5000);
            RespawnPlan plan = s.OnDeath(health, new Vec2(-3f, -3f));
            Check(f, "fallback spawn used", plan.UsedFallbackSpawn && plan.SanctuaryId == null);
            Check(f, "fallback position", plan.Position.Equals(new Vec2(-3f, -3f)));
            Check(f, "fallback revives full", health.CurrentHp == 1000);
        }

        private static void SaveSyncRoundTrip(List<string> f)
        {
            SanctuaryService s = TwoSanctuaries();
            var health = new HealthState(1000);
            s.Rest("sanctuary", health);
            s.Discover("millow_shrine");
            health.ApplyDamage(5000);
            s.OnDeath(health, new Vec2(-3f, -3f));

            var data = SaveData.NewGame();
            s.ApplyToSave(data);
            Check(f, "save data valid", data.IsValid());
            Check(f, "save last sanctuary", data.LastSanctuaryId == "sanctuary");
            Check(f, "save deaths", data.Deaths == 1);
            Check(f, "save discovered sorted",
                data.DiscoveredSanctuaryIds.Count == 2 &&
                data.DiscoveredSanctuaryIds[0] == "millow_shrine" &&
                data.DiscoveredSanctuaryIds[1] == "sanctuary");

            // Through the real serializer, then into a fresh service.
            SaveParseResult parsed = SaveSerializer.Deserialize(SaveSerializer.Serialize(data));
            Check(f, "save roundtrip parses", parsed.Status == SaveParseStatus.Ok);
            SanctuaryService restored = TwoSanctuaries();
            restored.LoadFromSave(parsed.Data);
            Check(f, "restored discovered", restored.IsDiscovered("sanctuary") &&
                                            restored.IsDiscovered("millow_shrine"));
            Check(f, "restored last sanctuary", restored.LastSanctuaryId == "sanctuary");
            Check(f, "restored deaths", restored.Deaths == 1);
            var health2 = new HealthState(1000);
            health2.ApplyDamage(5000);
            RespawnPlan plan = restored.OnDeath(health2, new Vec2(-3f, -3f));
            Check(f, "restored respawn works", plan.SanctuaryId == "sanctuary");
        }

        private static void UnknownIdsAreSafe(List<string> f)
        {
            SanctuaryService s = TwoSanctuaries();
            var health = new HealthState(1000);
            Check(f, "rest unknown null", s.Rest("nowhere", health) == null);
            Check(f, "discover unknown false", !s.Discover("nowhere"));
            Check(f, "discover null false", !s.Discover(null));

            // Save from content this build does not register yet: kept,
            // death falls back instead of crashing or erasing progress.
            var data = SaveData.NewGame();
            data.LastSanctuaryId = "future_shrine";
            data.DiscoveredSanctuaryIds = new List<string> { "future_shrine" };
            s.LoadFromSave(data);
            health.ApplyDamage(5000);
            RespawnPlan plan = s.OnDeath(health, new Vec2(-3f, -3f));
            Check(f, "unregistered last sanctuary falls back", plan.UsedFallbackSpawn);
            var back = SaveData.NewGame();
            s.ApplyToSave(back);
            Check(f, "future discovered id preserved",
                back.DiscoveredSanctuaryIds.Contains("future_shrine"));
        }

        // QC-03: rest can heal/discover without moving the respawn
        // point (banner shrine before the remnant is broken).
        private static void RestCanHoldRespawn(List<string> f)
        {
            SanctuaryService s = TwoSanctuaries();
            var health = new HealthState(1000);
            s.Rest("sanctuary", health);
            health.ApplyDamage(400);
            RestResult held = s.Rest("millow_shrine", health,
                                     moveRespawn: false);
            Check(f, "held rest heals", health.CurrentHp == 1000);
            Check(f, "held rest discovers", s.IsDiscovered("millow_shrine"));
            Check(f, "held rest reports not moved",
                held != null && !held.RespawnMoved);
            Check(f, "held rest keeps respawn",
                s.LastSanctuaryId == "sanctuary");
            RestResult moved = s.Rest("millow_shrine", health);
            Check(f, "normal rest moves respawn",
                moved != null && moved.RespawnMoved
                && s.LastSanctuaryId == "millow_shrine");
            // First-ever rest always sets respawn, hold or not.
            SanctuaryService fresh = TwoSanctuaries();
            RestResult first = fresh.Rest("millow_shrine", health,
                                          moveRespawn: false);
            Check(f, "first rest sets respawn despite hold",
                first != null && first.RespawnMoved
                && fresh.LastSanctuaryId == "millow_shrine");
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }
    }
}
