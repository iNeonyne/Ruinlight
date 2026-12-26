// Framework-free dialogue self-tests: Ink runtime + session contract
// on a tiny compiled fixture (inklecate output, knots renamed to the
// Chapter 1 trigger map). Real chapter1.json is walked by
// Tools/validate_dialogue.py; empty list = pass.
using System.Collections.Generic;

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

        private static void Check(List<string> f, string name, bool ok)
        {
            if (!ok) f.Add(name);
        }
    }
}
