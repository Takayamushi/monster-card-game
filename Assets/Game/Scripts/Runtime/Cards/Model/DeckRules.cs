using System;
using System.Linq;
using Game.Data;

namespace Game.Cards
{
    /// <summary>What a deck and its starting hand must keep to.</summary>
    public static class DeckRules
    {
        public static DeckProblem Check(DeckList deckList, GameSettings settings)
        {
            if (deckList.Cards.Count > settings.deckSizeLimit)
                return DeckProblem.TooManyCards;
            if (deckList.Cards.GroupBy(card => card).Any(copies => copies.Count() > CopyLimit(copies.Key, settings)))
                return DeckProblem.TooManyCopies;
            if (deckList.StartingHand.Count != StartingHandSize(deckList.Cards.Count, settings))
                return DeckProblem.StartingHandWrongSize;
            return deckList.StartingHand.GroupBy(card => card)
                .Any(copies => copies.Count() > deckList.Cards.Count(card => card == copies.Key))
                ? DeckProblem.StartingHandNotInDeck
                : DeckProblem.None;
        }

        /// <summary>The most copies of this card a deck can hold. It depends on the type of card.</summary>
        public static int CopyLimit(CardDefinition card, GameSettings settings) => card switch
        {
            MonsterCard _ => settings.copiesOfEachMonster,
            EquipmentCard _ => settings.copiesOfEachEquipment,
            AbilityCard _ => settings.copiesOfEachAbility,
            _ => throw new ArgumentException($"{card.GetType().Name} has no copy limit.")
        };

        /// <summary>A deck smaller than the starting hand is all in the hand.</summary>
        public static int StartingHandSize(int deckSize, GameSettings settings) =>
            Math.Min(settings.startingHand, deckSize);
    }
}
