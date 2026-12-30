using System.Linq;
using Game.Interface.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.Interface.Controller
{
    /// <summary>
    /// Remembers which input was used last, for the button names on screen. One memory for the whole game, so that a
    /// screen knows it as soon as it opens.
    /// </summary>
    public class InputDeviceTracker
    {
        private const float MouseMoveSquared = 4f;

        private static InputDeviceType lastUsed = InputDeviceType.Mouse;

        public InputDeviceType InputDeviceType => lastUsed;

        /// <summary>
        /// A finger or the left mouse button is down or was just lifted. Buttons must not move then, or the press
        /// would miss.
        /// </summary>
        public static bool IsPointerBusy =>
            IsBusy(Touchscreen.current?.primaryTouch.press) || IsBusy(Mouse.current?.leftButton);

        /// <summary>Notes that a device was used. True when it is another one than before.</summary>
        public bool Use(InputDeviceType inputDeviceType)
        {
            if (inputDeviceType == InputDeviceType)
                return false;
            lastUsed = inputDeviceType;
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

        private static bool IsBusy(ButtonControl button) =>
            button != null && (button.isPressed || button.wasReleasedThisFrame);

        /// <summary>Entering Play mode can keep static fields, so the last input is dropped then.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Forget() => lastUsed = InputDeviceType.Mouse;
    }
}
