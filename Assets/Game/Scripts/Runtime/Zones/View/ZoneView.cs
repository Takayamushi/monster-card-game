using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Zones.View
{
    /// <summary>Shows one room of a zone and hides the others, with the hero at one of its exits.</summary>
    public class ZoneView : MonoBehaviour
    {
        [SerializeField] private GameObject heroPrefab;

        private readonly Dictionary<string, GameObject> roomsById = new Dictionary<string, GameObject>();
        private GameObject hero;

        public string ShownRoomId { get; private set; }

        /// <summary>How many rooms are on screen.</summary>
        public int VisibleRoomCount => roomsById.Values.Count(room => room.activeSelf);

        public Vector3 HeroPosition => hero.transform.position;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(GameObject shownHeroPrefab) => heroPrefab = shownHeroPrefab;

        public void Show(ZoneRoom room, RoomExitSide heroExitSide)
        {
            if (!roomsById.TryGetValue(room.id, out var shownRoom))
            {
                shownRoom = Instantiate(room.prefab, transform);
                roomsById.Add(room.id, shownRoom);
            }

            foreach (var other in roomsById.Values)
                other.SetActive(other == shownRoom);
            ShownRoomId = room.id;

            if (hero == null)
                hero = Instantiate(heroPrefab, transform);
            var arrival = shownRoom.GetComponentsInChildren<RoomMarker>().FirstOrDefault(
                marker => marker.markerType == RoomMarkerType.Exit && marker.exitSide == heroExitSide);
            hero.transform.position = arrival != null ? arrival.transform.position : shownRoom.transform.position;
        }
    }
}
