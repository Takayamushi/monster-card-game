namespace Game.Enemy
{
    /// <summary>What an ability on a card is for, as the rival sees it.</summary>
    internal enum AbilityPurpose
    {
        Damage,
        Heal,
        Hold,
        ChooseTarget,
        Push,
        Jump,
        HealthBonus,
        AttackBonus,
        MoveBonus,
        RangeBonus,
        BlockDamage
    }
}
