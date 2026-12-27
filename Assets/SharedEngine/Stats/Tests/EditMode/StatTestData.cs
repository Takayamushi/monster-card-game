using UnityEngine;

namespace SharedEngine.Stats.Tests
{
    /// <summary>Made-up stats for the tests.</summary>
    internal static class StatTestData
    {
        public static StatDefinition Stat(string statName, StatRounding rounding = StatRounding.KeepDecimals)
        {
            var statDefinition = ScriptableObject.CreateInstance<StatDefinition>();
            statDefinition.name = statName;
            statDefinition.rounding = rounding;
            return statDefinition;
        }

        public static StatSet Set(params StatSetEntry[] statSetEntries)
        {
            var statSet = ScriptableObject.CreateInstance<StatSet>();
            statSet.statSetEntries = statSetEntries;
            return statSet;
        }

        public static StatCollection Collection(StatDefinition statDefinition, float startingValue) =>
            new StatCollection(Set(new StatSetEntry(statDefinition, startingValue)));
    }
}
