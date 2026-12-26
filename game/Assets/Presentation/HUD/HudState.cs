// Eclipsia Framework V2 ticket B + CF-2 - touch HUD state + input
// intents (pure). Canon guardrails encoded here: basic + dash + 3 skill
// buttons + 1 ultimate + 1 Form button; skill/ult buttons show the
// CURRENT crystal form's kit (Dual Blades Radiance Ch.1 / Sword Ember
// Ch.2 / Scythe Void Ch.4, ultimates Ch.8), elements fixed per form,
// white crystals with element edge glow only, corruption is not an
// element and never a HUD colour for Elyra's own resources. The Form
// button stays hidden until a second form unlocks (Gate 1A greybox =
// Dual Blades + Dawnbrand only). Cooldowns, crystal-repair energy and
// the ultimate gauge are separate resources; per-skill cooldowns
// persist across forms. The HUD never polls gameplay: gameplay pushes
// a HudState snapshot on change (plus once at startup), the HUD emits
// HudAction presses; combat decides what they do.
using System;
using Eclipsia.Core.Combat;

namespace Eclipsia.Presentation.Hud
{
    public enum HudAction
    {
        Attack = 0,   // basic shard chain (held = keep swinging)
        Dash = 1,
        Skill1 = 2,   // current form Skill 1
        Skill2 = 3,   // current form Skill 2
        Skill3 = 4,   // current form Skill 3
        Ultimate = 5, // current form Eclipse Requiem variant
        Repair = 6,   // crystal repair (spends repair energy, heals)
        Form = 7,     // cycle crystal form (hidden until 2nd form)
    }

    /// <summary>Why a press was refused; HUD shows the reason, never silence.</summary>
    public enum HudDenied
    {
        None = 0,
        Locked = 1,          // skill not unlocked yet (story gate)
        OnCooldown = 2,
        UltimateNotFull = 3,
        UltimateActive = 4,  // Eclipse already running
        RepairNotEnough = 5, // repair energy below the 25 cost
        HealthFull = 6,      // repair would be wasted
        Dead = 7,
        NoOtherForm = 8,     // only one form unlocked (button hidden)
        Morphing = 9,        // morph in progress
        SwitchCooldown = 10, // 1 s switch cooldown running
        UltimateFormLock = 11, // ultimate active: form locked 12 s
    }

    /// <summary>One skill button's display state. Cooldowns stay independent.</summary>
    public struct HudSkillSlot
    {
        public bool Unlocked;
        public float CooldownRemaining; // seconds, 0 = ready
        public float CooldownTotal;     // seconds, for the sweep fraction
        /// <summary>Current form's skill in this slot (kit display).</summary>
        public FormSkillId Skill;
        /// <summary>Short button label (DAWN/TWIN/WALTZ/...).</summary>
        public string ShortName;
        /// <summary>Fixed element of the skill (edge glow colour).</summary>
        public Element Element;
        /// <summary>Locked reason shown on the button; "" when unlocked.</summary>
        public string LockedReason;

        public bool Ready { get { return Unlocked && CooldownRemaining <= 0f; } }

        /// <summary>0 = just cast, 1 = ready. Sweep only.</summary>
        public float ReadyFraction
        {
            get
            {
                if (CooldownTotal <= 0f) return 1f;
                float f = 1f - CooldownRemaining / CooldownTotal;
                return f < 0f ? 0f : (f > 1f ? 1f : f);
            }
        }
    }

