using Game.Zones.View;
using UnityEngine;

namespace Game.Zones.Controller
{
    /// <summary>
    /// Shows a room with the camera on it: the entrance at the start, then the one walked to, or the one picked in the
    /// Inspector, also while the game runs, so that each room can be looked at.
    /// </summary>
    public class ZoneSceneController : MonoBehaviour
    {
        [SerializeField] private ZoneDefinition zone;
        [SerializeField] private ZoneView zoneView;

        [Tooltip("The room on screen, counted from 1 in the order of the zone's list")]
        [SerializeField, Min(1)] private int shownRoomNumber = 1;

        [SerializeField] private ZoneCamera zoneCamera;

        private int appliedRoomNumber;

        public ZoneDefinition Zone => zone;
        public ZoneView ZoneView => zoneView;

        public int ShownRoomNumber
        {
            get => shownRoomNumber;
            set
            {
                shownRoomNumber = value;
                ShowPickedRoom();
            }
        }

        /// <summary>Shows a room with the hero at one of its exits.</summary>
        public void ShowRoom(string roomId, RoomExitSide arrivalSide)
        {
            var roomNumber = System.Array.FindIndex(zone.rooms, room => room.id == roomId) + 1;
            shownRoomNumber = roomNumber;
            appliedRoomNumber = roomNumber;
            var shownRoom = zone.rooms[roomNumber - 1];
            zoneView.Show(shownRoom, arrivalSide);

            if (zoneCamera == null)
                zoneCamera = FindFirstObjectByType<ZoneCamera>();
            if (zoneCamera != null)
                zoneCamera.Follow(zoneView.Hero.transform, shownRoom.size);
        }

        /// <summary>Set by the scene builder.</summary>
        public void Connect(ZoneDefinition shownZone, ZoneView view)
        {
            zone = shownZone;
            zoneView = view;
        }

        private void Start() => ShowPickedRoom();

        private void Update()
        {
            if (shownRoomNumber != appliedRoomNumber)
                ShowPickedRoom();
        }

        private void ShowPickedRoom()
        {
            shownRoomNumber = Mathf.Clamp(shownRoomNumber, 1, zone.rooms.Length);
            var roomId = zone.rooms[shownRoomNumber - 1].id;
            ShowRoom(roomId, zone.ArrivalSide(roomId));
        }
    }
}
