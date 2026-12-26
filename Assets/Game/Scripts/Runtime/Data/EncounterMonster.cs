using System;
using UnityEngine;

namespace Game.Data
{
    /// <summary>A monster and where it starts.</summary>
    [Serializable]
    public class EncounterMonster
    {
        public MonsterCard monster;

        [Tooltip("Column and row, counted from 1. Row 1 is the player's side")]
        public Vector2Int square;
    }
}
