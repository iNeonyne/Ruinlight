// Chapter 1 slice content wiring (Ticket B, Framework V2). Pure C#, no
// UnityEngine. Objective chain for the Western Awakening Battlefield:
//
//   awakening (crater) -> Nia/Maren at the sanctuary -> Dawnbrand
//   resonance at the shrine -> causeway -> corrupted battlefield
//   remnant (clearing boss) -> slice complete.
//
// Canon guardrails: Dawnbrand unlocks by sanctuary/shrine resonance in
// Ch.1 (never by protecting Nia; that is Cinder Halo in Ch.2), the boss
// is the corrupted battlefield remnant, corruption is not an element,
// death returns Elyra to the last sanctuary as gameplay only (the chain
// never regresses on death and no step references respawning).
// Dialogue is PLACEHOLDER LABELS ONLY ("placeholder:ch1_..."): no lines
// are drafted here; the dialogue ticket replaces labels with authored
// text keyed by the same stable IDs.
//
// Wiring (integrator, no bootstrap edit in this ticket): feed
// OnZoneEntered(elyra.CurrentZoneId) on zone change, call
// NotifyDawnbrandResonated() where shrine resonance is granted, call
// NotifyRemnantDefeated() on boss death, push ObjectiveText into the
// HUD snapshot, and show PlaceholderDialogueLabel once per step via
// TryConsumePlaceholderDialogue(). Persist CurrentStepId; restore with
// TryRestoreStepId(). Zone/prop IDs below are the authored Gate1ALevel
// IDs and are cross-checked against that level in the self-tests.
using System.Collections.Generic;
using Eclipsia.Core.Combat;
using Eclipsia.Data;

namespace Eclipsia.Gameplay.Content
{
    /// <summary>Things gameplay can report to the chain. Out-of-order reports are ignored.</summary>
    public enum Chapter1Event
    {
        LeftCrater = 0,          // awakening beat done, approach reached
        SanctuaryReached = 1,    // Nia/Maren sanctuary terrace entered
        DawnbrandResonated = 2,  // shrine resonance granted Dawnbrand
        ClearingReached = 3,     // remnant arena entered
        RemnantDefeated = 4,     // boss broken; slice complete
    }

    /// <summary>One authored objective step. Stable string ID; HUD text is one line.</summary>
    public sealed class Chapter1Step
    {
        public string Id;
        /// <summary>Gate1ALevel zone this step plays in ("" = no single zone).</summary>
        public string ZoneId;
        /// <summary>Gate1ALevel prop the step points at ("" = none).</summary>
        public string AnchorPropId;
        /// <summary>One-line HUD objective while this step is current.</summary>
        public string ObjectiveText;
        /// <summary>Placeholder dialogue label ID, shown once on step entry. Never drafted text.</summary>
        public string PlaceholderDialogueLabel;
        /// <summary>Event that completes this step (null on the terminal step).</summary>
        public Chapter1Event? CompletesOn;
        /// <summary>Skill this step unlocks (BasicChain = none).</summary>
        public SkillId UnlocksSkill;

        public Chapter1Step(string id, string zoneId, string anchorPropId,
            string objectiveText, string placeholderDialogueLabel,
            Chapter1Event? completesOn, SkillId unlocksSkill)
        {
            Id = id;
            ZoneId = zoneId;
            AnchorPropId = anchorPropId;
            ObjectiveText = objectiveText;
            PlaceholderDialogueLabel = placeholderDialogueLabel;
            CompletesOn = completesOn;
            UnlocksSkill = unlocksSkill;
        }
    }

    public static class Chapter1Content
    {
        public const int ChapterNumber = 1;
        /// <summary>Working outline: 12 chapters / 3 arcs (not locked canon).</summary>
        public const int CampaignChapterCount = 12;
        public const string BossDisplayName = "Corrupted Battlefield Remnant";
        public const string BossPropId = "remnant_boss";
        public const string ShrinePropId = "shrine";
        public const string NiaMarkerPropId = "marker_nia";
        public const string MarenMarkerPropId = "marker_maren";