    /// <summary>
    /// Everything the HUD draws, pushed by gameplay. Fractions are derived,
    /// never stored, so bars cannot disagree with the numbers beside them.
    /// </summary>
    public struct HudState
    {
        public float Hp;
        public float MaxHp;
        public float Shield;          // Cinder Halo shield, drawn over HP, not HP
        public float RepairEnergy;
        public float RepairMax;
        public float RepairCost;      // tick mark on the repair bar (canon 25)
        public float UltimateGauge;
        public float UltimateMax;
        public bool UltimateActive;   // Eclipse buff running
        public float UltimateActiveRemaining;
        public float DashCooldownRemaining;
        public float DashCooldownTotal;
        public HudSkillSlot Skill1;
        public HudSkillSlot Skill2;
        public HudSkillSlot Skill3;
        /// <summary>Eclipse Requiem story gate (locked through Ch.7).</summary>
        public bool UltimateUnlocked;
        /// <summary>Current crystal form; skill/ult slots show its kit.</summary>
        public FormId CurrentForm;
        /// <summary>Morph target while morphing, else CurrentForm.</summary>
        public FormId PendingForm;
        /// <summary>False in Gate 1A: Form button hidden, one form only.</summary>
        public bool FormButtonVisible;
        public bool Morphing;
        public float MorphRemaining;      // seconds
        public float MorphTotal;          // 0.35 s
        public float SwitchCooldownRemaining; // seconds, 0 = can switch
        public float SwitchCooldownTotal;     // 1.0 s
        /// <summary>Ultimate variant of the current form (button label).</summary>
        public FormSkillId UltimateSkill;
        public string UltimateShortName;
        public string UltimateLockedReason;
        /// <summary>One-line current objective; "" hides the line.</summary>
        public string Objective;
        /// <summary>Boss bar: shown only while BossMaxHp > 0 and engaged.</summary>
        public string BossName;
        public float BossHp;
        public float BossMaxHp;
        public int BossPhase; // 1..3, phase ticks drawn at 66%/33%

        public bool Dead { get { return Hp <= 0f; } }
        public float HpFraction { get { return Fraction(Hp, MaxHp); } }
        public float ShieldFraction { get { return Fraction(Shield, MaxHp); } }
        public float RepairFraction { get { return Fraction(RepairEnergy, RepairMax); } }
        public float RepairCostFraction { get { return Fraction(RepairCost, RepairMax); } }
        public float UltimateFraction { get { return Fraction(UltimateGauge, UltimateMax); } }
        public bool UltimateFull { get { return UltimateMax > 0f && UltimateGauge >= UltimateMax; } }
        public bool RepairAffordable { get { return RepairEnergy >= RepairCost && RepairCost > 0f; } }
        public bool LowHp { get { return !Dead && HpFraction <= 0.30f; } }
        public bool BossVisible { get { return BossMaxHp > 0f && BossHp > 0f; } }
        public float BossFraction { get { return Fraction(BossHp, BossMaxHp); } }

        private static float Fraction(float v, float max)
        {
            if (max <= 0f) return 0f;
            float f = v / max;
            return f < 0f ? 0f : (f > 1f ? 1f : f);
        }

        public HudSkillSlot SlotFor(HudAction action)
        {
            switch (action)
            {
                case HudAction.Skill1: return Skill1;
                case HudAction.Skill2: return Skill2;
                case HudAction.Skill3: return Skill3;
                default: return new HudSkillSlot { Unlocked = true };
            }
        }

        /// <summary>Sensible pre-push default: full bars, skills locked until told.</summary>
        public static HudState Default()
        {
            var s = new HudState();
            s.MaxHp = (float)ElyraStats.BaseMaxHp;
            s.Hp = s.MaxHp;
            s.RepairMax = (float)RepairEnergyPool.DefaultMax;
            s.RepairCost = (float)ElyraStats.RepairEnergyCost;
            // Qualified: the UltimateGauge field above shadows the type name.
            s.UltimateMax = (float)Eclipsia.Core.Combat.UltimateGauge.DefaultMax;
            s.DashCooldownTotal = (float)DashRules.CooldownSeconds;
            s.CurrentForm = FormId.DualBlades;
            s.PendingForm = FormId.DualBlades;
            s.FormButtonVisible = false;
            s.MorphTotal = (float)CrystalFormCatalog.MorphSeconds;
            s.SwitchCooldownTotal = (float)CrystalFormCatalog.SwitchCooldownSeconds;
            s.Skill1 = LockedFormSlot(FormSkillId.DawnbrandArc, "LOCKED RESONANCE");
            s.Skill2 = LockedFormSlot(FormSkillId.TwinfallCross,
                "LOCKED CRYSTAL UPGRADE");
            s.Skill3 = LockedFormSlot(FormSkillId.RadiantWaltz,
                "LOCKED CRYSTAL UPGRADE");
            s.UltimateSkill = FormSkillId.TwinSeraphim;
            s.UltimateShortName = "ULT";
            s.UltimateLockedReason = "LOCKED CH."
                + CrystalFormCatalog.UltimateUnlockChapter;
            s.UltimateUnlocked = false;
            s.Objective = "";
            s.BossName = "";
            return s;
        }

