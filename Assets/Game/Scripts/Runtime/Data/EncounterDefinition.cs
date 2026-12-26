using UnityEngine;

namespace Game.Data
{
    /// <summary>A fight.</summary>
    public class EncounterDefinition : DataDefinition
    {
        public EncounterType encounterType;
        public int playerMonsterLimit;
        public EncounterMonster[] monsters;
        public int enemyHeroHealth;
        public Vector2Int enemyHeroSquare;
    }
}
