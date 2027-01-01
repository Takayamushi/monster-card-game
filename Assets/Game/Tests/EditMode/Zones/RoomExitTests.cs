using System.Linq;
using Game.Zones.Editor;
using Game.Zones.View;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Zones.Tests
{
    /// <summary>Where the forest's exits lead, and when the hero counts as walking off one.</summary>
    public class RoomExitTests
    {
        private ZoneDefinition zone;

        [SetUp]
        public void LoadTheZone() =>
            zone = AssetDatabase.LoadAssetAtPath<ZoneDefinition>(ForestZoneBuilder.ZoneAssetPath);

        [Test]
        public void EachConnectionLeadsToTheOtherEndBothWays()
        {
            foreach (var connection in zone.connections.Where(connection => !connection.LeadsToWorldMap))
            {
                AssertLeads(connection.fromRoomId, connection.fromSide, connection.toRoomId, connection.toSide);
                AssertLeads(connection.toRoomId, connection.toSide, connection.fromRoomId, connection.fromSide);
            }
        }

        [Test]
        public void TheWaysToTheWorldMapHaveNoDestination()
        {
            foreach (var connection in zone.connections.Where(connection => connection.LeadsToWorldMap))
                Assert.That(zone.TryFindDestination(connection.fromRoomId, connection.fromSide, out _, out _),
                    Is.False, connection.fromRoomId);
        }

        [Test]
        public void ArrivingDoesNotLeadStraightBack()
        {
            foreach (var room in zone.rooms)
            foreach (var marker in room.prefab.GetComponentsInChildren<RoomMarker>(true)
                         .Where(marker => marker.markerType == RoomMarkerType.Exit))
            {
                var position = new Vector2(marker.transform.localPosition.x, marker.transform.localPosition.z);
                Assert.That(room.IsWalkingOff(marker.exitSide, position), Is.False, room.id);
            }
        }

        [TestCase(RoomExitSide.East, 19f, 0f, true)]
        [TestCase(RoomExitSide.West, -19f, 2f, true)]
        [TestCase(RoomExitSide.North, 0f, 13f, true)]
        [TestCase(RoomExitSide.South, -1f, -13f, true)]
        [TestCase(RoomExitSide.East, 16f, 0f, false)]
        [TestCase(RoomExitSide.East, 19f, 6f, false)]
        [TestCase(RoomExitSide.West, 19f, 0f, false)]
        public void OnlyTheEndOfAPathIsWalkingOff(RoomExitSide side, float x, float y, bool isWalkingOff)
        {
            var room = new ZoneRoom { size = new Vector2(40f, 28f) };
            Assert.That(room.IsWalkingOff(side, new Vector2(x, y)), Is.EqualTo(isWalkingOff));
        }

        private void AssertLeads(string roomId, RoomExitSide side, string toRoomId, RoomExitSide toSide)
        {
            Assert.That(zone.TryFindDestination(roomId, side, out var foundRoomId, out var foundSide), Is.True, roomId);
            Assert.That(foundRoomId, Is.EqualTo(toRoomId));
            Assert.That(foundSide, Is.EqualTo(toSide));
        }
    }
}
