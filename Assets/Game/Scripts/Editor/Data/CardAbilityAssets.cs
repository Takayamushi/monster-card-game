using System.Collections.Generic;
using System.Linq;
using SharedEngine.Abilities;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>
    /// Fills a card's abilities and effects from its rows. Those it already has are filled again, so an unchanged
    /// card keeps the same objects. They are named like the cards: "ABL-001-A1 Damage" is the first ability of card
    /// ABL-001 and "ABL-001-A1-E1 Damage" its first effect, so each effect is listed under its ability.
    /// </summary>
    public static class CardAbilityAssets
    {
        private const string SummonScriptName = "Summon creature";
        private const string EquipScriptName = "Equip item";

        /// <summary>Playing a monster card summons its creature. It needs no row.</summary>
        public static CardAbilityDefinition[] Summon(CardAbilityDefinition[] existing, string cardId,
            AssetLinks links)
        {
            var cardAbility = Reused(existing, 0, AbilityName(cardId, 1, SummonScriptName),
                links.AbilityScripts[SummonScriptName]);
            cardAbility.abilityEffects = System.Array.Empty<AbilityEffect>();
            return new[] { cardAbility };
        }

        /// <summary>One ability for each row, in order, numbered from the first number the card has free.</summary>
        public static CardAbilityDefinition[] OnePerRow(CardAbilityDefinition[] existing, List<CardEffectRow> rows,
            int rangeFromHero, string cardId, int firstNumber, AssetLinks links) => rows.Select((row, index) =>
        {
            var effect = row.Effect;
            var cardAbility = Reused(existing, index, AbilityName(cardId, firstNumber + index, effect.Name),
                links.AbilityScripts[effect.Script.ScriptName]);
            cardAbility.description = Describe(row, rangeFromHero);
            var changesStats = effect.StatDefinition != null;
            cardAbility.abilityEffects = changesStats
                ? new[] { Effect(cardAbility, cardAbility.abilityEffects, 0, row) }
                : System.Array.Empty<AbilityEffect>();
            cardAbility.effectAmount = changesStats ? 0 : row.EffectAmount;
            cardAbility.durationInTurns = changesStats ? 0 : row.DurationInTurns;
            return cardAbility;
        }).ToArray();

        /// <summary>All rows of an equipment card are effects of its one ability.</summary>
        public static CardAbilityDefinition[] Equip(CardAbilityDefinition[] existing, List<CardEffectRow> rows,
            string cardId, AssetLinks links)
        {
            var cardAbility = Reused(existing, 0, AbilityName(cardId, 1, EquipScriptName),
                links.AbilityScripts[EquipScriptName]);
            cardAbility.description = string.Join(". ", rows.Select(row => Describe(row, 0)));
            var existingEffects = cardAbility.abilityEffects;
            cardAbility.abilityEffects = rows
                .Select((row, index) => Effect(cardAbility, existingEffects, index, row))
                .ToArray();
            return new[] { cardAbility };
        }

        /// <summary>The row's template filled with the card's numbers. {bonus} is the amount with its sign.</summary>
        private static string Describe(CardEffectRow row, int rangeFromHero) => row.Effect.Description
            .Replace("{amount}", row.EffectAmount.ToString())
            .Replace("{bonus}", row.EffectAmount.ToString("+0;-0"))
            .Replace("{turns}", row.DurationInTurns.ToString())
            .Replace("{range}", rangeFromHero.ToString());

        private static string AbilityName(string cardId, int number, string name) => $"{cardId}-A{number} {name}";

        private static CardAbilityDefinition Reused(CardAbilityDefinition[] existing, int index, string name,
            CardAbilityScript abilityScript)
        {
            var cardAbility = index < existing.Length && existing[index] != null
                ? existing[index]
                : ScriptableObject.CreateInstance<CardAbilityDefinition>();
            cardAbility.name = name;
            cardAbility.abilityScript = abilityScript;
            cardAbility.description = "";
            cardAbility.effectAmount = 0;
            cardAbility.durationInTurns = 0;
            return cardAbility;
        }

        private static AbilityEffect Effect(CardAbilityDefinition cardAbility, AbilityEffect[] existing, int index,
            CardEffectRow row)
        {
            var abilityEffect = index < existing.Length && existing[index] != null
                ? existing[index]
                : ScriptableObject.CreateInstance<AbilityEffect>();
            var effect = row.Effect;
            var abilityNumber = cardAbility.name.Split(' ')[0];
            abilityEffect.name = $"{abilityNumber}-E{index + 1} {effect.Name}";
            abilityEffect.durationType = effect.DurationType;
            abilityEffect.duration =
                effect.DurationType == AbilityEffectDurationType.Timed ? row.DurationInTurns : 0;
            abilityEffect.modifiers = new[]
            {
                new AbilityEffectModifier(effect.StatDefinition, effect.Operation,
                    effect.AmountSign * row.EffectAmount)
            };
            return abilityEffect;
        }
    }
}
