using Game.Data;
using SharedEngine.Stats;

namespace Game.Cards
{
    /// <summary>One copy of a card in a fight. Its number tells apart two copies of the same card.</summary>
    public class CardInstance
    {
        // Shared between copies of a fight, as nothing changes a card's stats yet.
        private readonly StatCollection statCollection;

        public CardInstance(int cardNumber, CardDefinition card)
        {
            CardNumber = cardNumber;
            Card = card;

            var definitions = CombatStatDefinitions.Load();
            statCollection = new StatCollection(definitions.cardStatSet);
            statCollection.SetBaseValue(definitions.manaCost, card.manaCost);
            statCollection.SetBaseValue(definitions.rangeFromHero, card.RangeFromHero);
        }

        public int CardNumber { get; }
        public CardDefinition Card { get; }

        public int ManaCost => (int)statCollection.GetCurrentValue(CombatStatDefinitions.Load().manaCost);

        /// <summary>How far from the hero it can be used. 0 for cards without such a range.</summary>
        public int RangeFromHero =>
            (int)statCollection.GetCurrentValue(CombatStatDefinitions.Load().rangeFromHero);

        public override string ToString() => $"card {CardNumber}";
    }
}
