using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WorldMap.Controller
{
    /// <summary>
    /// The direction of a finger or the left mouse button held on the screen: where it is, seen from the center. It
    /// knows nothing of the map, so it can move to Interface if another screen needs it.
    /// </summary>
    public class HeldScreenInput
    {
        /// <summary>A press this close to the center has no direction, in pixels on a 1920 by 1080 screen.</summary>
        private const float CentreRadius = 60f;

        private readonly Func<Vector2, bool> isOnButton;

        private bool wasDown;
        private bool startedOnButton;

        /// <param name="isOnButton">Whether a button is at a screen position, measured from the bottom left.</param>
        public HeldScreenInput(Func<Vector2, bool> isOnButton)
        {
            this.isOnButton = isOnButton;
        }

        /// <summary>The direction a press at a screen position gives, of length 1, or zero for none.</summary>
        public static Vector2 Direction(Vector2 position, Vector2 screenSize, bool startedOnButton)
        {
            var fromCentre = position - screenSize * 0.5f;
            var radius = CentreRadius * Mathf.Min(screenSize.x / 1920f, screenSize.y / 1080f);
            return startedOnButton || fromCentre.magnitude <= radius ? Vector2.zero : fromCentre.normalized;
        }

        /// <summary>The direction held this frame, of length 1, or zero for none.</summary>
        public Vector2 Read()
        {
            // A finger also moves the mouse the system makes of it, so touch is looked at first.
            var touch = Touchscreen.current?.primaryTouch;
            Vector2 position;
            if (touch != null && touch.press.isPressed)
                position = touch.position.ReadValue();
            else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
                position = Mouse.current.position.ReadValue();
            else
            {
                wasDown = false;
                return Vector2.zero;
            }

            // Only where the press began counts: a finger may slide over a button while walking.
            if (!wasDown)
                startedOnButton = isOnButton(position);
            wasDown = true;
            return Direction(position, new Vector2(Screen.width, Screen.height), startedOnButton);
        }
    }
}