        private static HudSkillSlot LockedSlot(SkillId id)
        {
            FormSkillId formSkill;
            CrystalFormCatalog.TryMapLegacySkill(id, out formSkill);
            return LockedFormSlot(formSkill, "LOCKED");
        }

        private static HudSkillSlot LockedFormSlot(FormSkillId skill, string reason)
        {
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            return new HudSkillSlot
            {
                Unlocked = false,
                CooldownRemaining = 0f,
                CooldownTotal = (float)def.CooldownSeconds,
                Skill = skill,
                ShortName = CrystalFormCatalog.ShortName(skill),
                Element = def.Element,
                LockedReason = reason,
            };
        }

        private static HudSkillSlot FormSlot(FormSkillCooldowns cooldowns,
            FormSkillUnlocks unlocks, FormState forms, FormSkillId skill)
        {
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            bool unlocked = unlocks != null && unlocks.IsUnlocked(skill, forms);
            return new HudSkillSlot
            {
                Unlocked = unlocked,
                CooldownRemaining = cooldowns != null
                    ? (float)cooldowns.RemainingSeconds(skill) : 0f,
                CooldownTotal = (float)def.CooldownSeconds,
                Skill = skill,
                ShortName = CrystalFormCatalog.ShortName(skill),
                Element = def.Element,
                LockedReason = unlocked || unlocks == null
                    ? "" : unlocks.LockedReason(skill, forms),
            };
        }

        /// <summary>
        /// One-liner for the integrator: snapshot the combat core pools.
        /// Unlock flags are story state owned by gameplay (Dawnbrand by
        /// sanctuary resonance in Ch.1, Cinder Halo Ch.2, Umbral later);
        /// the HUD only displays them. Dash timing is passed in because the
        /// greybox controller still owns dash; pass DashState values once
        /// combat owns it.
        /// </summary>
        public static HudState FromCombat(
            HealthState health, RepairEnergyPool repair, UltimateGauge ultimate,
            SkillCooldowns cooldowns, EclipseState eclipse,
            bool dawnbrandUnlocked, bool cinderUnlocked, bool umbralUnlocked,
            float dashCooldownRemaining, float dashCooldownTotal)
        {
            var s = Default();
            if (health != null)
            {
                s.Hp = (float)health.CurrentHp;
                s.MaxHp = (float)health.MaxHp;
                s.Shield = (float)health.ShieldHp;
            }
            if (repair != null)
            {
                s.RepairEnergy = (float)repair.Current;
                s.RepairMax = (float)repair.Max;
            }
            if (ultimate != null)
            {
                s.UltimateGauge = (float)ultimate.Current;
                s.UltimateMax = (float)ultimate.Max;
            }
            if (eclipse != null)
            {
                s.UltimateActive = eclipse.IsActive;
                s.UltimateActiveRemaining = (float)eclipse.RemainingSeconds;
            }
            s.Skill1 = Slot(cooldowns, SkillId.Dawnbrand, dawnbrandUnlocked);
            s.Skill2 = Slot(cooldowns, SkillId.CinderHalo, cinderUnlocked);
            s.Skill3 = Slot(cooldowns, SkillId.UmbralLance, umbralUnlocked);
            s.DashCooldownRemaining = dashCooldownRemaining;
            s.DashCooldownTotal = dashCooldownTotal > 0f
                ? dashCooldownTotal : (float)DashRules.CooldownSeconds;
            return s;
        }

        /// <summary>
        /// Integrator snapshot: unlocks straight from SkillUnlocks (the
        /// verb's story state, Eclipse included), plus objective + boss.
        /// </summary>
        public static HudState FromCombat(
            HealthState health, RepairEnergyPool repair, UltimateGauge ultimate,
            SkillCooldowns cooldowns, EclipseState eclipse, SkillUnlocks unlocks,
            float dashCooldownRemaining, float dashCooldownTotal,
            string objective, string bossName, float bossHp, float bossMaxHp,
            int bossPhase)
        {
            HudState s = FromCombat(health, repair, ultimate, cooldowns, eclipse,
                unlocks != null && unlocks.IsUnlocked(SkillId.Dawnbrand),
                unlocks != null && unlocks.IsUnlocked(SkillId.CinderHalo),
                unlocks != null && unlocks.IsUnlocked(SkillId.UmbralLance),
                dashCooldownRemaining, dashCooldownTotal);
            s.UltimateUnlocked = unlocks != null
                && unlocks.IsUnlocked(SkillId.EclipseRequiem);
            s.Objective = objective ?? "";
            s.BossName = bossName ?? "";
            s.BossHp = bossHp;
            s.BossMaxHp = bossMaxHp;
            s.BossPhase = bossPhase;
            return s;
        }

