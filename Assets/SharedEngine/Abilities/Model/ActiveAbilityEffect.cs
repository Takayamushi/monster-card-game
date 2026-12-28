namespace SharedEngine.Abilities
{
    /// <summary>A Timed or UntilRemoved effect now on an owner.</summary>
    public sealed class ActiveAbilityEffect
    {
        public AbilityEffect AbilityEffect { get; }
        public object Source { get; }

        /// <summary>Positive infinity for an UntilRemoved effect.</summary>
        public float RemainingDuration { get; internal set; }

        // The source of this effect's stat modifiers, so that it ends on its own. It never changes,
        // so a copy shares it with the modifiers in the copied stats.
        internal object ModifierSource { get; }

        internal ActiveAbilityEffect(AbilityEffect abilityEffect, object source, float remainingDuration)
            : this(abilityEffect, source, remainingDuration, new object())
        {
        }

        private ActiveAbilityEffect(AbilityEffect abilityEffect, object source, float remainingDuration,
            object modifierSource)
        {
            AbilityEffect = abilityEffect;
            Source = source;
            RemainingDuration = remainingDuration;
            ModifierSource = modifierSource;
        }

        internal ActiveAbilityEffect Copy() =>
            new ActiveAbilityEffect(AbilityEffect, Source, RemainingDuration, ModifierSource);
    }
}
