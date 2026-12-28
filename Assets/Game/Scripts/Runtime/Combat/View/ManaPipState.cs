namespace Game.Combat.View
{
    /// <summary>What one mana pip stands for.</summary>
    public enum ManaPipState
    {
        /// <summary>Filled: it can be spent.</summary>
        Available,

        /// <summary>Striped: the selected card would spend it.</summary>
        WouldSpend,

        /// <summary>Empty ring: spent, it refills next turn.</summary>
        Spent,

        /// <summary>Small dot: it comes in a later round.</summary>
        Later
    }
}
