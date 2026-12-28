using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>One hit or heal that a monster's turn brings about, while the preview is being read.</summary>
    internal class MonsterPreviewContribution
    {
        /// <summary>The monster whose turn brings it about.</summary>
        public int SourcePieceNumber;

        public int TargetPieceNumber;
        public Vector2Int Square;
        public bool IsHeal;
        public int Amount;
        public MonsterPreviewOutcome Outcome;

        /// <summary>Whether it is a Watchful hit on the monster that is walking.</summary>
        public bool IsWatchful;

        public string WatcherName;
    }
}
