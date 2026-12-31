using System;
using UnityEngine;

namespace Game.Zones
{
    /// <summary>One room of a zone.</summary>
    [Serializable]
    public class ZoneRoom
    {
        public string id;
        public string displayName;
        public GameObject prefab;
    }
}
