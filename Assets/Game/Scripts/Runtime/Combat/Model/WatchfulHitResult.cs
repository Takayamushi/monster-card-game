namespace Game.Combat
{
    /// <summary>A Watchful monster hit an opponent that moved next to it. The damage follows as its own result.</summary>
    public class WatchfulHitResult : CombatResult
    {
        internal WatchfulHitResult(int watchfulPieceNumber, int targetPieceNumber)
        {
            WatchfulPieceNumber = watchfulPieceNumber;
            TargetPieceNumber = targetPieceNumber;
        }

        public int WatchfulPieceNumber { get; }
        public int TargetPieceNumber { get; }
    }
}
