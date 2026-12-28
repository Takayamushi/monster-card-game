using System;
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

        /// <summary>Reports a definition that was filled in wrongly.</summary>
        internal void CheckForMistakes()
        {
            if (abilityScript == null)
                throw new InvalidOperationException($"The ability '{name}' has no script.");
            foreach (AbilityEffect abilityEffect in abilityEffects)
            {
                if (abilityEffect == null)
                    throw new InvalidOperationException($"The ability '{name}' lists a missing effect.");
                abilityEffect.CheckForMistakes();
            }
            foreach (AbilityCost abilityCost in abilityCosts)
                if (abilityCost.statDefinition == null)
                    throw new InvalidOperationException($"The ability '{name}' has a cost without a stat.");
        }
    }
}
