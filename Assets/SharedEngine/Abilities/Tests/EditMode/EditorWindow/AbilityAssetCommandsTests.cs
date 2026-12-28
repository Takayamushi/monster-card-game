using NUnit.Framework;
using UnityEditor;

namespace SharedEngine.Abilities.Editor.Tests
{
    public class AbilityAssetCommandsTests
    {
        private const string FolderName = "AbilityEditorTests";
        private const string Folder = "Assets/" + FolderName;
        private const string AbilityPath = Folder + "/Spark.asset";

        [SetUp]
        public void MakeFolder() => AssetDatabase.CreateFolder("Assets", FolderName);

        [TearDown]
        public void RemoveFolder() => AssetDatabase.DeleteAsset(Folder);

        [Test]
        public void CreatingSavesAnAsset()
        {
            Create();

            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<AbilityDefinition>(AbilityPath));
        }

        [Test]
        public void ADuplicateKeepsValuesUnderItsOwnName()
        {
            AbilityDefinition original = Create();
            original.cooldownDuration = 3;
            EditorUtility.SetDirty(original);

            AbilityDefinition copy = AbilityAssetCommands.Duplicate(original);

            Assert.AreNotEqual(original.name, copy.name);
            Assert.AreEqual(3, copy.cooldownDuration);
        }

        [Test]
        public void RenamingRenamesTheFile()
        {
            AbilityDefinition abilityDefinition = Create();

            Assert.IsEmpty(AbilityAssetCommands.Rename(abilityDefinition, "Flame"));

            Assert.AreEqual(Folder + "/Flame.asset", AssetDatabase.GetAssetPath(abilityDefinition));
        }

        [Test]
        public void AnEmptyNameIsRefused()
        {
            AbilityDefinition abilityDefinition = Create();

            Assert.IsNotEmpty(AbilityAssetCommands.Rename(abilityDefinition, " "));

            Assert.AreEqual(AbilityPath, AssetDatabase.GetAssetPath(abilityDefinition));
        }

        [Test]
        public void DeletingRemovesTheFile()
        {
            Assert.IsTrue(AbilityAssetCommands.MoveToTrash(Create()));

            Assert.IsNull(AssetDatabase.LoadAssetAtPath<AbilityDefinition>(AbilityPath));
        }

        [Test]
        public void TypesMadeForTestsAreNotOffered()
        {
            Assert.IsTrue(AbilityAssetCommands.FindCreatableTypes<AbilityScript>()
                .TrueForAll(type => !type.Assembly.GetName().Name.EndsWith("Tests")));
        }

        private static AbilityDefinition Create() =>
            AbilityAssetCommands.Create<AbilityDefinition>(typeof(AbilityDefinition), AbilityPath);
    }
}
