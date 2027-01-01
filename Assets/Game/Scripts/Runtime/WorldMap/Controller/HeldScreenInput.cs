using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.WorldMap.Controller
{
    /// <summary>
    /// The direction of a finger or the left mouse button held on the screen: where it is, seen from a center such as
    /// the hero. The direction is taken when the press begins and again when it moves, so that a still finger keeps
    /// walking one way while the center moves. It knows nothing of the map, so it can move to Interface if another
    /// screen needs it.
    /// </summary>
    public class HeldScreenInput
    {
        /// <summary>A press this close to the center has no direction, in pixels on a 1920 by 1080 screen.</summary>
        private const float CentreRadius = 60f;

        /// <summary>A press has moved when it is this far from where its direction was taken, in those pixels.</summary>
        private const float MoveRadius = 12f;

        private readonly Func<Vector2, bool> isOnButton;

        private bool isDown;
        private bool startedOnButton;
        private Vector2 takenAt;
        private Vector2 direction;

        /// <param name="isOnButton">Whether a button is at a screen position, measured from the bottom left.</param>
        public HeldScreenInput(Func<Vector2, bool> isOnButton)
        {
            this.isOnButton = isOnButton;
        }

        /// <summary>The direction held this frame, of length 1, or zero for none.</summary>
        public Vector2 Read(Vector2 centre)
        {
            // A finger also moves the mouse the system makes of it, so touch is looked at first.
            var touch = Touchscreen.current?.primaryTouch;
            if (touch != null && touch.press.isPressed)
                return Hold(touch.position.ReadValue(), centre, new Vector2(Screen.width, Screen.height));
            if (Mouse.current != null && Mouse.current.leftButton.isPressed)
                return Hold(Mouse.current.position.ReadValue(), centre, new Vector2(Screen.width, Screen.height));

            Release();
            return Vector2.zero;
        }

        /// <summary>What a press at a screen position gives this frame, of length 1, or zero for none.</summary>
        public Vector2 Hold(Vector2 position, Vector2 centre, Vector2 screenSize)
        {
            var scale = Mathf.Min(screenSize.x / 1920f, screenSize.y / 1080f);
            // Only where the press began counts: a finger may slide over a button while walking.
            if (!isDown)
                startedOnButton = isOnButton(position);

            if (!isDown || direction == Vector2.zero || Vector2.Distance(position, takenAt) > MoveRadius * scale)
            {
                var fromCentre = position - centre;
                direction = startedOnButton || fromCentre.magnitude <= CentreRadius * scale
                    ? Vector2.zero
                    : fromCentre.normalized;
                takenAt = position;
            }

            isDown = true;
            return direction;
        }

        /// <summary>Nothing is held, so the next press is a new one.</summary>
        public void Release()
        {
            isDown = false;
            direction = Vector2.zero;
        }
    }
}
