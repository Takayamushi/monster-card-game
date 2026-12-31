using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using SharedEngine.Abilities;
using SharedEngine.Stats;
using UnityEditor;
using UnityEngine;

namespace Game.Cards.Editor
{
    /// <summary>
    /// Changes to cards and effects, each of which can be undone. Values out of range are brought into it, and the
    /// abilities of the cards concerned are built again.
    /// </summary>
    public class CardEdits
    {
        private readonly CardCatalog catalog;

        public CardEdits(CardCatalog catalog) => this.catalog = catalog;

        public void SetName(CardDefinition card, string name) => Change(card, () => card.displayName = name.Trim());

        public void SetNumber(CardDefinition card, CardField field, int value) => Change(card, () =>
        {
            var statReferences = StatReferences.Load();
            switch (field)
            {
                case CardField.ManaCost:
                    card.cardStatSet.SetStartingValue(statReferences.manaCost, Math.Max(0, value));
                    break;
                case CardField.RangeFromHero:
                    card.cardStatSet.SetStartingValue(statReferences.rangeFromHero, Math.Max(0, value));
                    break;
                case CardField.DefaultCopies:
                    card.defaultCopies = Mathf.Clamp(value, 0, catalog.CopyLimit(card.CardType));
                    break;
                default:
                    SetCreatureNumber((MonsterCard)card, field, value);
                    break;
            }
        });

        public void SetStatus(CardDefinition card, CardStatus status) => Change(card, () => card.status = status);

        public void SetTarget(AbilityCard card, AllowedTarget target) =>
            Change(card, () => card.allowedTarget = target);

        public void SetBehaviour(MonsterCard card, BehaviourDefinition behaviour) =>
            Change(card, () => card.behaviour = behaviour);

        public void AddKeyword(MonsterCard card, KeywordDefinition keyword) =>
            Change(card, () => card.keywords = card.keywords.Append(keyword).ToArray());

        public void SetKeyword(MonsterCard card, int index, KeywordDefinition keyword) =>
            Change(card, () => card.keywords[index] = keyword);

        public void RemoveKeyword(MonsterCard card, int index) => Change(card, () =>
            card.keywords = card.keywords.Where((_, keywordIndex) => keywordIndex != index).ToArray());

        public void AddEffect(CardDefinition card, CardEffectDefinition effect) => Change(card, () =>
            card.effects = card.effects.Append(NewEntry(effect)).ToArray());

        public void SetEffect(CardDefinition card, int index, CardEffectDefinition effect) => Change(card, () =>
        {
            var entry = card.effects[index];
            var fresh = NewEntry(effect);
            entry.effect = effect;
            entry.effectAmount = effect.UsesAmount && entry.effectAmount != 0 ? entry.effectAmount : fresh.effectAmount;
            entry.durationInTurns =
                effect.UsesDuration && entry.durationInTurns > 0 ? entry.durationInTurns : fresh.durationInTurns;
        });

        public void SetAmount(CardDefinition card, int index, int amount) => Change(card, () =>
        {
            var entry = card.effects[index];
            var minimum = entry.effect.MinimumAmount;
            if (amount != 0)
            {
                entry.effectAmount = Math.Max(minimum, amount);
            }
        });

        public void SetTurns(CardDefinition card, int index, int turns) =>
            Change(card, () => card.effects[index].durationInTurns = Math.Max(1, turns));

        public void RemoveEffect(CardDefinition card, int index) => Change(card, () =>
            card.effects = card.effects.Where((_, entryIndex) => entryIndex != index).ToArray());

        public void MoveEffect(CardDefinition card, int from, int to)
        {
            if (from == to || to < 0 || to >= card.effects.Length)
            {
                return;
            }

            Change(card, () =>
            {
                var entries = card.effects.ToList();
                var entry = entries[from];
                entries.RemoveAt(from);
                entries.Insert(to, entry);
                card.effects = entries.ToArray();
            });
        }

        public void SetName(CardEffectDefinition effect, string name) =>
            Change(effect, () => effect.displayName = name.Trim());

        public void SetCardType(CardEffectDefinition effect, CardType cardType) =>
            Change(effect, () => effect.cardType = cardType);

        public void SetScript(CardEffectDefinition effect, CardAbilityScript abilityScript) =>
            Change(effect, () => effect.abilityScript = abilityScript);

        public void SetStat(CardEffectDefinition effect, StatDefinition statDefinition) =>
            Change(effect, () => effect.statDefinition = statDefinition);

        public void SetStatChange(CardEffectDefinition effect, StatChangeType statChange) =>
            Change(effect, () => effect.statChange = statChange);

        public void SetDuration(CardEffectDefinition effect, AbilityEffectDurationType durationType) =>
            Change(effect, () => effect.durationType = durationType);

        public void SetText(CardEffectDefinition effect, string text) =>
            Change(effect, () => effect.description = text);

        private static CardEffectEntry NewEntry(CardEffectDefinition effect) => new CardEffectEntry
        {
            effect = effect,
            effectAmount = effect.UsesAmount ? 1 : 0,
            durationInTurns = effect.UsesDuration ? 1 : 0
        };

        private static void SetCreatureNumber(MonsterCard card, CardField field, int value)
        {
            var statReferences = StatReferences.Load();
            var statSet = card.creatureStatSet;
            switch (field)
            {
                case CardField.Health:
                    statSet.SetStartingValue(statReferences.maximumHealth, Math.Max(1, value));
                    statSet.SetStartingValue(statReferences.health, Math.Max(1, value));
                    break;
                case CardField.Attack:
                    statSet.SetStartingValue(statReferences.attackDamage, Math.Max(0, value));
                    break;
                case CardField.Move:
                    statSet.SetStartingValue(statReferences.moveDistance, Math.Max(0, value));
                    break;
                case CardField.AttackRange:
                    statSet.SetStartingValue(statReferences.attackRange, Math.Max(1, value));
                    break;
                case CardField.Speed:
                    statSet.SetStartingValue(statReferences.speed, Math.Max(0, value));
                    break;
                default:
                    throw new ArgumentException($"{field} is not a number of a card.");
            }
        }

        private void Change(CardDefinition card, Action change)
        {
            // Abilities are not recorded: they are built again from the card, also after an undo.
            var recorded = new List<UnityEngine.Object> { card };
            recorded.AddRange(card.StatSets.Where(statSet => statSet != null));
            Undo.RegisterCompleteObjectUndo(recorded.ToArray(), "Edit card");
            change();
            foreach (var changed in recorded)
            {
                EditorUtility.SetDirty(changed);
            }

            catalog.Refresh(card);
        }

        private void Change(CardEffectDefinition effect, Action change)
        {
            Undo.RegisterCompleteObjectUndo(effect, "Edit effect");
            change();
            CardEffectRules.Fit(effect, catalog.AbilityScripts.Values.OrderBy(script => script.name));
            EditorUtility.SetDirty(effect);
            CardCatalog.MatchFileName(effect);
            catalog.RefreshCardsUsing(effect);
        }
    }
}
