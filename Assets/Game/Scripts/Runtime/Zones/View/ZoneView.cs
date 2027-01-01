using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;

namespace Game.Zones.View
{
    /// <summary>Shows one room of a zone and hides the others, with the hero at one of its exits.</summary>
    public class ZoneView : MonoBehaviour
    {
        [SerializeField] private GameObject heroPrefab;

        private readonly Dictionary<string, GameObject> roomsById = new Dictionary<string, GameObject>();
        private GameObject shownRoom;

        /// <summary>The hero on screen, or null before a room was shown.</summary>
        public ZoneHeroView Hero { get; private set; }

        /// <summary>The banner of the shown room's way to the world map, or null.</summary>
        public WorldMapExitMark ShownExitMark { get; private set; }

        public string ShownRoomId { get; private set; }

        /// <summary>How many rooms are on screen.</summary>
        public int VisibleRoomCount => roomsById.Values.Count(room => room.activeSelf);

        public Vector3 HeroPosition => Hero.transform.position;

        /// <summary>Set by the scene builder.</summary>
        public void Connect(GameObject shownHeroPrefab) => heroPrefab = shownHeroPrefab;

        public void Show(ZoneRoom room, RoomExitSide heroExitSide)
        {
            var isNew = !roomsById.TryGetValue(room.id, out shownRoom);
            if (isNew)
            {
                shownRoom = Instantiate(room.prefab, transform);
                roomsById.Add(room.id, shownRoom);
            }

            // Hiding a room also takes its walkable ground away.
            foreach (var other in roomsById.Values)
                other.SetActive(other == shownRoom);
            ShownRoomId = room.id;
            if (isNew)
                RefreshWalkableGround();
            ShownExitMark = shownRoom.GetComponentInChildren<WorldMapExitMark>();

            if (Hero == null)
                Hero = Instantiate(heroPrefab, transform).AddComponent<ZoneHeroView>();
            var arrival = shownRoom.GetComponentsInChildren<RoomMarker>().FirstOrDefault(
                marker => marker.markerType == RoomMarkerType.Exit && marker.exitSide == heroExitSide);
            Hero.Place(arrival != null ? arrival.transform.position : shownRoom.transform.position);
        }

        /// <summary>
        /// Works out where the hero can walk in the shown room, from its colliders. Call it again when the room changes.
        /// </summary>
        public void RefreshWalkableGround()
        {
            if (!shownRoom.TryGetComponent<NavMeshSurface>(out var surface))
            {
                surface = shownRoom.AddComponent<NavMeshSurface>();
                surface.collectObjects = CollectObjects.Children;
                surface.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
            }

            surface.BuildNavMesh();
        }
    }
}
