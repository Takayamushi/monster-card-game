using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>The fields of the selected card.</summary>
    public class CardDetailView
    {
        private const string HiddenClass = "card-editor__hidden";

        private static readonly CardStatus[] Statuses = (CardStatus[])Enum.GetValues(typeof(CardStatus));
        private static readonly AllowedTarget[] Targets = (AllowedTarget[])Enum.GetValues(typeof(AllowedTarget));

        private readonly Dictionary<CardField, VisualElement> fields = new();
        private readonly Label copiesHint;
        private readonly Label behaviourHint;
        private readonly VisualElement effectRows;
        private readonly Button addEffect;
        private readonly Label orderHint;
        private readonly List<CardEffectRowView> rows = new();
        private readonly VisualElement keywordRows;
        private readonly Button addKeyword;
        private readonly List<CardKeywordRowView> shownKeywords = new();
        private CardCatalog catalog;
        private CardDefinition shown;

        public CardDetailView(VisualElement parent)
        {
            Root = new VisualElement();
            parent.Add(Root);
            CardEditorLayouts.CloneInto(Root, "CardDetail");

            Number(CardField.ManaCost, "mana-cost");
            Number(CardField.DefaultCopies, "copies");
            Number(CardField.RangeFromHero, "range-from-hero");
            Number(CardField.Health, "health");
            Number(CardField.Attack, "attack");
            Number(CardField.Move, "move");
            Number(CardField.AttackRange, "attack-range");
            Number(CardField.Speed, "speed");
            copiesHint = Root.Q<Label>("copies-hint");
            behaviourHint = Root.Q<Label>("behaviour-hint");
            effectRows = Root.Q("effects");
            orderHint = Root.Q<Label>("order-hint");

            Choice(CardField.Target, "target", field => TargetChanged?.Invoke(Targets[field.index]));
            Choice(CardField.Status, "status", field => StatusChanged?.Invoke(Statuses[field.index]));
            Choice(CardField.Behaviour, "behaviour",
                field => BehaviourChanged?.Invoke(catalog.Database.behaviours[field.index]));
            keywordRows = Root.Q("keywords");
            addKeyword = Root.Q<Button>("add-keyword");
            fields[CardField.Keyword] = addKeyword;
            addKeyword.clicked += () =>
            {
                var keyword = UnusedKeywords((MonsterCard)shown).FirstOrDefault();
                if (keyword != null)
                {
                    KeywordAdded?.Invoke(keyword);
                }
            };

            addEffect = Root.Q<Button>("add-effect");
            fields[CardField.Effects] = addEffect;
            addEffect.clicked += () =>
            {
                var effect = EffectsFor(shown).FirstOrDefault();
                if (effect != null)
                {
                    EffectAdded?.Invoke(effect);
                }
            };
        }

        public event Action<CardField, int> NumberChanged;
        public event Action<AllowedTarget> TargetChanged;
        public event Action<CardStatus> StatusChanged;
        public event Action<BehaviourDefinition> BehaviourChanged;
        public event Action<KeywordDefinition> KeywordAdded;
        public event Action<int, KeywordDefinition> KeywordChosen;
        public event Action<int> KeywordRemoved;
        public event Action<CardEffectDefinition> EffectAdded;
        public event Action<int, CardEffectDefinition> EffectChosen;
        public event Action<int, int> AmountChanged;
        public event Action<int, int> TurnsChanged;
        public event Action<int> EffectRemoved;

        /// <summary>From one place in the order to another.</summary>
        public event Action<int, int> EffectMoved;

        public VisualElement Root { get; }

        public void Focus(CardField field)
        {
            if (fields.TryGetValue(field, out var element))
            {
                element.Focus();
            }
        }

        public void FocusEffect(int index)
        {
            if (index >= 0 && index < rows.Count)
            {
                rows[index].Root.Focus();
            }
        }

        public void Show(CardDefinition card, CardCatalog cardCatalog)
        {
            shown = card;
            catalog = cardCatalog;
            var monster = card as MonsterCard;
            var ability = card as AbilityCard;

            SetNumber(CardField.ManaCost, card.ManaCost);
            SetNumber(CardField.DefaultCopies, card.defaultCopies);
            var copyLimit = catalog.CopyLimit(card.CardType);
            copiesHint.text = $"0 {(copyLimit == 1 ? "or" : "to")} {copyLimit}. A card with 0 is crafted";
            SetChoice(CardField.Status, Statuses.Select(CardNames.Of), Array.IndexOf(Statuses, card.status));

            Root.Q("target-row").EnableInClassList(HiddenClass, ability == null);
            Root.Q("creature").EnableInClassList(HiddenClass, monster == null);
            if (ability != null)
            {
                SetChoice(CardField.Target, Targets.Select(CardNames.Of),
                    Array.IndexOf(Targets, ability.allowedTarget));
                SetNumber(CardField.RangeFromHero, card.RangeFromHero);
            }

            if (monster != null)
            {
                var behaviours = catalog.Database.behaviours;
                SetChoice(CardField.Behaviour, behaviours.Select(behaviour => behaviour.displayName),
                    Array.IndexOf(behaviours, monster.behaviour));
                behaviourHint.text = monster.behaviour == null ? "" : monster.behaviour.description;
                ShowKeywords(monster);
                SetNumber(CardField.Health, monster.Health);
                SetNumber(CardField.Attack, monster.AttackDamage);
                SetNumber(CardField.Move, monster.MoveDistance);
                SetNumber(CardField.AttackRange, monster.AttackRange);
                SetNumber(CardField.Speed, monster.Speed);
            }

            ShowEffects(card);
        }

        private IEnumerable<KeywordDefinition> UnusedKeywords(MonsterCard monster) =>
            catalog.Database.keywords.Except(monster.keywords);

        private void ShowKeywords(MonsterCard monster)
        {
            addKeyword.SetEnabled(UnusedKeywords(monster).Any());
            while (shownKeywords.Count > monster.keywords.Length)
            {
                shownKeywords[shownKeywords.Count - 1].Root.RemoveFromHierarchy();
                shownKeywords.RemoveAt(shownKeywords.Count - 1);
            }

            while (shownKeywords.Count < monster.keywords.Length)
            {
                shownKeywords.Add(NewKeywordRow(shownKeywords.Count));
                keywordRows.Add(shownKeywords[shownKeywords.Count - 1].Root);
            }

            for (var index = 0; index < shownKeywords.Count; index++)
            {
                // A monster has each keyword once, so a row offers its own and those the card lacks.
                var keyword = monster.keywords[index];
                shownKeywords[index].Show(keyword, catalog.Database.keywords
                    .Where(other => other == keyword || !monster.keywords.Contains(other)).ToList());
            }
        }

        private CardKeywordRowView NewKeywordRow(int index)
        {
            var row = new CardKeywordRowView();
            row.KeywordChosen += keyword => KeywordChosen?.Invoke(index, keyword);
            row.RemoveRequested += () => KeywordRemoved?.Invoke(index);
            return row;
        }

        private List<CardEffectDefinition> EffectsFor(CardDefinition card) => catalog.Effects
            .Where(effect => effect.cardType == card.CardType)
            .OrderBy(effect => effect.displayName)
            .ToList();

        private void ShowEffects(CardDefinition card)
        {
            var choices = EffectsFor(card);
            addEffect.SetEnabled(choices.Count > 0);
            orderHint.EnableInClassList(HiddenClass, card.effects.Length < 2);

            while (rows.Count > card.effects.Length)
            {
                rows[rows.Count - 1].Root.RemoveFromHierarchy();
                rows.RemoveAt(rows.Count - 1);
            }

            while (rows.Count < card.effects.Length)
            {
                rows.Add(NewRow(rows.Count));
                effectRows.Add(rows[rows.Count - 1].Root);
            }

            for (var index = 0; index < rows.Count; index++)
            {
                rows[index].Show(card.effects[index], choices);
            }
        }

        private CardEffectRowView NewRow(int index)
        {
            var row = new CardEffectRowView();
            row.EffectChosen += effect => EffectChosen?.Invoke(index, effect);
            row.AmountChanged += amount => AmountChanged?.Invoke(index, amount);
            row.TurnsChanged += turns => TurnsChanged?.Invoke(index, turns);
            row.RemoveRequested += () => EffectRemoved?.Invoke(index);
            row.StepRequested += step => EffectMoved?.Invoke(index, index + step);
            row.Dropped += height =>
            {
                // The new place is after every other row whose middle is above where it was let go.
                var place = rows.Where((other, otherIndex) =>
                    otherIndex != index && other.Root.worldBound.center.y < height).Count();
                EffectMoved?.Invoke(index, place);
            };
            return row;
        }

        private void Number(CardField field, string elementName)
        {
            var element = Root.Q<IntegerField>(elementName);
            fields[field] = element;
            element.RegisterValueChangedCallback(change => NumberChanged?.Invoke(field, change.newValue));
        }

        private void Choice(CardField field, string elementName, Action<DropdownField> chosen)
        {
            var element = Root.Q<DropdownField>(elementName);
            fields[field] = element;
            element.RegisterValueChangedCallback(_ =>
            {
                if (element.index >= 0)
                {
                    chosen(element);
                }
            });
        }

        private void SetNumber(CardField field, int value) =>
            ((IntegerField)fields[field]).SetValueWithoutNotify(value);

        private void SetChoice(CardField field, IEnumerable<string> choices, int index)
        {
            var element = (DropdownField)fields[field];
            element.choices = choices.ToList();
            element.SetValueWithoutNotify(index >= 0 && index < element.choices.Count ? element.choices[index] : "");
        }
    }
}
