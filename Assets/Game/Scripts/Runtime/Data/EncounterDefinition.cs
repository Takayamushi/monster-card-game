using System;
using UnityEngine;

namespace Game.Data
{
    public enum EncounterType
    {
        Wild,
        Leader
    }

    [Serializable]
    public class EncounterMonster
    {
        public MonsterCard monster;

        [UnityEngine.Tooltip("Column and row, counted from 1. Row 1 is the player's side")]
        public Vector2Int square;
    }

    public class EncounterDefinition : DataDefinition
    {
        public EncounterType type;
        public int playerMonsterLimit;
        public EncounterMonster[] monsters;
        public int enemyHeroHealth;
        public Vector2Int enemyHeroSquare;
    }
}
