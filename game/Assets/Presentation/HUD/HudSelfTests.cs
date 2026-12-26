// Framework-free self-tests for the touch HUD (pure layout/state/rules).
// Call RunAll() from an EditMode test, a debug menu, or any headless
// harness; empty list = pass. Mirrors CombatSelfTests' pattern.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Gameplay.Combat;

namespace Eclipsia.Presentation.Hud
{
    public static class HudSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            LayoutSweep(failures);
            SafeArea(failures);
            Stick(failures);
            Buffer(failures);
            Rules(failures);
            FromCombatSeparation(failures);
            FormKit(failures);
            return failures;
        }

        // ------------------------------------------------------------ layout

        private static void LayoutSweep(List<string> failures)
        {
            // POCO X6 Pro 2712x1220, 1080p, 720p, 20:9, 16:9 tablet-ish.
            float[][] sizes =
            {
                new[] { 2712f, 1220f }, new[] { 1920f, 1080f },
                new[] { 1280f, 720f }, new[] { 2400f, 1080f },
                new[] { 1600f, 900f },
            };
            for (int i = 0; i < sizes.Length; i++)
            {
                float w = sizes[i][0], h = sizes[i][1];
                string tag = (int)w + "x" + (int)h;
                CheckLayout(failures, tag, HudLayout.Compute(
                    w, h, new Rect2(0f, 0f, w, h), false));
                CheckLayout(failures, tag + " mirrored", HudLayout.Compute(
                    w, h, new Rect2(0f, 0f, w, h), true));
            }

            // POCO punch-hole: safe area inset from the left in landscape.
            HudLayout poco = HudLayout.Compute(2712f, 1220f,
                HudLayout.SafeRectTopLeft(2712f, 1220f, 110f, 0f, 2602f, 1220f), false);
            CheckLayout(failures, "POCO safe-area", poco);
            Check(failures, "POCO bars clear of punch-hole", poco.HpBar.X >= 110f);
            Check(failures, "POCO stick clear of punch-hole",
                poco.StickBase.Bounds.X >= 110f);

            // Touch targets at POCO density (~446 dpi => dp = px * 160/446).
            float dp = 160f / 446f;
            Check(failures, "attack target 64-84dp",
                InRange(poco.Attack.Radius * 2f * dp, 64f, 88f));
            Check(failures, "skill target >=64dp", poco.Skill1.Radius * 2f * dp >= 64f);
            Check(failures, "dash target >=64dp", poco.Dash.Radius * 2f * dp >= 64f);
            Check(failures, "ult target >=64dp", poco.Ultimate.Radius * 2f * dp >= 64f);
            Check(failures, "repair target >=64dp", poco.Repair.Radius * 2f * dp >= 64f);
            Check(failures, "form target >=64dp", poco.Form.Radius * 2f * dp >= 64f);

            // Scale policy: reference size = 1, match-0.5 between axes.
            Near(failures, "scale at reference", HudLayout.ComputeScale(1920f, 1080f), 1f);
            Near(failures, "scale at 720p", HudLayout.ComputeScale(1280f, 720f), 2f / 3f);
        }

        private static void CheckLayout(List<string> failures, string tag, HudLayout layout)
        {
            HudCircle[] buttons =
            {
                layout.Attack, layout.Dash, layout.Skill1, layout.Skill2,
                layout.Skill3, layout.Ultimate, layout.Repair, layout.Form,
            };
            string[] names = { "attack", "dash", "skill1", "skill2", "skill3", "ult", "repair", "form" };

            for (int i = 0; i < buttons.Length; i++)
            {
                Check(failures, tag + " " + names[i] + " inside safe area",
                    Inside(buttons[i].Bounds, layout.Safe));
                // Centre third stays gameplay: no button centre in it.
                float third = layout.ScreenWidth / 3f;
                Check(failures, tag + " " + names[i] + " outside centre third",
                    buttons[i].Center.X < third || buttons[i].Center.X > third * 2f);
                for (int j = i + 1; j < buttons.Length; j++)
                {
                    float gap = buttons[i].DistanceTo(buttons[j])
                        - buttons[i].Radius - buttons[j].Radius;
                    Check(failures, tag + " " + names[i] + "/" + names[j] + " gap",
                        gap >= 10f * layout.Scale);
                }
            }

            Check(failures, tag + " stick inside safe area",
                Inside(layout.StickBase.Bounds, layout.Safe));
            Check(failures, tag + " stick zone clear of buttons",
                !layout.StickZone.Overlaps(layout.Skill3.Bounds)
                && !layout.StickZone.Overlaps(layout.Dash.Bounds));
            Check(failures, tag + " bars inside safe area",
                Inside(layout.HpBar, layout.Safe)
                && Inside(layout.RepairBar, layout.Safe)
                && Inside(layout.UltBar, layout.Safe));
            Check(failures, tag + " bars do not overlap",
                !layout.HpBar.Overlaps(layout.RepairBar)
                && !layout.RepairBar.Overlaps(layout.UltBar));
            Check(failures, tag + " repair button clear of bars",
                !layout.Repair.Bounds.Overlaps(layout.HpBar)
                && !layout.Repair.Bounds.Overlaps(layout.UltBar));
            // Thumbs never cross: stick and attack on opposite halves.
            Check(failures, tag + " thumbs on opposite halves",
                (layout.StickBase.Center.X < layout.ScreenWidth * 0.5f)
                != (layout.Attack.Center.X < layout.ScreenWidth * 0.5f));
            // Floating origin clamp keeps the whole base in the safe area.
            Vec2 clamped = layout.ClampStickOrigin(new Vec2(-500f, 99999f));
            var clampedBase = new HudCircle(clamped, layout.StickBase.Radius);
            Check(failures, tag + " clamped stick origin inside safe area",
                Inside(clampedBase.Bounds, layout.Safe));
        }

        private static bool Inside(Rect2 inner, Rect2 outer)
        {
            const float eps = 0.5f;
            return inner.X >= outer.X - eps && inner.Y >= outer.Y - eps
                && inner.MaxX <= outer.MaxX + eps && inner.MaxY <= outer.MaxY + eps;
        }

        private static void SafeArea(List<string> failures)
        {
            // Bottom-left -> top-left conversion.
            Rect2 r = HudLayout.SafeRectTopLeft(2000f, 1000f, 100f, 50f, 1800f, 900f);
            Near(failures, "safe x", r.X, 100f);
            Near(failures, "safe y top", r.Y, 50f);
            Near(failures, "safe w", r.W, 1800f);
            Near(failures, "safe h", r.H, 900f);
            // Empty report falls back to full screen (view keeps last good).
            Rect2 empty = HudLayout.SafeRectTopLeft(2000f, 1000f, 0f, 0f, 0f, 0f);
            Near(failures, "empty safe fallback w", empty.W, 2000f);
            Near(failures, "empty safe fallback h", empty.H, 1000f);
            // Overflowing report clamps inside the screen.
            Rect2 over = HudLayout.SafeRectTopLeft(2000f, 1000f, -50f, -50f, 3000f, 2000f);
            Check(failures, "safe clamp inside screen",
                over.X >= 0f && over.Y >= 0f && over.MaxX <= 2000f && over.MaxY <= 1000f);
        }

        // ------------------------------------------------------------- stick

        private static void Stick(List<string> failures)
        {
            Vec2 origin = new Vec2(200f, 200f);
            Check(failures, "stick centre is zero",
                HudStick.Evaluate(origin, origin, 100f).Length == 0f);
            Check(failures, "stick inside deadzone is zero",
                HudStick.Evaluate(origin, new Vec2(215f, 200f), 100f).Length == 0f);
            Vec2 half = HudStick.Evaluate(origin, new Vec2(259f, 200f), 100f);
            Check(failures, "stick half tilt rescales past deadzone",
                half.X > 0.4f && half.X < 0.6f && Math.Abs(half.Y) < 0.001f);
            Vec2 full = HudStick.Evaluate(origin, new Vec2(400f, 200f), 100f);
            Near(failures, "stick over-tilt caps at 1", full.Length, 1f);
            Check(failures, "full tilt runs", HudStick.IsRun(full));
            Check(failures, "half tilt walks", !HudStick.IsRun(half));
            // Screen->ground matches InputSystemAdapter: up-screen moves
            // north-east ground diagonal, right-screen south-east.
            Vec2 up = HudStick.ScreenToGround(new Vec2(0f, 1f));
            Check(failures, "screen up = ground NE", up.X > 0.6f && up.Y > 0.6f);
            Vec2 right = HudStick.ScreenToGround(new Vec2(1f, 0f));
            // Adapter parity: (0.5,-0.5), magnitude <1 (inherited anisotropy,
            // integrator fixes both adapters together or neither).
            Check(failures, "screen right = ground SE",
                right.X > 0.4f && right.Y < -0.4f
                && Math.Abs(right.X + right.Y) < 0.001f);
        }

        // ------------------------------------------------------------ buffer

        private static void Buffer(List<string> failures)
        {
            var buffer = new HudInputBuffer();
            buffer.Press(HudAction.Skill1, 10f);
            Check(failures, "buffer window is the one 200ms tune",
                Math.Abs(HudInputBuffer.DefaultWindowSeconds - 0.200f) < 0.001f);
            Check(failures, "buffered press consumes inside 200ms",
                buffer.Consume(HudAction.Skill1, 10.19f));
            Check(failures, "consumed press does not refire",
                !buffer.Consume(HudAction.Skill1, 10.11f));
            buffer.Press(HudAction.Skill2, 10f);
            Check(failures, "stale press expires after 200ms",
                !buffer.Consume(HudAction.Skill2, 10.21f));
            buffer.Press(HudAction.Dash, 10f);
            buffer.Clear();
            Check(failures, "clear drops pending presses",
                !buffer.Peek(HudAction.Dash, 10.01f, HudInputBuffer.DefaultWindowSeconds));
            // Actions buffer independently.
            buffer.Press(HudAction.Attack, 10f);
            Check(failures, "buffer slots independent",
                !buffer.Peek(HudAction.Ultimate, 10.01f, HudInputBuffer.DefaultWindowSeconds)
                && buffer.Peek(HudAction.Attack, 10.01f, HudInputBuffer.DefaultWindowSeconds));
        }

        // ------------------------------------------------------------- rules

        private static void Rules(List<string> failures)
        {
            HudState s = HudState.Default();
            Check(failures, "default skills locked (story gates)",
                !s.Skill1.Unlocked && !s.Skill2.Unlocked && !s.Skill3.Unlocked);
            Check(failures, "locked skill denied with reason",
                HudRules.DeniedReason(HudAction.Skill1, s) == HudDenied.Locked);
            Check(failures, "attack never denied by HUD",
                HudRules.DeniedReason(HudAction.Attack, s) == HudDenied.None);
            Check(failures, "dash never swallowed by HUD",
                HudRules.DeniedReason(HudAction.Dash, s) == HudDenied.None);
            Check(failures, "ult locked by default (Ch.1 story gate)",
                !s.UltimateUnlocked
                && HudRules.DeniedReason(HudAction.Ultimate, s) == HudDenied.Locked);
            s.UltimateUnlocked = true;
            Check(failures, "unlocked ult denied until full",
                HudRules.DeniedReason(HudAction.Ultimate, s) == HudDenied.UltimateNotFull);
            Check(failures, "repair denied below 25 energy",
                HudRules.DeniedReason(HudAction.Repair, s) == HudDenied.RepairNotEnough);

            s.Skill1.Unlocked = true;
            s.Skill1.CooldownRemaining = 2.5f;
            Check(failures, "cooling skill denied",
                HudRules.DeniedReason(HudAction.Skill1, s) == HudDenied.OnCooldown);
            Near(failures, "ready fraction mid-cooldown", s.Skill1.ReadyFraction, 0.5f);
            s.Skill1.CooldownRemaining = 0f;
            Check(failures, "ready skill allowed",
                HudRules.DeniedReason(HudAction.Skill1, s) == HudDenied.None);

            s.UltimateGauge = s.UltimateMax;
            Check(failures, "full ult allowed",
                HudRules.DeniedReason(HudAction.Ultimate, s) == HudDenied.None);
            s.UltimateActive = true;
            Check(failures, "active ult denied",
                HudRules.DeniedReason(HudAction.Ultimate, s) == HudDenied.UltimateActive);
            s.UltimateActive = false;

            s.RepairEnergy = (float)ElyraStats.RepairEnergyCost;
            Check(failures, "repair at full HP denied (no waste)",
                HudRules.DeniedReason(HudAction.Repair, s) == HudDenied.HealthFull);
            s.Hp = 500f;
            Check(failures, "repair allowed when hurt and affordable",
                HudRules.DeniedReason(HudAction.Repair, s) == HudDenied.None);
            Near(failures, "repair cost tick at 25%", s.RepairCostFraction, 0.25f);

            s.Hp = 250f;
            Check(failures, "low HP flag at 25%", s.LowHp);
            s.Hp = 0f;
            Check(failures, "dead denies everything",
                HudRules.DeniedReason(HudAction.Attack, s) == HudDenied.Dead);
            Check(failures, "denied reasons have player text",
                HudRules.DeniedText(HudDenied.Locked).Length > 0
                && HudRules.DeniedText(HudDenied.UltimateNotFull).Length > 0);
        }

        private static void FromCombatSeparation(List<string> failures)
        {
            var health = new HealthState(1000.0);
            var repair = new RepairEnergyPool();
            var ultimate = new UltimateGauge();
            var cooldowns = new SkillCooldowns();
            var eclipse = new EclipseState();
            health.ApplyDamage(400.0);
            health.AddShield(120.0);
            repair.Add(45.0);
            ultimate.Add(72.0);
            cooldowns.TryCast(SkillId.Dawnbrand);

            HudState s = HudState.FromCombat(health, repair, ultimate, cooldowns,
                eclipse, true, false, false, 0.2f, 0.55f);
            Near(failures, "hp from combat", s.Hp, 600f);
            Near(failures, "shield separate from hp", s.Shield, 120f);
            Near(failures, "repair pool separate", s.RepairEnergy, 45f);
            Near(failures, "ult gauge separate", s.UltimateGauge, 72f);
            Check(failures, "dawnbrand unlocked + cooling",
                s.Skill1.Unlocked && s.Skill1.CooldownRemaining > 4.9f);
            Check(failures, "cinder still locked, cooldown untouched",
                !s.Skill2.Unlocked && s.Skill2.CooldownRemaining == 0f);
            Near(failures, "dawnbrand cooldown total 5s", s.Skill1.CooldownTotal, 5f);
            Near(failures, "cinder cooldown total 8s", s.Skill2.CooldownTotal, 8f);
            Near(failures, "umbral cooldown total 12s", s.Skill3.CooldownTotal, 12f);

            // Integrator snapshot: unlocks + objective + boss bar state.
            var unlocks = new SkillUnlocks();
            unlocks.Unlock(SkillId.Dawnbrand);
            HudState b = HudState.FromCombat(health, repair, ultimate, cooldowns,
                eclipse, unlocks, 0f, 0.55f, "Reach the sanctuary shrine",
                "Corrupted Battlefield Remnant", 6000f, 12000f, 2);
            Check(failures, "dawnbrand unlocked, cinder/umbral/eclipse locked",
                b.Skill1.Unlocked && !b.Skill2.Unlocked && !b.Skill3.Unlocked
                && !b.UltimateUnlocked);
            Check(failures, "objective carried", b.Objective.Length > 0);
            Check(failures, "boss bar visible at half hp phase 2",
                b.BossVisible && Math.Abs(b.BossFraction - 0.5f) < 0.01f
                && b.BossPhase == 2);
            b.BossHp = 0f;
            Check(failures, "boss bar hides at death", !b.BossVisible);

            // Boss/objective rects stay in safe area and off the buttons.
            HudLayout layout = HudLayout.Compute(2712f, 1220f,
                new Rect2(0f, 0f, 2712f, 1220f), false);
            Check(failures, "boss bar inside safe area",
                Inside(layout.BossBar, layout.Safe));
            Check(failures, "objective inside safe area",
                Inside(layout.ObjectiveLine, layout.Safe));
            Check(failures, "boss bar clear of repair button",
                !layout.BossBar.Overlaps(layout.Repair.Bounds));
            Check(failures, "objective clear of ult bar",
                !layout.ObjectiveLine.Overlaps(layout.UltBar));
            HudLayout mirrored = HudLayout.Compute(2712f, 1220f,
                new Rect2(0f, 0f, 2712f, 1220f), true);
            Check(failures, "mirrored boss bar inside safe area",
                Inside(mirrored.BossBar, mirrored.Safe));
        }

        // CF-2: HUD shows current form kit + locked reasons; Form
        // button hidden in Gate 1A, visible after Sword unlocks.
        private static void FormKit(List<string> failures)
        {
            var loop = new CombatLoop(1);
            HudState s = Snapshot(loop);
            Check(failures, "hud gate1a dual kit",
                s.CurrentForm == FormId.DualBlades && !s.FormButtonVisible
                && s.Skill1.ShortName == "DAWN"
                && s.Skill2.ShortName == "TWIN"
                && s.Skill1.LockedReason.Contains("RESONANCE")
                && s.UltimateLockedReason.Contains("CH.8"));
            Check(failures, "hud form denied no other form",
                HudRules.DeniedReason(HudAction.Form, s)
                    == HudDenied.NoOtherForm);
            loop.Unlock(SkillId.Dawnbrand);
            loop.Unlock(SkillId.CinderHalo);
            loop.QueueAction(CombatAction.Form);
            for (int t = 0; t < CrystalFormCatalog.SwitchCooldownTicks + 2; t++)
                loop.Tick(Vec2.Zero, new Vec2(1f, 0f),
                    new List<IAttackTarget>(), false);
            s = Snapshot(loop);
            Check(failures, "hud sword kit after switch",
                s.CurrentForm == FormId.Sword && s.FormButtonVisible
                && s.Skill1.ShortName == "CINDER"
                && s.Skill1.Element == Element.Ember
                && s.Skill1.Unlocked
                && s.Skill2.LockedReason.Contains("CRYSTAL UPGRADE"));
            Check(failures, "hud form allowed when settled",
                HudRules.DeniedReason(HudAction.Form, s) == HudDenied.None);
        }

        private static HudState Snapshot(CombatLoop loop)
        {
            return HudState.FromCombat(loop.Health, loop.Repair, loop.Ultimate,
                loop.Verb.Cooldowns, loop.Verb.Eclipse, loop.Verb.Forms,
                loop.Verb.Unlocks, 0f, 0.55f, "", "", 0f, 0f, 0);
        }

        // ------------------------------------------------------------ helpers

        private static bool InRange(float v, float lo, float hi)
        {
            return v >= lo && v <= hi;
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static void Near(List<string> failures, string name, float actual, float expected)
        {
            if (Math.Abs(actual - expected) > 0.01f)
                failures.Add(name + ": expected " + expected + ", got " + actual);
        }
    }
}
