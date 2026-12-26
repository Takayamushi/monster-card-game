using System.IO;
using System.Linq;
using Game.Data.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Data.Tests
{
    public class GameDataTests
    {
        private const string Folder = "Assets/GameDataTestOutput";
        private string sheetPath;

        [SetUp]
        public void SetUp()
        {
            sheetPath = Path.Combine(Path.GetTempPath(), "monster-card-game-test.xlsx");
            AssetDatabase.DeleteAsset(Folder);
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(Folder);
            File.Delete(sheetPath);
        }

        [Test]
        public void EachEntryBecomesAnAssetWithItsValuesAndLinks()
        {
            Build(new SampleSheet());

            var database = Database();
            var hound = database.monsters.Single();
            Assert.AreEqual(("MON-001", "Hound", 5, 18.5f), (hound.id, hound.displayName, hound.health, hound.balancePoints));
            Assert.AreEqual(MonsterBehaviour.Hunter, hound.behaviour.monsterBehaviour);
            Assert.AreEqual(MonsterKeyword.Watchful, hound.keyword.monsterKeyword);
            Assert.AreEqual(1, database.equipment.Single().attackBonus);
            Assert.AreEqual(AbilityEffect.Hold, database.abilities.Single().effect);
            var placed = database.encounters.Single().monsters.Single();
            Assert.AreSame(hound, placed.monster);
            Assert.AreEqual(new Vector2Int(4, 6), placed.square);
            Assert.AreEqual(7, database.settings.gridWidth);
        }

        [Test]
        public void BuildingAgainUpdatesTheSameAsset()
        {
            var sheet = new SampleSheet();
            Build(sheet);
            var path = AssetDatabase.GetAssetPath(Database().monsters.Single());
            var guid = AssetDatabase.AssetPathToGUID(path);

            sheet.Set("Monsters", "Health", 9);
            sheet.Set("Monsters", "Name", "Old Hound");
            sheet.Tabs["Monster checks"][2][0] = "Old Hound";
            sheet.Set("Encounters", "Monster 1", "Old Hound");
            Build(sheet);

            var hound = Database().monsters.Single();
            Assert.AreEqual(9, hound.health);
            Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(hound)));
        }

        [Test]
        public void BuildingAnUnchangedSheetChangesNothing()
        {
            var sheet = new SampleSheet();
            Build(sheet);

            Assert.IsEmpty(Build(sheet));
        }

        [Test]
        public void ARemovedRowRemovesItsAsset()
        {
            var sheet = new SampleSheet();
            Build(sheet);
            var path = AssetDatabase.GetAssetPath(Database().equipment.Single());

            sheet.Tabs["Equipment"].RemoveAt(1);
            Build(sheet);

            Assert.IsEmpty(Database().equipment);
            Assert.IsNull(AssetDatabase.LoadAssetAtPath<EquipmentCard>(path));
        }

        [TestCase("Monsters", "Health", "lots", "must be a number")]
        [TestCase("Monsters", "Health", null, "is empty")]
        [TestCase("Monsters", "Health", 0, "at least")]
        [TestCase("Monsters", "Behaviour", "Dancer", "unknown behaviour")]
        [TestCase("Monsters", "Keyword", "Flying", "unknown keyword")]
        [TestCase("Monsters", "ID", null, "'ID' is empty")]
        [TestCase("Abilities", "Effect code", "Explode", "unknown effect code")]
        [TestCase("Encounters", "Monster 1", "Dragon", "unknown monster")]
        [TestCase("Encounters", "Square 1", "H1", "not on the grid")]
        [TestCase("Encounters", "Enemy hero health", 20, "cannot have an enemy hero")]
        [TestCase("Encounters", "Type", "Leader", "needs an enemy hero")]
        public void ABadEntryIsReportedAndNothingChanges(string tab, string column, object value, string expected)
        {
            var sheet = new SampleSheet();
            Build(sheet);
            sheet.Set("Monsters", "Attack", 9);
            sheet.Set(tab, column, value);

            var error = Assert.Throws<SheetException>(() => Build(sheet));

            Assert.That(error.Problems, Has.Some.Contains(expected));
            Assert.AreEqual(3, Database().monsters.Single().attackDamage);
        }

        [Test]
        public void AMissingTabColumnAndSettingAreReported()
        {
            var sheet = new SampleSheet();
            sheet.Tabs.Remove("Keywords");
            sheet.Tabs["Equipment"][0][1] = "Price";
            sheet.Tabs["Settings"].RemoveAt(sheet.Tabs["Settings"].Count - 1);

            var error = Assert.Throws<SheetException>(() => Build(sheet));

            var text = string.Join("\n", error.Problems);
            StringAssert.Contains("'Keywords' is missing", text);
            StringAssert.Contains("missing column(s) Cost", text);
            StringAssert.Contains("SET-033 is missing", text);
        }

        [Test]
        public void CommittedAssetsMatchTheSheet()
        {
            var database = GameDatabase.Load();
            Assert.IsNotNull(database, "Run Game > Rebuild game data");

            var sheet = SheetParser.Parse(GameDataImport.SheetPath);

            CollectionAssert.AreEqual(sheet.Monsters.Select(entry => entry.Id), database.monsters.Select(card => card.id));
            CollectionAssert.AreEqual(sheet.Equipment.Select(entry => entry.Id), database.equipment.Select(card => card.id));
            CollectionAssert.AreEqual(sheet.Abilities.Select(entry => entry.Id), database.abilities.Select(card => card.id));
            CollectionAssert.AreEqual(sheet.Encounters.Select(entry => entry.Id), database.encounters.Select(e => e.id));
            Assert.AreEqual(sheet.Settings["SET-001"], database.settings.heroHealth);

            // A rebuild into a scratch folder gives the same values as the committed assets.
            GameDataBuilder.Build(GameDataImport.SheetPath, Folder);
            var rebuilt = Database();
            CollectionAssert.AreEqual(rebuilt.monsters.Select(Values), database.monsters.Select(Values));
            CollectionAssert.AreEqual(rebuilt.equipment.Select(Values), database.equipment.Select(Values));
            CollectionAssert.AreEqual(rebuilt.abilities.Select(Values), database.abilities.Select(Values));
            Assert.AreEqual(EditorJsonUtility.ToJson(rebuilt.settings), EditorJsonUtility.ToJson(database.settings));
        }

        /// <summary>An asset's values without the links, which differ between two folders.</summary>
        private static string Values(CardDefinition card)
        {
            var json = EditorJsonUtility.ToJson(card);
            return System.Text.RegularExpressions.Regex.Replace(json, "\"(behaviour|keyword|m_Script)\":\\{[^}]*\\}", "");
        }

        private System.Collections.Generic.List<string> Build(SampleSheet sheet)
        {
            sheet.Write(sheetPath);
            return GameDataBuilder.Build(sheetPath, Folder);
        }

        private static GameDatabase Database() =>
            AssetDatabase.LoadAssetAtPath<GameDatabase>($"{Folder}/Resources/{GameDatabase.ResourceName}.asset");
    }
}
