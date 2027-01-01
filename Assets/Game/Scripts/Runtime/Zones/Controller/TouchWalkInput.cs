using System;
using UnityEngine;

namespace Game.Zones.Controller
{
    /// <summary>
    /// Tells a finger's tap from a drag, and gives the thumbstick's direction while it drags. Positions are in screen
    /// pixels from the bottom left. A press on a button or outside the safe area does neither.
    /// </summary>
    public class TouchWalkInput
    {
        /// <summary>In pixels on a 1920 by 1080 screen.</summary>
        private const float DragDistance = 24f;

        private const float StickRadius = 180f;

        /// <summary>A stick this near its middle gives no direction, as a share of its radius.</summary>
        private const float DeadShare = 0.1f;

        private readonly Func<Vector2, bool> isOnButton;

        private bool isIgnored;
        private float scale;

        /// <param name="isOnButton">Whether a button is at a screen position.</param>
        public TouchWalkInput(Func<Vector2, bool> isOnButton)
        {
            this.isOnButton = isOnButton;
        }

        public bool IsDown { get; private set; }

        /// <summary>The press has moved far enough to be the thumbstick.</summary>
        public bool IsStick { get; private set; }

        /// <summary>Where the press began.</summary>
        public Vector2 Start { get; private set; }

        /// <summary>The stick's place, of length 1 at the ring.</summary>
        public Vector2 Stick { get; private set; }

        /// <summary>The direction to walk, of length 1, or zero for none.</summary>
        public Vector2 Direction => IsStick && Stick.magnitude > DeadShare ? Stick.normalized : Vector2.zero;

        public void Press(Vector2 position, Vector2 screenSize, Rect safeArea)
        {
            IsDown = true;
            IsStick = false;
            Stick = Vector2.zero;
            Start = position;
            scale = Mathf.Min(screenSize.x / 1920f, screenSize.y / 1080f);
            isIgnored = !safeArea.Contains(position) || isOnButton(position);
        }

        public void Move(Vector2 position)
        {
            if (!IsDown || isIgnored)
                return;

            var fromStart = position - Start;
            IsStick |= fromStart.magnitude >= DragDistance * scale;
            Stick = IsStick ? Vector2.ClampMagnitude(fromStart / (StickRadius * scale), 1f) : Vector2.zero;
        }

        /// <summary>Lifts the finger. True when the press was a tap.</summary>
        public bool Release()
        {
            var isTap = IsDown && !IsStick && !isIgnored;
            Cancel();
            return isTap;
        }

        public void Cancel()
        {
            IsDown = false;
            IsStick = false;
            Stick = Vector2.zero;
        }
    }
}
