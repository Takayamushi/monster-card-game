using System;

namespace Game.Zones
{
    /// <summary>Two exits that lead to each other, or an exit that leads to the world map.</summary>
    [Serializable]
    public class ZoneConnection
    {
        public string fromRoomId;
        public RoomExitSide fromSide;

        /// <summary>Empty for a way to the world map.</summary>
        public string toRoomId;

        /// <summary>Not used for a way to the world map.</summary>
        public RoomExitSide toSide;

        public bool LeadsToWorldMap => string.IsNullOrEmpty(toRoomId);
    }
}
