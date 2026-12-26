using Eclipsia.Core;
using Eclipsia.Gameplay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// Input System adapter: keyboard + gamepad into semantic ElyraInput.
    /// Screen directions map to ground axes for the dimetric camera:
    /// screen (sx, sy) -> ground ((sx/2 + sy), (sy - sx/2)) normalised,
    /// which makes W move up-screen and D move right-screen.
    ///
    /// Keyboard: WASD/arrows move, Shift run, Space dash, J attack
    /// (hold = keep swinging), 1/2/3 current form skills, Q Eclipse
    /// ultimate, R crystal repair, Tab/F cycle crystal form.
    /// Gamepad: left stick move, RT run, south dash, west attack,
    /// LB/RB/D-pad-up skills 1/2/3, north ultimate, east repair,
    /// D-pad-down cycle crystal form.
    /// Presses are edge events; CombatLoop buffers them 200 ms.
    /// </summary>
    public sealed class InputSystemAdapter : IElyraInputSource
    {
        private bool _dashWasHeld;
        private bool _attackWasHeld;
        private bool _skill1WasHeld;
        private bool _skill2WasHeld;
        private bool _skill3WasHeld;
        private bool _ultimateWasHeld;
        private bool _repairWasHeld;
        private bool _formWasHeld;

        public ElyraInput Read()
        {
            float sx = 0f, sy = 0f;
            bool run = false;
            bool dashHeld = false, attackHeld = false;
            bool skill1Held = false, skill2Held = false, skill3Held = false;
            bool ultimateHeld = false, repairHeld = false, formHeld = false;

            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) sx -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) sx += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) sy -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) sy += 1f;
                run |= kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                dashHeld |= kb.spaceKey.isPressed;
                attackHeld |= kb.jKey.isPressed;
                skill1Held |= kb.digit1Key.isPressed;
                skill2Held |= kb.digit2Key.isPressed;
                skill3Held |= kb.digit3Key.isPressed;
                ultimateHeld |= kb.qKey.isPressed;
                repairHeld |= kb.rKey.isPressed;
                formHeld |= kb.tabKey.isPressed || kb.fKey.isPressed;
            }

            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 stick = pad.leftStick.ReadValue();
                if (stick.magnitude > 0.18f) { sx += stick.x; sy += stick.y; }
                run |= pad.rightTrigger.ReadValue() > 0.4f;
                dashHeld |= pad.buttonSouth.isPressed;
                attackHeld |= pad.buttonWest.isPressed;
                skill1Held |= pad.leftShoulder.isPressed;
                skill2Held |= pad.rightShoulder.isPressed;
                skill3Held |= pad.dpad.up.isPressed;
                ultimateHeld |= pad.buttonNorth.isPressed;
                repairHeld |= pad.buttonEast.isPressed;
                formHeld |= pad.dpad.down.isPressed;
            }

            var screen = new Vec2(sx, sy);
            if (screen.Length > 1f) screen = screen.Normalized;
            Vec2 ground = new Vec2(screen.X * 0.5f + screen.Y, screen.Y - screen.X * 0.5f);
            if (ground.Length > 1f) ground = ground.Normalized;

            return new ElyraInput
            {
                Move = ground,
                RunHeld = run,
                DashPressed = Edge(dashHeld, ref _dashWasHeld),
                AttackPressed = Edge(attackHeld, ref _attackWasHeld),
                AttackHeld = attackHeld,
                Skill1Pressed = Edge(skill1Held, ref _skill1WasHeld),
                Skill2Pressed = Edge(skill2Held, ref _skill2WasHeld),
                Skill3Pressed = Edge(skill3Held, ref _skill3WasHeld),
                UltimatePressed = Edge(ultimateHeld, ref _ultimateWasHeld),
                RepairPressed = Edge(repairHeld, ref _repairWasHeld),
                FormPressed = Edge(formHeld, ref _formWasHeld),
            };
        }

        private static bool Edge(bool held, ref bool wasHeld)
        {
            bool pressed = held && !wasHeld;
            wasHeld = held;
            return pressed;
        }
    }
}
