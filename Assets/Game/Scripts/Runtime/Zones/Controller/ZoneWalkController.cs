using System.Collections;
using Game.Interface.Controller;
using Game.Interface.View;
using Game.Zones.View;
using SharedEngine.SimpleDialogueSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;

namespace Game.Zones.Controller
{
    /// <summary>
    /// Turns the mouse, touch, keys and gamepad into walking, notices when the hero walks off a path and changes rooms.
    /// Nothing walks while <see cref="IsPaused"/> is set, while a dialogue is open or during the fade.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(100)] // After the camera has moved, so that the ring follows it.
    public class ZoneWalkController : MonoBehaviour
    {
        /// <summary>The class of elements that a press does not walk from.</summary>
        public const string ButtonClass = "walk-blocking";

        private const float ClickRayLength = 500f;

        [SerializeField] private ZoneSceneController zoneSceneController;
        [SerializeField] private ZoneViewSettings zoneViewSettings;
        [SerializeField] private ZoneCamera zoneCamera;

        private TouchWalkInput touchWalkInput;
        private ThumbstickView thumbstickView;
        private ScreenFadeView screenFadeView;
        private bool isWaitingForRelease;

        /// <summary>The left mouse button is held from a press that walks, so moving it moves the target.</summary>
        private bool isMouseAiming;

        private Vector2 aimedAt;

        public WalkTargetView WalkTargetView { get; private set; }

        /// <summary>Set for menus and fights.</summary>
        public bool IsPaused { get; set; }

        public bool IsChangingRoom { get; private set; }

        private ZoneHeroView Hero => zoneSceneController.ZoneView.Hero;

        /// <summary>Set by the setup command.</summary>
        public void Connect(ZoneSceneController sceneController, ZoneViewSettings settings, ZoneCamera viewCamera)
        {
            zoneSceneController = sceneController;
            zoneViewSettings = settings;
            zoneCamera = viewCamera;
        }

        /// <summary>Walks for some time: in the held direction, or else along the walk to a clicked spot.</summary>
        public void Walk(Vector2 direction, float seconds)
        {
            if (IsChangingRoom || IsPaused || Hero == null)
                return;

            var distance = zoneViewSettings.walkingSpeed * seconds;
            if (direction != Vector2.zero)
                Hero.Steer(direction, distance);
            else if (Hero.IsWalkingToSpot)
                Hero.Advance(distance);
            else
                return;

            LeaveRoomAtExit();
        }

        /// <summary>Sets off for a spot in the shown room.</summary>
        public void WalkTo(Vector3 spot)
        {
            if (!IsChangingRoom && !IsPaused && Hero != null)
                Hero.WalkTo(spot);
        }

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            // The dialogue screen shares the panel, so this one lies over the whole of it and takes no press.
            root.StretchToParentSize();
            root.pickingMode = PickingMode.Ignore;
            touchWalkInput = new TouchWalkInput(
                position => ButtonPress.IsOnButton(root, position, ButtonClass));
            thumbstickView = new ThumbstickView(root);
            screenFadeView = new ScreenFadeView(root.Q("fade"));
            WalkTargetView = root.Q<WalkTargetView>();
        }

        private void Update()
        {
            if (DialogueSystem.IsShowing || IsPaused)
            {
                // Whatever closes it must be let go before it counts for walking.
                isWaitingForRelease = true;
                StopInput();
                return;
            }

            if (isWaitingForRelease)
            {
                isWaitingForRelease = IsAnyPointerHeld() || WalkInput.Read() != Vector2.zero;
                return;
            }

            ReadPointer();
            var keys = WalkInput.Read();
            Walk(keys != Vector2.zero ? keys : touchWalkInput.Direction, Time.deltaTime);
        }

        private void LateUpdate()
        {
            if (touchWalkInput.IsStick && !IsPaused)
                thumbstickView.Show(touchWalkInput.Start, touchWalkInput.Stick);
            else
                thumbstickView.Hide();

            if (Hero != null && Hero.IsWalkingToSpot)
                WalkTargetView.Show(zoneCamera.GetComponent<Camera>(), Hero.Destination);
            else
                WalkTargetView.Hide();
        }

