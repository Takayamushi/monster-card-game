using System.Linq;
using Game.WorldMap.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.WorldMap.Tests
{
    /// <summary>The committed world map holds together.</summary>
    public class WorldMapDefinitionTests
    {
        private WorldMapDefinition worldMap;

        [SetUp]
        public void LoadTheWorldMap() => worldMap =
            AssetDatabase.LoadAssetAtPath<WorldMapDefinition>(WorldMapSceneBuilder.WorldMapAssetPath);

        [Test]
        public void NodeIdsAreUnique() =>
            Assert.That(worldMap.nodes.Select(node => node.id), Is.Unique);

        [Test]
        public void EveryPathJoinsTwoDifferentNodesThatExist()
        {
            foreach (var path in worldMap.paths)
            {
                var name = $"{path.fromNodeId} to {path.toNodeId}";
                Assert.That(worldMap.FindNode(path.fromNodeId), Is.Not.Null, name);
                Assert.That(worldMap.FindNode(path.toNodeId), Is.Not.Null, name);
                Assert.That(path.toNodeId, Is.Not.EqualTo(path.fromNodeId), name);
            }
        }

        [Test]
        public void EveryNodeCanBeReachedWithTheGateOpen() => Assert.That(worldMap.ReachableNodeIds(true),
            Is.EquivalentTo(worldMap.nodes.Select(node => node.id)));

        [Test]
        public void OnlyRoadsEndCannotBeReachedWithTheGateClosed() => Assert.That(worldMap.ReachableNodeIds(false),
            Is.EquivalentTo(worldMap.nodes.Where(node => node.nodeType != WorldMapNodeType.End)
                .Select(node => node.id)));

        [Test]
        public void EveryNodeIsInsideTheAreaA4By3ScreenShows()
        {
            var halfArea = new Vector2(14.4f, 10.8f) * 0.5f;
            foreach (var node in worldMap.nodes)
            {
                Assert.That(Mathf.Abs(node.position.x), Is.LessThan(halfArea.x), node.id);
                Assert.That(Mathf.Abs(node.position.y), Is.LessThan(halfArea.y), node.id);
            }
        }
    }
}
