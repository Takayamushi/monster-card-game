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
            foreach (var cardPlay in PlayerActionOptions.ListCardPlays(encounter, hero, card))
            {
                var playRefusal = encounter.CheckAction(cardPlay.CombatAction);
                if (playRefusal == ActionRefusal.None || playRefusal == ActionRefusal.EncounterOver)
                    return playRefusal;
                if (playRefusal == ActionRefusal.MonsterLimitReached)
                    refusal = playRefusal;
            }

            return refusal;
        }
    }
}
