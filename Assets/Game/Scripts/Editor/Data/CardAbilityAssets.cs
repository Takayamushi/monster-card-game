using System.Collections.Generic;
using System.Linq;
using SharedEngine.Abilities;
using SharedEngine.Stats;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>
    /// Builds a card's abilities and effects from its effect list. Those it already has are filled again, so an
    /// unchanged card keeps the same objects. They are named like the cards: "ABL-001-A1 Damage" is the first ability
    /// of card ABL-001 and "ABL-001-A1-E1 Damage" its first effect, so each effect is listed under its ability.
    /// </summary>
    public static class CardAbilityAssets
    {
        private const string SummonScriptName = "Summon creature";
        private const string EquipScriptName = "Equip item";

        /// <summary>Entries that are not filled in enough to work are left out.</summary>
        public static void Rebuild(CardDefinition card,
            IReadOnlyDictionary<string, CardAbilityScript> abilityScripts)
        {
            var entries = card.effects
                .Where(entry => entry.effect != null && entry.effect.abilityScript != null
                    && (!entry.effect.ChangesStats || entry.effect.statDefinition != null))
                .ToList();
            switch (card)
            {
                case MonsterCard monster:
                    monster.cardAbilities = Summon(monster.cardAbilities, card.id, abilityScripts);
                    monster.creatureAbilities = OnePerEntry(monster.creatureAbilities, entries, 0, card.id,
                        monster.cardAbilities.Length + 1);
                    break;
                case EquipmentCard:
                    card.cardAbilities = Equip(card.cardAbilities, entries, card.id, abilityScripts);
                    break;
                default:
                    card.cardAbilities =
                        OnePerEntry(card.cardAbilities, entries, card.RangeFromHero, card.id, 1);
                    break;
            }
        }

        /// <summary>Playing a monster card summons its creature. It needs no effect.</summary>
        private static CardAbilityDefinition[] Summon(CardAbilityDefinition[] existing, string cardId,
            IReadOnlyDictionary<string, CardAbilityScript> abilityScripts)
        {
            var cardAbility = Reused(existing, 0, AbilityName(cardId, 1, SummonScriptName),
                abilityScripts[SummonScriptName]);
            cardAbility.abilityEffects = System.Array.Empty<AbilityEffect>();
            return new[] { cardAbility };
        }

        /// <summary>One ability for each entry, in order, numbered from the first number the card has free.</summary>
        private static CardAbilityDefinition[] OnePerEntry(CardAbilityDefinition[] existing,
            List<CardEffectEntry> entries, int rangeFromHero, string cardId, int firstNumber) => entries
            .Select((entry, index) =>
            {
                var effect = entry.effect;
                var cardAbility = Reused(existing, index,
                    AbilityName(cardId, firstNumber + index, effect.displayName), effect.abilityScript);
                cardAbility.description = Describe(entry, rangeFromHero);
                var changesStats = effect.ChangesStats;
                cardAbility.abilityEffects = changesStats
                    ? new[] { Effect(cardAbility, cardAbility.abilityEffects, 0, entry) }
                    : System.Array.Empty<AbilityEffect>();
                cardAbility.effectAmount = changesStats || !effect.UsesAmount ? 0 : entry.effectAmount;
                cardAbility.durationInTurns = changesStats || !effect.UsesDuration ? 0 : entry.durationInTurns;
                return cardAbility;
            }).ToArray();

        /// <summary>All entries of an equipment card are effects of its one ability.</summary>
        private static CardAbilityDefinition[] Equip(CardAbilityDefinition[] existing, List<CardEffectEntry> entries,
            string cardId, IReadOnlyDictionary<string, CardAbilityScript> abilityScripts)
        {
            var cardAbility = Reused(existing, 0, AbilityName(cardId, 1, EquipScriptName),
                abilityScripts[EquipScriptName]);
            cardAbility.description = string.Join(". ", entries.Select(entry => Describe(entry, 0)));
            var existingEffects = cardAbility.abilityEffects;
            cardAbility.abilityEffects = entries
                .Select((entry, index) => Effect(cardAbility, existingEffects, index, entry))
                .ToArray();
            return new[] { cardAbility };
        }

        /// <summary>The effect's text filled with the card's numbers. {bonus} is the amount with its sign.</summary>
        public static string Describe(CardEffectEntry entry, int rangeFromHero) => (entry.effect.description ?? "")
            .Replace("{amount}", entry.effectAmount.ToString())
            .Replace("{bonus}", entry.effectAmount.ToString("+0;-0"))
            .Replace("{turns}", entry.durationInTurns.ToString())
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
            CardEffectEntry entry)
        {
            var abilityEffect = index < existing.Length && existing[index] != null
                ? existing[index]
                : ScriptableObject.CreateInstance<AbilityEffect>();
            var effect = entry.effect;
            var abilityNumber = cardAbility.name.Split(' ')[0];
            abilityEffect.name = $"{abilityNumber}-E{index + 1} {effect.displayName}";
            abilityEffect.durationType = effect.durationType;
            abilityEffect.duration = effect.UsesDuration ? entry.durationInTurns : 0;
            var operation = effect.statChange == StatChangeType.SetToZero
                ? StatModifierOperation.Override
                : StatModifierOperation.Add;
            var amount = effect.UsesAmount ? entry.effectAmount : 0;
            abilityEffect.modifiers = new[]
            {
                new AbilityEffectModifier(effect.statDefinition, operation,
                    effect.statChange == StatChangeType.Subtract ? -amount : amount)
            };
            return abilityEffect;
        }
    }
}
