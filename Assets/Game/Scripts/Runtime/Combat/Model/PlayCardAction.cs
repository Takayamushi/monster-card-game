using System.Collections.Generic;
using Game.Cards;

namespace Game.Combat
{
    /// <summary>A hero plays a card from hand on their turn, paying its mana.</summary>
    public abstract class PlayCardAction : CombatAction
    {
        protected PlayCardAction(int heroPieceNumber, int cardNumber)
        {
            HeroPieceNumber = heroPieceNumber;
            CardNumber = cardNumber;
        }

        public int HeroPieceNumber { get; }
        public int CardNumber { get; }

        internal sealed override ActionRefusal Check(Encounter encounter)
        {
            var turnRefusal = encounter.CheckHeroTurn(HeroPieceNumber);
            if (turnRefusal != ActionRefusal.None)
                return turnRefusal;

            var hero = (HeroPiece)encounter.FindPiece(HeroPieceNumber);
            var sideCards = encounter.CardsOf(hero.Side);
            var card = sideCards.Piles.FindInHand(CardNumber);
            if (card == null)
                return ActionRefusal.CardNotInHand;
            if (!IsRightCardType(card))
                return ActionRefusal.WrongCardType;
            return sideCards.ManaPool.CanPay(card.Card.manaCost)
                ? CheckPlay(encounter, hero, card)
                : ActionRefusal.NotEnoughMana;
        }

        internal sealed override void Perform(Encounter encounter, List<CombatResult> combatResults)
        {
            var hero = (HeroPiece)encounter.FindPiece(HeroPieceNumber);
            var sideCards = encounter.CardsOf(hero.Side);
            var card = sideCards.Piles.FindInHand(CardNumber);
            sideCards.Piles.RemoveFromHand(card);
            sideCards.ManaPool.Spend(card.Card.manaCost);
            combatResults.Add(new CardPlayedResult(hero.Side, card));
            combatResults.Add(new ManaChangedResult(hero.Side, sideCards.ManaPool.Mana));
            PerformPlay(encounter, hero, card, combatResults);
        }

        private protected abstract bool IsRightCardType(CardInstance card);

        /// <summary>The checks of this kind of card. Changes nothing.</summary>
        private protected abstract ActionRefusal CheckPlay(Encounter encounter, HeroPiece hero, CardInstance card);

        private protected abstract void PerformPlay(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults);
    }
}
