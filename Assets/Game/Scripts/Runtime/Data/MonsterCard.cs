using System.Collections.Generic;
using System.Linq;
using SharedEngine.Stats;

namespace Game.Data
{
    /// <summary>A monster card.</summary>
    public class MonsterCard : CardDefinition
    {
        public BehaviourDefinition behaviour;
        public KeywordDefinition keyword;

        /// <summary>The stats of the creature it summons.</summary>
        public StatSet creatureStatSet;

        public int defeatsToEarnCard;
        public float balancePoints;

        public int Health => CreatureValue(CombatStatDefinitions.Load().maximumHealth);
        public int AttackDamage => CreatureValue(CombatStatDefinitions.Load().attackDamage);
        public int MoveDistance => CreatureValue(CombatStatDefinitions.Load().moveDistance);
        public int AttackRange => CreatureValue(CombatStatDefinitions.Load().attackRange);
        public int Speed => CreatureValue(CombatStatDefinitions.Load().speed);

        public override IEnumerable<StatSet> StatSets => base.StatSets.Append(creatureStatSet);

        private int CreatureValue(StatDefinition statDefinition) =>
            creatureStatSet.StartingValueOf(statDefinition);
    }
}
