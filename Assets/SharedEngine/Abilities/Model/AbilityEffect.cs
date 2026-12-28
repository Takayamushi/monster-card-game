using System;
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

        /// <summary>Reports an effect that was filled in wrongly.</summary>
        internal void CheckForMistakes()
        {
            if (durationType == AbilityEffectDurationType.Timed && !(duration > 0))
                throw new InvalidOperationException($"The timed effect '{name}' has no duration.");
            foreach (AbilityEffectModifier abilityEffectModifier in modifiers)
                if (abilityEffectModifier.statDefinition == null)
                    throw new InvalidOperationException($"The effect '{name}' has a modifier without a stat.");
        }
    }
}
