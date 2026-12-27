using System.Linq;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>Plays the first useful card, in the order of <see cref="CardUses"/>.</summary>
    internal class PlayCardPriority : HeroPriority
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook) => outlook.Hand
            .Where(card => CardUses.HasRuleFor(card) && card.Card.manaCost <= outlook.Mana)
            .OrderBy(CardUses.OrderOf)
            .Select(card => CardUses.For(card).ChooseAction(outlook, card))
            .FirstOrDefault(combatAction => combatAction != null);
    }
}
