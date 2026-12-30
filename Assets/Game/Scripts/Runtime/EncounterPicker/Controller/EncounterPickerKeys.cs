using Game.Interface.View;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.EncounterPicker.Controller
{
    /// <summary>The keys and gamepad buttons of the picker: reads them and names them.</summary>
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

        /// <summary>
        /// What to call the button of a command on screen. Null for mouse and touch, and for commands with no hint.
        /// </summary>
        public static string Name(EncounterPickerCommand command, InputDeviceType inputDeviceType)
        {
            if (inputDeviceType != InputDeviceType.Keyboard && inputDeviceType != InputDeviceType.Gamepad)
                return null;
            var isGamepad = inputDeviceType == InputDeviceType.Gamepad;
            return command switch
            {
                EncounterPickerCommand.LowerLimit => isGamepad ? "LB" : "Q",
                EncounterPickerCommand.HigherLimit => isGamepad ? "RB" : "E",
                EncounterPickerCommand.Back => isGamepad ? "B" : "Esc",
                EncounterPickerCommand.Start => isGamepad ? "A" : "Enter",
                _ => null
            };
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
