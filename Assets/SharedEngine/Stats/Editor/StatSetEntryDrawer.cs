using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace SharedEngine.Stats.Editor
{
    /// <summary>Titles each entry of a stat set with the name of its stat instead of its place in the list.</summary>
    [CustomPropertyDrawer(typeof(StatSetEntry))]
    public class StatSetEntryDrawer : PropertyDrawer
    {
        private const string TitleWithoutStat = "No stat";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var statDefinitionProperty = property.FindPropertyRelative(nameof(StatSetEntry.statDefinition));
            var startingValueProperty = property.FindPropertyRelative(nameof(StatSetEntry.startingValue));

            var foldout = new Foldout { text = TitleOf(statDefinitionProperty), value = property.isExpanded };
            foldout.RegisterValueChangedCallback(changeEvent =>
            {
                if (changeEvent.target == foldout)
                    property.isExpanded = changeEvent.newValue;
            });
            foldout.Add(new PropertyField(statDefinitionProperty));
            foldout.Add(new PropertyField(startingValueProperty));
            foldout.TrackPropertyValue(statDefinitionProperty,
                changedProperty => foldout.text = TitleOf(changedProperty));
            return foldout;
        }

        private static string TitleOf(SerializedProperty statDefinitionProperty)
        {
            var statDefinition = statDefinitionProperty.objectReferenceValue;
            return statDefinition != null ? statDefinition.name : TitleWithoutStat;
        }
    }
}
