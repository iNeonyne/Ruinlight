// Headless contract checks over the combat table. A failure here blocks
// the tuning change (it is not a warning): fixed elements, legal windups,
// monotonic salience, caps, ascending TTK bands, non-lethal ultimate.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Combat
{
    public static class CombatValidator
    {
        /// <summary>Empty list = table is legal. Run in EditMode tests and before content commits.</summary>
        // CS0162: most checks compare compile-time constants, so the compiler
        // proves the error branches unreachable while the table is legal.
        // That is the point of the contract: change a constant and the check
        // becomes reachable and fires. Silence the warning, keep the checks.
#pragma warning disable CS0162
        public static List<string> ValidateCatalog()
        {
            var errors = new List<string>();

            // Fixed elements, forever.
            ExpectElement(errors, SkillId.Dawnbrand, Element.Radiance);
            ExpectElement(errors, SkillId.CinderHalo, Element.Ember);
            ExpectElement(errors, SkillId.UmbralLance, Element.Void);
            if (Enum.IsDefined(typeof(Element), 4))
                errors.Add("a fourth element exists; corruption is not an element");

            // Basic chain arithmetic.
            double sum = 0.0;
            foreach (double ratio in SkillCatalog.BasicChainApRatios) sum += ratio;
            if (Math.Abs(sum - SkillCatalog.BasicChainTotalApRatio) > 1e-9)
                errors.Add("basic chain hits do not sum to the stated total AP ratio");
            if (SkillCatalog.BasicChainDurationSeconds <= 0.0)
                errors.Add("basic chain duration must be positive");

            // Cooldown skills: positive cooldown, positive damage, cast lock.
            foreach (SkillId id in new[] { SkillId.Dawnbrand, SkillId.CinderHalo, SkillId.UmbralLance })
            {
                SkillDefinition def = SkillCatalog.Get(id);
                if (def.CooldownSeconds <= 0.0) errors.Add(id + " must have a cooldown");
                if (def.ApRatio <= 0.0) errors.Add(id + " must deal damage");
                if (def.StartupTicks <= 0 || def.RecoveryTicks <= 0)
                    errors.Add(id + " must have cast startup/recovery (no instant skills)");
            }

            // Mechanics-plan numbers, exact (audit-aligned).
            ExpectNear(errors, "basic hit 1 90%", SkillCatalog.BasicChainApRatios[0], 0.90);
            ExpectNear(errors, "basic hit 2 100%", SkillCatalog.BasicChainApRatios[1], 1.00);
            ExpectNear(errors, "basic finisher 140%", SkillCatalog.BasicChainApRatios[2], 1.40);
            SkillDefinition dawn = SkillCatalog.Get(SkillId.Dawnbrand);
            ExpectNear(errors, "Dawnbrand CD 5s", dawn.CooldownSeconds, 5.0);
            if (dawn.HitCount != 2) errors.Add("Dawnbrand must hit twice");
            ExpectNear(errors, "Dawnbrand 110% per hit", dawn.ApRatioPerHit, 1.10);
            SkillDefinition cinder = SkillCatalog.Get(SkillId.CinderHalo);
            ExpectNear(errors, "Cinder CD 8s", cinder.CooldownSeconds, 8.0);
            ExpectNear(errors, "Cinder 160%", cinder.ApRatio, 1.60);
            ExpectNear(errors, "Cinder ally shield 8%", cinder.ShieldPercentOfMaxHp, 0.08);
            foreach (SkillEffectFlags flag in new[]
                { SkillEffectFlags.Burn, SkillEffectFlags.Knockback,
                  SkillEffectFlags.ClearsProjectiles, SkillEffectFlags.AllyShield })
                if ((cinder.Effects & flag) == 0) errors.Add("Cinder Halo missing effect " + flag);
            SkillDefinition umbral = SkillCatalog.Get(SkillId.UmbralLance);
            ExpectNear(errors, "Umbral CD 12s", umbral.CooldownSeconds, 12.0);
            ExpectNear(errors, "Umbral 300%", umbral.ApRatio, 3.00);
            if ((umbral.Effects & SkillEffectFlags.Pierce) == 0
                || (umbral.Effects & SkillEffectFlags.Mark) == 0)
                errors.Add("Umbral Lance must pierce and mark");
            ExpectNear(errors, "Eclipse burst 400%",
                SkillCatalog.Get(SkillId.EclipseRequiem).ApRatio, 4.00);
            ExpectNear(errors, "Eclipse +35%", SkillCatalog.EclipseDamageBonusPercent, 0.35);
            ExpectNear(errors, "Eclipse duration 12s", SkillCatalog.EclipseDurationSeconds, 12.0);
            if (SkillCatalog.EclipseCooldownSpeedMultiplier != 2)
                errors.Add("Eclipse cooldown speed must be 2x");
            if (SkillCatalog.Get(SkillId.EclipseRequiem).StartupTicks <= 0)
                errors.Add("Eclipse Requiem must have cast startup (no instant ultimate)");

            // Cinder shield can never be permanently up.
            if (SkillCatalog.CinderShieldDurationSeconds >= SkillCatalog.Get(SkillId.CinderHalo).CooldownSeconds)
                errors.Add("Cinder Halo shield lifetime must stay under its cooldown");
            if (SkillCatalog.CinderShieldPercentOfMaxHp <= 0.0)
                errors.Add("Cinder Halo shield must be positive");

            // Ultimate: buff, gauge-gated, never lethal at any HP.
            SkillDefinition ult = SkillCatalog.Get(SkillId.EclipseRequiem);
            if (ult.CooldownSeconds != 0.0)
                errors.Add("Eclipse Requiem is gauge-gated; it must not also carry a cooldown");
            if (SkillCatalog.EclipseDamageBonusPercent <= 0.0)
                errors.Add("Eclipse Requiem damage bonus must be positive");
            foreach (double hp in new[] { 1.0, 2.0, 50.0, 500.0, 1000.0 })
            {
                double paid = ElyraStats.UltimateSelfDamage(hp, 1000.0);
                if (hp - paid < ElyraStats.UltimateHpFloor - 1e-9)
                    errors.Add("ultimate self-damage is lethal at " + hp + " HP");
            }

            // Dash: i-frames from the dash-start tick (audit: a delayed
            // start quantised a tick late), ending before the dash ends.
            if (!(DashRules.IFrameStartSeconds == 0.0
                  && DashRules.IFrameStartSeconds < DashRules.IFrameEndSeconds
                  && DashRules.IFrameEndSeconds < DashRules.DurationSeconds))
                errors.Add("dash i-frames must start at dash start and end before dash end");
            if (!DashRules.IsInvulnerableAt(0.0))
                errors.Add("dash must be invulnerable on its start tick");
            if (DashRules.InputBufferSeconds < 0.20)
                errors.Add("input buffer must stay widened (>= 200 ms)");
            if (AttackChainRules.BufferTicks < 12)
                errors.Add("chain buffer must stay widened (>= 12 ticks)");

            // Hitstop: present, ordered, capped.
            if (!(HitstopRules.BasicHitTicks > 0
                  && HitstopRules.BasicFinisherTicks > HitstopRules.BasicHitTicks
                  && HitstopRules.UltimateBurstTicks > HitstopRules.SkillHitTicks
                  && HitstopRules.MaxTicks >= HitstopRules.UltimateBurstTicks))
                errors.Add("hitstop ticks must be positive, ordered and capped");
            if (DashRules.CooldownSeconds <= DashRules.DurationSeconds)
                errors.Add("dash cooldown must outlast the dash itself");

            // Telegraphs: legal, monotonic windup/salience/damage band.
            double previousWindup = 0.0;
            int previousSalience = -1;
            double previousDamageMax = 0.0;
            foreach (TelegraphTier tier in Enum.GetValues(typeof(TelegraphTier)))
            {
                double windup = TelegraphRules.WindupSeconds(tier);
                if (!TelegraphRules.IsWindupLegal(tier, windup))
                    errors.Add(tier + " windup is below its own legal minimum");
                if (windup <= previousWindup)
                    errors.Add("telegraph windups must rise with tier (" + tier + ")");
                if (TelegraphRules.SalienceRank(tier) <= previousSalience)
                    errors.Add("telegraph salience must rise with tier (" + tier + ")");
                double dmgMin, dmgMax;
                TelegraphRules.DamagePercentBand(tier, out dmgMin, out dmgMax);
                if (dmgMin <= 0.0 || dmgMax <= dmgMin || dmgMax > 0.40)
                    errors.Add(tier + " telegraph damage band malformed");
                if (dmgMin < previousDamageMax - 1e-9)
                    errors.Add(tier + " telegraph damage band overlaps previous tier");
                if (!TelegraphRules.IsDamagePercentLegal(tier, (dmgMin + dmgMax) * 0.5))
                    errors.Add(tier + " telegraph damage band rejects its own midpoint");
                previousWindup = windup;
                previousSalience = TelegraphRules.SalienceRank(tier);
                previousDamageMax = dmgMax;
            }

            // Caps (applied mechanics, gdd-canon S5.7).
            if (TelegraphRules.MaxLiveEnemies != 6) errors.Add("live-enemy cap must be 6");
            if (TelegraphRules.MaxConcurrentTelegraphs != 3) errors.Add("telegraph cap must be 3");
            if (TelegraphRules.StandardThreatMin != 8 || TelegraphRules.StandardThreatMax != 12)
                errors.Add("standard pack threat must be 8-12");
            if (TelegraphRules.PeakThreatMin != 14 || TelegraphRules.PeakThreatMax != 18)
                errors.Add("peak pack threat must be 14-18");
            if (TelegraphRules.AttackTokenCapForChapter(1) != 1)
                errors.Add("Ch.1 attack token cap must be 1");
            if (TelegraphRules.AttackTokenCapForChapter(2) != 2)
                errors.Add("standard attack token cap must be 2");
            if (TelegraphRules.AttackTokenCapForChapter(TelegraphRules.LateTokenChapterStart) != 3)
                errors.Add("late attack token cap must be 3");
            if (TelegraphRules.AttackTokensLate > TelegraphRules.MaxConcurrentTelegraphs)
                errors.Add("attack tokens must not exceed the telegraph cap");

            // Applied prices/multipliers (gdd-canon 2026-12-26).
            if (ElyraStats.RepairEnergyCost != 25.0) errors.Add("repair cost must be 25 energy");
            if (ElyraStats.ResistantMultiplier != 0.65) errors.Add("resist multiplier must be x0.65");
            if (ElyraStats.WeakMultiplier != 1.35) errors.Add("weak multiplier must be x1.35");

            // TTK bands: positive, ordered, ascending by tier.
            double previousMax = 0.0;
            foreach (EnemyTier tier in Enum.GetValues(typeof(EnemyTier)))
            {
                TtkBand band = TtkBalance.BandFor(tier);
                if (band.MinSeconds <= 0.0 || band.MaxSeconds <= band.MinSeconds)
                    errors.Add(tier + " TTK band is malformed");
                if (band.MinSeconds < previousMax)
                    errors.Add(tier + " TTK band overlaps the previous tier");
                previousMax = band.MaxSeconds;
            }

            // Scaling sanity.
            if (ElyraStats.MaxHp(1) != ElyraStats.BaseMaxHp) errors.Add("L1 HP must equal base HP");
            if (ElyraStats.AttackPower(1) != ElyraStats.BaseAttackPower) errors.Add("L1 AP must equal base AP");
            if (ElyraStats.MaxHp(ElyraStats.LevelCap) <= ElyraStats.MaxHp(1))
                errors.Add("HP must grow with level");

            return errors;
        }
#pragma warning restore CS0162

        private static void ExpectNear(List<string> errors, string name, double actual, double expected)
        {
            if (Math.Abs(actual - expected) > 1e-9)
                errors.Add(name + ": expected " + expected + ", got " + actual);
        }

        private static void ExpectElement(List<string> errors, SkillId id, Element expected)
        {
            Element actual = SkillCatalog.Get(id).Element;
            if (actual != expected)
                errors.Add(id + " element is " + actual + ", fixed element is " + expected);
        }
    }
}