        private static HudSkillSlot Slot(SkillCooldowns cooldowns, SkillId id, bool unlocked)
        {
            FormSkillId formSkill;
            CrystalFormCatalog.TryMapLegacySkill(id, out formSkill);
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(formSkill);
            return new HudSkillSlot
            {
                Unlocked = unlocked,
                CooldownRemaining = cooldowns != null
                    ? (float)cooldowns.RemainingSeconds(id) : 0f,
                CooldownTotal = (float)SkillCatalog.Get(id).CooldownSeconds,
                Skill = formSkill,
                ShortName = CrystalFormCatalog.ShortName(formSkill),
                Element = def.Element,
                LockedReason = unlocked ? "" : "LOCKED",
            };
        }

        /// <summary>
        /// CF-2 integrator snapshot: current form kit (3 skills + ult
        /// variant), morph/switch timers, locked reasons, Form button
        /// visibility. Objective/boss ride along like the legacy overload.
        /// </summary>
        public static HudState FromCombat(
            HealthState health, RepairEnergyPool repair, UltimateGauge ultimate,
            FormSkillCooldowns cooldowns, EclipseState eclipse,
            FormState forms, FormSkillUnlocks unlocks,
            float dashCooldownRemaining, float dashCooldownTotal,
            string objective, string bossName, float bossHp, float bossMaxHp,
            int bossPhase)
        {
            var s = Default();
            if (health != null)
            {
                s.Hp = (float)health.CurrentHp;
                s.MaxHp = (float)health.MaxHp;
                s.Shield = (float)health.ShieldHp;
            }
            if (repair != null)
            {
                s.RepairEnergy = (float)repair.Current;
                s.RepairMax = (float)repair.Max;
            }
            if (ultimate != null)
            {
                s.UltimateGauge = (float)ultimate.Current;
                s.UltimateMax = (float)ultimate.Max;
            }
            if (eclipse != null)
            {
                s.UltimateActive = eclipse.IsActive;
                s.UltimateActiveRemaining = (float)eclipse.RemainingSeconds;
            }
            FormId form = forms != null ? forms.CurrentForm : FormId.DualBlades;
            s.CurrentForm = form;
            s.PendingForm = forms != null ? forms.PendingForm : form;
            s.FormButtonVisible = forms != null && forms.FormButtonVisible;
            s.Morphing = forms != null && forms.IsMorphing;
            s.MorphRemaining = forms != null
                ? (float)CombatClock.TicksToSeconds(forms.MorphTicksRemaining) : 0f;
            s.SwitchCooldownRemaining = forms != null
                ? (float)CombatClock.TicksToSeconds(
                    forms.SwitchCooldownTicksRemaining) : 0f;
            CrystalFormDefinition def = CrystalFormCatalog.GetForm(form);
            s.Skill1 = FormSlot(cooldowns, unlocks, forms, def.Skill1);
            s.Skill2 = FormSlot(cooldowns, unlocks, forms, def.Skill2);
            s.Skill3 = FormSlot(cooldowns, unlocks, forms, def.Skill3);
            s.UltimateSkill = def.Ultimate;
            s.UltimateShortName = CrystalFormCatalog.ShortName(def.Ultimate);
            s.UltimateUnlocked = unlocks != null && unlocks.UltimatesUnlocked;
            s.UltimateLockedReason = s.UltimateUnlocked || unlocks == null
                ? "" : unlocks.LockedReason(def.Ultimate, forms);
            s.DashCooldownRemaining = dashCooldownRemaining;
            s.DashCooldownTotal = dashCooldownTotal > 0f
                ? dashCooldownTotal : (float)DashRules.CooldownSeconds;
            s.Objective = objective ?? "";
            s.BossName = bossName ?? "";
            s.BossHp = bossHp;
            s.BossMaxHp = bossMaxHp;
            s.BossPhase = bossPhase;
            return s;
        }
    }

