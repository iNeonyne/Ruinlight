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
    ///
    /// Pixel-perfect layer (PixelPerfectCameraMath): orthographic size is
    /// solved so one 48-PPU texel is an integer number of screen pixels
    /// when that stays within the deviation band of the designed view
    /// (POCO 1220p and 1080p: scale 2; 720p/1440p: snapped fallback at the
    /// exact designed ortho, reported via IsIntegerScale). The final
    /// centre (rig + shake, shake still last) is snapped to the
    /// screen-pixel grid inside the clamp bounds, so a slowly moving
    /// camera never leaves the world at a fractional pixel (shimmer).
    /// Follow/deadzone/lookahead/clamp, 60 Hz sim and 120 FPS render are
    /// unchanged; the rig state itself is never snapped, only the
    /// presented transform, so smoothing cannot accumulate snap error.
    /// </summary>
    public sealed class GreyboxCamera : MonoBehaviour
    {
        private Camera _camera;
        private ElyraController _target;
        private readonly CameraRigMath _rig = new CameraRigMath();
        private bool _snapped;
        private PixelPerfectSolution _pixel;
        private int _solvedBaseHeightPx;

        /// <summary>Game-feel shake: additive offset applied last,
        /// after follow+lookahead+clamp (design-specs). Set by
        /// GameFeelDirector each frame; never moves the rig itself,
        /// so telegraphs/world stay put and rest = exactly centred.</summary>
        public Vec2 ShakeOffset;

        /// <summary>Diagnostics for HUD/debug/QC captures: is the current
        /// presentation truly integer-scaled right now? Dynamic resolution
        /// (quality ladder render scale below 1) degrades this to false
        /// without popping the view size; see PixelPerfectCameraMath.</summary>
        public bool IsIntegerScale
        {
            get { return _pixel.IsIntegerScale && RenderScaleFactor >= 0.999f; }
        }

        public int IntegerScale { get { return _pixel.IntegerScale; } }
        public float OrthoHalfHeight { get { return _pixel.OrthoHalfHeight; } }

        private static float RenderScaleFactor
        {
            get
            {
                float scale = ScalableBufferManager.heightScaleFactor;
                return scale > 0.01f ? scale : 1f;
            }
        }

        public void Initialise(ElyraController target, Rect2 renderBounds)
        {
            _target = target;
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0.08f, 0.07f, 0.10f);
            _rig.ViewBounds = renderBounds;
            SolvePixelPerfect();
            UpdateViewHalfSize();
            _rig.SnapTo(_target.RenderPosition);
            _snapped = true;
            Apply();
            Debug.Log("[Camera] pixel-perfect: baseHeight " + _solvedBaseHeightPx
                + "px, integerScale " + (_pixel.IsIntegerScale ? _pixel.IntegerScale.ToString() : "fallback")
                + ", orthoHalfHeight " + _pixel.OrthoHalfHeight.ToString("0.000")
                + " (designed " + ElyraMetrics.CameraOrthoHalfHeight.ToString("0.0")
                + ", deviation " + (_pixel.OrthoDeviationFraction * 100f).ToString("+0.0;-0.0;0.0")
                + "%), texel " + _pixel.TexelScreenPixels.ToString("0.00")
                + " screen px, HD texel " + _pixel.HdTexelScreenPixels.ToString("0.00") + " screen px");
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
            // Re-solve only on a real display-size change (rotation,
            // foldable, editor resize). Dynamic-resolution steps change
            // pixelHeight but not the base height, so they never pop ortho.
            if (BaseHeightPx() != _solvedBaseHeightPx) SolvePixelPerfect();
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

        /// <summary>Display height at render scale 1: the height the
        /// integer solve is based on, stable across ladder steps.</summary>
        private int BaseHeightPx()
        {
            int pixelHeight = _camera != null ? _camera.pixelHeight : Screen.height;
            if (pixelHeight <= 0) pixelHeight = Screen.height;
            return Mathf.Max(0, Mathf.RoundToInt(pixelHeight / RenderScaleFactor));
        }

        private void SolvePixelPerfect()
        {
            _solvedBaseHeightPx = BaseHeightPx();
            _pixel = PixelPerfectCameraMath.Solve(_solvedBaseHeightPx);
            _camera.orthographicSize = _pixel.OrthoHalfHeight;
        }

        private void UpdateViewHalfSize()
        {
            float halfH = _camera.orthographicSize;
            float aspect = _camera.pixelHeight > 0
                ? (float)_camera.pixelWidth / _camera.pixelHeight
                : _camera.aspect;
            _rig.ViewHalfSize = new Vec2(halfH * aspect, halfH);
        }

        private void Apply()
        {
            Vec2 presented = _rig.Position + ShakeOffset;
            // Snap grid follows the actually rendered pixels (dynamic
            // resolution included); clamp bounds still win at the edges.
            float grid = PixelPerfectCameraMath.EffectiveSnapGridUnits(
                _camera.pixelHeight, _camera.orthographicSize);
            presented = PixelPerfectCameraMath.SnapWithinBounds(
                presented, grid, _rig.ViewBounds, _rig.ViewHalfSize);
            transform.position = new Vector3(presented.X, presented.Y, -10f);
        }
    }
}
