using UnityEngine;

namespace SharedEngine.Abilities
{
    /// <summary>
    /// What an ability does. Every owner shares the asset, so a script never stores anything about one use.
    /// </summary>
    public abstract class AbilityScript : ScriptableObject
    {
        /// <summary>The script's own rules, such as reach. Changes nothing.</summary>
        public virtual bool CanExecute(Ability ability, AbilityContext abilityContext) => true;

        public abstract void Execute(Ability ability, AbilityContext abilityContext);
    }
}