        /// <summary>The authored chain, in order. Last step is terminal.</summary>
        public static readonly Chapter1Step[] Steps =
        {
            new Chapter1Step(
                "ch1_awakening", "crater", "crater_heart",
                "Awaken. Fight east out of the crater",
                "placeholder:ch1_awakening",
                Chapter1Event.LeftCrater, SkillId.BasicChain),
            new Chapter1Step(
                "ch1_sanctuary_nia_maren", "sanctuary", NiaMarkerPropId,
                "Reach the sanctuary terrace: Nia and Maren",
                "placeholder:ch1_sanctuary_nia_maren",
                Chapter1Event.SanctuaryReached, SkillId.BasicChain),
            new Chapter1Step(
                "ch1_dawnbrand_unlock", "sanctuary", ShrinePropId,
                "Resonate with the golden shrine",
                "placeholder:ch1_dawnbrand_unlock",
                Chapter1Event.DawnbrandResonated, SkillId.Dawnbrand),
            new Chapter1Step(
                "ch1_causeway", "causeway", Gate1ALevel.ResonanceGateId,
                "Cross the causeway to the clearing",
                "placeholder:ch1_causeway",
                Chapter1Event.ClearingReached, SkillId.BasicChain),
            new Chapter1Step(
                "ch1_remnant_boss", "clearing", BossPropId,
                "Break the corrupted battlefield remnant",
                "placeholder:ch1_remnant_boss",
                Chapter1Event.RemnantDefeated, SkillId.BasicChain),
            new Chapter1Step(
                "ch1_slice_complete", "clearing", "",
                "The remnant is broken",
                "placeholder:ch1_slice_complete",
                null, SkillId.BasicChain),
        };

        public static Chapter1Step StepById(string id)
        {
            for (int i = 0; i < Steps.Length; i++)
                if (Steps[i].Id == id) return Steps[i];
            return null;
        }

        /// <summary>
        /// Content validation against the authored level: unique stable
        /// IDs, every zone/anchor exists, sanctuary before Dawnbrand
        /// before boss, only Dawnbrand unlocks in Ch.1, dialogue stays
        /// placeholder-labelled. Empty list = valid.
        /// </summary>
        public static List<string> Validate(LevelDef level)
        {
            var errors = new List<string>();
            if (level == null) { errors.Add("level is null"); return errors; }

            var zoneIds = new HashSet<string>();
            for (int i = 0; i < level.Zones.Count; i++) zoneIds.Add(level.Zones[i].Id);
            var propIds = new HashSet<string>();
            for (int i = 0; i < level.Props.Count; i++) propIds.Add(level.Props[i].Id);

            var seen = new HashSet<string>();
            int sanctuaryAt = -1, dawnbrandAt = -1, bossAt = -1;
            for (int i = 0; i < Steps.Length; i++)
            {
                Chapter1Step s = Steps[i];
                if (string.IsNullOrEmpty(s.Id) || !seen.Add(s.Id))
                    errors.Add("duplicate/empty step id at " + i);
                if (string.IsNullOrEmpty(s.ObjectiveText))
                    errors.Add("step " + s.Id + " has no HUD objective");
                if (s.PlaceholderDialogueLabel == null
                    || !s.PlaceholderDialogueLabel.StartsWith("placeholder:"))
                    errors.Add("step " + s.Id + " dialogue is not a placeholder label");
                if (!string.IsNullOrEmpty(s.ZoneId) && !zoneIds.Contains(s.ZoneId))
                    errors.Add("step " + s.Id + " zone not in level: " + s.ZoneId);
                if (!string.IsNullOrEmpty(s.AnchorPropId) && !propIds.Contains(s.AnchorPropId))
                    errors.Add("step " + s.Id + " anchor prop not in level: " + s.AnchorPropId);
                if (s.UnlocksSkill != SkillId.BasicChain && s.UnlocksSkill != SkillId.Dawnbrand)
                    errors.Add("step " + s.Id + " unlocks a later-chapter skill: " + s.UnlocksSkill);
                if (i < Steps.Length - 1 && !s.CompletesOn.HasValue)
                    errors.Add("step " + s.Id + " can never complete");
                if (s.Id == "ch1_sanctuary_nia_maren") sanctuaryAt = i;
                if (s.UnlocksSkill == SkillId.Dawnbrand) dawnbrandAt = i;
                if (s.Id == "ch1_remnant_boss") bossAt = i;
            }
            if (Steps[Steps.Length - 1].CompletesOn.HasValue)
                errors.Add("terminal step must not complete further");
            if (sanctuaryAt < 0 || dawnbrandAt < 0 || bossAt < 0
                || !(sanctuaryAt < dawnbrandAt && dawnbrandAt < bossAt))
                errors.Add("chain order must be sanctuary -> Dawnbrand -> remnant boss");
            if (!propIds.Contains(NiaMarkerPropId) || !propIds.Contains(MarenMarkerPropId))
                errors.Add("Nia/Maren sanctuary markers missing from level");
            if (!propIds.Contains(BossPropId))
                errors.Add("remnant boss prop missing from level");
            return errors;
        }
    }

