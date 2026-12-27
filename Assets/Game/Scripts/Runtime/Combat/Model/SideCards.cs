using Game.Cards;

namespace Game.Combat
{
    /// <summary>One side's cards in a fight.</summary>
    public class SideCards
    {
        internal SideCards(CardPiles piles)
        {
            Piles = piles;
        }

        public CardPiles Piles { get; }

        internal SideCards Copy() => new SideCards(Piles.Copy());
    }
}
