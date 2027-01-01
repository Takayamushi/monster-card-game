using Game.Zones.View;
using NUnit.Framework;
using UnityEngine;

namespace Game.Zones.Tests
{
    /// <summary>
    /// How far the camera moves with the hero. The limit is in metres of the room, so it is the same on every screen
    /// shape.
    /// </summary>
    public class ZoneCameraPanTests
    {
        private static readonly Vector2 Framed = new Vector2(40f, 28f);
        private static readonly Vector2 Larger = new Vector2(72f, 46f);

        [TestCase(19f, 13f)]
        [TestCase(-19f, -13f)]
        public void ItStandsStillInARoomThatFits(float x, float y) =>
            Assert.That(ZoneCamera.PanFor(new Vector2(x, y), Framed, Framed), Is.EqualTo(Vector2.zero));

        [TestCase(5f, -4f, 5f, -4f)]
        [TestCase(35f, 0f, 16f, 0f)]
        [TestCase(-35f, 0f, -16f, 0f)]
        [TestCase(0f, 22f, 0f, 9f)]
        [TestCase(0f, -22f, 0f, -9f)]
        public void InALargerRoomItFollowsAndStopsAtEachEdge(float x, float y, float panX, float panY) =>
            Assert.That(ZoneCamera.PanFor(new Vector2(x, y), Larger, Framed), Is.EqualTo(new Vector2(panX, panY)));
    }
}
