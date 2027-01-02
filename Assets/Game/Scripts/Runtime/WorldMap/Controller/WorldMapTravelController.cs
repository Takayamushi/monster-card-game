using System.Collections.Generic;
using Game.Interface.Controller;
using Game.Interface.View;
using Game.WorldMap.View;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Game.WorldMap.Controller
{
    /// <summary>Passes the held direction and the interact input to the travel, and keeps the views in step.</summary>
    [DefaultExecutionOrder(100)] // After the camera has moved, so that the button follows it.
    public class WorldMapTravelController : MonoBehaviour
    {
        /// <summary>How far along a way its arrow lies, and further for one that would be under the hero.</summary>
        private const float ArrowDistance = 0.78f;

        private const float UpwardArrowDistance = 1.22f;

        /// <summary>The height part of a direction from which an arrow counts as above the hero.</summary>
        private const float Upward = 0.7f;

        [SerializeField] private WorldMapView worldMapView;
        [SerializeField] private WorldMapArrowsView worldMapArrowsView;
        [SerializeField] private WorldMapCamera worldMapCamera;
        [SerializeField] private UIDocument uiDocument;

        private readonly InputDeviceTracker inputDeviceTracker = new InputDeviceTracker();

        private WorldMapViewSettings worldMapViewSettings;
        private HeldScreenInput heldScreenInput;
        private InputDeviceType shownDevice;
        private bool isMessageOpen;
        private bool wasPushingOnGate;
        private bool isWaitingForRelease;

        public WorldMapTravel Travel { get; private set; }
        public WorldMapPromptView PromptView { get; private set; }
        public WorldMapArrowsView ArrowsView => worldMapArrowsView;

        /// <summary>Set for menus: nothing is read or walked.</summary>
        public bool IsPaused { get; set; }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(WorldMapView view, WorldMapArrowsView arrowsView, WorldMapCamera viewCamera,
            UIDocument document)
        {
            worldMapView = view;
            worldMapArrowsView = arrowsView;
            worldMapCamera = viewCamera;
            uiDocument = document;
        }

        public void Begin(WorldMapTravel travel, WorldMapViewSettings settings)
        {
            Travel = travel;
            worldMapViewSettings = settings;
            PromptView = new WorldMapPromptView(uiDocument.rootVisualElement);
            PromptView.ButtonPressed += Interact;
            heldScreenInput = new HeldScreenInput(PromptView.IsOnButton);
            inputDeviceTracker.Poll();
            var inputDeviceType = inputDeviceTracker.InputDeviceType;
            // A phone has no mouse, also before its first touch.
            UseInputDevice(Application.isMobilePlatform && inputDeviceType == InputDeviceType.Mouse
                ? InputDeviceType.Touch
                : inputDeviceType);
            Refresh(false);
        }

        /// <summary>Notes that this input was used: its button name and its hint are shown.</summary>
        public void UseInputDevice(InputDeviceType inputDeviceType)
        {
            inputDeviceTracker.Use(inputDeviceType);
            shownDevice = inputDeviceType;
            PromptView.ShowInput(inputDeviceType, InteractInput.ButtonName(inputDeviceType));
        }

        /// <summary>What holding a direction for some time does. No direction means it was released.</summary>
        public void Walk(Vector2 direction, float seconds)
        {
            var from = Travel.Position;
            var isPushingOnGate = Travel.Walk(direction, worldMapViewSettings.walkingSpeed * seconds);
            // Once for each push, not every frame of it.
            if (isPushingOnGate && !wasPushingOnGate)
                worldMapView.ShakePadlock();
            wasPushingOnGate = isPushingOnGate;

            var hasMoved = Travel.Position != from;
            if (hasMoved)
                isMessageOpen = false;
            // The hint has done its work once the hero has walked to a node.
            if (hasMoved && Travel.NodeId != null)
                PromptView.HideHint();
            Refresh(hasMoved && Travel.NodeId == null);
        }

        /// <summary>Opens or closes the message of the node the hero stands on.</summary>
        public void Interact()
        {
            if (Travel.ActionNode == null)
                return;
            isMessageOpen = !isMessageOpen;
            Refresh(false);
        }

        /// <summary>Closes the message, if it is open.</summary>
        public void Back()
        {
            isMessageOpen = false;
            Refresh(false);
        }

        public void SetGateOpen(bool isOpen)
        {
            if (Travel.IsGateOpen == isOpen)
                return;
            Travel.IsGateOpen = isOpen;
            isMessageOpen = false;
            worldMapView.SetGateOpen(isOpen);
            Refresh(false);
        }

        private void Update()
        {
            if (Travel == null)
                return;

            inputDeviceTracker.Poll();
            if (shownDevice != inputDeviceTracker.InputDeviceType && !InputDeviceTracker.IsPointerBusy)
                UseInputDevice(inputDeviceTracker.InputDeviceType);

            if (IsPaused)
            {
                // Whatever closes the menu must be let go before it counts for walking.
                isWaitingForRelease = true;
                heldScreenInput.Release();
                return;
            }

            if (isWaitingForRelease)
            {
                isWaitingForRelease = WalkInput.Read() != Vector2.zero || IsAnyPointerHeld();
                return;
            }

            var viewCamera = worldMapCamera.Camera;
            var held = heldScreenInput.Read(viewCamera.WorldToScreenPoint(Travel.Position));
            // Keys and the stick win over a finger or the mouse held at the same time.
            var keys = WalkInput.Read();
            var direction = keys != Vector2.zero ? keys : held;
            Walk(direction, Time.deltaTime);
            if (InteractInput.IsPressed)
                Interact();
            if (InteractInput.IsBackPressed)
                Back();
        }

        private static bool IsAnyPointerHeld() =>
            Touchscreen.current?.primaryTouch.press.isPressed == true
            || Mouse.current?.leftButton.isPressed == true;

        private void LateUpdate()
        {
            var node = Travel?.Node;
            if (node != null)
                PromptView.Place(worldMapCamera.Camera.WorldToViewportPoint(node.position));
        }

        private void Refresh(bool isWalking)
        {
            worldMapView.MoveHero(Travel.Position, Travel.NodeId);

            var places = new List<(Vector2, Vector2)>();
            if (!isWalking)
            {
                foreach (var exit in Travel.Exits())
                {
                    var ahead = exit.Direction.y > Upward ? UpwardArrowDistance : ArrowDistance;
                    places.Add(Travel.AlongExit(exit, ahead));
                }
            }

            worldMapArrowsView.Show(places);

            var actionNode = Travel.ActionNode;
            if (actionNode == null)
            {
                isMessageOpen = false;
                PromptView.HideButton();
                return;
            }

            PromptView.ShowButton(actionNode.buttonText, isMessageOpen, actionNode.messageTitle,
                actionNode.messageText);
        }
    }
}
