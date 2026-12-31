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
