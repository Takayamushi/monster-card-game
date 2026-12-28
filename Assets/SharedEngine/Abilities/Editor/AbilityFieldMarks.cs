using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>Which element shows which field, so a mistake can be marked on it and gone to.</summary>
    internal sealed class AbilityFieldMarks
    {
        private const string MarkedClass = "ability-field--mistake";
        private const string IconClass = "ability-field__warning";
        private const string WarningIcon = "console.warnicon.sml";

        private readonly Dictionary<(Object, string), VisualElement> fields =
            new Dictionary<(Object, string), VisualElement>();

        public void Add(Object asset, string propertyPath, VisualElement field) => fields[(asset, propertyPath)] = field;

        public void Clear() => fields.Clear();

        /// <summary>Marks the fields with a mistake with an icon and an outline, and unmarks the rest.</summary>
        public void Mark(IReadOnlyCollection<AbilityMistake> abilityMistakes)
        {
            foreach (VisualElement field in fields.Values)
            {
                field.RemoveFromClassList(MarkedClass);
                field.Q(className: IconClass)?.RemoveFromHierarchy();
            }
            foreach (AbilityMistake abilityMistake in abilityMistakes)
            {
                VisualElement field = Find(abilityMistake);
                if (field == null || field.ClassListContains(MarkedClass)) continue;

                field.AddToClassList(MarkedClass);
                var icon = new Image { image = WarningImage(), tooltip = abilityMistake.Message };
                icon.AddToClassList(IconClass);
                field.Insert(0, icon);
            }
        }

        public VisualElement Find(AbilityMistake abilityMistake) =>
            fields.TryGetValue((abilityMistake.Asset, abilityMistake.PropertyPath), out VisualElement field)
                ? field
                : null;

        public static Texture WarningImage() => EditorGUIUtility.IconContent(WarningIcon).image;
    }
}