        private void StopInput()
        {
            touchWalkInput.Cancel();
            isMouseAiming = false;
            if (Hero != null)
                Hero.Stop();
        }

        /// <summary>
        /// A finger taps or drags; the left mouse button walks to where it clicks, and on to where it is moved while
        /// held.
        /// </summary>
        private void ReadPointer()
        {
            var screenSize = new Vector2(Screen.width, Screen.height);
            var safeArea = SafeAreaFitter.SafeAreaOverride ?? Screen.safeArea;

            // A finger also moves the mouse the system makes of it, so touch is looked at first.
            var touch = Touchscreen.current?.primaryTouch;
            if (touch != null && (touch.press.isPressed || touch.press.wasPressedThisFrame
                                                        || touch.press.wasReleasedThisFrame))
            {
                if (touch.press.wasPressedThisFrame)
                    touchWalkInput.Press(touch.startPosition.ReadValue(), screenSize, safeArea);
                var position = touch.position.ReadValue();
                touchWalkInput.Move(position);
                // The thumbstick takes over from a walk to a spot at once, even before it gives a direction.
                if (touchWalkInput.IsStick && Hero != null)
                    Hero.Stop();
                if (!touch.press.isPressed && touchWalkInput.Release())
                    Click(position);
                return;
            }

            touchWalkInput.Cancel();
            ReadMouse(safeArea);
        }

        private void ReadMouse(Rect safeArea)
        {
            var mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.isPressed && !mouse.leftButton.wasPressedThisFrame)
            {
                isMouseAiming = false;
                return;
            }

            var position = mouse.position.ReadValue();
            if (mouse.leftButton.wasPressedThisFrame)
                isMouseAiming = safeArea.Contains(position)
                                && !ButtonPress.IsOnButton(GetComponent<UIDocument>().rootVisualElement, position,
                                    ButtonClass);
            else if ((position - aimedAt).sqrMagnitude < 1f)
                return;

            if (!isMouseAiming)
                return;

            aimedAt = position;
            Click(position);
        }

        /// <summary>Walks to what is under a screen position.</summary>
        private void Click(Vector2 screenPosition)
        {
            var ray = zoneCamera.GetComponent<Camera>().ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out var hit, ClickRayLength))
                WalkTo(hit.point);
            else if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out var distance))
                WalkTo(ray.GetPoint(distance));
        }

        private static bool IsAnyPointerHeld() =>
            IsHeld(Touchscreen.current?.primaryTouch.press) || IsHeld(Mouse.current?.leftButton);

        private static bool IsHeld(ButtonControl button) => button != null && button.isPressed;

        private void LeaveRoomAtExit()
        {
            var zone = zoneSceneController.Zone;
            var roomId = zoneSceneController.ZoneView.ShownRoomId;
            var room = zone.FindRoom(roomId);
            var position = new Vector2(Hero.transform.position.x, Hero.transform.position.z);
            foreach (RoomExitSide side in System.Enum.GetValues(typeof(RoomExitSide)))
            {
                // The way to the world map has no destination yet, so the hero only stops there.
                if (room.IsWalkingOff(side, position)
                    && zone.TryFindDestination(roomId, side, out var toRoomId, out var toSide))
                {
                    StartCoroutine(ChangeRoom(toRoomId, toSide));
                    return;
                }
            }
        }

        private IEnumerator ChangeRoom(string roomId, RoomExitSide arrivalSide)
        {
            IsChangingRoom = true;
            isMouseAiming = false;
            Hero.Stop();
            yield return Fade(1f);
            zoneSceneController.ShowRoom(roomId, arrivalSide);
            yield return Fade(0f);
            IsChangingRoom = false;
        }

        private IEnumerator Fade(float darkness)
        {
            var from = screenFadeView.Darkness;
            var seconds = zoneViewSettings.fadeSeconds;
            for (var passed = 0f; passed < seconds; passed += Time.deltaTime)
            {
                screenFadeView.Darkness = Mathf.Lerp(from, darkness, passed / seconds);
                yield return null;
            }

            screenFadeView.Darkness = darkness;
        }
    }
}
