using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Game.Cards.Controller
{
    /// <summary>Reads the keys and gamepad buttons of the deck builder.</summary>
    public static class DeckBuilderKeys
    {
        /// <summary>The command pressed this frame.</summary>
        public static DeckBuilderCommand Read()
        {
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if (Pressed(keyboard?.upArrowKey, gamepad?.dpad.up, gamepad?.leftStick.up))
                return DeckBuilderCommand.Up;
            if (Pressed(keyboard?.downArrowKey, gamepad?.dpad.down, gamepad?.leftStick.down))
                return DeckBuilderCommand.Down;
            if (Pressed(keyboard?.leftArrowKey, gamepad?.dpad.left, gamepad?.leftStick.left))
                return DeckBuilderCommand.Left;
            if (Pressed(keyboard?.rightArrowKey, gamepad?.dpad.right, gamepad?.leftStick.right))
                return DeckBuilderCommand.Right;
            if (Pressed(keyboard?.enterKey, keyboard?.numpadEnterKey, gamepad?.buttonSouth))
                return DeckBuilderCommand.Press;
            if (Pressed(keyboard?.deleteKey, gamepad?.buttonWest))
                return DeckBuilderCommand.RemoveCopy;
            if (Pressed(keyboard?.hKey, gamepad?.buttonNorth))
                return DeckBuilderCommand.AddToHand;
            if (Pressed(keyboard?.qKey, gamepad?.leftShoulder))
                return DeckBuilderCommand.PreviousFilter;
            if (Pressed(keyboard?.eKey, gamepad?.rightShoulder))
                return DeckBuilderCommand.NextFilter;
            if (Pressed(keyboard?.tabKey, gamepad?.rightStickButton))
                return DeckBuilderCommand.SwitchArea;
            if (Pressed(gamepad?.startButton))
                return DeckBuilderCommand.Save;
            return Pressed(keyboard?.escapeKey, gamepad?.buttonEast)
                ? DeckBuilderCommand.Back
                : DeckBuilderCommand.None;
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
