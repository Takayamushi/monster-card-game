namespace Game.Combat
{
    /// <summary>A side's mana was refilled or spent.</summary>
    public class ManaChangedResult : CombatResult
    {
        internal ManaChangedResult(CombatSide side, int mana)
        {
            Side = side;
            Mana = mana;
        }

        public CombatSide Side { get; }
        public int Mana { get; }
    }
}
