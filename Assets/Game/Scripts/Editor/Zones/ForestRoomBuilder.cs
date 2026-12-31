using System;
using System.Linq;
using Game.Zones.View;
using UnityEngine;

namespace Game.Zones.Editor
{
    /// <summary>
    /// The starting layout of each forest room, as in the approved pictures. A room is 40 m from west to east and 28 m
    /// from south to north. The tall trees are at the back and sides, so nothing hides the player.
    /// </summary>
    public class ForestRoomBuilder
    {
        public const int RoomCount = 9;

        private const float Width = 40f;
        private const float Depth = 28f;
        private const float PathWidth = 4.2f;
        private const float ExitDistanceX = 16f;
        private const float ExitDistanceZ = 10f;

        private static readonly Color32 Ground = new Color32(0x4D, 0x63, 0x58, 0xFF);
        private static readonly Color32 BarrowGround = new Color32(0x5D, 0x58, 0x70, 0xFF);
        private static readonly Color32 PathColor = new Color32(0xB9, 0xAE, 0x97, 0xFF);
        private static readonly Color32 Edge = new Color32(0x2A, 0x33, 0x36, 0xFF);
        private static readonly Color32 Tree = new Color32(0x4F, 0x74, 0x66, 0xFF);
        private static readonly Color32 BarrowTree = new Color32(0x6D, 0x68, 0x84, 0xFF);
        private static readonly Color32 Bush = new Color32(0x3F, 0x5B, 0x50, 0xFF);
        private static readonly Color32 BarrowBush = new Color32(0x57, 0x52, 0x6B, 0xFF);
        private static readonly Color32 Trunk = new Color32(0x3A, 0x2F, 0x33, 0xFF);
        private static readonly Color32 Rock = new Color32(0x8D, 0x89, 0x9C, 0xFF);
        private static readonly Color32 DarkRock = new Color32(0x6A, 0x66, 0x78, 0xFF);
        private static readonly Color32 Platform = new Color32(0x77, 0x73, 0x8A, 0xFF);
        private static readonly Color32 Water = new Color32(0x5F, 0x8F, 0xB8, 0xFF);
        private static readonly Color32 Wood = new Color32(0x9A, 0x6B, 0x42, 0xFF);
        private static readonly Color32 ChestLid = new Color32(0xA9, 0x71, 0x3F, 0xFF);
        private static readonly Color32 Amber = new Color32(0xE8, 0xB2, 0x5C, 0xFF);
        private static readonly Color32 AmberGlow = new Color32(0x9C, 0x62, 0x20, 0xFF);
        private static readonly Color32 Cream = new Color32(0xFD, 0xF4, 0xDC, 0xFF);
        private static readonly Color32 Bone = new Color32(0xD8, 0xD2, 0xC4, 0xFF);
        private static readonly Color32 LampCap = new Color32(0x3F, 0x33, 0x54, 0xFF);

        private readonly RoomShapes shapes;
        private Transform room;
        private System.Random random;

        public ForestRoomBuilder(RoomShapes shapes)
        {
            this.shapes = shapes;
        }

        public static string RoomId(int roomNumber) => roomNumber switch
        {
            1 => "forest-edge",
            2 => "stream-crossing",
            3 => "waystone-glade",
            4 => "owl-roost",
            5 => "sunken-path",
            6 => "the-den",
            7 => "pale-hollow",
            8 => "fog-barrow",
            9 => "rivals-barrow",
            _ => throw new ArgumentOutOfRangeException(nameof(roomNumber))
        };

        public static string RoomName(int roomNumber) => roomNumber switch
        {
            1 => "Forest Edge",
            2 => "Stream Crossing",
            3 => "Waystone Glade",
            4 => "Owl Roost",
            5 => "Sunken Path",
            6 => "The Den",
            7 => "Pale Hollow",
            8 => "Fog Barrow",
            9 => "Rival’s Barrow",
            _ => throw new ArgumentOutOfRangeException(nameof(roomNumber))
        };

