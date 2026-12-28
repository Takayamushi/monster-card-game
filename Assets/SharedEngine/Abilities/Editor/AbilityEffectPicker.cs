using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>A drop down that picks one of the project's effects, with a search.</summary>
    internal sealed class AbilityEffectPicker : EditorWindow
    {
        private static readonly Vector2 PickerSize = new Vector2(260, 300);

        private readonly List<AbilityEffect> shownEffects = new List<AbilityEffect>();
        private List<AbilityEffect> abilityEffects = new List<AbilityEffect>();
        private Action<AbilityEffect> effectPicked;

        public static void Show(Rect buttonOnScreen, List<AbilityEffect> choices, Action<AbilityEffect> picked)
        {
            var picker = CreateInstance<AbilityEffectPicker>();
            picker.abilityEffects = choices;
            picker.effectPicked = picked;
            picker.ShowAsDropDown(buttonOnScreen, PickerSize);
        }

        private void CreateGUI()
        {
            AbilityEditorLayouts.Load(this, "AbilityEffectPicker").CloneTree(rootVisualElement);
            var searchField = rootVisualElement.Q<ToolbarSearchField>("search");
            var listView = rootVisualElement.Q<ListView>("effects");
            var emptyLabel = rootVisualElement.Q<Label>("none");

            listView.itemsSource = shownEffects;
            listView.makeItem = () =>
            {
                var label = new Label();
                label.AddToClassList("ability-picker__item");
                label.RegisterCallback<ClickEvent>(_ => Pick(label.userData as AbilityEffect));
                return label;
            };
            listView.bindItem = (element, index) =>
            {
                ((Label)element).text = shownEffects[index].name;
                element.userData = shownEffects[index];
            };

            void Filter()
            {
                string searchText = searchField.value ?? "";
                shownEffects.Clear();
                shownEffects.AddRange(abilityEffects.Where(abilityEffect => abilityEffect != null &&
                    abilityEffect.name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0));
                listView.RefreshItems();
                listView.ClearSelection();
                emptyLabel.EnableInClassList("ability-hidden", shownEffects.Count > 0);
            }

            searchField.RegisterValueChangedCallback(_ => Filter());
            rootVisualElement.RegisterCallback<KeyDownEvent>(keyDownEvent =>
            {
                if (keyDownEvent.keyCode == KeyCode.Escape)
                    Close();
                else if (keyDownEvent.keyCode == KeyCode.DownArrow && listView.selectedIndex < 0 &&
                         shownEffects.Count > 0)
                {
                    listView.Focus();
                    listView.SetSelection(0);
                    keyDownEvent.StopPropagation();
                }
                else if (keyDownEvent.keyCode == KeyCode.Return || keyDownEvent.keyCode == KeyCode.KeypadEnter)
                    Pick(listView.selectedItem as AbilityEffect ?? shownEffects.FirstOrDefault());
            }, TrickleDown.TrickleDown);

            Filter();
            searchField.schedule.Execute(searchField.Focus);
        }

        private void Pick(AbilityEffect abilityEffect)
        {
            if (abilityEffect == null || effectPicked == null) return;

            Action<AbilityEffect> picked = effectPicked;
            effectPicked = null;
            Close();
            picked(abilityEffect);
        }
    }
}
