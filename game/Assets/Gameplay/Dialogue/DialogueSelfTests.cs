// Framework-free dialogue self-tests: Ink runtime + session contract
// on a tiny compiled fixture (inklecate output, knots renamed to the
// Chapter 1 trigger map). Real chapter1.json is walked by
// Tools/validate_dialogue.py; empty list = pass.
using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Gameplay.Dialogue
{
    public static class DialogueSelfTests
    {
        private const string FixtureJson = @"{""inkVersion"":21,""root"":[[{""->"":""ch1_wake""},[""done"",{""#n"":""g-0""}],null],""done"",{""ch1_wake"":[[""^Wind. "",""#"",""^speaker:stage "",""/#"",""#"",""^id:test_001 "",""/#"",""#"",""^trigger:game_start"",""/#"",""\n"",""^Elyra. "",""#"",""^speaker:nia "",""/#"",""#"",""^id:test_002"",""/#"",""\n"",""ev"",""str"",""^Accept the name"",""/str"",""/ev"",{""*"":"".^.c-0"",""flg"":20},{""c-0"":[""\n"",""^Elyra. "",""#"",""^speaker:elyra "",""/#"",""#"",""^id:test_003"",""/#"",""\n"",{""->"":"".^.^.g-0""},{""#f"":5}],""g-0"":[""^Good. "",""#"",""^speaker:nia "",""/#"",""#"",""^id:test_004"",""/#"",""\n"",""done"",null]}],null],""ch1_first_fight"":[""^Later. "",""#"",""^speaker:elyra "",""/#"",""#"",""^id:test_005 "",""/#"",""#"",""^trigger:first_combat"",""/#"",""\n"",""done"",null]}],""listDefs"":{}}";

        public static List<string> RunAll()
        {
            var f = new List<string>();
            FormatBudgets(f);
            TriggerMap(f);
            WalkChoiceAndSeen(f);
            SkipAndQueue(f);
            AlbaStagingGate(f);
            ChainFromSceneFinished(f);
            SpineTriggerGates(f);
            return f;
        }

        private static void FormatBudgets(List<string> f)
        {
            Check(f, "short line fits",
                DialogueFormat.LineProblem("elyra", "Damage.") == null);
            Check(f, "long line refused",
                DialogueFormat.LineProblem("elyra", new string('x', 101)) != null);
            Check(f, "wordy line refused",
                DialogueFormat.LineProblem("nia",
                    "one two three four five six seven eight nine ten "
                    + "eleven twelve thirteen fourteen fifteen sixteen "
                    + "seventeen eighteen nineteen") != null);
            Check(f, "unknown speaker refused",
                DialogueFormat.LineProblem("nobody", "Hi.") != null);
            Check(f, "stage has no plate",
                DialogueFormat.SpeakerName("stage") == "");
            Check(f, "maren plate",
                DialogueFormat.SpeakerName("maren") == "Maren Holt");
        }

        private static void TriggerMap(List<string> f)
        {
            Check(f, "9 triggers", Chapter1Dialogue.Triggers.Length == 9);
            var seen = new HashSet<string>();
            for (int i = 0; i < Chapter1Dialogue.Triggers.Length; i++)
            {
                var t = Chapter1Dialogue.Triggers[i];
                Check(f, "unique trigger " + t.Key, seen.Add(t.Key));
                Check(f, "knot for " + t.Key,
                    Chapter1Dialogue.KnotForTrigger(t.Key) == t.Value);
            }
            Check(f, "unknown trigger", Chapter1Dialogue.KnotForTrigger("nope") == null);
            Check(f, "seen flag id",
                Chapter1Dialogue.SeenFlag("game_start") == "dialogue_seen.game_start");
        }

        private static void WalkChoiceAndSeen(List<string> f)
        {
            var s = new DialogueSession(FixtureJson, null);
            var finished = new List<string>();
            s.SceneFinished += finished.Add;
            Check(f, "queue wake", s.QueueTrigger("game_start"));
            Check(f, "duplicate queue refused", !s.QueueTrigger("game_start"));
            Check(f, "unknown queue refused", !s.QueueTrigger("nope"));
            Check(f, "open", s.IsOpen && s.Current != null);
            Check(f, "stage line", s.Current.IsStage
                && s.Current.LineId == "test_001" && s.Current.Text == "Wind.");
            s.Advance();
            Check(f, "nia line", s.Current.SpeakerId == "nia"
                && s.Current.SpeakerName == "Nia");
            Check(f, "choice pending", s.AwaitingChoice
                && s.Choices.Count == 1 && s.Choices[0] == "Accept the name");
            s.Advance(); // must not skip a pending choice
            Check(f, "advance blocked by choice", s.AwaitingChoice);
            s.Choose(0);
            Check(f, "acceptance line", s.Current.SpeakerId == "elyra"
                && s.Current.Text == "Elyra.");
            s.Advance();
            Check(f, "closing line", s.Current.Text == "Good.");
            s.Advance();
            Check(f, "scene closed", !s.IsOpen && s.Current == null);
            Check(f, "finished once", finished.Count == 1
                && finished[0] == "game_start");
            Check(f, "seen after finish", s.HasSeen("game_start"));
            Check(f, "seen never replays", !s.QueueTrigger("game_start"));
        }

        private static void SkipAndQueue(List<string> f)
        {
            var s = new DialogueSession(FixtureJson,
                new[] { "dialogue_seen.game_start" });
            Check(f, "restored seen", s.HasSeen("game_start")
                && !s.QueueTrigger("game_start"));
            Check(f, "queue second", s.QueueTrigger("first_combat"));
            Check(f, "second open", s.IsOpen
                && s.Current.Text == "Later.");
            s.SkipScene();
            Check(f, "skip closes + seen", !s.IsOpen
                && s.HasSeen("first_combat"));
        }

        // Alba gate: meal only after naming + remnant, close only
        // after meal, seen-once, zone + radius respected. Seen flags
        // are injected the way a restored save presents them.
        private static void AlbaStagingGate(List<string> f)
        {
            var alba = new Vec2(44.75f, -27.25f); // marker_alba centre
            var atAlba = new Vec2(44f, -27.25f);
            var far = new Vec2(42f, -30f); // Briarford POI, out of range

            var early = new DialogueSession(FixtureJson, null);
            Check(f, "alba early visit fires nothing",
                AlbaInteraction.NextTrigger(early, "briarford",
                    atAlba, alba, false, false) == null);
            Check(f, "alba early blocked on naming",
                AlbaInteraction.BlockedReason(early, "briarford",
                    atAlba, alba, false, false).Contains("naming"));
            Check(f, "alba naming alone is not enough",
                AlbaInteraction.NextTrigger(early, "briarford",
                    atAlba, alba, true, false) == null);
            Check(f, "alba blocked on remnant after naming",
                AlbaInteraction.BlockedReason(early, "briarford",
                    atAlba, alba, true, false).Contains("remnant"));
            Check(f, "alba remnant alone is not enough",
                AlbaInteraction.NextTrigger(early, "briarford",
                    atAlba, alba, false, true) == null);
            Check(f, "alba meal after naming + remnant (world proofs)",
                AlbaInteraction.NextTrigger(early, "briarford",
                    atAlba, alba, true, true)
                    == AlbaInteraction.MealTrigger);
            Check(f, "alba wrong zone fires nothing",
                AlbaInteraction.NextTrigger(early, "banner_road",
                    atAlba, alba, true, true) == null);
            Check(f, "alba out of range fires nothing",
                AlbaInteraction.NextTrigger(early, "briarford",
                    far, alba, true, true) == null);
            Check(f, "alba radius is the interact metric",
                AlbaInteraction.InRange(atAlba, alba)
                && !AlbaInteraction.InRange(far, alba)
                && AlbaInteraction.Radius == ElyraMetrics.InteractRadius);

            var seenBeats = new DialogueSession(FixtureJson, new[]
            {
                "dialogue_seen.name_accept",
                "dialogue_seen.remnant_boss_outro",
            });
            Check(f, "alba meal after naming + outro seen flags",
                AlbaInteraction.NextTrigger(seenBeats, "briarford",
                    atAlba, alba, false, false)
                    == AlbaInteraction.MealTrigger);
            Check(f, "objective points to Alba after remnant",
                AlbaInteraction.ObjectiveOverride(seenBeats, false)
                    .Contains("Sister Alba"));
            Check(f, "no objective override before remnant",
                AlbaInteraction.ObjectiveOverride(early, false) == "");

            var mealSeen = new DialogueSession(FixtureJson, new[]
            {
                "dialogue_seen.name_accept",
                "dialogue_seen.remnant_boss_outro",
                "dialogue_seen.first_meal",
            });
            Check(f, "alba close recovery after meal seen",
                AlbaInteraction.NextTrigger(mealSeen, "briarford",
                    atAlba, alba, false, false)
                    == AlbaInteraction.CloseTrigger);
            Check(f, "chain close only from meal finish",
                AlbaInteraction.ShouldChainClose("first_meal",
                    seenBeats)
                && !AlbaInteraction.ShouldChainClose("first_meal",
                    new DialogueSession(FixtureJson,
                        new[] { "dialogue_seen.chapter1_close" }))
                && !AlbaInteraction.ShouldChainClose(
                    "chapter1_close", seenBeats));

            var done = new DialogueSession(FixtureJson, new[]
            {
                "dialogue_seen.first_meal",
                "dialogue_seen.chapter1_close",
            });
            Check(f, "alba seen-once: both seen fires nothing",
                AlbaInteraction.NextTrigger(done, "briarford",
                    atAlba, alba, true, true) == null);
            Check(f, "objective after close",
                AlbaInteraction.ObjectiveOverride(done, true)
                    .Contains("Chapter 1 complete"));

            var open = new DialogueSession(FixtureJson, null);
            open.QueueTrigger("game_start");
            Check(f, "alba never interrupts an open scene",
                open.IsOpen && AlbaInteraction.NextTrigger(open,
                    "briarford", atAlba, alba, true, true) == null);
        }

        // Bootstrap chains chapter1_close from the SceneFinished
        // handler; the session must not clobber that scene when the
        // outer FinishScene resumes (reentrancy regression test,
        // wake -> first fight standing in for meal -> close).
        private static void ChainFromSceneFinished(List<string> f)
        {
            var s = new DialogueSession(FixtureJson, null);
            s.SceneFinished += finished =>
            {
                if (finished == "game_start")
                    s.QueueTrigger("first_combat");
            };
            Check(f, "chain queue first", s.QueueTrigger("game_start"));
            s.SkipScene(); // skip still chains, like meal -> close
            Check(f, "chained scene survives handler queue",
                s.IsOpen && s.ActiveTrigger == "first_combat"
                && s.Current != null && s.Current.Text == "Later.");
            s.SkipScene();
            Check(f, "chained scene closes cleanly",
                !s.IsOpen && s.HasSeen("game_start")
                && s.HasSeen("first_combat"));
        }

        // Spine order gates (CODE ticket): first fight at the fight,
        // never at boot or after meet/naming; boot recovery re-queues
        // quit-mid-scene beats in canon order, meal/close excluded.
        private static void SpineTriggerGates(List<string> f)
        {
            var fresh = new DialogueSession(FixtureJson, null);
            Check(f, "first combat needs engagement",
                !Chapter1Dialogue.ShouldFireFirstCombat(fresh, false));
            Check(f, "first combat fires on engagement",
                Chapter1Dialogue.ShouldFireFirstCombat(fresh, true));
            var met = new DialogueSession(FixtureJson,
                new[] { "dialogue_seen.meet_nia_maren" });
            Check(f, "first combat never after meet",
                !Chapter1Dialogue.ShouldFireFirstCombat(met, true));
            var fought = new DialogueSession(FixtureJson,
                new[] { "dialogue_seen.first_combat" });
            Check(f, "first combat exactly once",
                !Chapter1Dialogue.ShouldFireFirstCombat(fought, true));
            var open = new DialogueSession(FixtureJson, null);
            open.QueueTrigger("game_start");
            Check(f, "first combat never interrupts wake",
                open.IsOpen
                && !Chapter1Dialogue.ShouldFireFirstCombat(open, true));

            Check(f, "recovery empty when nothing proved",
                Chapter1Dialogue.RecoveryTriggers(fresh, false, false)
                    .Count == 0);
            var quitNaming = new DialogueSession(FixtureJson, new[]
            {
                "dialogue_seen.game_start",
                "dialogue_seen.first_combat",
                "dialogue_seen.meet_nia_maren",
                "dialogue_seen.sanctuary_resonance",
            });
            var owed = Chapter1Dialogue.RecoveryTriggers(
                quitNaming, true, false);
            Check(f, "quit mid-naming recovers naming only",
                owed.Count == 1 && owed[0] == "name_accept");
            var quitOutro = new DialogueSession(FixtureJson, new[]
            {
                "dialogue_seen.meet_nia_maren",
                "dialogue_seen.sanctuary_resonance",
                "dialogue_seen.name_accept",
                "dialogue_seen.remnant_boss_intro",
            });
            owed = Chapter1Dialogue.RecoveryTriggers(
                quitOutro, true, true);
            Check(f, "quit mid-outro recovers outro only",
                owed.Count == 1 && owed[0] == "remnant_boss_outro");
            owed = Chapter1Dialogue.RecoveryTriggers(fresh, true, true);
            Check(f, "recovery canon order, no meal/close",
                owed.Count == 4
                && owed[0] == "meet_nia_maren"
                && owed[1] == "sanctuary_resonance"
                && owed[2] == "name_accept"
                && owed[3] == "remnant_boss_outro");
            var allSeen = new DialogueSession(FixtureJson, new[]
            {
                "dialogue_seen.meet_nia_maren",
                "dialogue_seen.sanctuary_resonance",
                "dialogue_seen.name_accept",
                "dialogue_seen.remnant_boss_outro",
            });
            Check(f, "recovery empty when all seen",
                Chapter1Dialogue.RecoveryTriggers(allSeen, true, true)
                    .Count == 0);
            Check(f, "recovery null session safe",
                Chapter1Dialogue.RecoveryTriggers(null, true, true)
                    .Count == 0);
        }

        private static void Check(List<string> f, string name, bool ok)
        {
            if (!ok) f.Add(name);
        }
    }
}
