using System.Collections.Generic;
using SharedEngine.Stats;
using UnityEngine;

namespace Game.Data
{
    /// <summary>A fight.</summary>
    public class EncounterDefinition : DataDefinition, IStatSetOwner
    {
        public EncounterType encounterType;
        public int playerMonsterLimit;
        public EncounterMonster[] monsters;
        /// <summary>Only for a Leader.</summary>
        public StatSet enemyHeroStatSet;

        public Vector2Int enemyHeroSquare;

        /// <summary>Only for a Leader. A Wild Encounter has no enemy hero, so no deck and no AI.</summary>
        public EnemyDeck enemyDeck;

        /// <summary>How the enemy hero of a Leader decides.</summary>
        public EnemyAiTemplate enemyAiTemplate;

        public IEnumerable<StatSet> StatSets => new[] { enemyHeroStatSet };
    }
}
