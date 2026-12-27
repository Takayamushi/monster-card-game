using System;
using SharedEngine.Stats;
using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// Says which stats a hero, a creature and a card have, and fills their stat sets. Each method fills the given set,
    /// or a new one when there is none.
    /// </summary>
    public static class CombatStatSets
    {
        public static StatSet Hero(StatSet statSet, int maximumHealth, int attackDamage, int moveDistance,
            int attackRange, int startingMana, int manaPerTurn, int maximumMana)
        {
            var definitions = CombatStatDefinitions.Load();
            return Filled(statSet, "Hero stats",
                new StatSetEntry(definitions.maximumHealth, maximumHealth),
                new StatSetEntry(definitions.health, maximumHealth),
                new StatSetEntry(definitions.attackDamage, attackDamage),
                new StatSetEntry(definitions.moveDistance, moveDistance),
                new StatSetEntry(definitions.attackRange, attackRange),
                new StatSetEntry(definitions.blockedDamage, 0),
                new StatSetEntry(definitions.mana, 0),
                new StatSetEntry(definitions.startingMana, startingMana),
                new StatSetEntry(definitions.manaPerTurn, manaPerTurn),
                new StatSetEntry(definitions.maximumMana, maximumMana));
        }

        public static StatSet Creature(StatSet statSet, int maximumHealth, int attackDamage, int moveDistance,
            int attackRange, int speed)
        {
            var definitions = CombatStatDefinitions.Load();
            return Filled(statSet, "Creature stats",
                new StatSetEntry(definitions.maximumHealth, maximumHealth),
                new StatSetEntry(definitions.health, maximumHealth),
                new StatSetEntry(definitions.attackDamage, attackDamage),
                new StatSetEntry(definitions.moveDistance, moveDistance),
                new StatSetEntry(definitions.attackRange, attackRange),
                new StatSetEntry(definitions.blockedDamage, 0),
                new StatSetEntry(definitions.speed, speed));
        }

        public static StatSet Card(StatSet statSet, int manaCost, int rangeFromHero)
        {
            var definitions = CombatStatDefinitions.Load();
            return Filled(statSet, "Card stats",
                new StatSetEntry(definitions.manaCost, manaCost),
                new StatSetEntry(definitions.rangeFromHero, rangeFromHero));
        }

        /// <summary>The starting value of a stat in a set, as a whole number.</summary>
        public static int StartingValueOf(this StatSet statSet, StatDefinition statDefinition) =>
            (int)statSet.statSetEntries[IndexOf(statSet, statDefinition)].startingValue;

        public static void SetStartingValue(this StatSet statSet, StatDefinition statDefinition, int startingValue) =>
            statSet.statSetEntries[IndexOf(statSet, statDefinition)].startingValue = startingValue;

        private static int IndexOf(StatSet statSet, StatDefinition statDefinition)
        {
            var index = Array.FindIndex(statSet.statSetEntries, entry => entry.statDefinition == statDefinition);
            if (index < 0)
                throw new ArgumentException($"The stat set '{statSet.name}' has no stat '{statDefinition.name}'.");
            return index;
        }

        private static StatSet Filled(StatSet statSet, string statSetName, params StatSetEntry[] statSetEntries)
        {
            if (statSet == null)
                statSet = ScriptableObject.CreateInstance<StatSet>();
            statSet.name = statSetName;
            statSet.statSetEntries = statSetEntries;
            return statSet;
        }
    }
}
