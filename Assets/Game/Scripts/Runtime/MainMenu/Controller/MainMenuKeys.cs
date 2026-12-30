using Game.Interface.View;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.MainMenu.Controller
{
    /// <summary>Reads the keys and gamepad buttons of the main menu, and names them.</summary>
    public static class MainMenuKeys
    {
        /// <summary>
        /// The name of what presses the chosen button on this input. Null for the mouse and touch, which press the
        /// button itself.
        /// </summary>
        public static string PressName(InputDeviceType inputDeviceType) => inputDeviceType switch
        {
            InputDeviceType.Keyboard => "Enter",
            InputDeviceType.Gamepad => "A",
            _ => null
        };

        /// <summary>The command pressed this frame.</summary>
        public static MainMenuCommand Read()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if (Pressed(keyboard?.upArrowKey, gamepad?.dpad.up, gamepad?.leftStick.up))
                return MainMenuCommand.Up;
            if (Pressed(keyboard?.downArrowKey, gamepad?.dpad.down, gamepad?.leftStick.down))
                return MainMenuCommand.Down;
            if (Pressed(keyboard?.leftArrowKey, gamepad?.dpad.left, gamepad?.leftStick.left))
                return MainMenuCommand.Left;
            if (Pressed(keyboard?.rightArrowKey, gamepad?.dpad.right, gamepad?.leftStick.right))
                return MainMenuCommand.Right;
            if (Pressed(keyboard?.enterKey, keyboard?.numpadEnterKey, keyboard?.spaceKey, gamepad?.buttonSouth))
                return MainMenuCommand.Press;
            return Pressed(keyboard?.escapeKey, gamepad?.buttonEast)
                ? MainMenuCommand.Back
                : MainMenuCommand.None;
        }

        private static bool Pressed(params ButtonControl[] buttons)
        {
            foreach (var button in buttons)
            {
                if (button != null && button.wasPressedThisFrame)
                    return true;
            }

            return false;
        }
    }
}
