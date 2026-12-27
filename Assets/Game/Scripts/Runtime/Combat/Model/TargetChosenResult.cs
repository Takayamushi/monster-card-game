namespace Game.Combat
{
    /// <summary>A monster was told which opponent to attack.</summary>
    public class TargetChosenResult : CombatResult
    {
        internal TargetChosenResult(int pieceNumber, int targetPieceNumber, int turns)
        {
            PieceNumber = pieceNumber;
            TargetPieceNumber = targetPieceNumber;
            Turns = turns;
        }

        public int PieceNumber { get; }
        public int TargetPieceNumber { get; }
        public int Turns { get; }
    }
}
