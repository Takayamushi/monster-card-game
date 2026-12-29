namespace SharedEngine.Crafting
{
    /// <summary>Why a recipe cannot be crafted.</summary>
    public enum CraftingRefusal
    {
        None,
        RecipeNotKnown,
        NotEnoughItems,
        NotEnoughSpace
    }
}
