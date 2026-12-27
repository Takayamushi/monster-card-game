namespace Game.Combat
{
    /// <summary>A monster cannot move for a number of its turns.</summary>
    public class PieceHeldResult : CombatResult
    {
        internal PieceHeldResult(int pieceNumber, int turns)
        {
            PieceNumber = pieceNumber;
            Turns = turns;
        }

        public int PieceNumber { get; }
        public int Turns { get; }
    }
}
