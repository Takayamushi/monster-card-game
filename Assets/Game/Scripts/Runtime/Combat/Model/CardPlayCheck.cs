using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>Tells whether a card in hand can be played on anything now, by trying every target.</summary>
    internal static class CardPlayCheck
    {
        /// <summary>
        /// None when some play of the card is allowed. Otherwise the reason that says most: the turn, the mana, the
        /// monster limit, or else SquareOutOfReach or TargetNotAllowed when there is nothing to use it on.
        /// </summary>
        internal static ActionRefusal Check(Encounter encounter, int heroPieceNumber, int cardNumber)
        {
            var turnRefusal = encounter.CheckHeroTurn(heroPieceNumber);
            if (turnRefusal != ActionRefusal.None)
                return turnRefusal;

            var hero = (HeroPiece)encounter.FindPiece(heroPieceNumber);
            var card = encounter.CardsOf(hero.Side).Piles.FindInHand(cardNumber);
            if (card == null)
                return ActionRefusal.CardNotInHand;
            if (!hero.CanPay(card.ManaCost))
                return ActionRefusal.NotEnoughMana;

            var refusal = ActionRefusal.TargetNotAllowed;
            foreach (var cardPlay in ListPlays(encounter, hero, card))
            {
                var playRefusal = encounter.CheckAction(cardPlay);
                if (playRefusal == ActionRefusal.None || playRefusal == ActionRefusal.EncounterOver)
                    return playRefusal;
                if (playRefusal == ActionRefusal.MonsterLimitReached)
                    refusal = playRefusal;
            }

            return refusal;
        }

        private static IEnumerable<PlayCardAction> ListPlays(Encounter encounter, HeroPiece hero, CardInstance card)
        {
            var pieceNumbers = encounter.Pieces.Select(piece => piece.PieceNumber).ToList();
            switch (card.Card)
            {
                case MonsterCard _:
                    return ListSquares(encounter.Grid)
                        .Select(square => new PlayMonsterAction(hero.PieceNumber, card.CardNumber, square));
                case EquipmentCard _:
                    return pieceNumbers.Select(target =>
                        new PlayEquipmentAction(hero.PieceNumber, card.CardNumber, target));
                default:
                    // On a piece, on a piece with a second target, or on a square.
                    return pieceNumbers.SelectMany(target => pieceNumbers.Prepend(0).Select(chosenTarget =>
                            new PlayAbilityAction(hero.PieceNumber, card.CardNumber, target, chosenTarget)))
                        .Concat(ListSquares(encounter.Grid).Select(square =>
                            new PlayAbilityAction(hero.PieceNumber, card.CardNumber, square)));
            }
        }

        private static IEnumerable<Vector2Int> ListSquares(CombatGrid grid)
        {
            for (var column = 1; column <= grid.Width; column++)
            {
                for (var row = 1; row <= grid.Height; row++)
                    yield return new Vector2Int(column, row);
            }
        }
    }
}
