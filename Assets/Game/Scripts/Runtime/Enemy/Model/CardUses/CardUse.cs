using Game.Cards;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>When a kind of effect is useful, and on which piece.</summary>
    internal abstract class CardUse
    {
        /// <summary>The best way to play the card now, or null to keep it. The hero can pay for it.</summary>
        internal abstract CombatAction ChooseAction(HeroOutlook outlook, CardInstance card);
    }
}
