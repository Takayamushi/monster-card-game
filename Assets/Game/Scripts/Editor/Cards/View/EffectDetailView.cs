using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using SharedEngine.Abilities;
using SharedEngine.Stats;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>The fields of the selected effect.</summary>
    public class EffectDetailView
    {
        private const string HiddenClass = "card-editor__hidden";
        private const string OffClass = "card-editor__off";

        private static readonly CardType[] CardTypes = (CardType[])Enum.GetValues(typeof(CardType));

        private readonly Dictionary<CardField, VisualElement> fields = new();
        private readonly TextField text;
        private readonly List<(Button button, string blank)> inserts = new();
        private List<CardAbilityScript> scripts = new();
        private List<StatDefinition> stats = new();
        private List<StatChangeType> changes = new();
        private List<AbilityEffectDurationType> durations = new();
        private CardEffectDefinition shown;

        public EffectDetailView(VisualElement parent)
        {
            Root = new VisualElement();
            parent.Add(Root);
            CardEditorLayouts.CloneInto(Root, "EffectDetail");

            Choice(CardField.CardType, "card-type", index => CardTypeChanged?.Invoke(CardTypes[index]));
            Choice(CardField.Script, "script", index => ScriptChanged?.Invoke(scripts[index]));
            Choice(CardField.Stat, "stat", index => StatChanged?.Invoke(stats[index]));
            Choice(CardField.Change, "change", index => ChangeChanged?.Invoke(changes[index]));
            Choice(CardField.Lasts, "lasts", index => DurationChanged?.Invoke(durations[index]));

            text = Root.Q<TextField>("text");
            fields[CardField.Text] = text;
            text.RegisterValueChangedCallback(change => TextChanged?.Invoke(change.newValue));

            var insertRow = Root.Q("inserts");
            foreach (var blank in CardEffectRules.Blanks)
            {
                var button = new Button { text = blank };
                button.clicked += () => Insert(blank);
                insertRow.Add(button);
                inserts.Add((button, blank));
            }
        }

        public event Action<CardType> CardTypeChanged;
        public event Action<CardAbilityScript> ScriptChanged;
        public event Action<StatDefinition> StatChanged;
        public event Action<StatChangeType> ChangeChanged;
        public event Action<AbilityEffectDurationType> DurationChanged;
        public event Action<string> TextChanged;

        public VisualElement Root { get; }

        public void Focus(CardField field)
        {
            if (fields.TryGetValue(field, out var element))
            {
                element.Focus();
            }
        }

        public void Show(CardEffectDefinition effect, CardCatalog catalog)
        {
            shown = effect;
            SetChoice(CardField.CardType, CardTypes.Select(CardNames.CardsThatUse),
                Array.IndexOf(CardTypes, effect.cardType));
            scripts = catalog.AbilityScripts.Values
                .Where(script => CardEffectRules.CanUse(effect.cardType, script))
                .OrderBy(script => script.name)
                .ToList();
            SetChoice(CardField.Script, scripts.Select(script => script.name), scripts.IndexOf(effect.abilityScript));

            Root.Q("stat-rows").EnableInClassList(HiddenClass, !effect.ChangesStats);
            stats = CardEffectRules.Stats(effect.cardType);
            if (effect.cardType == CardType.Equipment)
            {
                stats.Remove(StatReferences.Load().health);
            }

            changes = CardEffectRules.Changes(effect.cardType);
            durations = CardEffectRules.Durations(effect.cardType, effect.statDefinition);
            SetChoice(CardField.Stat, stats.Select(stat => stat.name), stats.IndexOf(effect.statDefinition));
            SetChoice(CardField.Change, changes.Select(CardNames.Of), changes.IndexOf(effect.statChange));
            SetChoice(CardField.Lasts, durations.Select(CardNames.Of), durations.IndexOf(effect.durationType));

            text.SetValueWithoutNotify(effect.description);
            foreach (var (button, blank) in inserts)
            {
                var canInsert = CardEffectRules.CanInsert(effect, blank);
                button.EnableInClassList(OffClass, !canInsert);
                button.tooltip = canInsert ? "" : "This effect has no such number";
            }
        }

        /// <summary>Puts the blank where the cursor last was.</summary>
        private void Insert(string blank)
        {
            if (!CardEffectRules.CanInsert(shown, blank))
            {
                return;
            }

            var current = text.value ?? "";
            var place = Math.Clamp(text.cursorIndex, 0, current.Length);
            TextChanged?.Invoke(current.Insert(place, blank));
        }

        private void Choice(CardField field, string elementName, Action<int> chosen)
        {
            var element = Root.Q<DropdownField>(elementName);
            fields[field] = element;
            element.RegisterValueChangedCallback(_ =>
            {
                if (element.index >= 0)
                {
                    chosen(element.index);
                }
            });
        }

        private void SetChoice(CardField field, IEnumerable<string> choices, int index)
        {
            var element = (DropdownField)fields[field];
            element.choices = choices.ToList();
            element.SetValueWithoutNotify(index >= 0 && index < element.choices.Count ? element.choices[index] : "");
        }
    }
}
