namespace Game.Combat
{
    /// <summary>A piece attacked an opponent. The damage follows as its own result.</summary>
    public class PieceAttackedResult : CombatResult
    {
        internal PieceAttackedResult(int attackerPieceNumber, int targetPieceNumber)
        {
            AttackerPieceNumber = attackerPieceNumber;
            TargetPieceNumber = targetPieceNumber;
        }

        public int AttackerPieceNumber { get; }
        public int TargetPieceNumber { get; }
    }
}
