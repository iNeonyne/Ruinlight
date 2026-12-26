// Alba interaction + Chapter 1 closing triggers (greybox slice).
// Pure C#, no UnityEngine: the bootstrap supplies zone/positions and
// world-state proofs; this file owns only the staging gate, so the
// canon order is unit-testable headless (DialogueSelfTests).
//
// Canon staging (chapter1.ink beats 4-7, GAME-FORMAT.md): naming at
// the sanctuary after Dawnbrand, then the remnant, then Alba's first
// meal in Briarford (soup + register, Elyra already named), then the
// quiet night close where Maren does not ask his question. The West
// map is open, so Elyra can reach Briarford early: proximity to the
// Alba marker fires nothing until the earlier beats are done, and no
// placeholder lines are invented for an early visit.
//
// Interaction model matches the greybox idiom (shrine resonance is
// proximity, there is no talk verb/button yet): walking within
// ElyraMetrics.InteractRadius of marker_alba in the briarford zone
// starts the scene. DialogueSession still owns seen-once, queueing
// and skip; while a scene is open the bootstrap pauses the sim and
// hides the combat HUD, exactly like every other Ch.1 scene.
using Eclipsia.Core;

namespace Eclipsia.Gameplay.Dialogue
{
    public static class AlbaInteraction
    {
        /// <summary>WestMapLevel prop for Sister Alba in Briarford.</summary>
        public const string MarkerPropId = "marker_alba";
        public const string ZoneId = "briarford";
        public const string MealTrigger = "first_meal";
        public const string CloseTrigger = "chapter1_close";
        public const string NamingTrigger = "name_accept";
        public const string BossOutroTrigger = "remnant_boss_outro";

        /// <summary>Authored interact metric; no second radius tune.</summary>
        public static float Radius
        {
            get { return ElyraMetrics.InteractRadius; }
        }

        public static bool InRange(Vec2 player, Vec2 alba)
        {
            return (player - alba).Length <= Radius;
        }

        /// <summary>
        /// Trigger to queue at Alba right now, or null. Meal first,
        /// close only after the meal is seen (the bootstrap chains
        /// close onto meal finish; returning to Alba with meal seen
        /// and close unseen is the quit-mid-close recovery path, so
        /// the close can never be lost). Both seen: nothing, ever.
        ///
        /// namingReached / remnantDefeated are world-state proofs
        /// (resonance flag / boss dead) accepted beside the seen
        /// flags: quitting mid-naming or mid-outro leaves those
        /// scenes unseen through no player choice, and gating the
        /// meal on the flags alone would soft-lock Chapter 1. The
        /// beats were still reached in canon order either way.
        /// </summary>
        public static string NextTrigger(
            DialogueSession session, string zoneId,
            Vec2 player, Vec2 alba,
            bool namingReached, bool remnantDefeated)
        {
            if (session == null || session.IsOpen) return null;
            if (zoneId != ZoneId || !InRange(player, alba)) return null;
            if (!session.HasSeen(MealTrigger))
            {
                bool named = session.HasSeen(NamingTrigger)
                    || namingReached;
                bool remnantDone = session.HasSeen(BossOutroTrigger)
                    || remnantDefeated;
                return named && remnantDone ? MealTrigger : null;
            }
            return session.HasSeen(CloseTrigger) ? null : CloseTrigger;
        }

        /// <summary>
        /// Why Alba fires nothing in range, for the bootstrap's
        /// once-per-approach log; "" when a scene would start or
        /// both closing scenes are already seen. Never player text:
        /// an early visit gets no invented dialogue.
        /// </summary>
        public static string BlockedReason(
            DialogueSession session, string zoneId,
            Vec2 player, Vec2 alba,
            bool namingReached, bool remnantDefeated)
        {
            if (session == null || session.IsOpen) return "";
            if (zoneId != ZoneId || !InRange(player, alba)) return "";
            if (session.HasSeen(MealTrigger)) return "";
            if (!session.HasSeen(NamingTrigger) && !namingReached)
                return "naming not reached yet (meal follows the name)";
            if (!session.HasSeen(BossOutroTrigger) && !remnantDefeated)
                return "remnant not broken yet (meal follows the boss)";
            return "";
        }

        /// <summary>
        /// Chain the quiet close onto the meal ending (finished or
        /// skipped: skipping the meal is a UI choice, the story beat
        /// still happened, and the close has its own Skip).
        /// </summary>
        public static bool ShouldChainClose(
            string finishedTrigger, DialogueSession session)
        {
            return finishedTrigger == MealTrigger
                && session != null
                && !session.HasSeen(CloseTrigger);
        }

        /// <summary>
        /// HUD objective once the remnant step is done; "" while the
        /// Chapter1Slice chain still owns the objective. HUD text
        /// only, never dialogue.
        /// </summary>
        public static string ObjectiveOverride(
            DialogueSession session, bool remnantDefeated)
        {
            if (session == null) return "";
            if (session.HasSeen(CloseTrigger))
                return "Chapter 1 complete. Rest in Briarford";
            if (session.HasSeen(MealTrigger))
                return "Return to Sister Alba in Briarford";
            if (remnantDefeated || session.HasSeen(BossOutroTrigger))
                return "Travel to Briarford and find Sister Alba";
            return "";
        }
    }
}
