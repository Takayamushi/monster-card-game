using System.Linq;
using Game.WorldMap.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.WorldMap.Tests
{
    /// <summary>Walking on the committed world map.</summary>
    public class WorldMapTravelTests
    {
        private const float Step = 0.05f;

        private WorldMapDefinition worldMap;

        [SetUp]
        public void LoadTheWorldMap() => worldMap =
            AssetDatabase.LoadAssetAtPath<WorldMapDefinition>(WorldMapSceneBuilder.WorldMapAssetPath);

        [Test]
        public void HoldingTheDirectionOfEachArrowReachesItsNodeWithoutTurningRound()
        {
            foreach (var node in worldMap.nodes)
            {
                var exitCount = TravelAt(node.id, true).Exits().Count;
                Assert.That(exitCount, Is.GreaterThan(0), node.id);
                for (var index = 0; index < exitCount; index++)
                {
                    var travel = TravelAt(node.id, true);
                    var exit = travel.Exits()[index];
                    var destination = worldMap.FindNode(exit.DestinationNodeId);
                    var name = $"{node.id} to {destination.id}";

                    var travelled = 0f;
                    travel.Walk(exit.Direction, Step);
                    while (travel.NodeId == null && travelled < 30f)
                    {
                        travel.Walk(exit.Direction, Step);
                        travelled += Step;
                    }

                    Assert.That(travel.NodeId, Is.EqualTo(destination.id), name);
                }
            }
        }

        [Test]
        public void ReleasingStopsAndTheOppositeDirectionLeadsBack()
        {
            var travel = TravelAt("crossroads");
            var exit = ExitTo(travel, "old-forest");
            travel.Walk(exit.Direction, 0.5f);
            var stopped = travel.Position;

            travel.Walk(Vector2.zero, Step);
            Assert.That(travel.Position, Is.EqualTo(stopped));
            Assert.That(travel.NodeId, Is.Null);
            Assert.That(travel.Exits().Count, Is.EqualTo(2));

            travel.Walk(-exit.Direction, 1f);
            Assert.That(travel.NodeId, Is.EqualTo("crossroads"));
        }

        [Test]
        public void ChangingToTheOppositeDirectionWhileWalkingTurnsRound()
        {
            var travel = TravelAt("crossroads");
            var exit = ExitTo(travel, "old-road");
            travel.Walk(exit.Direction, 0.5f);

            travel.Walk(-exit.Direction, 1f);

            Assert.That(travel.NodeId, Is.EqualTo("crossroads"));
        }

        [Test]
        public void EveryNodeStopsTheHeroUntilTheDirectionIsReleased()
        {
            var travel = TravelAt("old-road");
            var direction = travel.Exits().Single().Direction;

            travel.Walk(direction, 100f);
            Assert.That(travel.NodeId, Is.EqualTo("crossroads"));
            travel.Walk(direction, 100f);
            Assert.That(travel.NodeId, Is.EqualTo("crossroads"));

            travel.Walk(Vector2.zero, Step);
            travel.Walk(ExitTo(travel, "standing-stones").Direction, 100f);
            Assert.That(travel.NodeId, Is.EqualTo("standing-stones"));
        }

        [Test]
        public void ADirectionFarFromEveryPathDoesNothing()
        {
            // Old Road's only path leaves to the right.
            var travel = TravelAt("old-road");

            travel.Walk(Vector2.left, 1f);

            Assert.That(travel.NodeId, Is.EqualTo("old-road"));
        }

        [Test]
        public void TheClosedGateBlocksItsPathAndTheOpenGateDoesNot()
        {
            var open = TravelAt("old-gate", true);
            var onwards = ExitTo(open, "roads-end").Direction;
            var closed = TravelAt("old-gate");

            Assert.That(closed.Exits().Select(exit => exit.DestinationNodeId), Is.EqualTo(new[] { "crossroads" }));
            Assert.That(closed.Walk(onwards, 100f), Is.True);
            Assert.That(closed.NodeId, Is.EqualTo("old-gate"));

            Assert.That(open.Walk(onwards, 100f), Is.False);
            Assert.That(open.NodeId, Is.EqualTo("roads-end"));
        }

        [Test]
        public void OnlyTheClosedGateHasSomethingToDo()
        {
            foreach (var node in worldMap.nodes)
            {
                var expected = node.nodeType == WorldMapNodeType.Gate ? node : null;
                Assert.That(TravelAt(node.id).ActionNode, Is.SameAs(expected), node.id);
                Assert.That(TravelAt(node.id, true).ActionNode, Is.Null, node.id);
            }
        }

        private WorldMapTravel TravelAt(string nodeId, bool isGateOpen = false) =>
            new WorldMapTravel(worldMap, nodeId) { IsGateOpen = isGateOpen };

        private static WorldMapExit ExitTo(WorldMapTravel travel, string nodeId) =>
            travel.Exits().Single(exit => exit.DestinationNodeId == nodeId);
    }
}
