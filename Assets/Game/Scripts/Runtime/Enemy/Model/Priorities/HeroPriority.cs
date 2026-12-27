using Game.Combat;

namespace Game.Enemy
{
    /// <summary>One thing a hero can want on its turn.</summary>
    internal abstract class HeroPriority
    {
        /// <summary>The next action towards it, or null when there is nothing to do for it now.</summary>
        internal abstract CombatAction ChooseAction(HeroOutlook outlook);
    }
}
