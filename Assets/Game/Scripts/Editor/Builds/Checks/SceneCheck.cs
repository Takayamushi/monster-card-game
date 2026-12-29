using System;
using System.Collections.Generic;

namespace Game.Builds.Editor
{
    /// <summary>Only the game's own scenes go in, and the main menu opens first.</summary>
    public class SceneCheck : BuildCheck
    {
        public const string SceneFolder = "Assets/Game/Scenes";
        public const string FirstScene = SceneFolder + "/MainMenu.unity";

        public override string Id => "scenes";

        public override string Title => "The build's scenes are the game's, and MainMenu is first";

        public override string Fix => "Change the scene list in File > Build Profiles.";

        public override IEnumerable<string> FindProblems(BuildContext context)
        {
            foreach (var scene in context.BuildScenes)
            {
                if (!scene.StartsWith(SceneFolder + "/", StringComparison.Ordinal))
                    yield return $"{scene} is not in {SceneFolder}.";
                if (!context.ExistingScenes.Contains(scene))
                    yield return $"{scene} does not exist.";
            }

            if (context.BuildScenes.Length == 0 || context.BuildScenes[0] != FirstScene)
                yield return $"{FirstScene} is not the first scene.";
        }
    }
}
