using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Data;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>Semantic input only: adapters (touch/gamepad/keyboard) fill this,
    /// gameplay never reads devices directly.</summary>
    public struct ElyraInput
    {
        public Vec2 Move;       // ground-plane direction, magnitude 0..1
        public bool RunHeld;
        public bool DashPressed;
        // Combat verbs (touch buttons / keyboard / gamepad, same struct):
        // presses are edge events; the combat loop buffers them 200 ms.
        public bool AttackPressed;
        public bool AttackHeld;
        public bool Skill1Pressed;   // current form Skill 1
        public bool Skill2Pressed;   // current form Skill 2
        public bool Skill3Pressed;   // current form Skill 3
        public bool UltimatePressed; // current form Eclipse variant
        public bool RepairPressed;
        public bool FormPressed;     // cycle crystal form (CF-2)
    }

    public interface IElyraInputSource
    {
        ElyraInput Read();
    }

    /// <summary>
    /// Elyra greybox controller: fixed 60 Hz simulation with render
    /// interpolation, foot-box collision against authored blockers, height
    /// from stairs/terraces, 16-direction facing. Dash is the ONE tune
    /// (3.6 u / 0.32 s, i-frames 0-0.26 s, 200 ms buffer, DashRules):
    /// in the bootstrap the CombatLoop owns DashState and drives this
    /// controller per tick (DrivenExternally); standalone it self-ticks
    /// with the same rules. The visual is a child placeholder; this
    /// transform is the foot pivot.
    /// </summary>
    public sealed class ElyraController : MonoBehaviour
    {
        public IElyraInputSource InputSource;

        public Vec2 GroundPosition { get; private set; }
        public Vec2 RenderPosition { get; private set; }
        public Vec2 MoveDirectionGround { get; private set; }
        public float HeightUnits { get; private set; }
        public int Band { get; private set; }
        public int FacingIndex { get; private set; }
        public string CurrentZoneId { get; private set; }
        /// <summary>Continuous ground facing (soft-aim writes this).</summary>
        public Vec2 FacingGround { get; private set; }
        public bool HasResonance
        {
            get { return Flags != null && Flags.Contains(Gate1ALevel.ResonanceFlag); }
        }
        /// <summary>Fired once, at the shrine: Dawnbrand resonance granted.</summary>
        public event Action ResonanceGranted;
        /// <summary>True only after the remnant boss is defeated (or a
        /// cleared save restored) - never on clearing-zone entry.</summary>
        public bool HasRemnantBroken
        {
            get { return Flags != null && Flags.Contains(WestMapLevel.RemnantBrokenFlag); }
        }
        /// <summary>Bootstrap drives SimulateTick/Render; Update stands down.</summary>
        public bool DrivenExternally;
        /// <summary>Standalone-mode dash veil; bootstrap reads CombatLoop.Dash.</summary>
        public float DashCooldownRemaining
        {
            get { return (float)_dash.CooldownRemainingSeconds; }
        }
        public HashSet<string> Flags { get; private set; }

        private LevelDef _level;
        private CollisionWorld _collision;
        private Blocker _checkpointGate; // Aldenmere vista gate, remnant_broken
        private HeightField _heightField;
        // Cached at Initialise: UpdateZoneAndFlags runs per tick and
        // previously scanned every prop (~294) for the shrine until
        // resonance. Null if the level authors no shrine prop.
        private PropDef _shrineProp;
        private Vec2 _prevGround;
        private float _accumulator;
        private readonly DashState _dash = new DashState();
        private Vec2 _dashDirection;
        private float _dashBufferLeft;
        private readonly List<SpriteRenderer> _renderers = new List<SpriteRenderer>();
        private readonly List<int> _rendererOrderOffsets = new List<int>();

        public void Initialise(LevelDef level, CollisionWorld collision, HeightField heightField)
        {
            _level = level;
            _collision = collision;
            _checkpointGate = collision != null
                ? collision.Find(WestMapLevel.AldenmereCheckpointGateId) : null;
            _heightField = heightField;
            Flags = new HashSet<string>();
            GroundPosition = level.Spawn;
            _prevGround = GroundPosition;
            HeightUnits = _heightField.HeightAt(GroundPosition);
            Band = _heightField.BandAt(GroundPosition);
            FacingIndex = 4; // S
            FacingGround = new Vec2(0f, -1f);
            ZoneDef spawnZone = level.ZoneAt(GroundPosition);
            CurrentZoneId = spawnZone != null ? spawnZone.Id : level.StartZone;
            _shrineProp = null;
            for (int i = 0; i < level.Props.Count; i++)
                if (level.Props[i].Id == "shrine") { _shrineProp = level.Props[i]; break; }
            SyncCheckpointGate();
            _renderers.Clear();
            _rendererOrderOffsets.Clear();
            SpriteRenderer[] found = GetComponentsInChildren<SpriteRenderer>();
            for (int i = 0; i < found.Length; i++)
            {
                _renderers.Add(found[i]);
                _rendererOrderOffsets.Add(found[i].sortingOrder);
            }
            ApplyRender(1f);
        }

        private void Update()
        {
            if (DrivenExternally || _level == null || InputSource == null) return;
            ElyraInput input = InputSource.Read();
            if (input.DashPressed) _dashBufferLeft = ElyraMetrics.InputBufferSeconds;

            _accumulator += Mathf.Min(Time.deltaTime, 0.25f);
            while (_accumulator >= ElyraMetrics.SimStep)
            {
                _accumulator -= ElyraMetrics.SimStep;
                if (_dashBufferLeft > 0f) _dashBufferLeft -= ElyraMetrics.SimStep;
                bool dashing = _dash.IsDashing;
                if (_dashBufferLeft > 0f && _dash.TryStart())
                {
                    BeginDash(input.Move.LengthSquared > 0.01f
                        ? input.Move.Normalized : FacingGround);
                    _dashBufferLeft = 0f;
                    dashing = true;
                }
                SimulateTick(input, 1f, dashing);
                _dash.Tick();
            }
            ApplyRender(_accumulator / ElyraMetrics.SimStep);
        }

        /// <summary>Dash started (CombatLoop decided): lock its direction.</summary>
        public void BeginDash(Vec2 direction)
        {
            _dashDirection = direction.LengthSquared > 1e-6f
                ? direction.Normalized : FacingGround;
            SetFacingGround(_dashDirection);
        }

        /// <summary>Soft auto-aim / dash facing. Art facing derives from this.</summary>
        public void SetFacingGround(Vec2 direction)
        {
            if (direction.LengthSquared < 1e-6f) return;
            FacingGround = direction.Normalized;
            FacingIndex = IsoMath.Facing16(FacingGround);
        }

        /// <summary>
        /// One 60 Hz movement tick. speedScale is cast/swing commitment
        /// (CombatLoop.MoveSpeedScale); dashing replaces move velocity
        /// with the dash tune's 11.25 u/s along the locked direction.
        /// </summary>
        public void SimulateTick(ElyraInput input, float speedScale, bool dashing)
        {
            _prevGround = GroundPosition;
            Vec2 move = input.Move;
            if (move.Length > 1f) move = move.Normalized;
            MoveDirectionGround = move;

            Vec2 velocity;
            if (dashing)
            {
                velocity = _dashDirection * (float)DashRules.SpeedUnitsPerSecond;
            }
            else
            {
                float speed = input.RunHeld ? ElyraMetrics.RunSpeed : ElyraMetrics.WalkSpeed;
                velocity = move * (speed * speedScale);
                if (move.LengthSquared > 0.01f && speedScale > 0.99f)
                    SetFacingGround(move);
                else if (velocity.LengthSquared > 0.0001f && speedScale > 0.99f)
                    FacingIndex = IsoMath.Facing16(velocity);
            }

            Vec2 from = GroundPosition;
            float fromHeight = _heightField.HeightAt(from);
            Band = (int)System.Math.Round(fromHeight);
            Vec2 moved = _collision.Move(
                from, velocity * ElyraMetrics.SimStep, Band);
            // No-climb: height may only be gained on stairs (per-tick
            // stair rise is far below 0.1 u at dash speed); a terrace
            // edge is a one-way drop. Slide along the edge axis-first.
            if (_heightField.HeightAt(moved) > fromHeight + 0.1f
                && !_heightField.IsOnStair(moved))
            {
                Vec2 slideX = _collision.Move(from,
                    new Vec2(moved.X - from.X, 0f), Band);
                Vec2 slideY = _collision.Move(from,
                    new Vec2(0f, moved.Y - from.Y), Band);
                moved = _heightField.HeightAt(slideX) <= fromHeight + 0.1f
                    ? slideX
                    : (_heightField.HeightAt(slideY) <= fromHeight + 0.1f
                        ? slideY : from);
            }
            GroundPosition = moved;
            HeightUnits = _heightField.HeightAt(GroundPosition);
            Band = (int)System.Math.Round(HeightUnits);

            UpdateZoneAndFlags();
        }

        /// <summary>Render interpolation; alpha from the driver's accumulator.</summary>
        public void Render(float alpha)
        {
            ApplyRender(alpha);
        }

        /// <summary>
        /// Boss defeat (bootstrap) / cleared-save restore only: grant
        /// remnant_broken and open the Aldenmere checkpoint gate for
        /// movement. Sight toggling is the bootstrap's, mirroring the
        /// resonance gate. Entering the clearing grants nothing.
        /// </summary>
        public void GrantRemnantBroken()
        {
            if (Flags == null) Flags = new HashSet<string>();
            Flags.Add(WestMapLevel.RemnantBrokenFlag);
            SyncCheckpointGate();
        }

        private void SyncCheckpointGate()
        {
            if (_checkpointGate != null)
                _checkpointGate.Enabled = !HasRemnantBroken;
        }

        private void UpdateZoneAndFlags()
        {
            ZoneDef zone = _level.ZoneAt(GroundPosition);
            if (zone != null) CurrentZoneId = zone.Id;
            // Zone entry never grants remnant_broken; this only keeps
            // the checkpoint gate honest if the flag arrived by any
            // path other than GrantRemnantBroken (e.g. save restore).
            SyncCheckpointGate();

            // Dawnbrand resonance: granted at the shrine, not on zone entry,
            // so the causeway gate is seen blocked before it opens.
            if (!Flags.Contains(Gate1ALevel.ResonanceFlag))
            {
                if (_shrineProp != null)
                {
                    Vec2 toShrine = _shrineProp.Footprint.Center - GroundPosition;
                    float radius = ElyraMetrics.InteractRadius * 2.2f;
                    if (toShrine.LengthSquared <= radius * radius)
                    {
                        Flags.Add(Gate1ALevel.ResonanceFlag);
                        Blocker gate = _collision.Find(Gate1ALevel.ResonanceGateId);
                        if (gate != null) gate.Enabled = false;
                        Debug.Log("[Gate1A] Dawnbrand resonance granted; causeway gate open.");
                        if (ResonanceGranted != null) ResonanceGranted();
                    }
                }
            }
        }

        private void ApplyRender(float alpha)
        {
            Vec2 ground = _prevGround + (GroundPosition - _prevGround) * alpha;
            float height = _heightField != null ? _heightField.HeightAt(ground) : HeightUnits;
            RenderPosition = IsoMath.GroundToRender(ground, height);
            transform.position = new Vector3(RenderPosition.X, RenderPosition.Y, 0f);
            int baseOrder = IsoMath.SortingOrder(ground, height);
            for (int i = 0; i < _renderers.Count; i++)
                _renderers[i].sortingOrder = baseOrder + _rendererOrderOffsets[i];
        }

        /// <summary>
        /// Combat displacement (Dual Blades step-in, Twinfall Cross
        /// dash-through): moved through the same collision/height rules
        /// as a movement tick, in small steps so walls stop it. Grants
        /// no i-frames - Twinfall through a telegraph still hurts.
        /// </summary>
        public void Displace(Vec2 delta)
        {
            if (_level == null || delta.LengthSquared < 1e-8f) return;
            _prevGround = GroundPosition;
            int steps = System.Math.Max(1,
                (int)System.Math.Ceiling(delta.Length / 0.2f));
            Vec2 stepDelta = delta * (1f / steps);
            for (int i = 0; i < steps; i++)
            {
                Vec2 from = GroundPosition;
                float fromHeight = _heightField.HeightAt(from);
                Band = (int)System.Math.Round(fromHeight);
                Vec2 moved = _collision.Move(from, stepDelta, Band);
                if (_heightField.HeightAt(moved) > fromHeight + 0.1f
                    && !_heightField.IsOnStair(moved))
                    break; // terrace edge: displacement stops, never climbs
                GroundPosition = moved;
                if ((moved - from).LengthSquared < 1e-8f) break; // wall
            }
            HeightUnits = _heightField.HeightAt(GroundPosition);
            Band = (int)System.Math.Round(HeightUnits);
            UpdateZoneAndFlags();
        }

        /// <summary>Hard-cut respawn/teleport: no interpolation smear, camera snaps.
        /// Zone syncs immediately (no flag grants): sanctuary/boss/HUD
        /// reads after a respawn or save restore must not see the zone
        /// Elyra died in until the next movement tick.</summary>
        public void Teleport(Vec2 ground)
        {
            GroundPosition = ground;
            _prevGround = ground;
            _accumulator = 0f;
            _dash.Reset();
            _dashBufferLeft = 0f;
            HeightUnits = _heightField.HeightAt(ground);
            Band = _heightField.BandAt(ground);
            if (_level != null)
            {
                ZoneDef zone = _level.ZoneAt(ground);
                if (zone != null) CurrentZoneId = zone.Id;
            }
            ApplyRender(1f);
        }
    }
}
