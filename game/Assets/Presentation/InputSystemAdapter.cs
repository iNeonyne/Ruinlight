using Eclipsia.Core;
using Eclipsia.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// Input System adapter: keyboard (WASD/arrows, Shift run, Space dash)
    /// and gamepad (left stick, right trigger run, south button dash) into
    /// semantic ElyraInput. Screen directions map to ground axes for the
    /// dimetric camera: screen-up = north-east ground diagonal is wrong for
    /// players, so input is authored in screen space and converted:
    /// screen (sx, sy) -> ground ((sx/2 + sy), (sy - sx/2)) normalised,
    /// which makes W move up-screen and D move right-screen.
    /// Touch joystick adapter lands with the HUD ticket; same interface.
    /// </summary>
    public sealed class InputSystemAdapter : IElyraInputSource
    {
        private bool _dashWasHeld;

        public ElyraInput Read()
        {
            float sx = 0f, sy = 0f;
            bool run = false, dashHeld = false;

            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) sx -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) sx += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) sy -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) sy += 1f;
                run |= kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                dashHeld |= kb.spaceKey.isPressed;
            }

            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 stick = pad.leftStick.ReadValue();
                if (stick.magnitude > 0.18f) { sx += stick.x; sy += stick.y; }
                run |= pad.rightTrigger.ReadValue() > 0.4f;
                dashHeld |= pad.buttonSouth.isPressed;
            }

            var screen = new Vec2(sx, sy);
            if (screen.Length > 1f) screen = screen.Normalized;
            Vec2 ground = new Vec2(screen.X * 0.5f + screen.Y, screen.Y - screen.X * 0.5f);
            if (ground.Length > 1f) ground = ground.Normalized;

            bool dashPressed = dashHeld && !_dashWasHeld;
            _dashWasHeld = dashHeld;

            return new ElyraInput { Move = ground, RunHeld = run, DashPressed = dashPressed };
        }
    }
}
