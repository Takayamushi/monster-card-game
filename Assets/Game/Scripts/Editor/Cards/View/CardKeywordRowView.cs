using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>One keyword of the shown monster.</summary>
    public class CardKeywordRowView
    {
        private readonly DropdownField keywordField;
        private List<KeywordDefinition> choices = new();

        public CardKeywordRowView()
        {
            Root = new VisualElement();
            CardEditorLayouts.CloneInto(Root, "CardKeywordRow");
            keywordField = Root.Q<DropdownField>("keyword");
            keywordField.RegisterValueChangedCallback(change =>
            {
                var index = keywordField.choices.IndexOf(change.newValue);
                if (index >= 0)
                {
                    KeywordChosen?.Invoke(choices[index]);
                }
            });
            Root.Q<Button>("remove").clicked += () => RemoveRequested?.Invoke();
        }

        public event Action<KeywordDefinition> KeywordChosen;
        public event Action RemoveRequested;

        public VisualElement Root { get; }

        public void Show(KeywordDefinition keyword, List<KeywordDefinition> keywordChoices)
        {
            choices = keywordChoices;
            keywordField.choices = choices.Select(choice => choice.displayName).ToList();
            keywordField.SetValueWithoutNotify(keyword.displayName);
        }
    }
}
