namespace Game.Builds.Editor
{
    /// <summary>A script assembly made from the project's own files, as the checks see it.</summary>
    public class BuildAssembly
    {
        public string Name;
        public string[] SourceFiles = new string[0];
        public string[] References = new string[0];
    }
}
