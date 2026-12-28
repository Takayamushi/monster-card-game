using UnityEditor;

namespace SharedEngine.PRViewer
{
    /// <summary>An editor window that says it has unsaved changes. It saves and discards in its own way.</summary>
    public sealed class UnsavedWindow : UnsavedItem
    {
        private readonly EditorWindow window;

        public UnsavedWindow(EditorWindow window) => this.window = window;

        public override string Name => window.titleContent.text;

        public override void Save() => window.SaveChanges();

        public override void Revert() => window.DiscardChanges();
    }
}
