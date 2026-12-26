// Eclipsia dialogue runtime wiring (Chapter 1 format ticket).
// Pure C#, no UnityEngine: wraps the vendored Ink runtime
// (Assets/ThirdParty/InkRuntime, MIT, pinned) behind the game's
// fixed-story contract so presentation only displays lines/choices
// and gameplay only fires triggers (ui-systems-specs: one narrative
// store outside the UI; effects exactly once behind a seen-flag).
//
// Game format (GAME-FORMAT.md in the dialogue content folder):
//   - One knot = one triggered scene, ending DONE. Gameplay diverts
//     to a knot by trigger; the whole chapter never plays in one go.
//   - Every line carries #speaker:<id> #id:<stable id>; the first
//     line of a scene also carries #trigger:<trigger id>.
//   - Box budget: <=100 chars and <=18 words per line (fits the
//     placeholder box in 2 wrapped lines with +30% localisation
//     headroom); choices <=3, each <=32 chars; fixed story, so a
//     choice is an acceptance verb, never a branch.
//   - Seen scenes persist as story flags "dialogue_seen.<trigger>"
//     and never replay; skipping still marks seen.
using System;
using System.Collections.Generic;
using Ink.Runtime;

namespace Eclipsia.Gameplay.Dialogue
{
    /// <summary>One displayed dialogue line (speaker plate + text).</summary>
    public sealed class DialogueLine
    {
        public string SpeakerId;   // elyra|nia|maren|alba|stage
        public string LineId;      // stable #id, survives localisation
        public string Text;
        public bool IsStage { get { return SpeakerId == "stage"; } }
        public string SpeakerName
        {
            get { return DialogueFormat.SpeakerName(SpeakerId); }
        }
    }

    /// <summary>Box/choice budgets + speaker plates. One owner.</summary>
    public static class DialogueFormat
    {
        public const int MaxLineChars = 100;
        public const int MaxLineWords = 18;
        public const int MaxChoices = 3;
        public const int MaxChoiceChars = 32;
        public const int MaxLinesPerScene = 32;

        public static string SpeakerName(string speakerId)
        {
            switch (speakerId)
            {
                case "elyra": return "Elyra";
                case "nia": return "Nia";
                case "maren": return "Maren Holt";
                case "alba": return "Sister Alba";
                case "stage": return ""; // narration: no plate
                default: return speakerId ?? "";
            }
        }

        public static bool IsKnownSpeaker(string speakerId)
        {
            return speakerId == "elyra" || speakerId == "nia"
                || speakerId == "maren" || speakerId == "alba"
                || speakerId == "stage";
        }

        /// <summary>Null when the line fits the box; else the reason.</summary>
        public static string LineProblem(string speakerId, string text)
        {
            if (!IsKnownSpeaker(speakerId))
                return "unknown speaker: " + speakerId;
            if (string.IsNullOrEmpty(text)) return "empty line";
            if (text.Length > MaxLineChars)
                return "line " + text.Length + " chars > " + MaxLineChars;
            int words = text.Split(
                new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length;
            if (words > MaxLineWords)
                return "line " + words + " words > " + MaxLineWords;
            return null;
        }
    }

    /// <summary>
    /// Chapter 1 trigger -> knot map. Triggers are gameplay events;
    /// knots are Ink scenes. first_meal fires at the Alba marker in
    /// Briarford and chapter1_close chains onto it (AlbaInteraction
    /// owns the staging gate); all 9 triggers are fired by the
    /// greybox slice.
    /// </summary>
    public static class Chapter1Dialogue
    {
        // Shipped asset is Resources/Dialogue/chapter1.json.txt;
        // Resources.Load strips only the final extension, so the
        // TextAsset name (and load path) keeps ".json".
        public const string ResourcePath = "Dialogue/chapter1.json";

        public static readonly KeyValuePair<string, string>[] Triggers =
        {
            Pair("game_start", "ch1_wake"),
            Pair("first_combat", "ch1_first_fight"),
            Pair("meet_nia_maren", "ch1_found"),
            Pair("sanctuary_resonance", "ch1_sanctuary"),
            Pair("name_accept", "ch1_naming"),
            Pair("remnant_boss_intro", "ch1_boss_intro"),
            Pair("remnant_boss_outro", "ch1_boss_outro"),
            Pair("first_meal", "ch1_briarford"),
            Pair("chapter1_close", "ch1_close"),
        };

