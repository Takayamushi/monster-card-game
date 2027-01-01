using Game.Interface.View;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.Interface.Controller
{
    /// <summary>
    /// The key and gamepad button that interact, and their names. Mouse and touch press the button on screen instead.
    /// </summary>
    public static class InteractInput
    {
        /// <summary>Enter, Space or A was pressed this frame.</summary>
        public static bool IsPressed
        {
            get
            {
                var keyboard = Keyboard.current;
                return Pressed(keyboard?.enterKey) || Pressed(keyboard?.numpadEnterKey)
                                                   || Pressed(keyboard?.spaceKey)
                                                   || Pressed(Gamepad.current?.buttonSouth);
            }
        }

        /// <summary>Esc or B was pressed this frame.</summary>
        public static bool IsBackPressed =>
            Pressed(Keyboard.current?.escapeKey) || Pressed(Gamepad.current?.buttonEast);

        /// <summary>What to show on the button for this input. Null for the mouse and touch.</summary>
        public static string ButtonName(InputDeviceType inputDeviceType) => inputDeviceType switch
        {
            InputDeviceType.Keyboard => "Enter",
            InputDeviceType.Gamepad => "A",
            _ => null
        };

        private static bool Pressed(ButtonControl button) => button != null && button.wasPressedThisFrame;
    }
}
