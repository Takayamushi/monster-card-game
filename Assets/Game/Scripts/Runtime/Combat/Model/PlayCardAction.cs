using System.Collections.Generic;
using System.Linq;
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
            return hero.CanPay(card.ManaCost)
                ? CheckPlay(encounter, hero, card)
                : ActionRefusal.NotEnoughMana;
        }

        internal sealed override void Perform(Encounter encounter, List<CombatResult> combatResults)
        {
            var hero = (HeroPiece)encounter.FindPiece(HeroPieceNumber);
            var sideCards = encounter.CardsOf(hero.Side);
            var card = sideCards.Piles.FindInHand(CardNumber);
            sideCards.Piles.RemoveFromHand(card);
            hero.SpendMana(card.ManaCost);
            combatResults.Add(new CardPlayedResult(hero.Side, card));
            combatResults.Add(new ManaChangedResult(hero.Side, hero.Mana));
            PerformPlay(encounter, hero, card, combatResults);
        }

        /// <summary>Checks every ability of the card before any of them runs. Changes nothing.</summary>
        private protected static ActionRefusal CheckAbilities(CombatAbilityContext context)
        {
            foreach (var cardAbility in context.Card.Card.cardAbilities)
            {
                var abilityRefusal = ((CombatAbilityScript)cardAbility.abilityScript).CheckUse(cardAbility, context);
                if (abilityRefusal != ActionRefusal.None)
                    return abilityRefusal;
            }

            return ActionRefusal.None;
        }

        /// <summary>
        /// Gives the card's abilities to the hero, activates them in order, then takes them away. Mana is paid by the
        /// card, so the abilities cost nothing of their own.
        /// </summary>
        private protected static void RunAbilities(CombatAbilityContext context)
        {
            var abilitySystem = context.User.AbilityOwner.AbilitySystem;
            var abilities = context.Card.Card.cardAbilities
                .Select(cardAbility => abilitySystem.AddAbility(cardAbility, context.Card))
                .ToList();
            foreach (var ability in abilities)
            {
                // The rest are lost with the main target, or when the fight is over.
                if (context.Encounter.IsOver || context.TargetPiece?.IsDefeated == true)
                    break;
                // One that can no longer be used, such as a push with nowhere left to go, does nothing.
                abilitySystem.Activate(ability, context);
            }

            abilitySystem.RemoveAbilitiesFrom(context.Card);
        }

        private protected abstract bool IsRightCardType(CardInstance card);

        /// <summary>The checks of this kind of card. Changes nothing.</summary>
        private protected abstract ActionRefusal CheckPlay(Encounter encounter, HeroPiece hero, CardInstance card);

        private protected abstract void PerformPlay(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults);
    }
}
