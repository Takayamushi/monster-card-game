using System.Collections.Generic;
using System.Linq;
using SharedEngine.Abilities;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>
    /// Fills a card's abilities and effects from its rows. Those it already has are filled again, so an unchanged
    /// card keeps the same objects.
    /// </summary>
    public static class CardAbilityAssets
    {
        private const string SummonScriptName = "Summon creature";
        private const string EquipScriptName = "Equip item";

        /// <summary>Playing a monster card summons its creature. It needs no row.</summary>
        public static CardAbilityDefinition[] Summon(CardAbilityDefinition[] existing, AssetLinks links)
        {
            var cardAbility = Reused(existing, 0, SummonScriptName, links.AbilityScripts[SummonScriptName]);
            cardAbility.abilityEffects = System.Array.Empty<AbilityEffect>();
            return new[] { cardAbility };
        }

        /// <summary>One ability for each row, in order.</summary>
        public static CardAbilityDefinition[] OnePerRow(CardAbilityDefinition[] existing, List<CardEffectRow> rows,
            int rangeFromHero, AssetLinks links) => rows.Select((row, index) =>
        {
            var effect = row.Effect;
            var cardAbility = Reused(existing, index, effect.Name, links.AbilityScripts[effect.Script.ScriptName]);
            cardAbility.description = Describe(row, rangeFromHero);
            var changesStats = effect.StatDefinition != null;
            cardAbility.abilityEffects = changesStats
                ? new[] { Effect(cardAbility.abilityEffects, 0, row) }
                : System.Array.Empty<AbilityEffect>();
            cardAbility.effectAmount = changesStats ? 0 : row.EffectAmount;
            cardAbility.durationInTurns = changesStats ? 0 : row.DurationInTurns;
            return cardAbility;
        }).ToArray();

        /// <summary>All rows of an equipment card are effects of its one ability.</summary>
        public static CardAbilityDefinition[] Equip(CardAbilityDefinition[] existing, List<CardEffectRow> rows,
            AssetLinks links)
        {
            var cardAbility = Reused(existing, 0, EquipScriptName, links.AbilityScripts[EquipScriptName]);
            cardAbility.description = string.Join(". ", rows.Select(row => Describe(row, 0)));
            var existingEffects = cardAbility.abilityEffects;
            cardAbility.abilityEffects = rows.Select((row, index) => Effect(existingEffects, index, row)).ToArray();
            return new[] { cardAbility };
        }

        /// <summary>The row's template filled with the card's numbers. {bonus} is the amount with its sign.</summary>
        private static string Describe(CardEffectRow row, int rangeFromHero) => row.Effect.Description
            .Replace("{amount}", row.EffectAmount.ToString())
            .Replace("{bonus}", row.EffectAmount.ToString("+0;-0"))
            .Replace("{turns}", row.DurationInTurns.ToString())
            .Replace("{range}", rangeFromHero.ToString());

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

        private static AbilityEffect Effect(AbilityEffect[] existing, int index, CardEffectRow row)
        {
            var abilityEffect = index < existing.Length && existing[index] != null
                ? existing[index]
                : ScriptableObject.CreateInstance<AbilityEffect>();
            var effect = row.Effect;
            abilityEffect.name = effect.Name;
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
