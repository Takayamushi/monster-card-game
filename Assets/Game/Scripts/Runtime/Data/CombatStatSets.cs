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
            var statReferences = StatReferences.Load();
            return Filled(statSet, "Hero stats",
                new StatSetEntry(statReferences.maximumHealth, maximumHealth),
                new StatSetEntry(statReferences.health, maximumHealth),
                new StatSetEntry(statReferences.attackDamage, attackDamage),
                new StatSetEntry(statReferences.moveDistance, moveDistance),
                new StatSetEntry(statReferences.attackRange, attackRange),
                new StatSetEntry(statReferences.blockedDamage, 0),
                new StatSetEntry(statReferences.mana, 0),
                new StatSetEntry(statReferences.startingMana, startingMana),
                new StatSetEntry(statReferences.manaPerTurn, manaPerTurn),
                new StatSetEntry(statReferences.maximumMana, maximumMana));
        }

        public static StatSet Creature(StatSet statSet, int maximumHealth, int attackDamage, int moveDistance,
            int attackRange, int speed)
        {
            var statReferences = StatReferences.Load();
            return Filled(statSet, "Creature stats",
                new StatSetEntry(statReferences.maximumHealth, maximumHealth),
                new StatSetEntry(statReferences.health, maximumHealth),
                new StatSetEntry(statReferences.attackDamage, attackDamage),
                new StatSetEntry(statReferences.moveDistance, moveDistance),
                new StatSetEntry(statReferences.attackRange, attackRange),
                new StatSetEntry(statReferences.blockedDamage, 0),
                new StatSetEntry(statReferences.speed, speed));
        }

        public static StatSet Card(StatSet statSet, int manaCost, int rangeFromHero)
        {
            var statReferences = StatReferences.Load();
            return Filled(statSet, "Card stats",
                new StatSetEntry(statReferences.manaCost, manaCost),
                new StatSetEntry(statReferences.rangeFromHero, rangeFromHero));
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