        private static KeyValuePair<string, string> Pair(string a, string b)
        {
            return new KeyValuePair<string, string>(a, b);
        }

        public static string KnotForTrigger(string triggerId)
        {
            for (int i = 0; i < Triggers.Length; i++)
                if (Triggers[i].Key == triggerId) return Triggers[i].Value;
            return null;
        }

        public static string SeenFlag(string triggerId)
        {
            return "dialogue_seen." + triggerId;
        }

        /// <summary>
        /// First-fight scene gate: fires when the first enemy actually
        /// engages (Alert/Combat), never at boot before any fight, and
        /// never after the meet/naming beats - a player who slipped
        /// past the teach pack to the sanctuary must not get the
        /// crater fight scene replayed out of order later.
        /// </summary>
        public static bool ShouldFireFirstCombat(
            DialogueSession session, bool anyEnemyEngaged)
        {
            return session != null && anyEnemyEngaged
                && !session.IsOpen
                && !session.HasSeen("first_combat")
                && !session.HasSeen("meet_nia_maren")
                && !session.HasSeen("name_accept");
        }

        /// <summary>
        /// Boot recovery, in canon order: scenes whose world-state
        /// proof already happened but whose seen flag never landed
        /// (quit mid-scene; the resonance/boss-clear autosave is
        /// written before the scene queues). Without this, quitting
        /// during sanctuary/naming or the boss outro lost those beats
        /// forever - nothing re-queued them. Meal/close are excluded:
        /// AlbaInteraction recovers them in Briarford, where they are
        /// staged. Empty when nothing is owed.
        /// </summary>
        public static List<string> RecoveryTriggers(
            DialogueSession session, bool resonanceReached,
            bool remnantDefeated)
        {
            var owed = new List<string>();
            if (session == null) return owed;
            if (resonanceReached)
            {
                if (!session.HasSeen("meet_nia_maren"))
                    owed.Add("meet_nia_maren");
                if (!session.HasSeen("sanctuary_resonance"))
                    owed.Add("sanctuary_resonance");
                if (!session.HasSeen("name_accept"))
                    owed.Add("name_accept");
            }
            if (remnantDefeated
                && !session.HasSeen("remnant_boss_outro"))
                owed.Add("remnant_boss_outro");
            return owed;
        }
    }

    /// <summary>
    /// One Ink story + scene queue. Presentation calls Advance() /
    /// Choose(i); gameplay calls QueueTrigger(id). A scene is marked
    /// seen when it finishes or is skipped, never before, so quitting
    /// mid-scene replays it instead of losing it.
    /// </summary>
    public sealed class DialogueSession
    {
        private readonly Story _story;
        private readonly HashSet<string> _seenFlags;
        private readonly Queue<string> _queue = new Queue<string>();
        private string _activeTrigger;
        private int _linesThisScene;

        public DialogueLine Current { get; private set; }
        public bool IsOpen { get { return _activeTrigger != null; } }
        public string ActiveTrigger { get { return _activeTrigger; } }
        public int QueuedCount { get { return _queue.Count; } }
        /// <summary>Choice labels while a choice is pending; else empty.</summary>
        public List<string> Choices { get; private set; }
        public bool AwaitingChoice
        {
            get { return Choices != null && Choices.Count > 0; }
        }
        /// <summary>Fired once per finished/skipped scene (trigger id).</summary>
        public event Action<string> SceneFinished;

        public DialogueSession(string storyJson, IEnumerable<string> seenFlags)
        {
            if (string.IsNullOrEmpty(storyJson))
                throw new ArgumentException("storyJson is empty");
            _story = new Story(storyJson);
            _seenFlags = new HashSet<string>(
                seenFlags ?? new string[0]);
            Choices = new List<string>();
        }

        public bool HasSeen(string triggerId)
        {
            return _seenFlags.Contains(Chapter1Dialogue.SeenFlag(triggerId));
        }

