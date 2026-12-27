using System;
using UnityEngine;

namespace SharedEngine.Stats
{
    /// <summary>The stats an owner has. A game can derive from it to name each stat for code.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Stats/Stat set")]
    public class StatSet : ScriptableObject
    {
        public StatSetEntry[] statSetEntries = Array.Empty<StatSetEntry>();
    }
}
