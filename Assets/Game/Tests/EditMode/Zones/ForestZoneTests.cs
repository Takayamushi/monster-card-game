using System.Collections.Generic;
using System.Linq;
using Game.Zones.Editor;
using Game.Zones.View;
using NUnit.Framework;
using UnityEditor;

namespace Game.Zones.Tests
{
    /// <summary>The committed forest zone and its room prefabs hold together.</summary>
    public class ForestZoneTests
    {
        private ZoneDefinition zone;

        [SetUp]
        public void LoadTheZone() =>
            zone = AssetDatabase.LoadAssetAtPath<ZoneDefinition>(ForestZoneBuilder.ZoneAssetPath);

        [Test]
        public void RoomIdsAreUniqueAndEveryRoomHasAPrefab()
        {
            Assert.That(zone.rooms.Select(room => room.id), Is.Unique);
            foreach (var room in zone.rooms)
                Assert.That(room.prefab != null, Is.True, room.id);
        }

        [Test]
        public void EveryConnectionJoinsDifferentPlacesThatHaveAnExitMarker()
        {
            foreach (var connection in zone.connections)
            {
                Assert.That(ExitSides(connection.fromRoomId), Has.Member(connection.fromSide), connection.fromRoomId);
                if (connection.LeadsToWorldMap)
                    continue;
                Assert.That(connection.toRoomId, Is.Not.EqualTo(connection.fromRoomId));
                Assert.That(ExitSides(connection.toRoomId), Has.Member(connection.toSide), connection.toRoomId);
            }
        }

        [Test]
        public void EveryExitMarkerHasExactlyOneConnection()
        {
            var connected = new List<(string, RoomExitSide)>();
            foreach (var connection in zone.connections)
            {
                connected.Add((connection.fromRoomId, connection.fromSide));
                if (!connection.LeadsToWorldMap)
                    connected.Add((connection.toRoomId, connection.toSide));
            }

            var marked = zone.rooms.SelectMany(room => ExitSides(room.id).Select(side => (room.id, side)));
            Assert.That(connected, Is.EquivalentTo(marked));
        }

        [Test]
        public void EveryRoomCanBeReachedFromTheEntrance() =>
            Assert.That(zone.ReachableRoomIds(), Is.EquivalentTo(zone.rooms.Select(room => room.id)));

        [Test]
        public void TheRoomsHoldTheApprovedPlaces()
        {
            Assert.That(Ids(RoomMarkerType.Fight),
                Is.EqualTo(Enumerable.Range(1, 8).Select(number => $"ENC-00{number}")));
            Assert.That(Ids(RoomMarkerType.Puzzle), Is.EqualTo(new[] { "A", "B", "C" }));
            Assert.That(Ids(RoomMarkerType.Person).Count, Is.EqualTo(2));
            Assert.That(Ids(RoomMarkerType.Chest).Count, Is.EqualTo(2));
            Assert.That(Ids(RoomMarkerType.Checkpoint).Count, Is.EqualTo(1));
        }

        private IEnumerable<RoomMarker> Markers(string roomId) =>
            zone.FindRoom(roomId).prefab.GetComponentsInChildren<RoomMarker>(true);

        private List<RoomExitSide> ExitSides(string roomId) => Markers(roomId)
            .Where(marker => marker.markerType == RoomMarkerType.Exit).Select(marker => marker.exitSide).ToList();

        private List<string> Ids(RoomMarkerType markerType) => zone.rooms.SelectMany(room => Markers(room.id))
            .Where(marker => marker.markerType == markerType).Select(marker => marker.id).ToList();
    }
}
