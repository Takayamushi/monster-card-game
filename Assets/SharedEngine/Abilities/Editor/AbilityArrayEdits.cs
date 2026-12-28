using UnityEditor;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>Adds to and removes from a serialized list, so the change can be undone.</summary>
    internal static class AbilityArrayEdits
    {
        /// <summary>The new element starts as a copy of the last one.</summary>
        public static SerializedProperty Add(SerializedObject serializedObject, string arrayName)
        {
            serializedObject.Update();
            SerializedProperty array = serializedObject.FindProperty(arrayName);
            array.arraySize++;
            serializedObject.ApplyModifiedProperties();
            return array.GetArrayElementAtIndex(array.arraySize - 1);
        }

        public static void Remove(SerializedObject serializedObject, string arrayName, int index)
        {
            serializedObject.Update();
            SerializedProperty array = serializedObject.FindProperty(arrayName);
            SerializedProperty element = array.GetArrayElementAtIndex(index);
            // Unity empties a filled reference on the first delete in some versions, so empty it first.
            if (element.propertyType == SerializedPropertyType.ObjectReference)
                element.objectReferenceValue = null;
            array.DeleteArrayElementAtIndex(index);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
