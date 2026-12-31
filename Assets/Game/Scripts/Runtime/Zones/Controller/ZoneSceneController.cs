using Game.Zones.View;
using UnityEngine;

namespace Game.Zones.Controller
{
    /// <summary>
    /// Shows the room picked in the Inspector, also while the game runs, so that each room can be looked at. Walking
    /// from room to room comes with its own task.
    /// </summary>
    public class ZoneSceneController : MonoBehaviour
    {
        [SerializeField] private ZoneDefinition zone;
        [SerializeField] private ZoneView zoneView;

        [Tooltip("The room on screen, counted from 1 in the order of the zone's list")]
        [SerializeField, Min(1)] private int shownRoomNumber = 1;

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
            appliedRoomNumber = shownRoomNumber;
            var room = zone.rooms[shownRoomNumber - 1];
            zoneView.Show(room, zone.ArrivalSide(room.id));
        }
    }
}