        /// <summary>A new object holding the room. The same room comes out the same every time.</summary>
        public GameObject Build(int roomNumber)
        {
            var roomObject = new GameObject($"Room {roomNumber} {RoomName(roomNumber)}");
            room = roomObject.transform;
            random = new System.Random(roomNumber);
            switch (roomNumber)
            {
                case 1:
                    BuildForestEdge();
                    break;
                case 2:
                    BuildStreamCrossing();
                    break;
                case 3:
                    BuildWaystoneGlade();
                    break;
                case 4:
                    BuildOwlRoost();
                    break;
                case 5:
                    BuildSunkenPath();
                    break;
                case 6:
                    BuildTheDen();
                    break;
                case 7:
                    BuildPaleHollow();
                    break;
                case 8:
                    BuildFogBarrow();
                    break;
                case 9:
                    BuildRivalsBarrow();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(roomNumber));
            }

            return roomObject;
        }

        private void BuildForestEdge()
        {
            BuildSurroundings(false, new[] { RoomExitSide.West, RoomExitSide.East }, new Vector3(14f, 4f, 3f));
            shapes.Box(room, "Signpost", Wood, new Vector3(14f, 0f, 4.2f), new Vector3(0.3f, 2.4f, 0.3f));
            shapes.Box(room, "Sign", Wood, new Vector3(14f, 1.7f, 4.2f), new Vector3(2.4f, 0.9f, 0.25f));
            Mark(RoomMarkerType.Person, "traveller", new Vector3(8f, 0f, 4.5f));
            Mark(RoomMarkerType.Fight, "ENC-001", new Vector3(-6f, 0f, 0f));
        }

        /// <summary>The log bridge is finished, until the puzzle is built.</summary>
        private void BuildStreamCrossing()
        {
            BuildSurroundings(false, new[] { RoomExitSide.East, RoomExitSide.North },
                new Vector3(-20f, 4f, 3.5f), new Vector3(20f, 4.6f, 3.5f));
            var stream = new[]
            {
                new Vector2(-20f, 3f), new Vector2(-8f, 4f), new Vector2(4f, 3.6f), new Vector2(20f, 4.6f)
            };
            for (var index = 0; index + 1 < stream.Length; index++)
                Strip("Stream", Water, stream[index], stream[index + 1], 4.4f, 0.13f, 0.8f);
            foreach (var x in new[] { -1.65f, -0.55f, 0.55f, 1.65f })
                shapes.Log(room, Wood, new Vector3(x, 0.55f, 3.8f), 0.55f, 7.5f, 0f);
            shapes.Log(room, Wood, new Vector3(-9f, 0.65f, -4f), 0.65f, 7.5f, 52f);
            shapes.Log(room, Wood, new Vector3(-13f, 0.65f, -7f), 0.65f, 7.5f, 74f);
            Mark(RoomMarkerType.Puzzle, "A", new Vector3(-10f, 0f, -4f));
            Mark(RoomMarkerType.Fight, "ENC-002", new Vector3(8f, 0f, -3.4f));
        }

        /// <summary>The shortcut's gate stands open, until the puzzle task decides how it opens.</summary>
        private void BuildWaystoneGlade()
        {
            BuildSurroundings(false,
                new[] { RoomExitSide.North, RoomExitSide.South, RoomExitSide.East, RoomExitSide.West });
            shapes.Column(room, "Platform edge", Amber, Vector3.zero, 4.4f, 4.3f, 0.34f, 20);
            shapes.Column(room, "Platform", Platform, Vector3.zero, 3.8f, 3.8f, 0.42f, 20);
            shapes.Box(room, "Waystone", Rock, new Vector3(0f, 0.3f, 0f), new Vector3(1.6f, 5f, 1.1f), -11f);
            shapes.GlowingBox(room, "Waystone mark", Amber, AmberGlow, new Vector3(-0.12f, 2.6f, -0.62f),
                new Vector3(0.7f, 0.9f, 0.12f));
            shapes.AddLight(room, new Vector3(0f, 4f, -3f), 20f, 12f);
            BuildOpenGate(new Vector3(0f, 0f, 12f));
            Mark(RoomMarkerType.Checkpoint, "waystone", new Vector3(0f, 0f, -5.5f));
            Mark(RoomMarkerType.Person, "hermit", new Vector3(7.5f, 0f, -4.5f));
        }

