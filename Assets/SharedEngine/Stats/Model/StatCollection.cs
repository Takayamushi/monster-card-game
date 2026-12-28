using System;
using System.Collections.Generic;

namespace SharedEngine.Stats
{
    /// <summary>The stats of one owner. Current values are kept and only worked out again after a change.</summary>
    public sealed class StatCollection
    {
        // Both are fixed once built, so copies share them. A stat comes after the stat that limits it.
        private readonly StatDefinition[] statDefinitions;
        private readonly Dictionary<StatDefinition, int> statIndexes;

        private readonly StatValue[] statValues;
        private readonly List<StatModifier> statModifiers;

        /// <summary>A current value changed. A copy starts with no listeners.</summary>
        public event Action<StatChange> CurrentValueChanged;

        public StatCollection(params StatSet[] statSets)
        {
            Dictionary<StatDefinition, float> startingValues = ReadStartingValues(statSets);

            var limitsFirst = new List<StatDefinition>(startingValues.Count);
            foreach (StatDefinition statDefinition in startingValues.Keys)
                AddAfterItsLimit(statDefinition, startingValues, limitsFirst, new HashSet<StatDefinition>());

            statDefinitions = limitsFirst.ToArray();
            statIndexes = new Dictionary<StatDefinition, int>(statDefinitions.Length);
            statValues = new StatValue[statDefinitions.Length];
            statModifiers = new List<StatModifier>();

            for (int index = 0; index < statDefinitions.Length; index++)
            {
                statIndexes.Add(statDefinitions[index], index);
                statValues[index].BaseValue = startingValues[statDefinitions[index]];
            }

            Recalculate();
        }

        private StatCollection(StatCollection original)
        {
            statDefinitions = original.statDefinitions;
            statIndexes = original.statIndexes;
            statValues = (StatValue[])original.statValues.Clone();
            statModifiers = new List<StatModifier>(original.statModifiers);
        }

        /// <summary>A separate collection with the same values and modifiers.</summary>
        public StatCollection Copy() => new StatCollection(this);

        public bool HasStat(StatDefinition statDefinition) => statIndexes.ContainsKey(statDefinition);

        public float GetBaseValue(StatDefinition statDefinition) => statValues[IndexOf(statDefinition)].BaseValue;

        public float GetCurrentValue(StatDefinition statDefinition) => statValues[IndexOf(statDefinition)].CurrentValue;

        /// <summary>Sets the base value, kept within the stat's limits.</summary>
        public void SetBaseValue(StatDefinition statDefinition, float baseValue)
        {
            statValues[IndexOf(statDefinition)].BaseValue = baseValue;
            Recalculate();
        }

        public void ChangeBaseValue(StatDefinition statDefinition, float amount) =>
            SetBaseValue(statDefinition, GetBaseValue(statDefinition) + amount);

        public void AddModifier(StatModifier statModifier)
        {
            IndexOf(statModifier.StatDefinition);
            statModifiers.Add(statModifier);
            Recalculate();
        }

        /// <summary>Adds them all and recalculates once, so no half-finished state can cost a limited stat.</summary>
        public void AddModifiers(IReadOnlyList<StatModifier> addedModifiers)
        {
            foreach (StatModifier statModifier in addedModifiers) IndexOf(statModifier.StatDefinition);
            statModifiers.AddRange(addedModifiers);
            Recalculate();
        }

        /// <summary>Removes every modifier that came from the source.</summary>
        public void RemoveModifiersFrom(object source)
        {
            if (statModifiers.RemoveAll(statModifier => statModifier.Source.Equals(source)) > 0) Recalculate();
        }

        /// <summary>Removes every modifier that came from any of the sources and recalculates once.</summary>
        public void RemoveModifiersFromAll(IReadOnlyCollection<object> sources)
        {
            var removedSources = new HashSet<object>(sources);
            if (statModifiers.RemoveAll(statModifier => removedSources.Contains(statModifier.Source)) > 0)
                Recalculate();
        }

        private int IndexOf(StatDefinition statDefinition)
        {
            if (statIndexes.TryGetValue(statDefinition, out int index)) return index;
            throw new ArgumentException($"The owner has no stat '{statDefinition.name}'.");
        }

