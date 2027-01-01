using System.Linq;
using Game.Zones.Editor;
using Game.Zones.View;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Zones.Tests
{
    /// <summary>The banners at the forest's ways to the world map, and where their name may go.</summary>
    public class WorldMapExitMarkTests
    {
        private static readonly Rect Area = Rect.MinMaxRect(100f, 0f, 1800f, 1000f);
        private static readonly Vector2 Size = new Vector2(200f, 48f);

        private ZoneDefinition zone;

        [SetUp]
        public void LoadTheZone() =>
            zone = AssetDatabase.LoadAssetAtPath<ZoneDefinition>(ForestZoneBuilder.ZoneAssetPath);

        [Test]
        public void OnlyTheRoomsWithAWayToTheWorldMapHaveABanner()
        {
            var marked = zone.rooms.Where(room => room.prefab.GetComponentInChildren<WorldMapExitMark>(true) != null)
                .Select(room => room.id);
            var leading = zone.connections.Where(connection => connection.LeadsToWorldMap)
                .Select(connection => connection.fromRoomId);

            Assert.That(marked, Is.EquivalentTo(leading));
        }

        [Test]
        public void OnlyThePoleOfABannerIsInTheWay()
        {
            var marks = zone.rooms.Select(room => room.prefab.GetComponentInChildren<WorldMapExitMark>(true))
                .Where(mark => mark != null).ToList();
            Assert.That(marks, Is.Not.Empty);
            foreach (var mark in marks)
                Assert.That(mark.GetComponentsInChildren<Collider>(true).Select(collider => collider.name),
                    Is.EqualTo(new[] { "Pole" }));
        }

        [TestCase(900f, 500f, 900f, 500f)]
        [TestCase(1900f, 500f, 1700f, 500f)]
        [TestCase(0f, 500f, 200f, 500f)]
        [TestCase(900f, 10f, 900f, 48f)]
        public void TheNameStaysInsideTheArea(float x, float y, float keptX, float keptY) =>
            Assert.That(ExitNameView.Keep(new Vector2(x, y), Size, Area), Is.EqualTo(new Vector2(keptX, keptY)));
    }
}
