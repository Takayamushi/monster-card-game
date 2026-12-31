using UnityEditor;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>Loads the layouts of the Card Editor.</summary>
    public static class CardEditorLayouts
    {
        private const string Folder = "Assets/Game/UI/Cards/Editor";

        public static VisualTreeAsset Load(string layoutName) =>
            AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{Folder}/{layoutName}.uxml");

        public static void CloneInto(VisualElement parent, string layoutName) => Load(layoutName).CloneTree(parent);
    }
}
