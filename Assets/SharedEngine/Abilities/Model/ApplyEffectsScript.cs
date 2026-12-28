using System;
using UnityEngine;

namespace SharedEngine.Abilities
{
    /// <summary>Applies all of the definition's effects to all of the targets.</summary>
    [CreateAssetMenu(menuName = "Shared Engine/Abilities/Apply effects script")]
    public class ApplyEffectsScript : AbilityScript
    {
        // Every target is checked before anything is paid, so a mistake changes nothing.
        public override bool CanExecute(Ability ability, AbilityContext abilityContext)
        {
            foreach (IAbilitySystemOwner target in abilityContext.Targets)
                foreach (AbilityEffect abilityEffect in ability.AbilityDefinition.abilityEffects)
                    if (!target.AbilitySystem.HasStatsFor(abilityEffect))
                        throw new ArgumentException(
                            $"A target of '{ability.AbilityDefinition.name}' lacks a stat " +
                            $"that the effect '{abilityEffect.name}' changes.");
            return true;
        }

        public override void Execute(Ability ability, AbilityContext abilityContext)
        {
            foreach (IAbilitySystemOwner target in abilityContext.Targets)
                foreach (AbilityEffect abilityEffect in ability.AbilityDefinition.abilityEffects)
                    target.AbilitySystem.ApplyEffect(abilityEffect, ability.Source);
        }
    }
}
