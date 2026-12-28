using System;
using System.Collections.Generic;
using UnityEngine;

namespace SharedEngine.Abilities
{
    /// <summary>One ability as an asset. A game can derive from it to add a name, icon or text.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Abilities/Ability definition")]
    public class AbilityDefinition : ScriptableObject
    {
        public AbilityScript abilityScript;

        /// <summary>The effects the script can apply.</summary>
        public AbilityEffect[] abilityEffects = Array.Empty<AbilityEffect>();

        /// <summary>What the owner pays. Can be empty.</summary>
        public AbilityCost[] abilityCosts = Array.Empty<AbilityCost>();

        /// <summary>How long before it can be used again. 0 means no cooldown.</summary>
        public float cooldownDuration;

        /// <summary>Everything filled in wrongly, in this definition and in its effects. Changes nothing.</summary>
        public IEnumerable<AbilityMistake> FindMistakes()
        {
            if (abilityScript == null)
                yield return new AbilityMistake(this, nameof(abilityScript), $"The ability '{name}' has no script.");
            for (int effectIndex = 0; effectIndex < abilityEffects.Length; effectIndex++)
            {
                AbilityEffect abilityEffect = abilityEffects[effectIndex];
                if (abilityEffect == null)
                {
                    yield return new AbilityMistake(this, $"{nameof(abilityEffects)}.Array.data[{effectIndex}]",
                        $"The ability '{name}' lists a missing effect.");
                    continue;
                }
                foreach (AbilityMistake abilityMistake in abilityEffect.FindMistakes())
                    yield return abilityMistake;
            }
            for (int costIndex = 0; costIndex < abilityCosts.Length; costIndex++)
                if (abilityCosts[costIndex].statDefinition == null)
                    yield return new AbilityMistake(this,
                        $"{nameof(abilityCosts)}.Array.data[{costIndex}].{nameof(AbilityCost.statDefinition)}",
                        $"The ability '{name}' has a cost without a stat.");
        }

        /// <summary>Stops at the first mistake, with an error that names it.</summary>
        internal void CheckForMistakes()
        {
            foreach (AbilityMistake abilityMistake in FindMistakes())
                throw new InvalidOperationException(abilityMistake.Message);
        }
    }
}
