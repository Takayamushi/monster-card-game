using System;
using System.Linq;

namespace Game.Data
{
    /// <summary>What monster, equipment and ability cards share.</summary>
    public abstract class CardDefinition : DataDefinition
    {
        public int manaCost;

        /// <summary>What the card does, in the order the effects happen.</summary>
        public CardEffectEntry[] cardEffects = Array.Empty<CardEffectEntry>();

        /// <summary>How far from the hero the card can be used. 0 for cards without such a range.</summary>
        public virtual int RangeFromHero => 0;

        /// <summary>The card's text, built from its effects.</summary>
        public string BuildDescription() => string.Join(". ", cardEffects.Select(entry =>
            entry.effect.Describe(entry.effectAmount, entry.durationInTurns, RangeFromHero)));
    }
}
