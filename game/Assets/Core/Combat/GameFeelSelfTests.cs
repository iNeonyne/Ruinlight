// Framework-free self-tests for GameFeelRules. Empty = pass.
// Covers the design-specs feel contract: trauma ordering/decay/restore,
// flash band + large-flash rate cap + reduce-flash, telegraph alpha /
// edge-pulse readability, AV sync cue table, damage-number caps.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Combat
{
    public static class GameFeelSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();

            foreach (string error in GameFeelRules.Validate())
                failures.Add("validator: " + error);

            // Trauma ordering: hit < finisher < kill < heavy hurt < death,
            // telegraphs/sanctuary/UI never shake.
            Check(failures, "trauma ordering",
                GameFeelRules.TraumaFor(FeelEvent.Hit)
                    < GameFeelRules.TraumaFor(FeelEvent.Finisher)
                && GameFeelRules.TraumaFor(FeelEvent.Finisher)
                    < GameFeelRules.TraumaFor(FeelEvent.Kill)
                && GameFeelRules.TraumaFor(FeelEvent.Kill)
                    < GameFeelRules.TraumaFor(FeelEvent.PlayerHeavyHurt)
                && GameFeelRules.TraumaFor(FeelEvent.PlayerHeavyHurt)
                    < GameFeelRules.TraumaFor(FeelEvent.Death));
            Check(failures, "warnings/UI never shake",
                GameFeelRules.TraumaFor(FeelEvent.BossTelegraphSlam) == 0.0
                && GameFeelRules.TraumaFor(FeelEvent.SanctuaryRest) == 0.0
                && GameFeelRules.TraumaFor(FeelEvent.Refused) == 0.0
                && GameFeelRules.TraumaFor(FeelEvent.DawnbrandReady) == 0.0);

            // Restore: trauma decays to exactly 0 on unscaled time, even
            // starting from cap, inside a bounded window (freeze-proof).
            double trauma = GameFeelRules.TraumaCap;
            for (int i = 0; i < 120 && trauma > 0.0; i++)
                trauma = GameFeelRules.DecayTrauma(trauma, 1.0 / 60.0);
            Check(failures, "trauma restores to 0 within 2 s", trauma == 0.0);
            Near(failures, "light trauma settles fast",
                GameFeelRules.DecayTrauma(0.15, 0.11), 0.0, 0.01);
            Check(failures, "trauma stacks but caps",
                GameFeelRules.AddTrauma(0.9, FeelEvent.Death)
                    == GameFeelRules.TraumaCap
                && GameFeelRules.AddTrauma(0.0, FeelEvent.Hit) == 0.15);

            // Amplitude is trauma^2 and the slider reaches true 0.
            Near(failures, "shake amplitude trauma^2",
                GameFeelRules.ShakeAmplitude(0.5, 1.0),
                0.25 * GameFeelRules.MaxShakeUnits, 1e-9);
            Check(failures, "shake slider 0 = no shake",
                GameFeelRules.ShakeAmplitude(1.0, 0.0) == 0.0
                && GameFeelRules.ShakeAmplitude(1.0, 2.0)
                    == GameFeelRules.MaxShakeUnits);

            // Flash: band, large-flash <= 3/s, reduce-flash tints down,
            // small events never flash the screen.
            Check(failures, "flash 60-80 ms",
                GameFeelRules.FlashSeconds >= 0.060
                && GameFeelRules.FlashSeconds <= 0.080);
            Check(failures, "large flash rate-capped",
                GameFeelRules.FlashAlpha(FeelEvent.PlayerHeavyHurt, 0.10, false) == 0.0
                && GameFeelRules.FlashAlpha(FeelEvent.PlayerHeavyHurt, 0.34, false) > 0.0);
            Check(failures, "reduce-flash scales down, never up",
                GameFeelRules.FlashAlpha(FeelEvent.Death, 1.0, true)
                    < GameFeelRules.FlashAlpha(FeelEvent.Death, 1.0, false));
            Check(failures, "hit/UI events do not screen-flash",
                GameFeelRules.FlashAlpha(FeelEvent.Hit, 1.0, false) == 0.0
                && GameFeelRules.FlashAlpha(FeelEvent.Refused, 1.0, false) == 0.0
                && GameFeelRules.FlashAlpha(FeelEvent.BossTelegraphSlam, 1.0, false) == 0.0);

            // Telegraph readability: fill present at tick 0, denser at
            // lock, monotonic; edge pulse bounded and deeper late;
            // lock window only in the final stretch.
            Check(failures, "telegraph alpha monotonic, reads at tick 0",
                GameFeelRules.TelegraphAlpha(0.0) >= 0.8
                && GameFeelRules.TelegraphAlpha(0.5)
                    > GameFeelRules.TelegraphAlpha(0.0)
                && GameFeelRules.TelegraphAlpha(1.0) == 1.0
                && GameFeelRules.TelegraphAlpha(-1.0)
                    == GameFeelRules.TelegraphAlpha(0.0));
            double earlyMax = 0.0, lateMax = 0.0;
            for (int i = 0; i <= 200; i++)
            {
                double t = i * 0.01;
                earlyMax = Math.Max(earlyMax,
                    GameFeelRules.TelegraphEdgePulse(0.1, t));
                lateMax = Math.Max(lateMax,
                    GameFeelRules.TelegraphEdgePulse(0.95, t));
                double p = GameFeelRules.TelegraphEdgePulse(0.95, t);
                if (p < 0.0 || p > 1.0)
                    failures.Add("edge pulse outside 0..1 at t=" + t);
            }
            Check(failures, "edge pulse deepens toward lock",
                lateMax > earlyMax && lateMax > 0.8);
            Check(failures, "lock window is final stretch only",
                !GameFeelRules.TelegraphLocked(0.5)
                && GameFeelRules.TelegraphLocked(0.9));

            // AV sync table: previously-silent events carry cues,
            // contact-point events stay caller-owned (no double-fire),
            // boss kinds are audibly distinct and priority.
            Check(failures, "boss telegraph cues distinct + priority",
                GameFeelRules.AudioCueFor(FeelEvent.BossTelegraphSweep)
                    != GameFeelRules.AudioCueFor(FeelEvent.BossTelegraphSlam)
                && GameFeelRules.AudioCuePriority(FeelEvent.BossTelegraphSlam)
                && GameFeelRules.AudioCuePriority(FeelEvent.BossIntro));
            Check(failures, "refusal/ready cues exist (never silent)",
                GameFeelRules.AudioCueFor(FeelEvent.Refused).Length > 0
                && GameFeelRules.AudioCueFor(FeelEvent.DawnbrandReady).Length > 0);
            Check(failures, "contact cues caller-owned (no double-fire)",
                GameFeelRules.AudioCueFor(FeelEvent.Hit).Length == 0
                && GameFeelRules.AudioCueFor(FeelEvent.Kill).Length == 0
                && GameFeelRules.AudioCueFor(FeelEvent.PlayerHurt).Length == 0
                && GameFeelRules.AudioCueFor(FeelEvent.SanctuaryRest).Length == 0);

            // Damage numbers: capped pool, emphasis by HP share.
            Check(failures, "damage numbers capped + brief",
                GameFeelRules.MaxDamageNumbers <= 12
                && GameFeelRules.DamageNumberLifeSeconds <= 1.0);
            Check(failures, "damage emphasis by share",
                GameFeelRules.DamageEmphasis(10, 1000) < 0.1
                && GameFeelRules.DamageEmphasis(200, 1000) == 1.0
                && GameFeelRules.DamageEmphasis(0, 1000) == 0.0);

            // Moments/transitions inside canon bands.
            Check(failures, "transition/banner bands",
                GameFeelRules.UiTransitionSeconds >= 0.120
                && GameFeelRules.UiTransitionSeconds <= 0.250
                && GameFeelRules.BossBannerSeconds
                    > GameFeelRules.SanctuaryBannerSeconds
                && GameFeelRules.DeathFadeOutSeconds < 1.2); // inside death beat

            return failures;
        }

        private static void Check(List<string> failures, string name, bool ok)
        {
            if (!ok) failures.Add(name);
        }

        private static void Near(List<string> failures, string name,
                                 double actual, double expected, double tol)
        {
            if (Math.Abs(actual - expected) > tol)
                failures.Add(name + ": " + actual + " != " + expected);
        }
    }
}
