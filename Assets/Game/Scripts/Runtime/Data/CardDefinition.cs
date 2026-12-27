using System;
using System.Collections.Generic;
using System.Linq;
using SharedEngine.Stats;

namespace Game.Data
{
    /// <summary>What monster, equipment and ability cards share.</summary>
    public abstract class CardDefinition : DataDefinition, IStatSetOwner
    {
        /// <summary>Mana cost and range from hero.</summary>
        public StatSet cardStatSet;

        /// <summary>What the card does, in the order the effects happen.</summary>
        public CardEffectEntry[] cardEffects = Array.Empty<CardEffectEntry>();

        /// <summary>How far from the hero the card can be used. 0 for cards without such a range.</summary>
        public int RangeFromHero => cardStatSet.StartingValueOf(CombatStatDefinitions.Load().rangeFromHero);

        public int ManaCost => cardStatSet.StartingValueOf(CombatStatDefinitions.Load().manaCost);

        public virtual IEnumerable<StatSet> StatSets => new[] { cardStatSet };

        /// <summary>The card's text, built from its effects.</summary>
        public string BuildDescription() => string.Join(". ", cardEffects.Select(entry =>
            entry.effect.Describe(entry.effectAmount, entry.durationInTurns, RangeFromHero)));
    }
}
