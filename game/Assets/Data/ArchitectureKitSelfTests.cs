using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Data
{
    /// <summary>Pure headless checks for the modular architecture kit:
    /// completeness (pillars/stairs/doors/windows/roofs/floors/bridges/
    /// towers + ruined/corrupted), HD density band, snap grid, socket
    /// mating, collision/sorting contract, no-placeholder rule.
    /// Returns failure strings; empty list = pass.</summary>
    public static class ArchitectureKitSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            failures.AddRange(ArchitectureKit.Validate());

            // Snap grid.
            if (ArchitectureKit.Snap(1.24f) != 1.0f ||
                ArchitectureKit.Snap(1.26f) != 1.5f ||
                ArchitectureKit.Snap(-0.74f) != -0.5f)
                failures.Add("snap grid broken");

            // Footprint + rotation.
            ArchPiece stairs = ArchitectureKit.Find("west_stairs_terrace");
            Rect2 fp = ArchitectureKit.FootprintAt(stairs, 3.24f, 5.0f, false);
            if (fp.X != 3.0f || fp.W != 2.0f || fp.H != 2.0f)
                failures.Add("stairs footprint wrong: " + fp.X + "," + fp.W + "x" + fp.H);
            ArchPiece bal = ArchitectureKit.Find("west_balustrade_broken");
            Rect2 rot = ArchitectureKit.FootprintAt(bal, 0f, 0f, true);
            if (rot.W != 0.5f || rot.H != 2.0f)
                failures.Add("rotated footprint wrong");

            // Collision contract: pillar blocks all bands, balustrade
            // own band only, stairs/floor/roof add no blocker.
            ArchPiece pillar = ArchitectureKit.Find("west_pillar_marble");
            Blocker pb = ArchitectureKit.BlockerFor("p1", pillar, 0f, 0f, false, 0);
            if (pb == null || !pb.BlocksBand(0) || !pb.BlocksBand(2))
                failures.Add("pillar must block every band");
            Blocker bb = ArchitectureKit.BlockerFor("b1", bal, 0f, 0f, false, 1);
            if (bb == null || bb.BlocksBand(0) || !bb.BlocksBand(1))
                failures.Add("balustrade must block own band only");
            if (ArchitectureKit.BlockerFor("s1", stairs, 0f, 0f, false, 0) != null)
                failures.Add("stairs must not add a blocker (Stair data carries height)");
            ArchPiece roof = ArchitectureKit.Find("west_roof_gable");
            if (ArchitectureKit.BlockerFor("r1", roof, 0f, 0f, false, 0) != null)
                failures.Add("roof is overhead: no ground blocker");
            ArchPiece arch = ArchitectureKit.Find("west_gate_marble_arch");
            if (ArchitectureKit.BlockerFor("a1", arch, 0f, 0f, false, 0) != null)
                failures.Add("arch is pass-through: gating is a separate blocker");

            // Sorting contract: floor under actor key, front piece
            // sorts after back piece, higher band sorts earlier.
            ArchPiece floor = ArchitectureKit.Find("west_floor_floorboards");
            int floorOrder = ArchitectureKit.SortingOrderFor(floor, 0f, 0f, false, 0);
            int pillarOrder = ArchitectureKit.SortingOrderFor(pillar, 0f, 0f, false, 0);
            if (floorOrder >= pillarOrder)
                failures.Add("floor decal must sort under foot-Y pieces");
            int front = ArchitectureKit.SortingOrderFor(pillar, -4f, -4f, false, 0);
            int back = ArchitectureKit.SortingOrderFor(pillar, 4f, 4f, false, 0);
            if (front <= back)
                failures.Add("front (small x+y) must sort after back");
            int band1 = ArchitectureKit.SortingOrderFor(pillar, 0f, 0f, false, 1);
            if (band1 >= pillarOrder)
                failures.Add("higher band must sort earlier at same ground point");

            // Socket mating: door mates wall run on facing edge only;
            // mismatched kinds never mate; wall contract is external.
            ArchPiece door = ArchitectureKit.Find("west_door_house_closed");
            ArchPiece wallRef = ArchitectureKit.Find("shared_wall_run_socket");
            if (wallRef == null || wallRef.Status != "external" ||
                wallRef.ArtFile.Length != 0)
                failures.Add("wall socket ref must stay external/artless (walls ticket owns walls)");
            bool mated = false;
            for (int i = 0; i < door.Sockets.Count; i++)
                for (int j = 0; j < wallRef.Sockets.Count; j++)
                    if (ArchitectureKit.CanMate(door.Sockets[i], wallRef.Sockets[j]))
                        mated = true;
            if (!mated) failures.Add("door must mate the wall-run socket contract");
            var wrongKind = new ArchSocket(SocketKind.RoofRidge, "w", 0f);
            if (ArchitectureKit.CanMate(door.Sockets[1], wrongKind))
                failures.Add("mismatched socket kinds must not mate");
            var sameEdge = new ArchSocket(SocketKind.WallRun, "e", 0f);
            if (ArchitectureKit.CanMate(door.Sockets[1], sameEdge))
                failures.Add("same-edge sockets must not mate");

            // No placeholders: art_needed pieces carry specs, no sprite.
            int wired = 0, artNeeded = 0;
            for (int i = 0; i < ArchitectureKit.Pieces.Length; i++)
            {
                ArchPiece p = ArchitectureKit.Pieces[i];
                if (p.Status == "candidate" || p.Status == "final") wired++;
                if (p.Status == "art_needed")
                {
                    artNeeded++;
                    if (p.Notes == null || p.Notes.Length < 40)
                        failures.Add(p.Id + ": art_needed without a real art spec");
                }
            }
            if (wired < 12) failures.Add("too few wired HD pieces: " + wired);
            if (artNeeded < 8) failures.Add("kit gaps must be explicit art_needed specs");

            // Kingdom identity: West first/full, all five documented.
            if (ArchitectureKit.Kingdoms[0].Id != "west")
                failures.Add("West must be the first/full kingdom kit");
            for (int i = 0; i < ArchitectureKit.Kingdoms.Length; i++)
            {
                KingdomStyle k = ArchitectureKit.Kingdoms[i];
                if (k.Materials.Length == 0 || k.Silhouette.Length == 0 ||
                    k.Accents.Length == 0 || k.Forbidden.Length == 0)
                    failures.Add("kingdom style incomplete: " + k.Id);
            }
            return failures;
        }
    }
}
