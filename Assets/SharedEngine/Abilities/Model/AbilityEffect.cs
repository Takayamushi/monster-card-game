using System;
using System.Collections.Generic;
using UnityEngine;

namespace SharedEngine.Abilities
{
    /// <summary>Stat changes and how long they last.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Abilities/Ability effect")]
    public class AbilityEffect : ScriptableObject
    {
        public AbilityEffectDurationType durationType;

        /// <summary>Only for Timed effects, in the game's own time.</summary>
        public float duration;

        public AbilityEffectModifier[] modifiers = Array.Empty<AbilityEffectModifier>();

        /// <summary>Everything filled in wrongly. Changes nothing.</summary>
        public IEnumerable<AbilityMistake> FindMistakes()
        {
            if (durationType == AbilityEffectDurationType.Timed && !(duration > 0))
                yield return new AbilityMistake(this, nameof(duration), $"The timed effect '{name}' has no duration.");
            for (int modifierIndex = 0; modifierIndex < modifiers.Length; modifierIndex++)
                if (modifiers[modifierIndex].statDefinition == null)
                    yield return new AbilityMistake(this,
                        $"{nameof(modifiers)}.Array.data[{modifierIndex}].{nameof(AbilityEffectModifier.statDefinition)}",
                        $"The effect '{name}' has a modifier without a stat.");
        }

        /// <summary>Stops at the first mistake, with an error that names it.</summary>
        internal void CheckForMistakes()
        {
            foreach (AbilityMistake abilityMistake in FindMistakes())
                throw new InvalidOperationException(abilityMistake.Message);
        }
    }
}
