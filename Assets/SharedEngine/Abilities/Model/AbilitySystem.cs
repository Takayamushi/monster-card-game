using System;
using System.Collections.Generic;
using System.Linq;
using SharedEngine.Stats;

namespace SharedEngine.Abilities
{
    /// <summary>The abilities and running effects of one owner.</summary>
    public sealed class AbilitySystem
    {
        // Time passed in small steps does not add up exactly, so this much left counts as none.
        private const float TimeTolerance = 0.0001f;

        private readonly List<Ability> abilities = new List<Ability>();
        private readonly List<ActiveAbilityEffect> activeEffects = new List<ActiveAbilityEffect>();

        public StatCollection StatCollection { get; }
        public IReadOnlyList<Ability> Abilities => abilities;
        public IReadOnlyList<ActiveAbilityEffect> ActiveEffects => activeEffects;

        /// <summary>A lasting effect started. A copy starts with no listeners.</summary>
        public event Action<ActiveAbilityEffect> EffectStarted;

        /// <summary>A lasting effect ran out or was removed.</summary>
        public event Action<ActiveAbilityEffect> EffectEnded;

        public AbilitySystem(StatCollection statCollection)
        {
            StatCollection = statCollection ?? throw new ArgumentNullException(nameof(statCollection));
        }

        public Ability AddAbility(AbilityDefinition abilityDefinition, object source)
        {
            if (abilityDefinition == null) throw new ArgumentNullException(nameof(abilityDefinition));
            if (source == null) throw new ArgumentNullException(nameof(source));
            abilityDefinition.CheckForMistakes();

            var ability = new Ability(abilityDefinition, source);
            abilities.Add(ability);
            return ability;
        }

        public void RemoveAbilitiesFrom(object source) => abilities.RemoveAll(ability => ability.Source.Equals(source));

        /// <summary>Whether the ability can be used like this now. Changes nothing.</summary>
        public AbilityRefusal CheckActivation(Ability ability, AbilityContext abilityContext)
        {
            if (ability == null) throw new ArgumentNullException(nameof(ability));
            if (abilityContext == null) throw new ArgumentNullException(nameof(abilityContext));
            if (abilityContext.Owner.AbilitySystem != this)
                throw new ArgumentException("The context's owner does not have this ability system.");

            if (!abilities.Contains(ability)) return AbilityRefusal.AbilityNotOwned;
            ability.AbilityDefinition.CheckForMistakes();
            if (ability.RemainingCooldown > 0) return AbilityRefusal.OnCooldown;
            if (!CanPay(ability.AbilityDefinition.abilityCosts)) return AbilityRefusal.CostNotCovered;
            return ability.AbilityDefinition.abilityScript.CanExecute(ability, abilityContext)
                ? AbilityRefusal.None
                : AbilityRefusal.RefusedByScript;
        }

        /// <summary>Pays the costs, starts the cooldown and runs the script, unless refused.</summary>
        public AbilityRefusal Activate(Ability ability, AbilityContext abilityContext)
        {
            AbilityRefusal abilityRefusal = CheckActivation(ability, abilityContext);
            if (abilityRefusal != AbilityRefusal.None) return abilityRefusal;

            AbilityDefinition abilityDefinition = ability.AbilityDefinition;
            StatBaseValueChanges.Apply(StatCollection, abilityDefinition.abilityCosts.Select(abilityCost =>
                new AbilityEffectModifier(abilityCost.statDefinition, StatModifierOperation.Add, -abilityCost.amount)));
            ability.RemainingCooldown = abilityDefinition.cooldownDuration;
            abilityDefinition.abilityScript.Execute(ability, abilityContext);
            return AbilityRefusal.None;
        }

        public bool HasStatsFor(AbilityEffect abilityEffect) => abilityEffect.modifiers.All(modifier =>
            modifier.statDefinition != null && StatCollection.HasStat(modifier.statDefinition));

        /// <summary>Every amount is multiplied by the multiplier, for amounts only known during play.</summary>
        public void ApplyEffect(AbilityEffect abilityEffect, object source, float amountMultiplier = 1) =>
            ApplyEffect(abilityEffect, source, modifier => modifier.amount * amountMultiplier);

