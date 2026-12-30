using System;
using System.Collections.Generic;
using System.Linq;
using SharedEngine.Items;
using SharedEngine.Stats;

namespace Game.Data
{
    /// <summary>A monster card.</summary>
    public class MonsterCard : CardDefinition
    {
        public BehaviourDefinition behaviour;
        public KeywordDefinition[] keywords = Array.Empty<KeywordDefinition>();

        /// <summary>What the creature can do on its own turns, such as healing an ally.</summary>
        public CardAbilityDefinition[] creatureAbilities = Array.Empty<CardAbilityDefinition>();

        /// <summary>The stats of the creature it summons.</summary>
        public StatSet creatureStatSet;

        /// <summary>The items it drops when a Wild Encounter with it is won.</summary>
        public ItemCount[] drops = Array.Empty<ItemCount>();

        public float balancePoints;

        public override CardType CardType => CardType.Monster;

        public int Health => CreatureValue(StatReferences.Load().maximumHealth);
        public int AttackDamage => CreatureValue(StatReferences.Load().attackDamage);
        public int MoveDistance => CreatureValue(StatReferences.Load().moveDistance);
        public int AttackRange => CreatureValue(StatReferences.Load().attackRange);
        public int Speed => CreatureValue(StatReferences.Load().speed);

        public override IEnumerable<StatSet> StatSets => base.StatSets.Append(creatureStatSet);

        public override IEnumerable<CardAbilityDefinition> AllAbilities => cardAbilities.Concat(creatureAbilities);

        private int CreatureValue(StatDefinition statDefinition) =>
            creatureStatSet.StartingValueOf(statDefinition);
    }
}
