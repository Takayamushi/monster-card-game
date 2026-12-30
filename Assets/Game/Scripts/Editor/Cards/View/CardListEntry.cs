using Game.Data;

namespace Game.Cards.Editor
{
    /// <summary>A card or effect in the list, or the heading of a group of them.</summary>
    public class CardListEntry
    {
        public readonly string Label;
        public readonly DataDefinition Definition;
        public readonly int ProblemCount;

        public CardListEntry(string label, DataDefinition definition = null, int problemCount = 0)
        {
            Label = label;
            Definition = definition;
            ProblemCount = problemCount;
        }

        public bool IsGroup => Definition == null;
    }
}
