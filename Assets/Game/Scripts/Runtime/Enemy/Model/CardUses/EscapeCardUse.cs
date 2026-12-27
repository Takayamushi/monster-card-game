using Game.Cards;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>A push or a jump is kept until the hero is in danger. See <see cref="StayAlivePriority"/>.</summary>
    internal class EscapeCardUse : CardUse
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook, CardInstance card) => null;
    }
}