        /// <summary>
        /// Queue a scene by trigger. Returns false when unknown,
        /// already seen, already queued/active (exactly-once).
        /// </summary>
        public bool QueueTrigger(string triggerId)
        {
            if (Chapter1Dialogue.KnotForTrigger(triggerId) == null)
                return false;
            if (HasSeen(triggerId) || _activeTrigger == triggerId
                || _queue.Contains(triggerId))
                return false;
            _queue.Enqueue(triggerId);
            if (!IsOpen) StartNext();
            return true;
        }

        /// <summary>Advance one line. No-op while a choice is pending.</summary>
        public void Advance()
        {
            if (!IsOpen || AwaitingChoice) return;
            Step();
        }

        /// <summary>Pick a pending choice (fixed story: acceptance).</summary>
        public void Choose(int index)
        {
            if (!AwaitingChoice || index < 0 || index >= Choices.Count)
                return;
            _story.ChooseChoiceIndex(index);
            Choices = new List<string>();
            Step();
        }

        /// <summary>Skip the active scene; still marks it seen.</summary>
        public void SkipScene()
        {
            if (!IsOpen) return;
            FinishScene();
        }

        private void StartNext()
        {
            // Empty queue: leave _activeTrigger alone. FinishScene
            // already cleared it before firing SceneFinished, and a
            // handler may chain the next scene from that event
            // (first_meal -> chapter1_close); nulling here would
            // kill the scene the handler just started.
            if (_queue.Count == 0) return;
            _activeTrigger = _queue.Dequeue();
            _linesThisScene = 0;
            _story.ChoosePathString(
                Chapter1Dialogue.KnotForTrigger(_activeTrigger));
            Step();
        }

        private void Step()
        {
            Choices = new List<string>();
            if (!_story.canContinue)
            {
                CollectChoices();
                if (!AwaitingChoice) FinishScene();
                return;
            }
            string text = (_story.Continue() ?? "").Trim();
            if (text.Length == 0) { Step(); return; } // glue/blank guard
            _linesThisScene++;
            if (_linesThisScene > DialogueFormat.MaxLinesPerScene)
                throw new InvalidOperationException(
                    "scene " + _activeTrigger + " exceeds "
                    + DialogueFormat.MaxLinesPerScene + " lines");
            Current = ParseLine(text, _story.currentTags);
            string problem = DialogueFormat.LineProblem(
                Current.SpeakerId, Current.Text);
            if (problem != null)
                throw new InvalidOperationException(
                    "dialogue format: " + Current.LineId + " " + problem);
            if (!_story.canContinue) CollectChoices();
        }

        private void CollectChoices()
        {
            Choices = new List<string>();
            for (int i = 0; i < _story.currentChoices.Count; i++)
                Choices.Add(_story.currentChoices[i].text.Trim());
            if (Choices.Count > DialogueFormat.MaxChoices)
                throw new InvalidOperationException(
                    "scene " + _activeTrigger + " has " + Choices.Count
                    + " choices > " + DialogueFormat.MaxChoices);
            for (int i = 0; i < Choices.Count; i++)
                if (Choices[i].Length > DialogueFormat.MaxChoiceChars)
                    throw new InvalidOperationException(
                        "choice too long: " + Choices[i]);
        }

        private void FinishScene()
        {
            string finished = _activeTrigger;
            _activeTrigger = null;
            Current = null;
            Choices = new List<string>();
            if (finished != null)
            {
                _seenFlags.Add(Chapter1Dialogue.SeenFlag(finished));
                if (SceneFinished != null) SceneFinished(finished);
            }
            StartNext();
        }

        private static DialogueLine ParseLine(
            string text, List<string> tags)
        {
            var line = new DialogueLine
            {
                SpeakerId = "stage",
                LineId = "",
                Text = text,
            };
            if (tags != null)
            {
                for (int i = 0; i < tags.Count; i++)
                {
                    string tag = tags[i].Trim();
                    if (tag.StartsWith("speaker:"))
                        line.SpeakerId = tag.Substring(8).Trim();
                    else if (tag.StartsWith("id:"))
                        line.LineId = tag.Substring(3).Trim();
                }
            }
            return line;
        }
    }
}
