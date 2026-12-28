using System.Linq;
using Game.Cards;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>
    /// Heals only when nothing of the card is wasted: the hero first, then the monster that lost the most health.
    /// </summary>
    internal class HealCardUse : CardUse
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook, CardInstance card) => outlook.OwnMonsters
            .OrderByDescending(monster => monster.LostHealth)
            .Prepend<Piece>(outlook.Hero)
            .Where(piece => piece.LostHealth >= AbilityPurposes.MainOf(card.Card).Value.Amount)
            .Select(piece => new PlayAbilityAction(outlook.Hero.PieceNumber, card.CardNumber, piece.PieceNumber))
            .FirstOrDefault(outlook.IsAllowed);
    }
}
