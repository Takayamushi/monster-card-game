using System.IO;
using System.Linq;
using Game.Data.Editor;
using NUnit.Framework;
using SharedEngine.Abilities;
using SharedEngine.Crafting;
using SharedEngine.Inventories;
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
            SampleCards.Create(Folder);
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
            Assert.AreEqual(("MON-001", "Hound", 5), (hound.id, hound.displayName, hound.Health));
            Assert.AreEqual("Summon creature", hound.cardAbilities.Single().abilityScript.name);
            var placed = database.encounters[0].monsters.Single();
            Assert.AreSame(hound, placed.monster);
            Assert.AreEqual(new Vector2Int(4, 6), placed.square);
            Assert.AreEqual(7, database.settings.gridWidth);
        }

        [Test]
        public void AMonstersBalancePointsUseTheSettingsAndItsKeyword()
        {
            var hound = (MonsterCard)CardAssets.Cards(Folder).First(card => card is MonsterCard);
            var sheet = new SampleSheet();
            Build(sheet);
            var withoutKeyword = Database().monsters.Single().balancePoints;

            hound.keywords = new[] { Database().keywords.Single() };
            UnityEditor.EditorUtility.SetDirty(hound);
            Build(sheet);

            Assert.AreEqual(withoutKeyword + 2, Database().monsters.Single().balancePoints);
        }

        [Test]
        public void ItemsDropsAndRecipesAreBuiltAndLinked()
        {
            Build(new SampleSheet());

            var database = Database();
            var ash = database.gameItems[0];
            Assert.AreEqual(("ITM-001", "Ash", GameItemCategory.MagicalItem), (ash.id, ash.displayName, ash.gameItemCategory));
            var drop = database.monsters.Single().drops.Single();
            Assert.AreSame(ash, drop.itemData);
            Assert.AreEqual(1, drop.count);
            Assert.AreEqual(1, database.monsters.Single().defaultCopies);
            var recipe = database.recipes.Single();
            var snare = database.abilities.Single();
            Assert.AreEqual(("REC-ABL-001 Snare", "Snare"), (recipe.name, recipe.displayName));
            Assert.AreSame(ash, recipe.inputItems.Single().itemData);
            Assert.AreEqual(2, recipe.inputItems.Single().count);
            var cardGameItem = (CardGameItemData)recipe.outputItems.Single().itemData;
            Assert.AreSame(snare, cardGameItem.card);
            Assert.AreEqual(AssetDatabase.GetAssetPath(recipe), AssetDatabase.GetAssetPath(cardGameItem));
        }

        [Test]
        public void EachCommittedRecipeCraftsItsCardFromAMadeUpInventory()
        {
            var database = GameDatabase.Load();
            Assert.IsNotNull(database, "Run Game > Rebuild game data");
            var craftedCards = database.monsters.Cast<CardDefinition>().Concat(database.equipment)
                .Concat(database.abilities).Where(card => card.defaultCopies == 0).ToArray();
            CollectionAssert.AreEquivalent(craftedCards, database.recipes.Select(CraftedCard));

            foreach (var recipe in database.recipes)
            {
                var inventory = new Inventory();
                foreach (var input in recipe.inputItems)
                {
                    inventory.AddItem(input.itemData, input.count);
                }

                Assert.AreEqual(CraftingRefusal.None, recipe.Craft(inventory), recipe.displayName);
                var cardGameItem = (CardGameItemData)recipe.outputItems.Single().itemData;
                Assert.AreEqual(1, inventory.CountOf(cardGameItem));
                Assert.IsTrue(recipe.inputItems.All(input => inventory.CountOf(input.itemData) == 0));
            }
        }

        [Test]
        public void EnemyDecksAndAiTemplatesAreBuiltAndLinkedToTheirEncounter()
        {
            Build(new SampleSheet());

            var database = Database();
            var deck = database.enemyDecks.Single();
            Assert.AreEqual(("DCK-001", "Raiders"), (deck.id, deck.displayName));
            CollectionAssert.AreEqual(
                new CardDefinition[] { database.monsters[0], database.equipment[0], database.abilities[0] },
                deck.cards.Select(entry => entry.card));
            CollectionAssert.AreEqual(
                new[] { (1, 1), (1, 1), (1, 1) },
                deck.cards.Select(entry => (entry.copiesInDeck, entry.copiesInStartingHand)));

            var aiTemplate = database.enemyAiTemplates.Single();
            Assert.AreEqual(("EAI-001", "Careful"), (aiTemplate.id, aiTemplate.displayName));
            CollectionAssert.AreEqual(
                new[] { HeroPriorityType.WinNow, HeroPriorityType.Attack }, aiTemplate.heroPriorities);
            Assert.AreEqual(20, aiTemplate.stopsProtectingItselfFromRound);

            var wild = database.encounters[0];
            Assert.IsNull(wild.enemyDeck);
            Assert.IsNull(wild.enemyAiTemplate);
            var leader = database.encounters[1];
            Assert.AreEqual(EncounterType.Leader, leader.encounterType);
            Assert.IsEmpty(leader.monsters);
            Assert.AreSame(deck, leader.enemyDeck);
            Assert.AreSame(aiTemplate, leader.enemyAiTemplate);
        }

        [Test]
        public void StatSetsHoldTheValuesOfTheSheetInsideTheirAsset()
        {
            Build(new SampleSheet());

            var database = Database();
            var hound = database.monsters.Single();
            var leader = database.encounters[1];
            Assert.AreEqual(AssetDatabase.GetAssetPath(hound), AssetDatabase.GetAssetPath(hound.creatureStatSet));
            Assert.AreEqual(AssetDatabase.GetAssetPath(leader), AssetDatabase.GetAssetPath(leader.enemyHeroStatSet));
            Assert.AreEqual(10, leader.enemyHeroStatSet.StartingValueOf(StatReferences.Load().health));
            Assert.AreEqual(8, leader.enemyHeroStatSet.StartingValueOf(StatReferences.Load().maximumMana));
            Assert.IsNull(database.encounters[0].enemyHeroStatSet);
            Assert.AreEqual(database.settings.heroHealth,
                database.settings.playerHeroStatSet.StartingValueOf(StatReferences.Load().maximumHealth));
        }

        [Test]
        public void RenamingACardNeedsNoChangeToTheSheet()
        {
            var sheet = new SampleSheet();
            Build(sheet);
            var hound = Database().monsters.Single();
            hound.displayName = "Old Hound";
            UnityEditor.EditorUtility.SetDirty(hound);

            Build(sheet);

            Assert.AreSame(hound, Database().encounters[0].monsters.Single().monster);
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
            var path = AssetDatabase.GetAssetPath(Database().recipes.Single());

            sheet.Tabs["Recipes"].RemoveAt(1);
            Build(sheet);

            Assert.IsEmpty(Database().recipes);
            Assert.IsNull(AssetDatabase.LoadAssetAtPath<CraftingRecipe>(path));
        }

        [TestCase("Keywords", "Points", "lots", "must be a number")]
        [TestCase("Items", "Category", "Food", "category must be")]
        [TestCase("Monster drops", "Monster", "ABL-001 Snare", "unknown monster")]
        [TestCase("Monster drops", "Monster", "MON-009 Dragon", "unknown monster")]
        [TestCase("Monster drops", "Item", "Gold", "unknown item")]
        [TestCase("Monster drops", "Item", "Bone", "cannot drop the material item")]
        [TestCase("Monster drops", "Count", 0, "'Count' must be at least 1")]
        [TestCase("Recipes", "Card", "Spoon", "unknown card")]
        [TestCase("Recipes", "Item", "Gold", "unknown item")]
        [TestCase("Recipes", "Item", "Claw", "wrong category")]
        [TestCase("Recipes", "Count", 0, "'Count' must be at least 1")]
        [TestCase("Encounters", "Monster 1", "MON-009 Dragon", "unknown monster")]
        [TestCase("Encounters", "Square 1", "H1", "not on the grid")]
        [TestCase("Encounters", "Enemy hero health", 20, "cannot have an enemy hero")]
        [TestCase("Encounters", "Enemy hero attack", 2, "cannot have an enemy hero")]
        [TestCase("Encounters", "Monster 1", null, "has no monster")]
        [TestCase("Encounters", "Enemy deck", "Raiders", "a Wild encounter cannot have an enemy deck or AI")]
        [TestCase("Encounters", "Enemy AI", "Careful", "a Wild encounter cannot have an enemy deck or AI")]
        [TestCase("Enemy deck cards", "Deck", "Nobody", "unknown deck")]
        [TestCase("Enemy deck cards", "Card", "Spoon", "unknown card")]
        [TestCase("Enemy deck cards", "Copies", 0, "'Copies' must be at least 1")]
        [TestCase("Enemy deck cards", "In starting hand", 2, "more than 'Copies'")]
        [TestCase("Enemy deck cards", "In starting hand", null, "the starting hand has 2 cards, not 3")]
        [TestCase("Enemy AI", "Priority 1", "Dance", "unknown priority")]
        [TestCase("Enemy AI", "Priority 2", "Win now", "is listed twice")]
        [TestCase("Enemy AI", "Stops protecting itself from round", 0, "at least 1")]
        [TestCase("Enemy AI", "Stops protecting itself from round", 1.5, "whole number")]
        public void ABadEntryIsReportedAndNothingChanges(string tab, string column, object value, string expected)
        {
            var sheet = new SampleSheet();
            Build(sheet);
            sheet.SetSetting("SET-004", 9);
            sheet.Set(tab, column, value);

            var error = Assert.Throws<SheetException>(() => Build(sheet));

            Assert.That(error.Problems, Has.Some.Contains(expected));
            Assert.AreEqual(1, Database().settings.heroAttackRange);
        }

        [TestCase("Enemy deck cards", 2, "Card", "MON-001 Hound", "is listed twice")]
        [TestCase("Enemy deck cards", 1, "Copies", 2, "'Hound' has 2 copies, at most 1")]
        [TestCase("Enemy deck cards", 2, "Copies", 2, "'Blade' has 2 copies, at most 1")]
        [TestCase("Enemy deck cards", 3, "Copies", 2, "'Snare' has 2 copies, at most 1")]
        [TestCase("Encounters", 2, "Monster 1", "MON-001 Hound", "a Leader encounter starts without monsters")]
        [TestCase("Encounters", 2, "Enemy hero health", null, "needs an enemy hero")]
        [TestCase("Encounters", 2, "Enemy deck", null, "needs an enemy deck")]
        [TestCase("Encounters", 2, "Enemy hero maximum mana", null, "'Enemy hero maximum mana' is empty")]
        [TestCase("Encounters", 2, "Enemy deck", "Nobody", "unknown enemy deck")]
        [TestCase("Encounters", 2, "Enemy AI", null, "needs an enemy AI")]
        [TestCase("Encounters", 2, "Enemy AI", "Nobody", "unknown enemy AI")]
        public void ABadEntryFurtherDownIsReported(string tab, int row, string column, object value, string expected)
        {
            var sheet = new SampleSheet();
            sheet.Set(tab, column, value, row);

            var error = Assert.Throws<SheetException>(() => Build(sheet));

            Assert.That(error.Problems, Has.Count.EqualTo(1));
            Assert.That(error.Problems, Has.Some.Contains(expected));
        }

        [TestCase("Recipes", "ABL-001 Snare", "Ash", "'Ash' is listed twice for 'Snare'")]
        [TestCase("Monster drops", "MON-001 Hound", "Ash", "'Ash' is listed twice for 'Hound'")]
        public void AnItemListedTwiceIsReported(string tab, string cardName, string gameItemName, string expected)
        {
            var sheet = new SampleSheet();
            sheet.Tabs[tab].Add(new object[] { cardName, gameItemName, 1 });

            var error = Assert.Throws<SheetException>(() => Build(sheet));

            Assert.That(error.Problems, Has.Count.EqualTo(1));
            Assert.That(error.Problems, Has.Some.Contains(expected));
        }

        [Test]
        public void ADeckAboveTheSizeLimitIsReported()
        {
            var sheet = new SampleSheet();
            sheet.SetSetting("SET-013", 2);

            var error = Assert.Throws<SheetException>(() => Build(sheet));

            Assert.That(error.Problems, Has.Some.Contains("has 3 cards, at most 2"));
        }

        [Test]
        public void AnAiTemplateWithoutPrioritiesIsReported()
        {
            var sheet = new SampleSheet();
            sheet.Set("Enemy AI", "Priority 1", null);
            sheet.Set("Enemy AI", "Priority 3", null);

            var error = Assert.Throws<SheetException>(() => Build(sheet));

            Assert.That(error.Problems, Has.Some.Contains("needs at least one priority"));
        }

        [Test]
        public void AMissingTabColumnAndSettingAreReported()
        {
            var sheet = new SampleSheet();
            sheet.Tabs.Remove("Keywords");
            sheet.Tabs["Items"][0][1] = "Kind";
            sheet.Tabs["Settings"].RemoveAll(row => "SET-033".Equals(row[2]));

            var error = Assert.Throws<SheetException>(() => Build(sheet));

            var text = string.Join("\n", error.Problems);
            StringAssert.Contains("'Keywords' is missing", text);
            StringAssert.Contains("missing column(s) Category", text);
            StringAssert.Contains("SET-033 is missing", text);
        }

        [Test]
        public void CommittedAssetsMatchTheSheet()
        {
            var database = GameDatabase.Load();
            Assert.IsNotNull(database, "Run Game > Rebuild game data");

            var cards = CardAssets.Cards(GameDataImport.DataFolder);
            var sheet = SheetParser.Parse(GameDataImport.SheetPath, cards);

            Assert.IsTrue(database.monsters.Cast<CardDefinition>().Concat(database.equipment).Concat(database.abilities)
                .All(card => card.cardAbilities.Length > 0));
            CollectionAssert.AreEqual(cards, database.monsters.Cast<CardDefinition>().Concat(database.equipment)
                .Concat(database.abilities).OrderBy(card => card.id, System.StringComparer.Ordinal));
            CollectionAssert.AreEqual(sheet.Encounters.Select(entry => entry.Id), database.encounters.Select(e => e.id));
            CollectionAssert.AreEqual(sheet.EnemyDecks.Select(entry => entry.Id), database.enemyDecks.Select(d => d.id));
            CollectionAssert.AreEqual(
                sheet.EnemyAiTemplates.Select(entry => entry.Id), database.enemyAiTemplates.Select(a => a.id));
            CollectionAssert.AreEqual(sheet.GameItems.Select(entry => entry.Id), database.gameItems.Select(item => item.id));
            CollectionAssert.AreEqual(sheet.Recipes.Select(entry => entry.Id), database.recipes.Select(r => r.name.Split(' ')[0]));
            Assert.AreEqual(sheet.Settings["SET-001"], database.settings.heroHealth);

            // A rebuild into a scratch folder gives the same values as the committed assets.
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.CreateFolder("Assets", Folder.Substring("Assets/".Length));
            AssetDatabase.CopyAsset(CardAssets.CardFolder(GameDataImport.DataFolder), CardAssets.CardFolder(Folder));
            GameDataBuilder.Build(GameDataImport.SheetPath, Folder);
            var rebuilt = Database();
            CollectionAssert.AreEqual(rebuilt.monsters.Select(Values), database.monsters.Select(Values));
            CollectionAssert.AreEqual(rebuilt.equipment.Select(Values), database.equipment.Select(Values));
            CollectionAssert.AreEqual(rebuilt.abilities.Select(Values), database.abilities.Select(Values));
            CollectionAssert.AreEqual(rebuilt.monsters.Select(Abilities), database.monsters.Select(Abilities));
            CollectionAssert.AreEqual(rebuilt.equipment.Select(Abilities), database.equipment.Select(Abilities));
            CollectionAssert.AreEqual(rebuilt.abilities.Select(Abilities), database.abilities.Select(Abilities));
            Assert.AreEqual(WithoutLinks(rebuilt.settings), WithoutLinks(database.settings));
            CollectionAssert.AreEqual(rebuilt.monsters.Select(Stats), database.monsters.Select(Stats));
            CollectionAssert.AreEqual(rebuilt.equipment.Select(Stats), database.equipment.Select(Stats));
            CollectionAssert.AreEqual(rebuilt.abilities.Select(Stats), database.abilities.Select(Stats));
            CollectionAssert.AreEqual(rebuilt.encounters.Select(Stats), database.encounters.Select(Stats));
            Assert.AreEqual(Stats(rebuilt.settings), Stats(database.settings));
            CollectionAssert.AreEqual(rebuilt.enemyDecks.Select(DeckCards), database.enemyDecks.Select(DeckCards));
            CollectionAssert.AreEqual(
                rebuilt.enemyAiTemplates.Select(Decisions), database.enemyAiTemplates.Select(Decisions));
            CollectionAssert.AreEqual(rebuilt.encounters.Select(EnemyIds), database.encounters.Select(EnemyIds));
            CollectionAssert.AreEqual(rebuilt.gameItems.Select(GameItemValues), database.gameItems.Select(GameItemValues));
            CollectionAssert.AreEqual(rebuilt.monsters.Select(Drops), database.monsters.Select(Drops));
            CollectionAssert.AreEqual(rebuilt.recipes.Select(RecipeValues), database.recipes.Select(RecipeValues));
        }

        private static string GameItemValues(GameItemDefinition item) =>
            $"{item.id} {item.displayName} {item.gameItemCategory} {item.description}";

        private static string Drops(MonsterCard monster) => string.Join(",",
            monster.drops.Select(drop => $"{((GameItemDefinition)drop.itemData).id} {drop.count}"));

        private static CardDefinition CraftedCard(CraftingRecipe recipe) =>
            ((CardGameItemData)recipe.outputItems.Single().itemData).card;

        private static string RecipeValues(CraftingRecipe recipe) => $"{recipe.name} {CraftedCard(recipe).id} "
            + string.Join(",", recipe.inputItems.Select(input =>
                $"{((GameItemDefinition)input.itemData).id} {input.count}"));

        private static string DeckCards(EnemyDeck deck) => string.Join(",",
            deck.cards.Select(entry => $"{entry.card.id} {entry.copiesInDeck} {entry.copiesInStartingHand}"));

        private static string Decisions(EnemyAiTemplate aiTemplate) =>
            $"{string.Join(",", aiTemplate.heroPriorities)} {aiTemplate.stopsProtectingItselfFromRound}";

        private static string EnemyIds(EncounterDefinition encounter) =>
            $"{(encounter.enemyDeck == null ? "" : encounter.enemyDeck.id)} "
            + $"{(encounter.enemyAiTemplate == null ? "" : encounter.enemyAiTemplate.id)}";

        private static string Stats(IStatSetOwner owner) => string.Join("; ", owner.StatSets
            .Where(statSet => statSet != null).Select(statSet => string.Join(",",
                statSet.statSetEntries.Select(entry => $"{entry.statDefinition.name} {entry.startingValue}"))));

        private static string Abilities(CardDefinition card) => string.Join("; ", card.AllAbilities.Select(ability =>
            $"{ability.abilityScript.name} {ability.description} {ability.effectAmount} {ability.durationInTurns} "
            + string.Join(",", ability.abilityEffects.Select(abilityEffect =>
                $"{abilityEffect.durationType} {abilityEffect.duration} "
                + string.Join(" ", abilityEffect.modifiers.Select(modifier =>
                    $"{modifier.statDefinition.name} {modifier.operation} {modifier.amount}"))))));

        /// <summary>An asset's values without the links, which differ between two folders.</summary>
        private static string Values(CardDefinition card) => WithoutLinks(card);

        private static string WithoutLinks(Object asset) => System.Text.RegularExpressions.Regex.Replace(
            EditorJsonUtility.ToJson(asset),
            "\"(behaviour|m_Script|cardStatSet|creatureStatSet|playerHeroStatSet)\":\\{[^}]*\\}"
            + "|\"(keywords|cardAbilities|creatureAbilities|drops)\":\\[[^\\]]*\\]", "");

        private System.Collections.Generic.List<string> Build(SampleSheet sheet)
        {
            sheet.Write(sheetPath);
            return GameDataBuilder.Build(sheetPath, Folder);
        }

        private static GameDatabase Database() =>
            AssetDatabase.LoadAssetAtPath<GameDatabase>($"{Folder}/Resources/{GameDatabase.ResourceName}.asset");
    }
}