        private void BuildOwlRoost()
        {
            BuildSurroundings(false, new[] { RoomExitSide.West }, new Vector3(13f, 0f, 4f));
            Strip("Path", PathColor, Vector2.zero, new Vector2(12f, 0f), PathWidth, 0.06f, PathWidth * 0.6f);
            BuildChest(new Vector3(13f, 0f, 0f));
            Mark(RoomMarkerType.Fight, "ENC-003", new Vector3(-2f, 0f, 0f));
            Mark(RoomMarkerType.Chest, "owl-roost-chest", new Vector3(13f, 0f, 0f));
        }

        /// <summary>The stepping stones are above the water, until the puzzle is built.</summary>
        private void BuildSunkenPath()
        {
            BuildSurroundings(false, new[] { RoomExitSide.East, RoomExitSide.North },
                new Vector3(-14f, 4f, 3f), new Vector3(14f, 4f, 3f));
            var pond = shapes.Column(room, "Pond", Water, new Vector3(-1f, 0.01f, 5f), 9f, 9f, 0.12f, 28);
            pond.transform.localScale = new Vector3(27f, 0.12f, 9f);
            foreach (var stone in new[] { new Vector2(0f, 2f), new Vector2(0.6f, 4.6f), new Vector2(-0.4f, 7.4f) })
                shapes.Box(room, "Stepping stone", Rock, new Vector3(stone.x, 0f, stone.y), new Vector3(3f, 0.5f, 1.9f));
            foreach (var x in new[] { -14.5f, 13f })
            {
                shapes.Box(room, "Sluice", Wood, new Vector3(x, 0f, 4.2f), new Vector3(3f, 2.6f, 0.5f));
                shapes.Column(room, "Sluice axle", Trunk, new Vector3(x, 2.4f, 4.2f), 0.15f, 0.15f, 1.6f, 8);
                shapes.Box(room, "Sluice handle", Amber, new Vector3(x, 3.8f, 4.2f), new Vector3(1.6f, 0.3f, 0.3f));
            }

            Mark(RoomMarkerType.Puzzle, "B", new Vector3(-6f, 0f, -1.5f));
            Mark(RoomMarkerType.Fight, "ENC-004", new Vector3(6f, 0f, -4.6f));
        }

        private void BuildTheDen()
        {
            BuildSurroundings(true, new[] { RoomExitSide.South, RoomExitSide.West, RoomExitSide.East });
            foreach (var den in new[] { new Vector2(-9f, 6f), new Vector2(9f, 6f), new Vector2(-10f, -6f) })
            {
                shapes.Box(room, "Den rock", Rock, new Vector3(den.x, 0f, den.y), new Vector3(2.2f, 1.6f, 2f));
                shapes.Box(room, "Bone", Bone, new Vector3(den.x + 2f, 0f, den.y - 0.6f),
                    new Vector3(1.6f, 0.4f, 0.4f));
            }

            Mark(RoomMarkerType.Fight, "ENC-005", Vector3.zero);
        }

        private void BuildPaleHollow()
        {
            BuildSurroundings(true, new[] { RoomExitSide.East }, new Vector3(-13f, 0f, 4f));
            Strip("Path", PathColor, Vector2.zero, new Vector2(-12f, 0f), PathWidth, 0.06f, PathWidth * 0.6f);
            BuildChest(new Vector3(-13f, 0f, 0f));
            Mark(RoomMarkerType.Fight, "ENC-006", new Vector3(2f, 0f, 0f));
            Mark(RoomMarkerType.Chest, "pale-hollow-chest", new Vector3(-13f, 0f, 0f));
        }

        /// <summary>The lamps are lit and there is no fog, until the puzzle is built.</summary>
        private void BuildFogBarrow()
        {
            BuildSurroundings(true, new[] { RoomExitSide.West, RoomExitSide.East, RoomExitSide.South });
            foreach (var lamp in new[]
                     {
                         new Vector2(-12f, 4.2f), new Vector2(-5f, -5.2f), new Vector2(4f, 5.2f),
                         new Vector2(12f, -4.6f)
                     })
                BuildLamp(new Vector3(lamp.x, 0f, lamp.y));
            Mark(RoomMarkerType.Puzzle, "C", new Vector3(-6f, 0f, 3f));
            Mark(RoomMarkerType.Fight, "ENC-007", new Vector3(8f, 0f, 0f));
        }

