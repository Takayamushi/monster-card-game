using System.Collections.Generic;

namespace Game.Data.Editor
{
    /// <summary>A card found on one of the card tabs, and the effects the Card effects tab gives it.</summary>
    public class CardInSheet
    {
        public SheetRow Row;
        public SheetCardType CardType;

        public readonly List<CardEffectRow> Effects = new();
    }
}