        private static Dictionary<StatDefinition, float> ReadStartingValues(StatSet[] statSets)
        {
            var startingValues = new Dictionary<StatDefinition, float>();
            foreach (StatSet statSet in statSets)
            {
                foreach (StatSetEntry statSetEntry in statSet.statSetEntries)
                {
                    StatDefinition statDefinition = statSetEntry.statDefinition;
                    if (statDefinition == null)
                        throw new ArgumentException($"The stat set '{statSet.name}' has an entry without a stat.");
                    if (startingValues.ContainsKey(statDefinition))
                        throw new ArgumentException($"The stat '{statDefinition.name}' is listed twice.");
                    startingValues.Add(statDefinition, statSetEntry.startingValue);
                }
            }

            return startingValues;
        }

        private static void AddAfterItsLimit(StatDefinition statDefinition,
            Dictionary<StatDefinition, float> startingValues, List<StatDefinition> limitsFirst,
            HashSet<StatDefinition> waiting)
        {
            if (limitsFirst.Contains(statDefinition)) return;
            if (!waiting.Add(statDefinition))
                throw new ArgumentException($"The stat '{statDefinition.name}' is in a circle of stats that limit each other.");

            StatDefinition maximumStat = statDefinition.maximumStat;
            if (maximumStat != null)
            {
                if (!startingValues.ContainsKey(maximumStat))
                    throw new ArgumentException(
                        $"The owner has no stat '{maximumStat.name}', which limits '{statDefinition.name}'.");
                AddAfterItsLimit(maximumStat, startingValues, limitsFirst, waiting);
            }

            limitsFirst.Add(statDefinition);
        }

        // Every value is updated before anyone is told, so a listener never sees half a change.
        private void Recalculate()
        {
            List<StatChange> statChanges = null;
            for (int index = 0; index < statDefinitions.Length; index++)
            {
                StatDefinition statDefinition = statDefinitions[index];
                float oldValue = statValues[index].CurrentValue;

                // The base value stays limited too: health lost to a lower maximum does not come back.
                statValues[index].BaseValue = KeepWithinLimits(statDefinition, statValues[index].BaseValue);
                float newValue = CalculateCurrentValue(statDefinition, statValues[index].BaseValue);
                statValues[index].CurrentValue = newValue;

                if (newValue != oldValue && CurrentValueChanged != null)
                    (statChanges ??= new List<StatChange>()).Add(new StatChange(statDefinition, oldValue, newValue));
            }

            if (statChanges == null) return;
            foreach (StatChange statChange in statChanges) CurrentValueChanged?.Invoke(statChange);
        }

        private float CalculateCurrentValue(StatDefinition statDefinition, float baseValue)
        {
            double value = baseValue;
            double percentagePoints = 0;
            float? overrideValue = null;

            foreach (StatModifier statModifier in statModifiers)
            {
                if (statModifier.StatDefinition != statDefinition) continue;
                switch (statModifier.Operation)
                {
                    case StatModifierOperation.Add: value += statModifier.Amount; break;
                    case StatModifierOperation.Percentage: percentagePoints += statModifier.Amount; break;
                    case StatModifierOperation.Override: overrideValue = statModifier.Amount; break;
                }
            }

            value = overrideValue ?? value * (100 + percentagePoints) / 100;
            return KeepWithinLimits(statDefinition, Round(value, statDefinition.rounding));
        }

        private static float Round(double value, StatRounding statRounding)
        {
            if (statRounding == StatRounding.KeepDecimals) return (float)value;

            // Drops the tiny errors of decimal numbers first, so that 6.9999999 counts as 7.
            double cleanValue = Math.Round(value, 4);
            switch (statRounding)
            {
                case StatRounding.Down: return (float)Math.Floor(cleanValue);
                case StatRounding.Up: return (float)Math.Ceiling(cleanValue);
                default: return (float)Math.Round(cleanValue, MidpointRounding.AwayFromZero);
            }
        }

        // The minimum is applied last, so it wins if the limits cross.
        private float KeepWithinLimits(StatDefinition statDefinition, float value)
        {
            if (statDefinition.hasMaximumValue) value = Math.Min(value, statDefinition.maximumValue);
            if (statDefinition.maximumStat != null)
                value = Math.Min(value, statValues[statIndexes[statDefinition.maximumStat]].CurrentValue);
            if (statDefinition.hasMinimumValue) value = Math.Max(value, statDefinition.minimumValue);
            return value;
        }
    }
}
