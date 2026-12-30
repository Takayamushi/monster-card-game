using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Game.Data;
using SharedEngine.Abilities;
using SharedEngine.Stats;

namespace Game.Cards.Editor
{
    /// <summary>Which scripts, stats, changes and lengths an effect for each card type can use.</summary>
    public static class CardEffectRules
    {
        private const string SummonScriptName = "Summon creature";
        private const string EquipScriptName = "Equip item";
        private const string ChangeStatsScriptName = "Change stats";

        public static readonly string[] Blanks = { "{amount}", "{bonus}", "{turns}", "{range}" };

        public static bool CanUse(CardType cardType, CardAbilityScript abilityScript)
        {
            var scriptName = abilityScript == null
                ? null
                : abilityScript.GetType().GetCustomAttribute<CardScriptAttribute>()?.ScriptName;
            return scriptName != null && cardType switch
            {
                // A creature's own ability is only used to heal so far.
                CardType.Monster => scriptName == ChangeStatsScriptName,
                CardType.Equipment => scriptName == EquipScriptName,
                _ => scriptName != EquipScriptName && scriptName != SummonScriptName
            };
        }

        public static List<StatDefinition> Stats(CardType cardType)
        {
            var statReferences = StatReferences.Load();
            if (cardType == CardType.Monster)
            {
                return new List<StatDefinition> { statReferences.health };
            }

            return new List<StatDefinition>
            {
                statReferences.maximumHealth, statReferences.health, statReferences.attackDamage,
                statReferences.moveDistance, statReferences.attackRange, statReferences.blockedDamage
            };
        }

        public static List<StatChangeType> Changes(CardType cardType) => cardType == CardType.Monster
            ? new List<StatChangeType> { StatChangeType.Add }
            : new List<StatChangeType> { StatChangeType.Add, StatChangeType.Subtract, StatChangeType.SetToZero };

        /// <summary>Health only changes at once, and only equipment lasts while held.</summary>
        public static List<AbilityEffectDurationType> Durations(CardType cardType, StatDefinition statDefinition)
        {
            if (cardType == CardType.Equipment)
            {
                return statDefinition == StatReferences.Load().health
                    ? new List<AbilityEffectDurationType>()
                    : new List<AbilityEffectDurationType> { AbilityEffectDurationType.UntilRemoved };
            }

            var durations = new List<AbilityEffectDurationType> { AbilityEffectDurationType.Instant };
            if (cardType == CardType.Ability && statDefinition != StatReferences.Load().health)
            {
                durations.Add(AbilityEffectDurationType.Timed);
            }

            return durations;
        }

        /// <summary>Brings the values that depend on another choice back to what is allowed.</summary>
        public static void Fit(CardEffectDefinition effect, IEnumerable<CardAbilityScript> abilityScripts)
        {
            if (!CanUse(effect.cardType, effect.abilityScript))
            {
                effect.abilityScript = abilityScripts.FirstOrDefault(script => CanUse(effect.cardType, script));
            }

            if (!effect.ChangesStats)
            {
                effect.statDefinition = null;
                effect.statChange = StatChangeType.Add;
                effect.durationType = AbilityEffectDurationType.Instant;
                return;
            }

            var stats = Stats(effect.cardType);
            if (!stats.Contains(effect.statDefinition))
            {
                // Equipment cannot hold health, so it starts on the maximum.
                effect.statDefinition = stats[0];
            }

            if (effect.cardType == CardType.Equipment && effect.statDefinition == StatReferences.Load().health)
            {
                effect.statDefinition = StatReferences.Load().maximumHealth;
            }

            if (!Changes(effect.cardType).Contains(effect.statChange))
            {
                effect.statChange = StatChangeType.Add;
            }

            var durations = Durations(effect.cardType, effect.statDefinition);
            if (!durations.Contains(effect.durationType))
            {
                effect.durationType = durations[0];
            }
        }

        public static bool CanInsert(CardEffectDefinition effect, string blank) => blank switch
        {
            "{amount}" or "{bonus}" => effect.UsesAmount,
            "{turns}" => effect.UsesDuration,
            "{range}" => true,
            _ => false
        };

        public static IEnumerable<CardProblem> Problems(CardEffectDefinition effect)
        {
            if (!CanUse(effect.cardType, effect.abilityScript))
            {
                yield return new CardProblem(CardField.Script, $"{CardNames.CardsThatUse(effect.cardType)} cannot "
                    + "use its script.");
                yield break;
            }

            if (effect.ChangesStats)
            {
                if (!Stats(effect.cardType).Contains(effect.statDefinition))
                {
                    yield return new CardProblem(CardField.Stat, "Its stat is missing or not allowed.");
                }

                if (!Changes(effect.cardType).Contains(effect.statChange))
                {
                    yield return new CardProblem(CardField.Change, "Its change is not allowed.");
                }

                if (!Durations(effect.cardType, effect.statDefinition).Contains(effect.durationType))
                {
                    yield return new CardProblem(CardField.Lasts, "How long it lasts is not allowed.");
                }
            }

            foreach (Match blank in Regex.Matches(effect.description ?? "", @"\{[^}]*\}"))
            {
                if (!CanInsert(effect, blank.Value))
                {
                    yield return new CardProblem(CardField.Text, $"Its text cannot use {blank.Value}.");
                }
            }
        }
    }
}
