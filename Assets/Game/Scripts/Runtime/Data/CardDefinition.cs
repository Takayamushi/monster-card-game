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

        /// <summary>What playing the card does, in the order it happens.</summary>
        public CardAbilityDefinition[] cardAbilities = Array.Empty<CardAbilityDefinition>();

        /// <summary>Copies the player owns at the start of the story. A card with 0 is crafted.</summary>
        public int defaultCopies;

        public CardStatus status;

        /// <summary>What the card does, in order. Its abilities and text are built from this.</summary>
        public CardEffectEntry[] effects = Array.Empty<CardEffectEntry>();

        public abstract CardType CardType { get; }

        /// <summary>How far from the hero the card can be used. 0 for cards without such a range.</summary>
        public int RangeFromHero => cardStatSet.StartingValueOf(StatReferences.Load().rangeFromHero);

        public int ManaCost => cardStatSet.StartingValueOf(StatReferences.Load().manaCost);

        public virtual IEnumerable<StatSet> StatSets => new[] { cardStatSet };

        /// <summary>Every ability saved with the card.</summary>
        public virtual IEnumerable<CardAbilityDefinition> AllAbilities => cardAbilities;

        /// <summary>The card's text, built from its abilities.</summary>
        public string BuildDescription() => string.Join(". ", AllAbilities
            .Select(cardAbility => cardAbility.description)
            .Where(description => !string.IsNullOrEmpty(description)));
    }
}
