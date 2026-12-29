using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat.View
{
    /// <summary>Everything drawn on the board while the player aims.</summary>
    public class AimPicture
    {
        internal readonly List<AimAmountMark> amountMarks = new List<AimAmountMark>();
        internal readonly List<AimWordMark> wordMarks = new List<AimWordMark>();
        internal readonly List<AimArrowMark> arrowMarks = new List<AimArrowMark>();
        internal readonly List<Vector2Int> walkPath = new List<Vector2Int>();

        /// <summary>Targets that are free squares.</summary>
        public List<Vector2Int> LitSquares { get; } = new List<Vector2Int>();

        /// <summary>Targets that are pieces.</summary>
        public List<Vector2Int> BracketSquares { get; } = new List<Vector2Int>();

        public Vector2Int? AimedSquare { get; set; }

        /// <summary>The square of the hero that is open, or of the piece chosen first.</summary>
        public Vector2Int? OpenSquare { get; set; }

        /// <summary>A square pointed at that is no target.</summary>
        public Vector2Int? RefusedSquare { get; set; }

        /// <summary>The word over the refused square.</summary>
        public string RefusedWord { get; set; }

        /// <summary>What the aimed action would do, in words. Empty when nothing is aimed.</summary>
        public string Result { get; internal set; } = "";

        public IReadOnlyList<AimAmountMark> AmountMarks => amountMarks;
        public IReadOnlyList<AimWordMark> WordMarks => wordMarks;
        public IReadOnlyList<AimArrowMark> ArrowMarks => arrowMarks;

        /// <summary>The squares a piece would walk or be pushed along. Empty when none would.</summary>
        public IReadOnlyList<Vector2Int> WalkPath => walkPath;
    }
}
