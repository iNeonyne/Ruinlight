using Eclipsia.Core;
using Eclipsia.Gameplay;
using UnityEngine;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// Greybox camera: drives CameraRigMath (deadzone/lookahead/view clamp)
    /// in LateUpdate on Elyra's interpolated render position. Cinemachine is
    /// pinned in the manifest; adopting it is a later ticket once these
    /// metrics are proven — the contract above must survive that swap.
    /// </summary>
    public sealed class GreyboxCamera : MonoBehaviour
    {
        private Camera _camera;
        private ElyraController _target;
        private readonly CameraRigMath _rig = new CameraRigMath();
        private bool _snapped;

        /// <summary>Game-feel shake: additive offset applied last,
        /// after follow+lookahead+clamp (design-specs). Set by
        /// GameFeelDirector each frame; never moves the rig itself,
        /// so telegraphs/world stay put and rest = exactly centred.</summary>
        public Vec2 ShakeOffset;

        public void Initialise(ElyraController target, Rect2 renderBounds)
        {
            _target = target;
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;
            _camera.orthographicSize = ElyraMetrics.CameraOrthoHalfHeight;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0.08f, 0.07f, 0.10f);
            _rig.ViewBounds = renderBounds;
            UpdateViewHalfSize();
            _rig.SnapTo(_target.RenderPosition);
            _snapped = true;
            Apply();
        }

        /// <summary>Hard cut (respawn/teleport): no pan across the level.</summary>
        public void Snap()
        {
            if (_target == null) return;
            ShakeOffset = Vec2.Zero; // hard cut recentres everything
            _rig.SnapTo(_target.RenderPosition);
            Apply();
        }

        private void LateUpdate()
        {
            if (!_snapped || _target == null) return;
            UpdateViewHalfSize();
            Vec2 moveGround = _target.MoveDirectionGround;
            Vec2 moveRender = Vec2.Zero;
            if (moveGround.LengthSquared > 0.01f)
            {
                Vec2 a = IsoMath.GroundToRender(Vec2.Zero, 0f);
                Vec2 b = IsoMath.GroundToRender(moveGround, 0f);
                moveRender = (b - a).Normalized;
            }
            _rig.Update(_target.RenderPosition, moveRender, Time.deltaTime);
            Apply();
        }

        private void UpdateViewHalfSize()
        {
            float halfH = _camera.orthographicSize;
            float halfW = halfH * _camera.aspect;
            _rig.ViewHalfSize = new Vec2(halfW, halfH);
        }

        private void Apply()
        {
            transform.position = new Vector3(
                _rig.Position.X + ShakeOffset.X,
                _rig.Position.Y + ShakeOffset.Y, -10f);
        }
    }
}
