using Game.Interface.View;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.OverworldMenu.Controller
{
    /// <summary>Reads the keys and gamepad buttons of the overworld menu, and names them.</summary>
    public static class OverworldMenuKeys
    {
        /// <summary>The command pressed this frame.</summary>
        public static OverworldMenuCommand Read()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if (Pressed(gamepad?.startButton))
                return OverworldMenuCommand.Menu;
            if (Pressed(keyboard?.escapeKey))
                return OverworldMenuCommand.Escape;
            if (Pressed(gamepad?.buttonEast))
                return OverworldMenuCommand.Back;
            if (Pressed(keyboard?.qKey, gamepad?.leftShoulder))
                return OverworldMenuCommand.PreviousScreen;
            if (Pressed(keyboard?.eKey, gamepad?.rightShoulder))
                return OverworldMenuCommand.NextScreen;
            if (Pressed(keyboard?.upArrowKey, gamepad?.dpad.up, gamepad?.leftStick.up))
                return OverworldMenuCommand.Up;
            if (Pressed(keyboard?.downArrowKey, gamepad?.dpad.down, gamepad?.leftStick.down))
                return OverworldMenuCommand.Down;
            if (Pressed(keyboard?.leftArrowKey, gamepad?.dpad.left, gamepad?.leftStick.left))
                return OverworldMenuCommand.Left;
            if (Pressed(keyboard?.rightArrowKey, gamepad?.dpad.right, gamepad?.leftStick.right))
                return OverworldMenuCommand.Right;
            return Pressed(keyboard?.enterKey, keyboard?.numpadEnterKey, keyboard?.spaceKey, gamepad?.buttonSouth)
                ? OverworldMenuCommand.Confirm
                : OverworldMenuCommand.None;
        }

        /// <summary>The key or button that opens the menu. Null for the mouse and touch.</summary>
        public static string OpenName(InputDeviceType inputDeviceType) => Name(inputDeviceType, "Esc", "Start");

        public static string ChooseName(InputDeviceType inputDeviceType) => Name(inputDeviceType, "↑ ↓", "D-pad");

        public static string PressName(InputDeviceType inputDeviceType) => Name(inputDeviceType, "Enter", "A");

        public static string OtherScreenName(InputDeviceType inputDeviceType) =>
            Name(inputDeviceType, "Q E", "LB RB");

        public static string BackName(InputDeviceType inputDeviceType) => Name(inputDeviceType, "Esc", "B");

        private static string Name(InputDeviceType inputDeviceType, string key, string gamepadButton) =>
            inputDeviceType switch
            {
                InputDeviceType.Keyboard => key,
                InputDeviceType.Gamepad => gamepadButton,
                _ => null
            };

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