        private void BuildRivalsBarrow()
        {
            BuildSurroundings(true, new[] { RoomExitSide.West, RoomExitSide.East });
            shapes.Column(room, "Lower platform", Platform, new Vector3(0f, 0f, 1f), 9.6f, 9f, 0.6f, 28);
            shapes.Column(room, "Upper platform", Rock, new Vector3(0f, 0.6f, 1f), 6.4f, 6f, 0.5f, 28);
            for (var index = 0; index < 7; index++)
            {
                var angle = Mathf.PI * (1f + index / 6f);
                var position = new Vector3(Mathf.Cos(angle) * 11f, 0f, 1f - Mathf.Sin(angle) * 7.6f);
                shapes.Box(room, "Standing stone", Rock, position,
                    new Vector3(1.8f, Range(4f, 6.5f), 1.3f), angle * Mathf.Rad2Deg);
            }

            BuildLamp(new Vector3(-9.6f, 0f, -4.8f));
            BuildLamp(new Vector3(9.6f, 0f, -4.8f));
            Mark(RoomMarkerType.Fight, "ENC-008", new Vector3(0f, 1.1f, 2f));
        }

        /// <summary>
        /// The ground, the paths from the exits to the middle with their markers, the trees and the bushes. Each
        /// clearing is a circle without trees or bushes: x, z and its radius.
        /// </summary>
        private void BuildSurroundings(bool isBarrow, RoomExitSide[] exitSides, params Vector3[] clearings)
        {
            shapes.Box(room, "Edge", Edge, new Vector3(0f, -3.4f, 0f), new Vector3(Width + 0.8f, 2.6f, Depth + 0.8f));
            shapes.Box(room, "Ground", isBarrow ? BarrowGround : Ground, new Vector3(0f, -0.8f, 0f),
                new Vector3(Width, 0.8f, Depth));

            foreach (var side in exitSides)
            {
                var direction = Direction(side);
                var halfSize = new Vector2(direction.x * Width, direction.y * Depth) * 0.5f;
                Strip("Path", PathColor, halfSize * 1.02f, Vector2.zero, PathWidth, 0.06f, PathWidth * 0.6f);
                var position = new Vector3(direction.x * ExitDistanceX, 0f, direction.y * ExitDistanceZ);
                Mark(RoomMarkerType.Exit, side.ToString().ToLowerInvariant(), position).exitSide = side;
            }

            bool IsFree(float x, float z, float margin) =>
                !exitSides.Any(side =>
                {
                    var direction = Direction(side);
                    return direction.x != 0f
                        ? Mathf.Abs(z) < margin && x * direction.x > 0f
                        : Mathf.Abs(x) < margin && z * direction.y > 0f;
                })
                && !clearings.Any(clearing => new Vector2(x - clearing.x, z - clearing.y).magnitude < clearing.z);

            void AddTree(float x, float z, float size)
            {
                if (!IsFree(x, z, 4.6f))
                    return;
                var color = isBarrow ? BarrowTree : Tree;
                shapes.Column(room, "Trunk", Trunk, new Vector3(x, 0f, z), 0.45f * size, 0.35f * size,
                    1.4f * size, 6);
                shapes.Column(room, "Tree", color, new Vector3(x, 1.2f * size, z), 2.1f * size, 0f, 4.2f * size, 7);
                shapes.Column(room, "Tree top", color, new Vector3(x, 3.4f * size, z), 1.5f * size, 0f,
                    3.4f * size, 7);
            }

            for (var x = -Width / 2f + 1.5f; x < Width / 2f; x += 2.9f)
            {
                AddTree(x + Range(-0.5f, 0.5f), Depth / 2f - 1.4f + Range(-0.3f, 0.3f), Range(0.9f, 1.35f));
                AddTree(x + Range(-0.8f, 0.8f) + 1.4f, Depth / 2f - 3.8f + Range(-0.4f, 0.4f), Range(0.7f, 1f));
            }

            for (var z = -Depth / 2f + 5f; z < Depth / 2f - 4f; z += 3f)
            {
                AddTree(-Width / 2f + 1.4f, -z, Range(0.8f, 1.15f));
                AddTree(Width / 2f - 1.4f, -z, Range(0.8f, 1.15f));
            }

            for (var x = -Width / 2f + 1f; x < Width / 2f; x += 2.1f)
            {
                if (IsFree(x, -Depth / 2f + 1f, 4.2f))
                    shapes.Ball(room, "Bush", isBarrow ? BarrowBush : Bush,
                        new Vector3(x, 0.35f, -Depth / 2f + 1f + Range(-0.3f, 0.3f)), Range(0.6f, 1f));
            }
        }

