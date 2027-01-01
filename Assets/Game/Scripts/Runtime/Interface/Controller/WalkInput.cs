using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Interface.Controller
{
    /// <summary>The direction held to walk with arrows or WASD, or the left stick or D-pad.</summary>
    public static class WalkInput
    {
        private const float StickDeadZone = 0.3f;

        /// <summary>The direction held this frame, of length 1, or zero for none.</summary>
        public static Vector2 Read()
        {
            var keys = ReadKeys();
            return keys != Vector2.zero ? keys.normalized : ReadGamepad().normalized;
        }

        private static Vector2 ReadKeys()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return Vector2.zero;

            var direction = Vector2.zero;
            if (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed)
                direction.y += 1f;
            if (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed)
                direction.y -= 1f;
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
                direction.x -= 1f;
            if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
                direction.x += 1f;
            return direction;
        }

        private static Vector2 ReadGamepad()
        {
            var gamepad = Gamepad.current;
            if (gamepad == null)
                return Vector2.zero;

            var dpad = gamepad.dpad.ReadValue();
            if (dpad != Vector2.zero)
                return dpad;
            var stick = gamepad.leftStick.ReadValue();
            return stick.magnitude > StickDeadZone ? stick : Vector2.zero;
        }
    }
}
