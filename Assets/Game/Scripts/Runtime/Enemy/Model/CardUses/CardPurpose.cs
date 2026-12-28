namespace Game.Enemy
{
    /// <summary>One thing a card is for, and how much of it.</summary>
    internal readonly struct CardPurpose
    {
        internal CardPurpose(AbilityPurpose abilityPurpose, int amount = 0)
        {
            AbilityPurpose = abilityPurpose;
            Amount = amount;
        }

        internal AbilityPurpose AbilityPurpose { get; }

        /// <summary>The damage, health or bonus, as a positive number for damage.</summary>
        internal int Amount { get; }
    }
}
