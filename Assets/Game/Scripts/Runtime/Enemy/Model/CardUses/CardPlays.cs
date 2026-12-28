using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Combat;
using Game.Data;

namespace Game.Enemy
{
    /// <summary>Lists every allowed way to play an ability or equipment card.</summary>
    internal static class CardPlays
    {
        internal static IEnumerable<CombatAction> Of(HeroOutlook outlook, CardInstance card)
        {
            var hero = outlook.Hero.PieceNumber;
            var pieces = outlook.OwnMonsters.Concat(outlook.Opponents).Prepend(outlook.Hero)
                .Select(piece => piece.PieceNumber);
            var plays = card.Card switch
            {
                EquipmentCard _ => pieces.Select(piece =>
                    (CombatAction)new PlayEquipmentAction(hero, card.CardNumber, piece)),
                AbilityCard abilityCard
                    when AbilityPurposes.MainOf(abilityCard)?.AbilityPurpose == AbilityPurpose.Jump =>
                    outlook.FreeSquaresNearHero(abilityCard.RangeFromHero).Select(square =>
                        (CombatAction)new PlayAbilityAction(hero, card.CardNumber, square)),
                AbilityCard _ => pieces.Select(piece =>
                    (CombatAction)new PlayAbilityAction(hero, card.CardNumber, piece)),
                _ => Enumerable.Empty<CombatAction>()
            };
            return plays.Where(outlook.IsAllowed);
        }
    }
}
