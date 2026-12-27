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
        public int enemyHeroAttackDamage;
        public int enemyHeroMoveDistance;
        public int enemyHeroAttackRange;
        public int enemyHeroStartingMana;
        public int enemyHeroManaPerTurn;
        public int enemyHeroMaximumMana;
        public Vector2Int enemyHeroSquare;

        /// <summary>Only for a Leader. A Wild Encounter has no enemy hero, so no deck and no AI.</summary>
        public EnemyDeck enemyDeck;

        /// <summary>How the enemy hero of a Leader decides.</summary>
        public EnemyAiTemplate enemyAiTemplate;
    }
}
