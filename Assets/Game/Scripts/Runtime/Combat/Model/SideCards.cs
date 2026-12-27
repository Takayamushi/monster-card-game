using Game.Cards;

namespace Game.Combat
{
    /// <summary>One side's cards and mana in a fight.</summary>
    public class SideCards
    {
        internal SideCards(CardPiles piles, ManaPool manaPool)
        {
            Piles = piles;
            ManaPool = manaPool;
        }

        public CardPiles Piles { get; }
        public ManaPool ManaPool { get; }

        internal SideCards Copy() => new SideCards(Piles.Copy(), ManaPool.Copy());
    }
}