        private void Strip(string name, Color32 color, Vector2 from, Vector2 to, float width, float height,
            float overlap)
        {
            var line = to - from;
            var middle = (from + to) * 0.5f;
            shapes.Box(room, name, color, new Vector3(middle.x, 0f, middle.y),
                new Vector3(line.magnitude + overlap, height, width), -Mathf.Atan2(line.y, line.x) * Mathf.Rad2Deg);
        }

        private void BuildChest(Vector3 position)
        {
            shapes.Box(room, "Chest", Wood, position, new Vector3(2.2f, 1.1f, 1.4f));
            shapes.Box(room, "Chest lid", ChestLid, position + new Vector3(0f, 1.1f, 0f),
                new Vector3(2.3f, 0.6f, 1.5f));
            shapes.Box(room, "Chest lock", Cream, position + new Vector3(0f, 0.8f, -0.75f),
                new Vector3(0.5f, 0.6f, 0.15f));
        }

        /// <summary>Its bars are pulled up.</summary>
        private void BuildOpenGate(Vector3 position)
        {
            foreach (var side in new[] { -3.2f, 3.2f })
                shapes.Box(room, "Gate post", Rock, position + new Vector3(side, 0f, 0f), new Vector3(1.4f, 5f, 1.6f));
            shapes.Box(room, "Gate lintel", DarkRock, position + new Vector3(0f, 4.4f, 0f),
                new Vector3(8.4f, 1f, 1.9f));
            for (var bar = -2; bar <= 2; bar++)
                shapes.Box(room, "Gate bar", Trunk, position + new Vector3(bar, 3.6f, 0f),
                    new Vector3(0.35f, 0.8f, 0.35f));
            shapes.Box(room, "Gate rail", Trunk, position + new Vector3(0f, 3.6f, 0f),
                new Vector3(5.2f, 0.4f, 0.4f));
        }

        private void BuildLamp(Vector3 position)
        {
            shapes.Column(room, "Lamp post", Trunk, position, 0.28f, 0.2f, 2.8f, 8);
            shapes.GlowingBox(room, "Lamp", Amber, AmberGlow, position + new Vector3(0f, 2.8f, 0f),
                new Vector3(0.9f, 1.1f, 0.9f));
            shapes.Column(room, "Lamp cap", LampCap, position + new Vector3(0f, 3.9f, 0f), 0.85f, 0f, 0.7f, 4);
            shapes.AddLight(room, position + new Vector3(0f, 4f, 0f), 16f, 8f);
        }

        private RoomMarker Mark(RoomMarkerType markerType, string id, Vector3 position)
        {
            var marker = new GameObject($"{markerType} {id}").AddComponent<RoomMarker>();
            marker.transform.SetParent(room, false);
            marker.transform.localPosition = position;
            marker.markerType = markerType;
            marker.id = id;
            return marker;
        }

        private float Range(float lowest, float highest) =>
            lowest + (highest - lowest) * (float)random.NextDouble();

        /// <summary>Towards that side of the room, with x east and y north.</summary>
        private static Vector2 Direction(RoomExitSide side) => side switch
        {
            RoomExitSide.North => Vector2.up,
            RoomExitSide.East => Vector2.right,
            RoomExitSide.South => Vector2.down,
            _ => Vector2.left
        };
    }
}
