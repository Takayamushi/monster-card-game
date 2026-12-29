using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.Combat.Controller
{
    /// <summary>Reads the keys and gamepad buttons of the combat screen.</summary>
    public static class CombatKeys
    {
        /// <summary>The command pressed this frame.</summary>
        public static CombatCommand Read()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if (Pressed(keyboard?.qKey, gamepad?.leftShoulder))
                return CombatCommand.PreviousCard;
            if (Pressed(keyboard?.eKey, gamepad?.rightShoulder))
                return CombatCommand.NextCard;
            if (Pressed(keyboard?.upArrowKey, gamepad?.dpad.up, gamepad?.leftStick.up))
                return CombatCommand.Up;
            if (Pressed(keyboard?.downArrowKey, gamepad?.dpad.down, gamepad?.leftStick.down))
                return CombatCommand.Down;
            if (Pressed(keyboard?.leftArrowKey, gamepad?.dpad.left, gamepad?.leftStick.left))
                return CombatCommand.Left;
            if (Pressed(keyboard?.rightArrowKey, gamepad?.dpad.right, gamepad?.leftStick.right))
                return CombatCommand.Right;
            if (Pressed(keyboard?.escapeKey))
                return CombatCommand.Escape;
            if (Pressed(gamepad?.buttonEast))
                return CombatCommand.Close;
            if (Pressed(gamepad?.startButton))
                return CombatCommand.Menu;
            if (Pressed(keyboard?.backspaceKey, gamepad?.selectButton))
                return CombatCommand.Back;
            if (Pressed(keyboard?.enterKey, keyboard?.numpadEnterKey, keyboard?.spaceKey, gamepad?.buttonSouth))
                return CombatCommand.Confirm;
            return Pressed(keyboard?.tKey, gamepad?.buttonNorth) ? CombatCommand.EndTurn : CombatCommand.None;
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