        /// <summary>
        /// The game gives each modifier's amount, for one that depends on who the effect lands on. It is asked once
        /// per modifier, before anything changes.
        /// </summary>
        public void ApplyEffect(AbilityEffect abilityEffect, object source,
            Func<AbilityEffectModifier, float> amountOf)
        {
            if (abilityEffect == null) throw new ArgumentNullException(nameof(abilityEffect));
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (amountOf == null) throw new ArgumentNullException(nameof(amountOf));
            abilityEffect.CheckForMistakes();
            foreach (AbilityEffectModifier modifier in abilityEffect.modifiers)
                if (!StatCollection.HasStat(modifier.statDefinition))
                    throw new ArgumentException($"The effect '{abilityEffect.name}' changes the stat " +
                                                $"'{modifier.statDefinition.name}', which the owner lacks.");

            AbilityEffectModifier[] appliedModifiers = abilityEffect.modifiers.Select(modifier =>
                new AbilityEffectModifier(modifier.statDefinition, modifier.operation, amountOf(modifier))).ToArray();

            if (abilityEffect.durationType == AbilityEffectDurationType.Instant)
            {
                StatBaseValueChanges.Apply(StatCollection, appliedModifiers);
                return;
            }

            float remainingDuration = abilityEffect.durationType == AbilityEffectDurationType.Timed
                ? abilityEffect.duration
                : float.PositiveInfinity;
            var activeEffect = new ActiveAbilityEffect(abilityEffect, source, remainingDuration);
            activeEffects.Add(activeEffect);
            StatCollection.AddModifiers(appliedModifiers.Select(modifier =>
                new StatModifier(modifier.statDefinition, modifier.operation, modifier.amount,
                    activeEffect.ModifierSource)).ToArray());
            EffectStarted?.Invoke(activeEffect);
        }

        public void RemoveEffectsFrom(object source) =>
            EndEffects(activeEffects.FindAll(activeEffect => activeEffect.Source.Equals(source)));

        /// <summary>Counts down cooldowns and timed effects. The game decides what one unit of time is.</summary>
        public void AdvanceTime(float elapsedTime)
        {
            if (!(elapsedTime >= 0)) throw new ArgumentOutOfRangeException(nameof(elapsedTime));

            foreach (Ability ability in abilities)
                ability.RemainingCooldown = CountDown(ability.RemainingCooldown, elapsedTime);
            foreach (ActiveAbilityEffect activeEffect in activeEffects)
                activeEffect.RemainingDuration = CountDown(activeEffect.RemainingDuration, elapsedTime);
            EndEffects(activeEffects.FindAll(activeEffect => activeEffect.RemainingDuration <= 0));
        }

        /// <summary>A separate ability system on stats that have already been copied.</summary>
        public AbilitySystem Copy(StatCollection copiedStatCollection)
        {
            if (copiedStatCollection == StatCollection)
                throw new ArgumentException("A copy needs its own stats.", nameof(copiedStatCollection));

            var copy = new AbilitySystem(copiedStatCollection);
            copy.abilities.AddRange(abilities.Select(ability => ability.Copy()));
            copy.activeEffects.AddRange(activeEffects.Select(activeEffect => activeEffect.Copy()));
            return copy;
        }

        private bool CanPay(AbilityCost[] abilityCosts)
        {
            foreach (var costsOfStat in abilityCosts.GroupBy(abilityCost => abilityCost.statDefinition))
            {
                // A bonus cannot be spent, and neither can what a penalty has taken away for now.
                float affordableValue = Math.Min(StatCollection.GetBaseValue(costsOfStat.Key),
                    StatCollection.GetCurrentValue(costsOfStat.Key));
                if (affordableValue < costsOfStat.Sum(abilityCost => abilityCost.amount)) return false;
            }
            return true;
        }

        private static float CountDown(float remainingTime, float elapsedTime)
        {
            float timeLeft = remainingTime - elapsedTime;
            return timeLeft > TimeTolerance ? timeLeft : 0;
        }

        // All modifiers go at once, so effects ending together never leave a half-finished state.
        private void EndEffects(List<ActiveAbilityEffect> endedEffects)
        {
            if (endedEffects.Count == 0) return;

            activeEffects.RemoveAll(endedEffects.Contains);
            StatCollection.RemoveModifiersFromAll(
                endedEffects.Select(activeEffect => activeEffect.ModifierSource).ToArray());
            foreach (ActiveAbilityEffect endedEffect in endedEffects) EffectEnded?.Invoke(endedEffect);
        }
    }
}
