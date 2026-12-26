// Game-feel presentation rules (pure, no UnityEngine). Numbers are the
// design-specs canon bands, not new tuning: shake trauma light ~0.15 /
// heavy ~0.4 / slam ~0.7 with trauma^2 amplitude and 0.1-0.25 s decay,
// flat white/hot flash 60-80 ms, large flashes <= 3/s, shake slider to
// 0, reduce-flash tints instead of flashing, telegraph fill = area with
// edge pulse + shrinking inner = time left (drawn radius = true radius,
// never pulsed), damage numbers pooled/capped and shown after the
// hitstop freeze, UI transitions 120-250 ms. Hitstop itself stays in
// HitstopRules (local freeze, input buffer keeps filling); this file
// only prices the presentation bundle fired with each real state event
// (one bundle per tier from a single call, never polled).
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Combat
{
    /// <summary>Real state events presentation may hook. Add the event
    /// first, never poll gameplay state to invent feedback.</summary>
    public enum FeelEvent
    {
        Hit = 0,              // basic chain hit landed (medium)
        Finisher = 1,         // chain finisher / skill hit (medium+)
        Kill = 2,             // enemy killed by Elyra (large)
        Cast = 3,             // Dawnbrand cast started (medium)
        PlayerHurt = 4,       // enemy strike clean hit on Elyra
        PlayerHeavyHurt = 5,  // boss strike clean hit on Elyra (large)
        BossTelegraphSweep = 6,
        BossTelegraphSlam = 7,
        BossTelegraphPool = 8,
        BossIntro = 9,        // remnant first engages (large moment)
        BossPhase = 10,       // phase 2/3 applied at decision boundary
        BossDefeated = 11,    // remnant broken (large moment)
        SanctuaryRest = 12,   // rest/heal at a sanctuary (breather)
        Resonance = 13,       // Dawnbrand resonance unlock moment
        Refused = 14,         // queued press refused for good (never silent)
        DawnbrandReady = 15,  // cooldown finished (pop + tick, owns frequency)
        Death = 16,           // Elyra down, sanctuary return follows
        Respawn = 17,         // back at the sanctuary (fade in)
    }

    public static class GameFeelRules
    {
        // ---- Shake: trauma^2, additive camera offset applied last,
        // never on the HUD, decays on unscaled time even in a freeze.
        public const double TraumaLight = 0.15;
        public const double TraumaHeavy = 0.40;
        public const double TraumaSlam = 0.70;
        public const double TraumaCap = 1.0;
        /// <summary>Trauma units lost per unscaled second: a light hit
        /// settles in ~0.11 s, heavy in ~0.29 s of visible shake
        /// (amplitude is trauma^2, so the tail is sub-pixel).</summary>
        public const double TraumaDecayPerSecond = 1.4;
        /// <summary>Peak camera offset at trauma 1, world units. Small:
        /// pose change beats shake; the telegraph must stay readable.</summary>
        public const double MaxShakeUnits = 0.16;

        // ---- Flash: flat white/hot, 60-80 ms; large flashes <= 3/s.
        public const double FlashSeconds = 0.07;
        public const double MinLargeFlashIntervalSeconds = 1.0 / 3.0;
        public const double ReduceFlashAlphaScale = 0.35;

        // ---- Damage numbers: pooled, capped, after the freeze.
        public const int MaxDamageNumbers = 12;
        public const double DamageNumberLifeSeconds = 0.75;
        public const double DamageNumberRiseUnits = 0.55;

        // ---- Moments / transitions (UI transitions 120-250 ms).
        public const double UiTransitionSeconds = 0.18;
        public const double BannerFadeInSeconds = 0.25;
        public const double BannerFadeOutSeconds = 0.50;
        public const double BossBannerSeconds = 2.4;
        public const double SanctuaryBannerSeconds = 2.0;
        public const double DeathFadeOutSeconds = 0.45;
        public const double RespawnFadeInSeconds = 0.60;
        public const double BootFadeInSeconds = 0.60;

        /// <summary>Trauma added by one event. Telegraph warnings add
        /// none: shaking the camera while the player reads a windup
        /// would spend readability for nothing.</summary>
        public static double TraumaFor(FeelEvent e)
        {
            switch (e)
            {
                case FeelEvent.Hit: return TraumaLight;
                case FeelEvent.Finisher: return 0.25;
                case FeelEvent.Kill: return 0.30;
                case FeelEvent.Cast: return 0.20;
                case FeelEvent.PlayerHurt: return 0.35;
                case FeelEvent.PlayerHeavyHurt: return 0.55;
                case FeelEvent.BossIntro: return TraumaHeavy;
                case FeelEvent.BossPhase: return 0.45;
                case FeelEvent.BossDefeated: return 0.50;
                case FeelEvent.Resonance: return 0.20;
                case FeelEvent.Death: return 0.60;
                default: return 0.0; // telegraphs, sanctuary, UI, respawn
            }
        }

        public static double AddTrauma(double current, FeelEvent e)
        {
            double next = current + TraumaFor(e);
            if (next < 0.0) return 0.0;
            return next > TraumaCap ? TraumaCap : next;
        }

        /// <summary>Decay on unscaled dt so a hitstop freeze or slow-mo
        /// never stalls the settle; reaches exactly 0.</summary>
        public static double DecayTrauma(double trauma, double unscaledDt)
        {
            if (unscaledDt <= 0.0) return Clamp01(trauma);
            double next = trauma - TraumaDecayPerSecond * unscaledDt;
            return next <= 0.0 ? 0.0 : Clamp01(next);
        }

        /// <summary>trauma^2 amplitude, accessibility slider 0..1
        /// (0 = no shake, outcome must still read from flash/pose).</summary>
        public static double ShakeAmplitude(double trauma, double shakeScale)
        {
            double t = Clamp01(trauma);
            return t * t * MaxShakeUnits * Clamp01(shakeScale);
        }

        /// <summary>Screen-edge flash strength 0..1 for the event;
        /// 0 = no flash (small/UI events never flash the screen).</summary>
        public static double FlashStrengthFor(FeelEvent e)
        {
            switch (e)
            {
                case FeelEvent.Kill: return 0.35;
                case FeelEvent.PlayerHurt: return 0.55;
                case FeelEvent.PlayerHeavyHurt: return 0.80;
                case FeelEvent.BossIntro: return 0.40;
                case FeelEvent.BossPhase: return 0.50;
                case FeelEvent.BossDefeated: return 0.65;
                case FeelEvent.SanctuaryRest: return 0.30; // soft gold
                case FeelEvent.Resonance: return 0.55;     // soft gold
                case FeelEvent.Death: return 0.70;
                default: return 0.0;
            }
        }

        public static bool IsLargeFlash(FeelEvent e)
        {
            return FlashStrengthFor(e) >= 0.5;
        }

        /// <summary>Large-flash rate limiter (<= 3/s) + reduce-flash
        /// scaling. Returns the alpha to draw, 0 = suppressed.</summary>
        public static double FlashAlpha(FeelEvent e, double secondsSinceLastLargeFlash,
                                        bool reduceFlash)
        {
            double strength = FlashStrengthFor(e);
            if (strength <= 0.0) return 0.0;
            if (IsLargeFlash(e)
                && secondsSinceLastLargeFlash < MinLargeFlashIntervalSeconds)
                return 0.0;
            return strength * (reduceFlash ? ReduceFlashAlphaScale : 1.0);
        }

        // ---- Telegraph readability. The drawn footprint is the true
        // hit area from tick 0 and never grows/pulses; only fill
        // density and edge pulse carry time-left, so a player standing
        // outside the shape is safe at every progress value.
        /// <summary>Fill alpha multiplier: present from tick 0, denser
        /// as the strike nears. Floor 0.80 so the area never reads as
        /// "not yet dangerous".</summary>
        public static double TelegraphAlpha(double progress)
        {
            return 0.80 + 0.20 * Clamp01(progress);
        }

        /// <summary>Edge pulse 0..1: calm 2 Hz early, urgent 6 Hz in
        /// the last quarter (the dodge decision window). Shape and
        /// pattern still carry meaning for colourblind players.</summary>
        public static double TelegraphEdgePulse(double progress, double timeSeconds)
        {
            double p = Clamp01(progress);
            double hz = p < 0.75 ? 2.0 : 2.0 + 16.0 * (p - 0.75); // -> 6 Hz
            double phase = timeSeconds * hz;
            double frac = phase - Math.Floor(phase);
            double tri = frac < 0.5 ? frac * 2.0 : 2.0 - frac * 2.0;
            // Pulse depth also rises with progress: subtle early,
            // unmistakable at lock.
            return tri * (0.35 + 0.65 * p);
        }

        /// <summary>True in the final lock window: edge goes solid
        /// bright, the "move now" read.</summary>
        public static bool TelegraphLocked(double progress)
        {
            return progress >= 0.85;
        }

        // ---- Audio-visual sync hooks. One table: the cue that must
        // land on the same frame as the visual bundle. Events whose
        // cue the integrator already plays at the contact point map
        // to "" here so nothing double-fires; events that were silent
        // (boss telegraphs/intro/phase, refusal, cooldown-ready)
        // carry their existing production clip keys.
        public static string AudioCueFor(FeelEvent e)
        {
            switch (e)
            {
                case FeelEvent.BossTelegraphSweep: return "sfx_boss_telegraph_sweep";
                case FeelEvent.BossTelegraphSlam: return "sfx_boss_telegraph_slam";
                case FeelEvent.BossTelegraphPool: return "sfx_boss_telegraph_pool";
                case FeelEvent.BossIntro: return "sfx_boss_rise";
                case FeelEvent.BossPhase: return "sfx_boss_stagger";
                case FeelEvent.Refused: return "sfx_ui_denied";
                case FeelEvent.DawnbrandReady: return "sfx_dawnbrand_ready";
                default: return ""; // cue owned by the contact-point caller
            }
        }

        public static float AudioCueVolume(FeelEvent e)
        {
            switch (e)
            {
                case FeelEvent.BossTelegraphSlam: return 0.85f;
                case FeelEvent.BossTelegraphSweep:
                case FeelEvent.BossTelegraphPool: return 0.75f;
                case FeelEvent.BossIntro: return 0.9f;
                case FeelEvent.BossPhase: return 0.8f;
                case FeelEvent.Refused: return 0.45f;
                case FeelEvent.DawnbrandReady: return 0.5f;
                default: return 0f;
            }
        }

        /// <summary>Telegraph/hurt/ready cues own their frequencies:
        /// priority voices, music ducks, never buried under hits.</summary>
        public static bool AudioCuePriority(FeelEvent e)
        {
            return AudioCueFor(e).Length > 0 && e != FeelEvent.Refused;
        }

        /// <summary>Damage-number emphasis 0..1 from share of max HP:
        /// chip hits stay small, big hits pop. Never colour alone —
        /// size and (for the player) a leading minus carry it too.</summary>
        public static double DamageEmphasis(double amount, double maxHp)
        {
            if (maxHp <= 0.0 || amount <= 0.0) return 0.0;
            double share = amount / maxHp;
            double t = share / 0.20; // 20% of max HP = full emphasis
            return t > 1.0 ? 1.0 : t;
        }

        public static double Clamp01(double v)
        {
            if (double.IsNaN(v) || v < 0.0) return 0.0;
            return v > 1.0 ? 1.0 : v;
        }

        /// <summary>Canon-band validator for the feel numbers.</summary>
        public static List<string> Validate()
        {
            var errors = new List<string>();
            if (Math.Abs(TraumaFor(FeelEvent.Hit) - 0.15) > 1e-9)
                errors.Add("light-hit trauma must stay ~0.15 (design-specs)");
            if (TraumaFor(FeelEvent.BossIntro) > TraumaHeavy + 1e-9)
                errors.Add("boss intro trauma above heavy band");
            foreach (FeelEvent e in Enum.GetValues(typeof(FeelEvent)))
            {
                double t = TraumaFor(e);
                if (t < 0.0 || t > TraumaSlam)
                    errors.Add(e + " trauma outside 0..slam band");
                double f = FlashStrengthFor(e);
                if (f < 0.0 || f > 1.0)
                    errors.Add(e + " flash strength outside 0..1");
                string cue = AudioCueFor(e);
                if (cue.Length > 0 && AudioCueVolume(e) <= 0f)
                    errors.Add(e + " has a cue key but no volume");
            }
            double flash = FlashSeconds, largeGap = MinLargeFlashIntervalSeconds;
            double uiTransition = UiTransitionSeconds;
            int maxNumbers = MaxDamageNumbers;
            if (flash < 0.060 || flash > 0.080)
                errors.Add("flash must stay 60-80 ms");
            if (largeGap < 1.0 / 3.0 - 1e-9)
                errors.Add("large flashes must stay <= 3/s");
            if (uiTransition < 0.120 || uiTransition > 0.250)
                errors.Add("UI transition outside 120-250 ms");
            if (maxNumbers <= 0 || maxNumbers > 16)
                errors.Add("damage numbers must stay pooled/capped");
            if (TelegraphAlpha(0.0) < 0.8 || TelegraphAlpha(1.0) > 1.0)
                errors.Add("telegraph fill must read from tick 0");
            // Boss telegraph kinds must be audibly distinct (shape +
            // sound, never colour alone).
            string sweep = AudioCueFor(FeelEvent.BossTelegraphSweep);
            string slam = AudioCueFor(FeelEvent.BossTelegraphSlam);
            string pool = AudioCueFor(FeelEvent.BossTelegraphPool);
            if (sweep.Length == 0 || sweep == slam || slam == pool || sweep == pool)
                errors.Add("boss telegraph cues must exist and differ per kind");
            return errors;
        }
    }
}
