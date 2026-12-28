using System.Collections.Generic;

namespace Game.Combat.View
{
    /// <summary>Everything the preview shows now. Empty outside the player's hero turn.</summary>
    public class MonsterPreviewPicture
    {
        internal readonly List<MonsterWalkMark> walkMarks = new List<MonsterWalkMark>();
        internal readonly List<MonsterArrowMark> arrowMarks = new List<MonsterArrowMark>();
        internal readonly List<MonsterAmountMark> amountMarks = new List<MonsterAmountMark>();
        internal readonly List<MonsterTagMark> tagMarks = new List<MonsterTagMark>();

        public IReadOnlyList<MonsterWalkMark> WalkMarks => walkMarks;
        public IReadOnlyList<MonsterArrowMark> ArrowMarks => arrowMarks;
        public IReadOnlyList<MonsterAmountMark> AmountMarks => amountMarks;
        public IReadOnlyList<MonsterTagMark> TagMarks => tagMarks;

        /// <summary>Null unless one of the player's monsters is selected.</summary>
        public MonsterPlanDescription PlanDescription { get; internal set; }
    }
}
