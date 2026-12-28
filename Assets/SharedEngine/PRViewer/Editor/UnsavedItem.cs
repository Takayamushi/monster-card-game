namespace SharedEngine.PRViewer
{
    /// <summary>One thing with unsaved changes in Unity.</summary>
    public abstract class UnsavedItem
    {
        /// <summary>What it is called in a dialog.</summary>
        public abstract string Name { get; }

        /// <summary>The file it is in, from the project folder. Empty if it is not known or there is none yet.</summary>
        public virtual string FilePath => "";

        public abstract void Save();

        /// <summary>Goes back to the last save. The changes cannot be recovered.</summary>
        public abstract void Revert();
    }
}
