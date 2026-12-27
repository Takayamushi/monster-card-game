namespace Game.Combat
{
    /// <summary>An empty deck got the discard pile back, shuffled.</summary>
    public class DiscardPileShuffledResult : CombatResult
    {
        internal DiscardPileShuffledResult(CombatSide side)
        {
            Side = side;
        }

        public CombatSide Side { get; }
    }
}
