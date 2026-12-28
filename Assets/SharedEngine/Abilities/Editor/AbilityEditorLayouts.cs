using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SharedEngine.Abilities.Editor
{
    /// <summary>Loads the layouts beside the scripts, wherever the system's folder has been copied to.</summary>
    internal static class AbilityEditorLayouts
    {
        public static VisualTreeAsset Load(ScriptableObject scriptInThisFolder, string layoutName)
        {
            string scriptPath = AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(scriptInThisFolder));
            string folder = Path.GetDirectoryName(scriptPath).Replace('\\', '/');
            return AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{folder}/{layoutName}.uxml");
        }
    }
}
