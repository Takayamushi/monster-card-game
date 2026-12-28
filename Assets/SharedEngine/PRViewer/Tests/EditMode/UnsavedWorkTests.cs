using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SharedEngine.PRViewer.Tests
{
    /// <summary>
    /// Works on files made for each test, and saves and reverts only those, so that nothing else
    /// that is unsaved in the project is touched.
    /// </summary>
    [Category("EditorTools")]
    public sealed class UnsavedWorkTests
    {
        private const string Folder = "Assets/PRViewerTestFiles";
        private const string AnimationPath = Folder + "/clip.anim";
        private const string TextPath = Folder + "/note.txt";

        [SetUp]
        public void MakeFiles()
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(TextPath, "one\n");
            AssetDatabase.Refresh();
            AssetDatabase.CreateAsset(new AnimationClip { frameRate = 24 }, AnimationPath);
        }

        [TearDown]
        public void RemoveFiles() => AssetDatabase.DeleteAsset(Folder);

        [Test]
        public void AFileThatUnityOnlyImportsIsNotListed()
        {
            EditorUtility.SetDirty(AssetDatabase.LoadAssetAtPath<TextAsset>(TextPath));

            Assert.That(FindAt(TextPath), Is.Null);
        }

        [Test]
        public void ChangedImportSettingsAreListed()
        {
            EditorUtility.SetDirty(AssetImporter.GetAtPath(TextPath));

            Assert.That(FindAt(TextPath), Is.InstanceOf<UnsavedImportSettings>());
        }

        [Test]
        public void SavingWritesTheAsset()
        {
            Change(48);

            var savedFiles = UnsavedWork.Save(new[] { FindAt(AnimationPath) });

            Assert.That(savedFiles, Does.Contain(AnimationPath));
            Assert.That(FindAt(AnimationPath), Is.Null);
            Assert.That(File.ReadAllText(AnimationPath), Does.Contain("m_SampleRate: 48"));
        }

        [Test]
        public void RevertingGoesBackToTheLastSave()
        {
            Change(48);

            UnsavedWork.Revert(new[] { FindAt(AnimationPath) });

            Assert.That(FindAt(AnimationPath), Is.Null);
            Assert.That(Load().frameRate, Is.EqualTo(24));
            Assert.That(File.ReadAllText(AnimationPath), Does.Contain("m_SampleRate: 24"));
        }

        [Test]
        public void ALongListIsShortenedToFit()
        {
            string[] names = Enumerable.Range(1, 30).Select(number => $"A long file name {number}.asset").ToArray();

            string list = DialogList.Format(names, 120);

            Assert.That(list.Length, Is.LessThanOrEqualTo(120));
            Assert.That(list, Does.StartWith("• A long file name 1.asset"));
            Assert.That(list, Does.EndWith(" more"));
        }

        private static AnimationClip Load() => AssetDatabase.LoadAssetAtPath<AnimationClip>(AnimationPath);

        private static void Change(float frameRate)
        {
            AnimationClip clip = Load();
            clip.frameRate = frameRate;
            EditorUtility.SetDirty(clip);
        }

        private static UnsavedItem FindAt(string path) =>
            UnsavedWork.Find().SingleOrDefault(item => item.FilePath == path);
    }
}