    /// <summary>Press validation shared by view feedback and combat gating.</summary>
    public static class HudRules
    {
        public static HudDenied DeniedReason(HudAction action, HudState state)
        {
            if (state.Dead) return HudDenied.Dead;
            switch (action)
            {
                case HudAction.Attack:
                case HudAction.Dash:
                    // Dash cooldown is gameplay's call (buffered press may
                    // still land); HUD never swallows it.
                    return HudDenied.None;
                case HudAction.Skill1:
                case HudAction.Skill2:
                case HudAction.Skill3:
                    HudSkillSlot slot = state.SlotFor(action);
                    if (!slot.Unlocked) return HudDenied.Locked;
                    if (slot.CooldownRemaining > 0f) return HudDenied.OnCooldown;
                    return HudDenied.None;
                case HudAction.Ultimate:
                    if (!state.UltimateUnlocked) return HudDenied.Locked;
                    if (state.UltimateActive) return HudDenied.UltimateActive;
                    if (!state.UltimateFull) return HudDenied.UltimateNotFull;
                    return HudDenied.None;
                case HudAction.Repair:
                    if (!state.RepairAffordable) return HudDenied.RepairNotEnough;
                    if (state.Hp >= state.MaxHp) return HudDenied.HealthFull;
                    return HudDenied.None;
                case HudAction.Form:
                    if (!state.FormButtonVisible) return HudDenied.NoOtherForm;
                    if (state.UltimateActive) return HudDenied.UltimateFormLock;
                    if (state.Morphing) return HudDenied.Morphing;
                    if (state.SwitchCooldownRemaining > 0f)
                        return HudDenied.SwitchCooldown;
                    return HudDenied.None;
                default:
                    return HudDenied.None;
            }
        }

        /// <summary>Short player-facing reason. Localisation keys later; greybox text now.</summary>
        public static string DeniedText(HudDenied denied)
        {
            switch (denied)
            {
                case HudDenied.Locked: return "LOCKED";
                case HudDenied.OnCooldown: return "COOLDOWN";
                case HudDenied.UltimateNotFull: return "ULT NOT FULL";
                case HudDenied.UltimateActive: return "ECLIPSE ACTIVE";
                case HudDenied.RepairNotEnough: return "NEED " + (int)ElyraStats.RepairEnergyCost + " REPAIR";
                case HudDenied.HealthFull: return "HP FULL";
                case HudDenied.NoOtherForm: return "NO OTHER FORM YET";
                case HudDenied.Morphing: return "MORPHING";
                case HudDenied.SwitchCooldown: return "FORM COOLDOWN";
                case HudDenied.UltimateFormLock: return "ECLIPSE ACTIVE - FORM LOCKED";
                case HudDenied.Dead: return "";
                default: return "";
            }
        }
    }

    /// <summary>
    /// 200 ms press buffer (one tune with DashRules/CombatLoop): a press
    /// slightly before the
    /// action is usable still counts. Time is injected (unscaled seconds)
    /// so this stays pure and testable; combat consumes on its 60 Hz tick.
    /// One slot per action; a newer press replaces the older.
    /// </summary>
    public sealed class HudInputBuffer
    {
        public const float DefaultWindowSeconds = 0.200f;

        private readonly float[] _pressedAt = new float[8];
        private readonly bool[] _pending = new bool[8];

        public void Press(HudAction action, float nowSeconds)
        {
            _pressedAt[(int)action] = nowSeconds;
            _pending[(int)action] = true;
        }

        public bool Peek(HudAction action, float nowSeconds, float windowSeconds)
        {
            int i = (int)action;
            if (!_pending[i]) return false;
            if (nowSeconds - _pressedAt[i] > windowSeconds)
            {
                _pending[i] = false; // stale press dies, never fires late
                return false;
            }
            return true;
        }

        public bool Consume(HudAction action, float nowSeconds)
        {
            return Consume(action, nowSeconds, DefaultWindowSeconds);
        }

        public bool Consume(HudAction action, float nowSeconds, float windowSeconds)
        {
            if (!Peek(action, nowSeconds, windowSeconds)) return false;
            _pending[(int)action] = false;
            return true;
        }

        public void Clear()
        {
            Array.Clear(_pending, 0, _pending.Length);
        }
    }
}
