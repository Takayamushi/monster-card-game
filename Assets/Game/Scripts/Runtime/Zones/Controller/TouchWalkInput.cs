using System;
using UnityEngine;

namespace Game.Zones.Controller
{
    /// <summary>
    /// Tells what a finger does. A drag that starts at the bottom left is the thumbstick, and a short touch there a tap.
    /// A press anywhere else aims at the spot under the finger, also while it moves. Positions are in screen pixels from
    /// the bottom left. A press on a button or outside the safe area does nothing.
    /// </summary>
    public class TouchWalkInput
    {
        /// <summary>In pixels on a 1920 by 1080 screen.</summary>
        private const float DragDistance = 24f;

        private const float StickRadius = 180f;

        /// <summary>A stick this near its middle gives no direction, as a share of its radius.</summary>
        private const float DeadShare = 0.1f;

        /// <summary>The part of the screen a thumbstick starts in, as shares of its width and height.</summary>
        private const float StickAreaWidth = 0.35f;

        private const float StickAreaHeight = 0.5f;

        private readonly Func<Vector2, bool> isOnButton;

        private bool isIgnored;
        private bool isInStickArea;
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

        /// <summary>The finger walks to the spot under it.</summary>
        public bool IsAiming => IsDown && !isIgnored && !isInStickArea;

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
            isInStickArea = position.x < screenSize.x * StickAreaWidth && position.y < screenSize.y * StickAreaHeight;
        }

        public void Move(Vector2 position)
        {
            if (!IsDown || isIgnored || !isInStickArea)
                return;

            var fromStart = position - Start;
            IsStick |= fromStart.magnitude >= DragDistance * scale;
            Stick = IsStick ? Vector2.ClampMagnitude(fromStart / (StickRadius * scale), 1f) : Vector2.zero;
        }

        /// <summary>Lifts the finger. True for a short touch where the thumbstick starts.</summary>
        public bool Release()
        {
            var isTap = IsDown && isInStickArea && !IsStick && !isIgnored;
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
