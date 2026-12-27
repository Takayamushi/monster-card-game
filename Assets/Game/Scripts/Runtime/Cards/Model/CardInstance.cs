using Game.Data;

namespace Game.Cards
{
    /// <summary>One copy of a card in a fight. Its number tells apart two copies of the same card.</summary>
    public class CardInstance
    {
        public CardInstance(int cardNumber, CardDefinition card)
        {
            CardNumber = cardNumber;
            Card = card;
        }

        public int CardNumber { get; }
        public CardDefinition Card { get; }

        public override string ToString() => $"card {CardNumber}";
    }
}
