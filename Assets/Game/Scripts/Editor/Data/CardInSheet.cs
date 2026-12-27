using System;
using System.Collections.Generic;

namespace Game.Data.Editor
{
    /// <summary>A card found on one of the card tabs, and the effects the Card effects tab gives it.</summary>
    public class CardInSheet
    {
        public SheetRow Row;

        /// <summary>The kind of effect this card can have.</summary>
        public Type AllowedEffect;

        public readonly List<CardEffectRow> Effects = new();
    }
}
