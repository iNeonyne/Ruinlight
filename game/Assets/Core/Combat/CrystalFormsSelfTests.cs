// Framework-free self-tests for crystal forms. Call RunAll() from an
// EditMode test, a debug menu, or any headless harness; empty = pass.
// Covers the DESIGN.md contract: exact form/skill numbers, legacy parity
// (Dawnbrand/Cinder/Umbral/Eclipse reused, not re-typed), stable IDs,
// switch rules (morph 21 ticks, switch cooldown 60, ultimate lock,
// denial reasons) and cooldown persistence across forms.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Combat
{
    public static class CrystalFormsSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();

            // Catalog contract.
            foreach (string error in CrystalFormCatalog.Validate())
                failures.Add("validator: " + error);

            // Forms: element identity, unlock chapters, basic chains.
            CrystalFormDefinition dual = CrystalFormCatalog.GetForm(FormId.DualBlades);
            CrystalFormDefinition sword = CrystalFormCatalog.GetForm(FormId.Sword);
            CrystalFormDefinition scythe = CrystalFormCatalog.GetForm(FormId.Scythe);
            Check(failures, "dual is Radiance Ch.1",
                dual.Element == Element.Radiance && dual.UnlockChapter == 1);
            Check(failures, "sword is Ember Ch.2",
                sword.Element == Element.Ember && sword.UnlockChapter == 2);
            Check(failures, "scythe is Void Ch.4",
                scythe.Element == Element.Void && scythe.UnlockChapter == 4);
            Check(failures, "dual basic 4 hits", dual.BasicHitCount == 4);
            Near(failures, "dual basic total 310%", dual.BasicChainTotalApRatio, 3.10);
            Near(failures, "dual basic 0.92 s", dual.BasicChainDurationSeconds, 0.92);
            Near(failures, "dual finisher 120%", dual.BasicChainApRatios[3], 1.20);
            Check(failures, "dual steps in on basic hit", dual.StepInOnBasicHit);
            Check(failures, "sword basic reuses legacy chain",
                sword.BasicHitCount == 3
                && Math.Abs(sword.BasicChainTotalApRatio
                    - SkillCatalog.BasicChainTotalApRatio) < 1e-9
                && Math.Abs(sword.BasicChainDurationSeconds
                    - SkillCatalog.BasicChainDurationSeconds) < 1e-9);
            Near(failures, "scythe basic total 400%", scythe.BasicChainTotalApRatio, 4.00);
            Near(failures, "scythe basic 1.45 s", scythe.BasicChainDurationSeconds, 1.45);
            Near(failures, "scythe basic arc 200", scythe.BasicArcDegrees, 200.0);
            Check(failures, "scythe finisher pulls", scythe.FinisherPullsLightEnemies);
            Check(failures, "basic chains ordered fast to slow",
                dual.BasicChainDurationSeconds < sword.BasicChainDurationSeconds
                && sword.BasicChainDurationSeconds < scythe.BasicChainDurationSeconds);

            // Skill 1s: legacy numbers reused exactly.
            ExpectLegacy(failures, FormSkillId.DawnbrandArc, SkillId.Dawnbrand);
            ExpectLegacy(failures, FormSkillId.CinderHalo, SkillId.CinderHalo);
            ExpectLegacy(failures, FormSkillId.UmbralLance, SkillId.UmbralLance);
            FormSkillDefinition dawn = CrystalFormCatalog.GetSkill(FormSkillId.DawnbrandArc);
            Near(failures, "Dawnbrand 2x110 CD5", dawn.ApRatioPerHit, 1.10);
            Check(failures, "Dawnbrand cast 12/18",
                dawn.StartupTicks == 12 && dawn.RecoveryTicks == 18);
            FormSkillDefinition cinder = CrystalFormCatalog.GetSkill(FormSkillId.CinderHalo);
            Near(failures, "Cinder shield 8%", cinder.ShieldPercentOfMaxHp, 0.08);
            Check(failures, "Cinder effects kept",
                (cinder.Effects & SkillEffectFlags.Burn) != 0
                && (cinder.Effects & SkillEffectFlags.AllyShield) != 0);
            FormSkillDefinition umbral = CrystalFormCatalog.GetSkill(FormSkillId.UmbralLance);
            Check(failures, "Umbral pierce+mark kept",
                (umbral.Effects & SkillEffectFlags.Pierce) != 0
                && (umbral.Effects & SkillEffectFlags.Mark) != 0);

            // New skills: exact DESIGN.md numbers.
            FormSkillDefinition twinfall = CrystalFormCatalog.GetSkill(FormSkillId.TwinfallCross);
            Near(failures, "Twinfall 3x80", twinfall.ApRatioPerHit, 0.80);
            Check(failures, "Twinfall CD7 cast 10/20",
                twinfall.CooldownSeconds == 7.0 && twinfall.StartupTicks == 10
                && twinfall.RecoveryTicks == 20);
            Near(failures, "Twinfall travel 3.2u", twinfall.RangeUnits, 3.2);
            Check(failures, "Twinfall dash-through, no i-frame flag",
                (twinfall.FormEffects & FormSkillEffectFlags.DashThroughTarget) != 0);
            FormSkillDefinition waltz = CrystalFormCatalog.GetSkill(FormSkillId.RadiantWaltz);
            Near(failures, "Waltz 5x55", waltz.ApRatioPerHit, 0.55);
            Check(failures, "Waltz CD10 cast 14/24 radius 1.6",
                waltz.CooldownSeconds == 10.0 && waltz.StartupTicks == 14
                && waltz.RecoveryTicks == 24 && Math.Abs(waltz.RadiusUnits - 1.6) < 1e-9);
            FormSkillDefinition emberfall = CrystalFormCatalog.GetSkill(FormSkillId.EmberfallCleave);
            Near(failures, "Emberfall 220%", emberfall.ApRatio, 2.20);
            Check(failures, "Emberfall CD9 cast 20/28 cone 2.4",
                emberfall.CooldownSeconds == 9.0 && emberfall.StartupTicks == 20
                && emberfall.RecoveryTicks == 28
                && Math.Abs(emberfall.RangeUnits - 2.4) < 1e-9);
            Near(failures, "Emberfall burning ground 40%/s",
                CrystalFormCatalog.EmberfallBurningGroundApRatioPerSecond, 0.40);
            Near(failures, "Emberfall burning ground 3 s", emberfall.DurationSeconds, 3.0);
            FormSkillDefinition forgeheart = CrystalFormCatalog.GetSkill(FormSkillId.ForgeheartAegis);
            Near(failures, "Forgeheart 120% burst", forgeheart.ApRatio, 1.20);
            Near(failures, "Forgeheart shield 14%", forgeheart.ShieldPercentOfMaxHp, 0.14);
            Check(failures, "Forgeheart CD12 cast 12/22 shield 5 s radius 2.2",
                forgeheart.CooldownSeconds == 12.0 && forgeheart.StartupTicks == 12
                && forgeheart.RecoveryTicks == 22 && forgeheart.DurationSeconds == 5.0
                && Math.Abs(forgeheart.RadiusUnits - 2.2) < 1e-9);
            FormSkillDefinition toll = CrystalFormCatalog.GetSkill(FormSkillId.ReapersToll);
            Near(failures, "Toll 180%", toll.ApRatio, 1.80);
            Check(failures, "Toll CD9 cast 22/30 360 radius 2.6",
                toll.CooldownSeconds == 9.0 && toll.StartupTicks == 22
                && toll.RecoveryTicks == 30 && toll.ArcDegrees == 360.0
                && Math.Abs(toll.RadiusUnits - 2.6) < 1e-9);
            Near(failures, "Toll marked +50%",
                CrystalFormCatalog.ReapersTollMarkedBonusPercent, 0.50);
            Check(failures, "Toll consumes mark",
                (toll.FormEffects & FormSkillEffectFlags.ConsumesMark) != 0);
            FormSkillDefinition orbit = CrystalFormCatalog.GetSkill(FormSkillId.GraveOrbit);
            Near(failures, "Grave Orbit 4x45", orbit.ApRatioPerHit, 0.45);
            Check(failures, "Grave Orbit CD11 cast 16/26 radius 2.4, 2 orbits",
                orbit.CooldownSeconds == 11.0 && orbit.StartupTicks == 16
                && orbit.RecoveryTicks == 26 && Math.Abs(orbit.RadiusUnits - 2.4) < 1e-9
                && CrystalFormCatalog.GraveOrbitOrbits == 2);
            Check(failures, "Grave Orbit blocks basic, walk move",
                (orbit.FormEffects & FormSkillEffectFlags.BlocksBasicAttackWhileActive) != 0
                && (orbit.FormEffects & FormSkillEffectFlags.MoveAtWalkSpeedWhileActive) != 0);

            // Every skill carries its form's fixed element; S2/S3 unlock by
            // milestone (chapter 0), Skill 1 with the form.
            foreach (FormId form in new[] { FormId.DualBlades, FormId.Sword, FormId.Scythe })
            {
                CrystalFormDefinition def = CrystalFormCatalog.GetForm(form);
                for (int slot = 1; slot <= 3; slot++)
                {
                    FormSkillDefinition skill = CrystalFormCatalog.GetSkill(form, slot);
                    Check(failures, def.DisplayName + " S" + slot + " element fixed",
                        skill.Element == def.Element && skill.Slot == slot
                        && skill.Form == form);
                }
                Check(failures, def.DisplayName + " S2/S3 milestone unlock",
                    CrystalFormCatalog.GetSkill(form, 2).UnlockChapter == 0
                    && CrystalFormCatalog.GetSkill(form, 3).UnlockChapter == 0);
            }

            // Ultimates: Eclipse numbers reused, Ch.8, gauge-gated, variant flags.
            foreach (FormId form in new[] { FormId.DualBlades, FormId.Sword, FormId.Scythe })
            {
                FormSkillDefinition ult = CrystalFormCatalog.GetUltimate(form);
                string name = CrystalFormCatalog.GetForm(form).DisplayName + " ult";
                Check(failures, name + " is slot 0 ultimate", ult.IsUltimate && ult.Slot == 0);
                Near(failures, name + " burst 400%", ult.ApRatio, SkillCatalog.EclipseBurstApRatio);
                Near(failures, name + " 12 s", ult.DurationSeconds, SkillCatalog.EclipseDurationSeconds);
                Check(failures, name + " Ch.8, no cooldown, Element.None",
                    ult.UnlockChapter == 8 && ult.CooldownSeconds == 0.0
                    && ult.Element == Element.None);
                Check(failures, name + " burst+cooldown-speed flags",
                    (ult.Effects & SkillEffectFlags.Burst) != 0
                    && (ult.Effects & SkillEffectFlags.CooldownSpeed) != 0);
            }
            Near(failures, "Twin Seraphim phantom 40%",
                CrystalFormCatalog.TwinSeraphimPhantomApRatio, 0.40);
            Near(failures, "Twin Seraphim dash CD halved",
                CrystalFormCatalog.TwinSeraphimDashCooldownMultiplier, 0.5);
            Near(failures, "Twin Seraphim step-in +50%",
                CrystalFormCatalog.TwinSeraphimStepInRangeMultiplier, 1.5);
            Near(failures, "Cinder Sovereign shields +50%",
                CrystalFormCatalog.CinderSovereignShieldMultiplier, 1.5);
            Check(failures, "Cinder Sovereign knockback immunity",
                (CrystalFormCatalog.GetSkill(FormSkillId.CinderSovereign).FormEffects
                    & FormSkillEffectFlags.KnockbackImmunity) != 0);
            Near(failures, "Pale Harvest arcs +40%",
                CrystalFormCatalog.PaleHarvestArcRadiusMultiplier, 1.4);
            Near(failures, "Pale Harvest explosion 150%",
                CrystalFormCatalog.PaleHarvestMarkedExplosionApRatio, 1.50);
            Check(failures, "Pale Harvest marks all, Toll keeps marks",
                (CrystalFormCatalog.GetSkill(FormSkillId.PaleHarvest).FormEffects
                    & FormSkillEffectFlags.MarksAllHit) != 0
                && (CrystalFormCatalog.GetSkill(FormSkillId.PaleHarvest).FormEffects
                    & FormSkillEffectFlags.ReapersTollKeepsMarks) != 0);

            // Stable IDs: unique, parseable round-trip, unknown refused.
            var seen = new HashSet<string>();
            foreach (FormId form in new[] { FormId.DualBlades, FormId.Sword, FormId.Scythe })
            {
                string id = CrystalFormCatalog.StableId(form);
                Check(failures, "form stable id unique: " + id, seen.Add(id));
                FormId parsed;
                Check(failures, "form stable id round-trips: " + id,
                    CrystalFormCatalog.TryParseFormId(id, out parsed) && parsed == form);
            }
            for (int i = 0; i < 12; i++)
            {
                var skill = (FormSkillId)i;
                string id = CrystalFormCatalog.StableId(skill);
                Check(failures, "skill stable id unique: " + id, seen.Add(id));
                FormSkillId parsed;
                Check(failures, "skill stable id round-trips: " + id,
                    CrystalFormCatalog.TryParseFormSkillId(id, out parsed) && parsed == skill);
            }
            FormId badForm;
            FormSkillId badSkill;
            Check(failures, "unknown stable ids refused",
                !CrystalFormCatalog.TryParseFormId("form.greatsword", out badForm)
                && !CrystalFormCatalog.TryParseFormSkillId("skill.nope", out badSkill)
                && !CrystalFormCatalog.TryParseFormSkillId(null, out badSkill));

            // Switch rules constants.
            Check(failures, "morph 21 ticks / 0.35 s",
                CrystalFormCatalog.MorphTicks == 21
                && Math.Abs(CrystalFormCatalog.MorphSeconds - 0.35) < 1e-9);
            Check(failures, "switch cooldown 60 ticks / 1.0 s",
                CrystalFormCatalog.SwitchCooldownTicks == 60
                && Math.Abs(CrystalFormCatalog.SwitchCooldownSeconds - 1.0) < 1e-9);

            // FormState: starts Dual-only, button hidden, denials named.
            var state = new FormState();
            FormSwitchDenial denial;
            Check(failures, "starts in Dual Blades", state.CurrentForm == FormId.DualBlades);
            Check(failures, "only Dual unlocked at start",
                state.UnlockedCount == 1 && state.IsUnlocked(FormId.DualBlades)
                && !state.IsUnlocked(FormId.Sword) && !state.IsUnlocked(FormId.Scythe));
            Check(failures, "form button hidden with one form", !state.FormButtonVisible);
            Check(failures, "switch to locked Sword denied",
                !state.TrySwitch(FormId.Sword, out denial)
                && denial == FormSwitchDenial.FormLocked);
            Check(failures, "switch to current form denied",
                !state.TrySwitch(FormId.DualBlades, out denial)
                && denial == FormSwitchDenial.AlreadyInForm);
            Check(failures, "cycle with one form denied",
                !state.TrySwitchNext(out denial) && denial == FormSwitchDenial.NoOtherForm);
            Check(failures, "invalid form denied",
                !state.TrySwitch((FormId)99, out denial)
                && denial == FormSwitchDenial.InvalidForm
                && !state.IsUnlocked((FormId)99));

            // Morph: 21 ticks, old form live until completion, cooldown
            // 60 ticks from morph start (39 left when morph ends).
            state.Unlock(FormId.Sword);
            Check(failures, "form button shows at two forms", state.FormButtonVisible);
            Check(failures, "switch to Sword starts morph",
                state.TrySwitch(FormId.Sword, out denial)
                && denial == FormSwitchDenial.None && state.IsMorphing
                && state.PendingForm == FormId.Sword
                && state.CurrentForm == FormId.DualBlades);
            Check(failures, "switch during morph denied",
                !state.TrySwitch(FormId.DualBlades, out denial)
                && denial == FormSwitchDenial.Morphing);
            for (int i = 0; i < 20; i++)
                Check(failures, "morph not complete at tick " + (i + 1), !state.Tick());
            Check(failures, "still Dual at morph tick 20",
                state.CurrentForm == FormId.DualBlades && state.IsMorphing);
            Check(failures, "morph completes at tick 21", state.Tick());
            Check(failures, "now Sword, morph over",
                state.CurrentForm == FormId.Sword && !state.IsMorphing
                && state.PendingForm == FormId.Sword);
            Check(failures, "switch cooldown 39 left after morph",
                state.SwitchCooldownTicksRemaining == 39);
            Check(failures, "switch during cooldown denied",
                !state.TrySwitch(FormId.DualBlades, out denial)
                && denial == FormSwitchDenial.SwitchCooldown);
            for (int i = 0; i < 38; i++) state.Tick();
            Check(failures, "cooldown not ready 1 tick early",
                !state.CanSwitch(FormId.DualBlades, out denial)
                && denial == FormSwitchDenial.SwitchCooldown);
            state.Tick();
            Check(failures, "switch ready at 60 ticks from morph start",
                state.CanSwitch(FormId.DualBlades, out denial)
                && denial == FormSwitchDenial.None);

            // Cycle order skips locked forms, then visits all three.
            Check(failures, "cycle Sword -> Dual (Scythe locked)",
                state.TrySwitchNext(out denial) && state.PendingForm == FormId.DualBlades);
            for (int i = 0; i < 60; i++) state.Tick();
            state.Unlock(FormId.Scythe);
            Check(failures, "cycle Dual -> Sword",
                state.TrySwitchNext(out denial) && state.PendingForm == FormId.Sword);
            for (int i = 0; i < 60; i++) state.Tick();
            Check(failures, "cycle Sword -> Scythe",
                state.TrySwitchNext(out denial) && state.PendingForm == FormId.Scythe);
            for (int i = 0; i < 60; i++) state.Tick();
            Check(failures, "cycle Scythe -> Dual wraps",
                state.TrySwitchNext(out denial) && state.PendingForm == FormId.DualBlades);
            for (int i = 0; i < 60; i++) state.Tick();

            // Ultimate locks the form until it ends.
            state.SetUltimateLock(true);
            Check(failures, "ultimate lock denies switch",
                state.UltimateLockActive
                && !state.TrySwitch(FormId.Sword, out denial)
                && denial == FormSwitchDenial.UltimateLocked
                && state.CurrentForm == FormId.DualBlades && !state.IsMorphing);
            state.SetUltimateLock(false);
            Check(failures, "switch allowed after ultimate ends",
                state.TrySwitch(FormId.Sword, out denial));

            // Reset: new game back to Dual-only.
            state.Reset();
            Check(failures, "reset re-locks to Dual only",
                state.CurrentForm == FormId.DualBlades && state.UnlockedCount == 1
                && !state.IsMorphing && !state.UltimateLockActive
                && state.SwitchCooldownTicksRemaining == 0);

            // Cooldown persistence: cast in one form, switch away and back;
            // the cooldown keeps ticking and is never reset by switching.
            var forms = new FormState();
            forms.UnlockAll();
            var cooldowns = new FormSkillCooldowns();
            Check(failures, "Twinfall casts", cooldowns.TryCast(FormSkillId.TwinfallCross));
            Check(failures, "Twinfall recast refused",
                !cooldowns.TryCast(FormSkillId.TwinfallCross));
            Check(failures, "other form skill unaffected",
                cooldowns.IsReady(FormSkillId.EmberfallCleave));
            Check(failures, "Twinfall cooldown 420 ticks",
                cooldowns.RemainingTicks(FormSkillId.TwinfallCross) == 420);
            FormSwitchDenial switchDenial;
            Check(failures, "switch away mid-cooldown",
                forms.TrySwitch(FormId.Scythe, out switchDenial));
            for (int i = 0; i < 60; i++) { forms.Tick(); cooldowns.Tick(); }
            Check(failures, "cooldown ticked while in Scythe (360 left)",
                forms.CurrentForm == FormId.Scythe
                && cooldowns.RemainingTicks(FormSkillId.TwinfallCross) == 360
                && !cooldowns.IsReady(FormSkillId.TwinfallCross));
            Check(failures, "switch back mid-cooldown",
                forms.TrySwitch(FormId.DualBlades, out switchDenial));
            for (int i = 0; i < 359; i++) { forms.Tick(); cooldowns.Tick(); }
            Check(failures, "Twinfall not ready at 419 ticks",
                !cooldowns.IsReady(FormSkillId.TwinfallCross));
            cooldowns.Tick();
            Check(failures, "Twinfall ready at 420 ticks despite switches",
                cooldowns.IsReady(FormSkillId.TwinfallCross));
            // Eclipse 2x speed drains form cooldowns too (Dawnbrand 300 in 150).
            cooldowns.TryCast(FormSkillId.DawnbrandArc);
            for (int i = 0; i < 149; i++) cooldowns.Tick(2);
            Check(failures, "2x cooldown not ready at 149 ticks",
                !cooldowns.IsReady(FormSkillId.DawnbrandArc));
            cooldowns.Tick(2);
            Check(failures, "2x cooldown ready at 150 ticks",
                cooldowns.IsReady(FormSkillId.DawnbrandArc));
            // Ultimates are gauge-gated: no cooldown entry ever blocks them.
            Check(failures, "ultimate has no cooldown",
                cooldowns.TryCast(FormSkillId.TwinSeraphim)
                && cooldowns.IsReady(FormSkillId.TwinSeraphim)
                && cooldowns.ReadyFraction(FormSkillId.TwinSeraphim) == 1.0);
            cooldowns.TryCast(FormSkillId.GraveOrbit);
            cooldowns.ResetAll();
            Check(failures, "sanctuary reset readies all form skills",
                cooldowns.IsReady(FormSkillId.GraveOrbit));

            return failures;
        }

        private static void ExpectLegacy(List<string> failures, FormSkillId formSkill, SkillId legacyId)
        {
            FormSkillDefinition form = CrystalFormCatalog.GetSkill(formSkill);
            SkillDefinition legacy = SkillCatalog.Get(legacyId);
            Check(failures, form.DisplayName + " reuses legacy " + legacyId,
                form.HasLegacySkillId && form.LegacySkillId == legacyId
                && form.Element == legacy.Element
                && Math.Abs(form.CooldownSeconds - legacy.CooldownSeconds) < 1e-9
                && Math.Abs(form.ApRatio - legacy.ApRatio) < 1e-9
                && form.HitCount == legacy.HitCount
                && form.StartupTicks == legacy.StartupTicks
                && form.RecoveryTicks == legacy.RecoveryTicks);
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static void Near(List<string> failures, string name, double actual, double expected)
        {
            if (Math.Abs(actual - expected) > 1e-9)
                failures.Add(name + ": expected " + expected + ", got " + actual);
        }
    }
}
