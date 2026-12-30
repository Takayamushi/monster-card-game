using System.Collections.Generic;

namespace Game.Data.Editor
{
    /// <summary>A card found on one of the card tabs, and the effects the Card effects tab gives it.</summary>
    public class CardInSheet
    {
        public SheetRow Row;
        public SheetCardType CardType;

        public int DefaultCopies;

        public readonly List<CardEffectRow> Effects = new();

        /// <summary>Only for a monster.</summary>
        public readonly List<ItemCountRow> Drops = new();

        public readonly List<ItemCountRow> RecipeItems = new();

        public bool HasBadRecipeRow;
    }
}
