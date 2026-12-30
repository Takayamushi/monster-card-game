namespace Game.Data
{
    /// <summary>What an item is, which decides the card type it crafts.</summary>
    public enum GameItemCategory
    {
        /// <summary>Crafts monster cards.</summary>
        MonsterPart,

        /// <summary>Crafts ability cards.</summary>
        MagicalItem,

        /// <summary>Crafts equipment cards.</summary>
        MaterialItem
    }
}
