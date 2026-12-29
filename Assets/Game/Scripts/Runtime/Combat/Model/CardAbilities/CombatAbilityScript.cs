using Game.Data;
using SharedEngine.Abilities;

namespace Game.Combat
{
    /// <summary>
    /// Base of the scripts that work on the grid. A check gives the exact reason for a refusal, which the shared
    /// system only reports as refused by script.
    /// </summary>
    public abstract class CombatAbilityScript : CardAbilityScript
    {
        public sealed override bool CanExecute(Ability ability, AbilityContext abilityContext) =>
            CheckUse((CardAbilityDefinition)ability.AbilityDefinition, (CombatAbilityContext)abilityContext)
            == ActionRefusal.None;

        public sealed override void Execute(Ability ability, AbilityContext abilityContext) =>
            Perform(ability, (CombatAbilityContext)abilityContext);

        /// <summary>Whether the card is aimed at a square rather than at a piece.</summary>
        internal virtual bool UsesSquare => false;

        /// <summary>Why the ability cannot be used like this, or None. Changes nothing.</summary>
        internal virtual ActionRefusal CheckUse(CardAbilityDefinition cardAbility, CombatAbilityContext context) =>
            ActionRefusal.None;

        /// <summary>Changes the fight and adds what happened. Only called when the check allows it.</summary>
        internal abstract void Perform(Ability ability, CombatAbilityContext context);
    }
}
