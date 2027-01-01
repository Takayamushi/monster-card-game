using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Zones
{
    /// <summary>A zone: its rooms, how their exits connect and where the player enters. Edited in Unity.</summary>
    public class ZoneDefinition : ScriptableObject
    {
        public string entranceRoomId;
        public ZoneRoom[] rooms;
        public ZoneConnection[] connections;

        public ZoneRoom FindRoom(string roomId) => rooms.FirstOrDefault(room => room.id == roomId);

        /// <summary>
        /// Where an exit leads: the other room and the side the player arrives on. False for the way to the world map
        /// and for a side without an exit.
        /// </summary>
        public bool TryFindDestination(string roomId, RoomExitSide exitSide, out string toRoomId,
            out RoomExitSide toSide)
        {
            foreach (var connection in connections.Where(connection => !connection.LeadsToWorldMap))
            {
                if (connection.fromRoomId == roomId && connection.fromSide == exitSide)
                {
                    toRoomId = connection.toRoomId;
                    toSide = connection.toSide;
                    return true;
                }

                if (connection.toRoomId == roomId && connection.toSide == exitSide)
                {
                    toRoomId = connection.fromRoomId;
                    toSide = connection.fromSide;
                    return true;
                }
            }

            toRoomId = null;
            toSide = exitSide;
            return false;
        }

        /// <summary>The rooms that can be walked to from the entrance.</summary>
        public HashSet<string> ReachableRoomIds()
        {
            var reachable = new HashSet<string>();
            var waiting = new Stack<string>();
            waiting.Push(entranceRoomId);
            while (waiting.Count > 0)
            {
                var roomId = waiting.Pop();
                if (!reachable.Add(roomId))
                    continue;
                foreach (var connection in connections.Where(connection => !connection.LeadsToWorldMap))
                {
                    if (connection.fromRoomId == roomId)
                        waiting.Push(connection.toRoomId);
                    else if (connection.toRoomId == roomId)
                        waiting.Push(connection.fromRoomId);
                }
            }

            return reachable;
        }

        /// <summary>
        /// The exit a player most likely arrives by: the way from the world map in the entrance room, and elsewhere the
        /// way to the neighbour listed first.
        /// </summary>
        public RoomExitSide ArrivalSide(string roomId)
        {
            var arrivalSide = RoomExitSide.South;
            var earliestNeighbour = int.MaxValue;
            foreach (var connection in connections)
            {
                var isFrom = connection.fromRoomId == roomId;
                if (!isFrom && connection.toRoomId != roomId)
                    continue;

                var side = isFrom ? connection.fromSide : connection.toSide;
                if (connection.LeadsToWorldMap)
                {
                    if (roomId == entranceRoomId)
                        return side;
                    continue;
                }

                var neighbourId = isFrom ? connection.toRoomId : connection.fromRoomId;
                var neighbour = Array.FindIndex(rooms, room => room.id == neighbourId);
                if (neighbour < earliestNeighbour)
                {
                    earliestNeighbour = neighbour;
                    arrivalSide = side;
                }
            }

            return arrivalSide;
        }
    }
}
