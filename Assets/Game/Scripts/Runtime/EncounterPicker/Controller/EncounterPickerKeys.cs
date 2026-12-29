using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.EncounterPicker.Controller
{
    /// <summary>Reads the keys and gamepad buttons of the picker.</summary>
    public static class EncounterPickerKeys
    {
        /// <summary>The command pressed this frame.</summary>
        public static EncounterPickerCommand Read()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if (Pressed(keyboard?.upArrowKey, gamepad?.dpad.up, gamepad?.leftStick.up))
                return EncounterPickerCommand.Previous;
            if (Pressed(keyboard?.downArrowKey, gamepad?.dpad.down, gamepad?.leftStick.down))
                return EncounterPickerCommand.Next;
            if (Pressed(keyboard?.leftArrowKey, keyboard?.qKey, gamepad?.dpad.left, gamepad?.leftStick.left,
                    gamepad?.leftShoulder))
                return EncounterPickerCommand.LowerLimit;
            if (Pressed(keyboard?.rightArrowKey, keyboard?.eKey, gamepad?.dpad.right, gamepad?.leftStick.right,
                    gamepad?.rightShoulder))
                return EncounterPickerCommand.HigherLimit;
            // Not Backspace or View: those come back here from a fight, so a double press would leave twice.
            if (Pressed(keyboard?.escapeKey, gamepad?.buttonEast))
                return EncounterPickerCommand.Back;
            return Pressed(keyboard?.enterKey, keyboard?.numpadEnterKey, gamepad?.buttonSouth)
                ? EncounterPickerCommand.Start
                : EncounterPickerCommand.None;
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
