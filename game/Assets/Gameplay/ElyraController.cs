using System;
using System.Collections.Generic;
using Eclipsia.Core;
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
    }

    public interface IElyraInputSource
    {
        ElyraInput Read();
    }

    /// <summary>
    /// Elyra greybox controller: fixed 60 Hz simulation with render
    /// interpolation, foot-box collision against authored blockers, height
    /// from stairs/terraces, 16-direction facing, dash on its own cooldown.
    /// The visual is a child placeholder; this transform is the foot pivot.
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
        /// <summary>For HUD dash veil; total is ElyraMetrics.DashCooldown.</summary>
        public float DashCooldownRemaining { get { return _dashCooldownLeft > 0f ? _dashCooldownLeft : 0f; } }
        public HashSet<string> Flags { get; private set; }

        private LevelDef _level;
        private CollisionWorld _collision;
        private HeightField _heightField;
        private Vec2 _prevGround;
        private float _accumulator;
        private float _dashTimeLeft;
        private float _dashCooldownLeft;
        private Vec2 _dashDirection;
        private float _dashBufferLeft;
        private readonly List<SpriteRenderer> _renderers = new List<SpriteRenderer>();
        private readonly List<int> _rendererOrderOffsets = new List<int>();

        public void Initialise(LevelDef level, CollisionWorld collision, HeightField heightField)
        {
            _level = level;
            _collision = collision;
            _heightField = heightField;
            Flags = new HashSet<string>();
            GroundPosition = level.Spawn;
            _prevGround = GroundPosition;
            HeightUnits = _heightField.HeightAt(GroundPosition);
            Band = _heightField.BandAt(GroundPosition);
            FacingIndex = 4; // S
            CurrentZoneId = level.StartZone;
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
            if (_level == null || InputSource == null) return;
            ElyraInput input = InputSource.Read();
            if (input.DashPressed) _dashBufferLeft = ElyraMetrics.InputBufferSeconds;

            _accumulator += Mathf.Min(Time.deltaTime, 0.25f);
            while (_accumulator >= ElyraMetrics.SimStep)
            {
                _prevGround = GroundPosition;
                Simulate(input, ElyraMetrics.SimStep);
                _accumulator -= ElyraMetrics.SimStep;
            }
            float alpha = _accumulator / ElyraMetrics.SimStep;
            ApplyRender(alpha);
        }

        private void Simulate(ElyraInput input, float dt)
        {
            if (_dashCooldownLeft > 0f) _dashCooldownLeft -= dt;
            if (_dashBufferLeft > 0f) _dashBufferLeft -= dt;

            Vec2 move = input.Move;
            if (move.Length > 1f) move = move.Normalized;
            MoveDirectionGround = move;

            if (_dashBufferLeft > 0f && _dashCooldownLeft <= 0f && _dashTimeLeft <= 0f
                && move.LengthSquared > 0.01f)
            {
                _dashDirection = move.Normalized;
                _dashTimeLeft = ElyraMetrics.DashDuration;
                _dashCooldownLeft = ElyraMetrics.DashCooldown;
                _dashBufferLeft = 0f;
            }

            Vec2 velocity;
            if (_dashTimeLeft > 0f)
            {
                _dashTimeLeft -= dt;
                velocity = _dashDirection * (ElyraMetrics.DashDistance / ElyraMetrics.DashDuration);
            }
            else
            {
                float speed = input.RunHeld ? ElyraMetrics.RunSpeed : ElyraMetrics.WalkSpeed;
                velocity = move * speed;
            }

            if (velocity.LengthSquared > 0.0001f)
                FacingIndex = IsoMath.Facing16(velocity);

            Band = _heightField.BandAt(GroundPosition);
            GroundPosition = _collision.Move(GroundPosition, velocity * dt, Band);
            HeightUnits = _heightField.HeightAt(GroundPosition);
            Band = _heightField.BandAt(GroundPosition);

            UpdateZoneAndFlags();
        }

        private void UpdateZoneAndFlags()
        {
            ZoneDef zone = _level.ZoneAt(GroundPosition);
            if (zone != null) CurrentZoneId = zone.Id;

            // Dawnbrand resonance: granted at the shrine, not on zone entry,
            // so the causeway gate is seen blocked before it opens.
            if (!Flags.Contains(Gate1ALevel.ResonanceFlag))
            {
                PropDef shrine = FindProp("shrine");
                if (shrine != null)
                {
                    Vec2 toShrine = shrine.Footprint.Center - GroundPosition;
                    if (toShrine.Length <= ElyraMetrics.InteractRadius * 2.2f)
                    {
                        Flags.Add(Gate1ALevel.ResonanceFlag);
                        Blocker gate = _collision.Find(Gate1ALevel.ResonanceGateId);
                        if (gate != null) gate.Enabled = false;
                        Debug.Log("[Gate1A] Dawnbrand resonance granted; causeway gate open.");
                    }
                }
            }
        }

        private PropDef FindProp(string id)
        {
            for (int i = 0; i < _level.Props.Count; i++)
                if (_level.Props[i].Id == id) return _level.Props[i];
            return null;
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

        /// <summary>Hard-cut respawn/teleport: no interpolation smear, camera snaps.</summary>
        public void Teleport(Vec2 ground)
        {
            GroundPosition = ground;
            _prevGround = ground;
            _accumulator = 0f;
            HeightUnits = _heightField.HeightAt(ground);
            Band = _heightField.BandAt(ground);
            ApplyRender(1f);
        }
    }
}
