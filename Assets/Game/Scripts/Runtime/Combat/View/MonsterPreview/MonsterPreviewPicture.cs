using System.Collections.Generic;

namespace Game.Combat.View
{
    /// <summary>Everything the preview shows now: one monster's plan, or nothing.</summary>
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

        /// <summary>Null when there is nothing to show.</summary>
        public MonsterPlanDescription PlanDescription { get; internal set; }
    }
}
