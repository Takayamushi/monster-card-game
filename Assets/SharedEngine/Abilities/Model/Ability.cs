namespace SharedEngine.Abilities
{
    /// <summary>One ability of one owner while the game runs.</summary>
    public sealed class Ability
    {
        public AbilityDefinition AbilityDefinition { get; }

        /// <summary>What gave it, such as one sword. Used to remove it.</summary>
        public object Source { get; }

        public float RemainingCooldown { get; internal set; }

        internal Ability(AbilityDefinition abilityDefinition, object source)
        {
            AbilityDefinition = abilityDefinition;
            Source = source;
        }

        internal Ability Copy() =>
            new Ability(AbilityDefinition, Source) { RemainingCooldown = RemainingCooldown };
    }
}
