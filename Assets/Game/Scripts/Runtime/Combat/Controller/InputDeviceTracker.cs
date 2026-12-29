using System.Linq;
using Game.Combat.View;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.Combat.Controller
{
    /// <summary>Remembers which input was used last, for the button names on screen.</summary>
    public class InputDeviceTracker
    {
        private const float MouseMoveSquared = 4f;

        public InputDeviceType InputDeviceType { get; private set; } = InputDeviceType.Mouse;

        /// <summary>Notes that a device was used. True when it is another one than before.</summary>
        public bool Use(InputDeviceType inputDeviceType)
        {
            if (inputDeviceType == InputDeviceType)
                return false;
            InputDeviceType = inputDeviceType;
            return true;
        }

        /// <summary>Looks at the devices for this frame. True when another one than before is in use.</summary>
        public bool Poll()
        {
            // A finger also moves the mouse the system makes of it, so touch is looked at first.
            var touchscreen = Touchscreen.current;
            if (touchscreen != null && touchscreen.primaryTouch.press.isPressed)
                return Use(InputDeviceType.Touch);
            var gamepad = Gamepad.current;
            if (gamepad != null && gamepad.allControls.Any(control =>
                    control is ButtonControl button && !button.synthetic && button.wasPressedThisFrame
                    || control is ButtonControl direction && direction.parent is StickControl
                    && direction.wasPressedThisFrame))
                return Use(InputDeviceType.Gamepad);
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.anyKey.wasPressedThisFrame)
                return Use(InputDeviceType.Keyboard);
            var mouse = Mouse.current;
            if (mouse != null && InputDeviceType != InputDeviceType.Touch
                              && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame
                                  || mouse.delta.ReadValue().sqrMagnitude > MouseMoveSquared))
                return Use(InputDeviceType.Mouse);
            return mouse != null && mouse.rightButton.wasPressedThisFrame && Use(InputDeviceType.Mouse);
        }
    }
}
