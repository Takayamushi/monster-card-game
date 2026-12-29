using System.Collections.Generic;

namespace Game.Builds.Editor
{
    /// <summary>A made-up build that passes every check, for the build check tests to change one part at a time.</summary>
    public static class BuildContextFactory
    {
        public const string MainMenu = "Assets/Game/Scenes/MainMenu.unity";
        public const string Combat = "Assets/Game/Scenes/Combat.unity";

        public static BuildContext Good()
        {
            var context = new BuildContext
            {
                BuildScenes = new[] { MainMenu, Combat },
                GameScenes = new[] { MainMenu, Combat },
                ExistingScenes = new HashSet<string> { MainMenu, Combat },
                CompanyName = "Takayamushi",
                ProductName = "Monster Card Game",
                ProjectFolderName = "monster-card-game",
                AndroidId = "com.takayamushi.monstercardgame",
                Options = UnityEditor.BuildOptions.None,
                BuiltScenes = new List<string> { MainMenu, Combat },
                BuiltAssemblies = new[] { "Game.Cards", "Game.Combat" }
            };
            context.PlayerAssemblies.Add(new BuildAssembly
            {
                Name = "Game.Cards",
                SourceFiles = new[] { "Assets/Game/Scripts/Runtime/Cards/Model/CardInstance.cs" }
            });
            context.PlayerAssemblies.Add(new BuildAssembly
            {
                Name = "Game.Combat",
                SourceFiles = new[] { "Assets/Game/Scripts/Runtime/Combat/Model/Encounter.cs" },
                References = new[] { "Game.Cards" }
            });
            context.UsedAssemblies.Add("Game.Combat");
            return context;
        }
    }
}
