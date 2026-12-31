using System.Reflection;
using SharedEngine.Abilities;
using SharedEngine.Stats;

namespace Game.Data
{
    /// <summary>An effect cards are made of, such as Damage. Made in the Card Editor.</summary>
    public class CardEffectDefinition : DataDefinition
    {
        /// <summary>The only type of card that can have it.</summary>
        public CardType cardType;

        public CardAbilityScript abilityScript;

        /// <summary>Only for a script that changes stats, as are the change and how long it lasts.</summary>
        public StatDefinition statDefinition;

        public StatChangeType statChange;
        public AbilityEffectDurationType durationType;

        /// <summary>The text on the card: {amount}, {bonus}, {turns} and {range} stand for the card's numbers.</summary>
        public string description;

        public CardScriptAttribute Script =>
            abilityScript == null ? null : abilityScript.GetType().GetCustomAttribute<CardScriptAttribute>();

        public bool ChangesStats => Script?.ChangesStats ?? false;

        /// <summary>Whether each card gives it an amount.</summary>
        public bool UsesAmount => ChangesStats ? statChange != StatChangeType.SetToZero : Script?.UsesAmount ?? false;

        /// <summary>Whether each card gives it a number of turns.</summary>
        public bool UsesDuration =>
            ChangesStats ? durationType == AbilityEffectDurationType.Timed : Script?.UsesDuration ?? false;

        /// <summary>A bonus held by equipment can be a penalty, except for blocked damage.</summary>
        public int MinimumAmount =>
            ChangesStats && durationType == AbilityEffectDurationType.UntilRemoved
                         && statDefinition != StatReferences.Load().blockedDamage
                ? -99
                : 1;
    }
}
