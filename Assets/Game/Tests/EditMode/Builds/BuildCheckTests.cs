using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Game.Builds.Editor
{
    /// <summary>Each build check on made-up builds: a good one passes, and each bad part is reported.</summary>
    [TestFixture]
    public class BuildCheckTests
    {
        private static List<string> Problems(BuildCheck check, BuildContext context) =>
            check.FindProblems(context).ToList();

        [Test]
        public void SceneCheck_PassesWhenMainMenuIsFirst()
        {
            Assert.That(Problems(new SceneCheck(), BuildContextFactory.Good()), Is.Empty);
        }

        [Test]
        public void SceneCheck_ReportsWhenMainMenuIsNotFirst()
        {
            var context = BuildContextFactory.Good();
            context.BuildScenes = new[] { BuildContextFactory.Combat, BuildContextFactory.MainMenu };
            Assert.That(Problems(new SceneCheck(), context), Has.Some.Contains("is not the first scene"));
        }

        [Test]
        public void SceneCheck_ReportsSceneOutsideGameFolderAndMissingFile()
        {
            var context = BuildContextFactory.Good();
            context.BuildScenes = new[] { BuildContextFactory.MainMenu, "Assets/Other/Stray.unity" };
            var problems = Problems(new SceneCheck(), context);
            Assert.That(problems, Has.Count.EqualTo(2));
            Assert.That(problems, Has.Some.Contains("is not in Assets/Game/Scenes."));
            Assert.That(problems, Has.Some.Contains("does not exist."));
        }

        [Test]
        public void SceneCheck_ReportsSceneFileThatIsMissing()
        {
            var context = BuildContextFactory.Good();
            context.ExistingScenes.Remove(BuildContextFactory.Combat);
            Assert.That(Problems(new SceneCheck(), context), Has.Count.EqualTo(1));
        }

        [Test]
        public void TestCodeCheck_PassesForGoodBuild()
        {
            Assert.That(Problems(new TestCodeCheck(), BuildContextFactory.Good()), Is.Empty);
        }

        [Test]
        public void TestCodeCheck_ReportsTestAssembliesAndDevelopmentBuild()
        {
            var context = BuildContextFactory.Good();
            context.Options = BuildOptions.IncludeTestAssemblies | BuildOptions.Development;
            var problems = Problems(new TestCodeCheck(), context);
            Assert.That(problems, Has.Count.EqualTo(2));
        }

        [Test]
        public void TestCodeCheck_ReportsAssemblyThatReferencesTestRunner()
        {
            var context = BuildContextFactory.Good();
            context.PlayerAssemblies.Add(new BuildAssembly
            {
                Name = "Game.Hidden",
                SourceFiles = new[] { "Assets/Game/Scripts/Runtime/Hidden/Hidden.cs" },
                References = new[] { "UnityEngine.TestRunner" }
            });
            Assert.That(Problems(new TestCodeCheck(), context), Has.Some.Contains("Game.Hidden is test code."));
        }

        [Test]
        public void TestCodeCheck_ReportsAssemblyWithFilesInTestsFolder()
        {
            var context = BuildContextFactory.Good();
            context.PlayerAssemblies.Add(new BuildAssembly
            {
                Name = "Game.Cards.Tests",
                SourceFiles = new[] { "Assets/Game/Tests/Support/Helper.cs" }
            });
            Assert.That(Problems(new TestCodeCheck(), context), Has.Some.Contains("Game.Cards.Tests is test code."));
        }

        [Test]
        public void EditorOnlyCodeCheck_PassesWhenEveryGameAssemblyIsReached()
        {
            Assert.That(Problems(new EditorOnlyCodeCheck(), BuildContextFactory.Good()), Is.Empty);
        }

        [Test]
        public void EditorOnlyCodeCheck_ReportsGameAssemblyNoSceneReaches()
        {
            var context = BuildContextFactory.Good();
            context.PlayerAssemblies.Add(new BuildAssembly
            {
                Name = "Game.Leftover",
                SourceFiles = new[] { "Assets/Game/Scripts/Runtime/Leftover/Old.cs" }
            });
            Assert.That(Problems(new EditorOnlyCodeCheck(), context), Has.Count.EqualTo(1));
        }

        [Test]
        public void EditorOnlyCodeCheck_LeavesSharedUnusedCodeToItsOwnCheck()
        {
            var context = BuildContextFactory.Good();
            context.PlayerAssemblies.Add(new BuildAssembly
            {
                Name = "SharedEngine.Stats.Model",
                SourceFiles = new[] { "Assets/SharedEngine/Stats/Model/StatSet.cs" }
            });
            Assert.That(Problems(new EditorOnlyCodeCheck(), context), Is.Empty);
        }

        [Test]
        public void LooseScriptCheck_PassesWhenEveryScriptHasAnAssembly()
        {
            Assert.That(Problems(new LooseScriptCheck(), BuildContextFactory.Good()), Is.Empty);
        }

        [Test]
        public void LooseScriptCheck_ReportsScriptInAssemblyCSharp()
        {
            var context = BuildContextFactory.Good();
            context.PlayerAssemblies.Add(new BuildAssembly
            {
                Name = "Assembly-CSharp",
                SourceFiles = new[] { "Assets/Game/Scripts/Loose.cs" }
            });
            Assert.That(Problems(new LooseScriptCheck(), context),
                Is.EqualTo(new[] { "Assets/Game/Scripts/Loose.cs is in no assembly definition." }));
        }

        [Test]
        public void TemplateNameCheck_PassesWithGameNames()
        {
            Assert.That(Problems(new TemplateNameCheck(), BuildContextFactory.Good()), Is.Empty);
        }

        [Test]
        public void TemplateNameCheck_ReportsTemplateCompanyNameAndAndroidId()
        {
            var context = BuildContextFactory.Good();
            context.CompanyName = "DefaultCompany";
            context.AndroidId = "com.DefaultCompany.monstercardgame";
            Assert.That(Problems(new TemplateNameCheck(), context), Has.Count.EqualTo(2));
        }

        [Test]
        public void TemplateNameCheck_ReportsProductNamedAfterFolder()
        {
            var context = BuildContextFactory.Good();
            context.ProductName = context.ProjectFolderName;
            Assert.That(Problems(new TemplateNameCheck(), context), Has.Count.EqualTo(1));
        }

        [Test]
        public void TemplateNameCheck_ReportsUnityTemplateAndroidId()
        {
            var context = BuildContextFactory.Good();
            context.AndroidId = "com.unity.template.urp";
            Assert.That(Problems(new TemplateNameCheck(), context), Has.Some.Contains("com.unity.template.urp"));
        }

        [Test]
        public void MissingSceneCheck_ReportsGameSceneLeftOut()
        {
            var context = BuildContextFactory.Good();
            context.GameScenes = new[] { BuildContextFactory.MainMenu, BuildContextFactory.Combat, "Assets/Game/Scenes/Old.unity" };
            var check = new MissingSceneCheck();
            Assert.That(Problems(check, context), Is.EqualTo(new[] { "Assets/Game/Scenes/Old.unity is not in the build." }));
            Assert.That(check.Stops, Is.False);
        }

        [Test]
        public void UncommittedFilesCheck_ReportsEachFileAsANote()
        {
            var context = BuildContextFactory.Good();
            context.UncommittedFiles.Add("Assets/Game/Data/Source/balancing_sheet.xlsx");
            var check = new UncommittedFilesCheck();
            Assert.That(Problems(check, context),
                Is.EqualTo(new[] { "Uncommitted: Assets/Game/Data/Source/balancing_sheet.xlsx" }));
            Assert.That(check.Stops, Is.False);
        }

        [Test]
        public void CardProblemCheck_StopsOnAHalfFinishedCard()
        {
            var context = BuildContextFactory.Good();
            context.CardProblems.Add("ABL-007 New ability: has no effect.");
            var check = new CardProblemCheck();
            Assert.That(Problems(check, context), Is.EqualTo(new[] { "ABL-007 New ability: has no effect." }));
            Assert.That(check.Stops, Is.True);
        }

        [Test]
        public void UnusedSharedCodeCheck_ReportsSharedAssemblyNoSceneReaches()
        {
            var context = BuildContextFactory.Good();
            context.PlayerAssemblies.Add(new BuildAssembly
            {
                Name = "SharedEngine.Stats.Model",
                SourceFiles = new[] { "Assets/SharedEngine/Stats/Model/StatSet.cs" }
            });
            var check = new UnusedSharedCodeCheck();
            Assert.That(Problems(check, context), Is.EqualTo(new[] { "SharedEngine.Stats.Model is in the build but unused." }));
            Assert.That(check.Stops, Is.False);
        }

        [Test]
        public void BuildContentCheck_PassesWhenBuildMatchesTheProject()
        {
            Assert.That(Problems(new BuildContentCheck(), BuildContextFactory.Good()), Is.Empty);
        }

        [Test]
        public void BuildContentCheck_ReportsSceneMissingFromBuildAndExtraScene()
        {
            var context = BuildContextFactory.Good();
            context.BuiltScenes = new List<string> { BuildContextFactory.MainMenu, "Assets/Game/Scenes/Extra.unity" };
            var problems = Problems(new BuildContentCheck(), context);
            Assert.That(problems, Has.Some.EqualTo($"{BuildContextFactory.Combat} was not put into the build."));
            Assert.That(problems, Has.Some.EqualTo("Assets/Game/Scenes/Extra.unity is in the build but not in the scene list."));
        }

        [Test]
        public void BuildContentCheck_ReportsAssemblyListThatCouldNotBeRead()
        {
            var context = BuildContextFactory.Good();
            context.BuiltAssemblies = null;
            Assert.That(Problems(new BuildContentCheck(), context),
                Is.EqualTo(new[] { "The build's list of assemblies could not be read." }));
        }

        [Test]
        public void BuildContentCheck_ReportsRemoteControlEditorAndTestAssemblies()
        {
            var context = BuildContextFactory.Good();
            context.EditorOnlyAssemblies.Add("Game.Builds.Editor");
            context.BuiltAssemblies = new[] { "Unity.Pipeline", "Game.Builds.Editor", "nunit.framework" };
            Assert.That(Problems(new BuildContentCheck(), context), Has.Count.EqualTo(3));
        }

        [Test]
        public void PlatformSupportCheck_PassesWhenPlatformReportsNothingMissing()
        {
            var context = BuildContextFactory.Good();
            context.Platform = new FakeBuildPlatform { MissingSupport = false };
            Assert.That(Problems(new PlatformSupportCheck(), context), Is.Empty);
        }

        [Test]
        public void PlatformSupportCheck_ReportsWhatThePlatformLacks()
        {
            var context = BuildContextFactory.Good();
            context.Platform = new FakeBuildPlatform { MissingSupport = true };
            Assert.That(Problems(new PlatformSupportCheck(), context),
                Is.EqualTo(new[] { "Unity has no Fake Build Support module." }));
        }
    }
}
