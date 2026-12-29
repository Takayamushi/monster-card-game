using System;
using System.Collections.Generic;

namespace Game.Builds.Editor
{
    /// <summary>The names that show on a phone and in Windows are the game's own.</summary>
    public class TemplateNameCheck : BuildCheck
    {
        public override string Id => "template-names";

        public override string Title => "Company, game name and Android ID are not Unity's template values";

        public override string Fix => "Set them in Edit > Project Settings > Player.";

        public override IEnumerable<string> FindProblems(BuildContext context)
        {
            if (context.CompanyName == "DefaultCompany")
                yield return "The company is still DefaultCompany.";

            // Unity names a new project after its folder.
            if (context.ProductName == context.ProjectFolderName)
                yield return $"The game is still named after its folder, {context.ProductName}.";

            if (context.AndroidId.IndexOf("com.unity.template", StringComparison.OrdinalIgnoreCase) >= 0
                || context.AndroidId.IndexOf("DefaultCompany", StringComparison.OrdinalIgnoreCase) >= 0)
                yield return $"The Android ID is still {context.AndroidId}.";
        }
    }
}
