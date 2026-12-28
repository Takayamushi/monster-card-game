using System.Collections.Generic;

namespace Game.Combat.View
{
    /// <summary>The selected monster's plan in words.</summary>
    public class MonsterPlanDescription
    {
        internal MonsterPlanDescription(string title, IReadOnlyList<string> steps, string reason)
        {
            Title = title;
            Steps = steps;
            Reason = reason;
        }

        public string Title { get; }
        public IReadOnlyList<string> Steps { get; }

        /// <summary>Why it does this: its behaviour, or the card that chose its target.</summary>
        public string Reason { get; }
    }
}
