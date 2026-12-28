using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>Draws the fields the window has no layout for, such as a script's settings or a game's own.</summary>
    internal static class AbilityExtraFields
    {
        private const string ScriptProperty = "m_Script";

        /// <summary>Returns how many fields it added.</summary>
        public static int AddTo(VisualElement container, SerializedObject serializedObject,
            params string[] shownElsewhere)
        {
            int fieldCount = 0;
            SerializedProperty property = serializedObject.GetIterator();
            for (bool enterChildren = true; property.NextVisible(enterChildren); enterChildren = false)
            {
                if (property.name == ScriptProperty || shownElsewhere.Contains(property.name)) continue;

                var propertyField = new PropertyField();
                propertyField.BindProperty(property.Copy());
                container.Add(propertyField);
                fieldCount++;
            }
            return fieldCount;
        }
    }
}
