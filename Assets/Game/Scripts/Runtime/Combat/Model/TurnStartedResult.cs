namespace Game.Combat
{
    /// <summary>A piece's turn began.</summary>
    public class TurnStartedResult : CombatResult
    {
        internal TurnStartedResult(int pieceNumber, int round)
        {
            PieceNumber = pieceNumber;
            Round = round;
        }

        public int PieceNumber { get; }
        public int Round { get; }
    }
}
