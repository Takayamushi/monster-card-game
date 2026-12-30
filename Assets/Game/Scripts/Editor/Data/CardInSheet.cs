using System.Collections.Generic;

namespace Game.Data.Editor
{
    /// <summary>A card of the project, and what the sheet's tabs give it.</summary>
    public class CardInSheet
    {
        public CardDefinition Card;

        /// <summary>Only for a monster.</summary>
        public readonly List<GameItemCountRow> Drops = new();

        public readonly List<GameItemCountRow> RecipeGameItems = new();
    }
}
