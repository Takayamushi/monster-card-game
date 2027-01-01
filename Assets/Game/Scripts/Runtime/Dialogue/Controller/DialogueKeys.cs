using Game.Interface.View;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.Dialogue.Controller
{
    /// <summary>The keys and buttons that are pressed or held in a dialogue, and their names.</summary>
    public static class DialogueKeys
    {
        /// <summary>The name of what presses on this input. Null for the mouse and touch, which press anywhere.</summary>
        public static string PressName(InputDeviceType inputDeviceType) => inputDeviceType switch
        {
            InputDeviceType.Keyboard => "Enter",
            InputDeviceType.Gamepad => "A",
            _ => null
        };

        /// <summary>What was pressed this frame, or null.</summary>
        public static ButtonControl ReadPress()
        {
            var keyboard = Keyboard.current;
            // A finger can also move the mouse the system makes of it, so touch is looked at first.
            foreach (var button in new[]
                     {
                         Touchscreen.current?.primaryTouch.press, Mouse.current?.leftButton, keyboard?.enterKey,
                         keyboard?.numpadEnterKey, keyboard?.spaceKey, Gamepad.current?.buttonSouth
                     })
            {
                if (button != null && button.wasPressedThisFrame)
                    return button;
            }

            return null;
        }

        /// <summary>Whether any of them is down.</summary>
        public static bool IsAnyHeld
        {
            get
            {
                var keyboard = Keyboard.current;
                return IsHeld(Touchscreen.current?.primaryTouch.press) || IsHeld(Mouse.current?.leftButton)
                    || IsHeld(keyboard?.enterKey) || IsHeld(keyboard?.numpadEnterKey) || IsHeld(keyboard?.spaceKey)
                    || IsHeld(Gamepad.current?.buttonSouth);
            }
        }

        private static bool IsHeld(ButtonControl button) => button != null && button.isPressed;
    }
}
