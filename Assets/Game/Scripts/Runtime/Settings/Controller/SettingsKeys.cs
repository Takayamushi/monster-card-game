using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.Settings.Controller
{
    /// <summary>Reads the keys and gamepad buttons of the Settings screen.</summary>
    public static class SettingsKeys
    {
        /// <summary>The command pressed this frame.</summary>
        public static SettingsCommand Read()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if (Pressed(keyboard?.upArrowKey, gamepad?.dpad.up, gamepad?.leftStick.up))
                return SettingsCommand.Up;
            if (Pressed(keyboard?.downArrowKey, gamepad?.dpad.down, gamepad?.leftStick.down))
                return SettingsCommand.Down;
            if (Pressed(keyboard?.leftArrowKey, gamepad?.dpad.left, gamepad?.leftStick.left))
                return SettingsCommand.Left;
            if (Pressed(keyboard?.rightArrowKey, gamepad?.dpad.right, gamepad?.leftStick.right))
                return SettingsCommand.Right;
            if (Pressed(keyboard?.enterKey, keyboard?.numpadEnterKey, keyboard?.spaceKey, gamepad?.buttonSouth))
                return SettingsCommand.Press;
            if (Pressed(keyboard?.escapeKey, gamepad?.buttonEast))
                return SettingsCommand.Back;
            return Pressed(gamepad?.startButton) ? SettingsCommand.LeaveMenus : SettingsCommand.None;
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