    /// <summary>
    /// Runtime chain state. Advances only on the expected event, in
    /// order; duplicates and out-of-order reports are ignored, so zone
    /// re-entry, death/respawn and backtracking can never regress or
    /// skip the slice. DawnbrandUnlocked is true from the resonance
    /// step's completion onward (integrator mirrors it into SkillUnlocks).
    /// </summary>
    public sealed class Chapter1Slice
    {
        private int _index;
        private bool _dialoguePending;

        public Chapter1Slice()
        {
            _index = 0;
            _dialoguePending = true;
        }

        public Chapter1Step CurrentStep { get { return Chapter1Content.Steps[_index]; } }
        public string CurrentStepId { get { return CurrentStep.Id; } }
        public int CurrentStepIndex { get { return _index; } }
        public bool IsComplete
        {
            get { return _index >= Chapter1Content.Steps.Length - 1; }
        }
        /// <summary>HUD-ready one-line objective for the current step.</summary>
        public string ObjectiveText { get { return CurrentStep.ObjectiveText; } }
        /// <summary>Boss bar name while the boss step is current; "" otherwise.</summary>
        public string BossName
        {
            get
            {
                return CurrentStep.Id == "ch1_remnant_boss"
                    ? Chapter1Content.BossDisplayName : "";
            }
        }
        /// <summary>True once shrine resonance has granted Dawnbrand.</summary>
        public bool DawnbrandUnlocked
        {
            get
            {
                for (int i = 0; i < _index; i++)
                    if (Chapter1Content.Steps[i].UnlocksSkill == SkillId.Dawnbrand)
                        return true;
                return false;
            }
        }
        /// <summary>Resonance flag for the level gate, once Dawnbrand is unlocked.</summary>
        public string GrantedFlag
        {
            get { return DawnbrandUnlocked ? Gate1ALevel.ResonanceFlag : ""; }
        }

        /// <summary>
        /// Report a gameplay event. Returns true only if it completed the
        /// current step and advanced the chain.
        /// </summary>
        public bool Notify(Chapter1Event evt)
        {
            Chapter1Step step = CurrentStep;
            if (!step.CompletesOn.HasValue || step.CompletesOn.Value != evt)
                return false;
            _index++;
            _dialoguePending = true;
            return true;
        }

        /// <summary>
        /// Zone-entry wiring against Gate1ALevel zone IDs. Leaving the
        /// crater (approach) ends awakening; entering sanctuary, then
        /// clearing, advance their steps. The Dawnbrand step completes
        /// only via NotifyDawnbrandResonated (shrine interaction), never
        /// by merely standing in the sanctuary.
        /// </summary>
        public bool OnZoneEntered(string zoneId)
        {
            switch (zoneId)
            {
                case "approach": return Notify(Chapter1Event.LeftCrater);
                case "sanctuary":
                    // Reaching the sanctuary proves the crater was left,
                    // even if the approach zone change was never observed.
                    bool left = Notify(Chapter1Event.LeftCrater);
                    return Notify(Chapter1Event.SanctuaryReached) || left;
                case "clearing": return Notify(Chapter1Event.ClearingReached);
                default: return false; // crater / causeway / unknown: no advance
            }
        }

        /// <summary>Shrine resonance granted (call where the unlock fires).</summary>
        public bool NotifyDawnbrandResonated()
        {
            return Notify(Chapter1Event.DawnbrandResonated);
        }

        /// <summary>Remnant boss death.</summary>
        public bool NotifyRemnantDefeated()
        {
            return Notify(Chapter1Event.RemnantDefeated);
        }

        /// <summary>
        /// Death/respawn never regresses the chain (sanctuary return is
        /// gameplay only). Present so the integrator has an explicit
        /// no-op hook instead of resetting content state.
        /// </summary>
        public void OnDeath()
        {
        }

        /// <summary>
        /// Placeholder dialogue label for the current step, once per step
        /// entry. Returns false when already shown. The label is an ID
        /// for the dialogue system, not drafted text.
        /// </summary>
        public bool TryConsumePlaceholderDialogue(out string label)
        {
            if (!_dialoguePending)
            {
                label = "";
                return false;
            }
            _dialoguePending = false;
            label = CurrentStep.PlaceholderDialogueLabel;
            return true;
        }

        /// <summary>
        /// Restore from a persisted step ID (save integration is the
        /// integrator's; unknown IDs are refused and state is kept).
        /// Restoring past the Dawnbrand step also restores the unlock.
        /// </summary>
        public bool TryRestoreStepId(string stepId)
        {
            for (int i = 0; i < Chapter1Content.Steps.Length; i++)
            {
                if (Chapter1Content.Steps[i].Id != stepId) continue;
                _index = i;
                _dialoguePending = true;
                return true;
            }
            return false;
        }
    }
}
