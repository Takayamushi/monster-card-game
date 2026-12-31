using System.Linq;
using Game.Cards.Editor;
using Game.Data;
using Game.Data.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Game.Cards.Tests
{
    /// <summary>The Card Editor's model, on a copy of the project's cards and effects.</summary>
    public class CardEditorTests
    {
        private const string Folder = "Assets/CardEditorTestOutput";

        private CardCatalog catalog;
        private CardEdits edits;
        private CardAssetCommands commands;

        [SetUp]
        public void SetUp()
        {
            AssetDatabase.DeleteAsset(Folder);
            AssetDatabase.CreateFolder("Assets", "CardEditorTestOutput");
            foreach (var folder in new[] { "Cards", "CardEffects", "AbilityScripts" })
            {
                AssetDatabase.CopyAsset($"{GameDataImport.DataFolder}/{folder}", $"{Folder}/{folder}");
            }

            var committed = GameDatabase.Load();
            var database = ScriptableObject.CreateInstance<GameDatabase>();
            database.settings = committed.settings;
            database.behaviours = committed.behaviours;
            database.keywords = committed.keywords;
            database.encounters = new EncounterDefinition[0];
            database.enemyDecks = new EnemyDeck[0];
            database.recipes = new SharedEngine.Crafting.CraftingRecipe[0];
            AssetDatabase.CreateFolder(Folder, "Resources");
            AssetDatabase.CreateAsset(database, $"{Folder}/Resources/{GameDatabase.ResourceName}.asset");

            catalog = new CardCatalog(Folder);
            // The copied cards still point at the project's effects; these point them at the copies.
            foreach (var card in catalog.Cards)
            {
                foreach (var entry in card.effects)
                {
                    entry.effect = catalog.Effects.Single(effect => effect.id == entry.effect.id);
                }
            }

            edits = new CardEdits(catalog);
            commands = new CardAssetCommands(catalog);
        }

        [TearDown]
        public void TearDown() => AssetDatabase.DeleteAsset(Folder);

        [Test]
        public void UndoingANewCardOrEffectDeletesItsFile()
        {
            var card = commands.CreateCard(CardType.Ability);
            var effect = commands.CreateEffect(CardType.Ability);
            var cardPath = AssetDatabase.GetAssetPath(card);
            var effectPath = AssetDatabase.GetAssetPath(effect);

            Undo.PerformUndo();
            commands.DeleteUndone();

            Assert.IsNull(AssetDatabase.LoadAssetAtPath<CardEffectDefinition>(effectPath));
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<CardDefinition>(cardPath));

            Undo.PerformUndo();
            commands.DeleteUndone();

            Assert.IsNull(AssetDatabase.LoadAssetAtPath<CardDefinition>(cardPath));
        }

        [Test]
        public void UndoingAnAddedEffectLeavesNothingInTheCardFile()
        {
            var card = commands.CreateCard(CardType.Ability);
            var path = AssetDatabase.GetAssetPath(card);
            var before = AssetDatabase.LoadAllAssetsAtPath(path).Length;
            Undo.IncrementCurrentGroup();
            edits.AddEffect(card, catalog.Effects.First(effect => effect.cardType == CardType.Ability));

            Undo.PerformUndo();
            catalog.Refresh(card);

            Assert.AreEqual(before, AssetDatabase.LoadAllAssetsAtPath(path).Length);
        }

        [Test]
        public void EveryCardAndEffectInTheProjectIsFinished() =>
            Assert.That(CardProblems.All(new CardCatalog()), Is.Empty);

        [Test]
        public void EveryCardInTheProjectIsUpToDate()
        {
            foreach (var card in catalog.Cards)
            {
                var text = card.BuildDescription();
                var names = card.AllAbilities.Select(ability => ability.name).ToArray();

                catalog.Refresh(card);

                Assert.AreEqual(text, card.BuildDescription(), card.displayName);
                CollectionAssert.AreEqual(names, card.AllAbilities.Select(ability => ability.name), card.displayName);
            }
        }

        [Test]
        public void ANewCardGetsTheNextIdAndJoinsTheGamesCards()
        {
            var expected = catalog.NextCardId(CardType.Monster);

            var card = (MonsterCard)commands.CreateCard(CardType.Monster);

            Assert.AreEqual(expected, card.id);
            Assert.AreEqual("New monster", card.displayName);
            CollectionAssert.Contains(catalog.Database.monsters, card);
            Assert.AreEqual($"{card.id} New monster", System.IO.Path.GetFileNameWithoutExtension(
                AssetDatabase.GetAssetPath(card)));
            Assert.AreEqual("Summon creature", card.cardAbilities.Single().abilityScript.name);
        }

        [Test]
        public void AddingEffectsBuildsTheAbilitiesAndText()
        {
            var card = (AbilityCard)commands.CreateCard(CardType.Ability);
            var damage = catalog.Effects.Single(effect => effect.displayName == "Damage");

            edits.AddEffect(card, damage);
            edits.SetAmount(card, 0, 4);

            Assert.AreEqual($"{card.id}-A1 Damage", card.cardAbilities.Single().name);
            Assert.AreEqual(-4, card.cardAbilities.Single().abilityEffects.Single().modifiers.Single().amount);
            Assert.AreEqual("Deals 4 damage to a target within 3 squares of the hero", card.BuildDescription());
            Assert.That(CardProblems.Of(card, catalog), Is.Empty);
        }

        [Test]
        public void AHealOnAMonsterThatIsNoSupporterIsReported()
        {
            var card = (MonsterCard)commands.CreateCard(CardType.Monster);
            edits.SetBehaviour(card, catalog.Database.behaviours
                .First(behaviour => behaviour.monsterBehaviour == MonsterBehaviour.Hunter));

            edits.AddEffect(card, catalog.Effects.Single(effect => effect.displayName == "Heal ally"));

            Assert.AreEqual(CardField.Effects, CardProblems.Of(card, catalog).Single().Field);
        }

        [Test]
        public void AMonsterCanHaveSeveralKeywords()
        {
            var card = (MonsterCard)commands.CreateCard(CardType.Monster);
            var points = card.balancePoints;

            foreach (var keyword in catalog.Database.keywords)
            {
                edits.AddKeyword(card, keyword);
            }

            Assert.AreEqual(catalog.Database.keywords, card.keywords);
            Assert.AreEqual(points + catalog.Database.keywords.Sum(keyword => keyword.balancePoints), card.balancePoints);
        }

        [Test]
        public void ADuplicateHasItsOwnIdNameAndAbilities()
        {
            var original = catalog.Cards.OfType<EquipmentCard>().First();

            var copy = commands.Duplicate(original);

            Assert.AreNotEqual(original.id, copy.id);
            Assert.AreEqual($"{original.displayName} copy", copy.displayName);
            Assert.AreNotSame(original.cardAbilities.Single(), copy.cardAbilities.Single());
            Assert.AreEqual(original.BuildDescription(), copy.BuildDescription());
        }

        [Test]
        public void ACardInUseIsNotDeleted()
        {
            var card = catalog.Cards.OfType<MonsterCard>().First(monster => monster.drops.Length > 0);

            Assert.IsFalse(commands.Delete(card));
            CollectionAssert.Contains(catalog.Cards, card);
        }

        [Test]
        public void AnUnusedCardIsDeleted()
        {
            var card = commands.CreateCard(CardType.Equipment);
            var path = AssetDatabase.GetAssetPath(card);

            Assert.IsTrue(commands.Delete(card));

            Assert.IsNull(AssetDatabase.LoadAssetAtPath<EquipmentCard>(path));
            CollectionAssert.DoesNotContain(catalog.Cards, card);
        }

        [Test]
        public void ProblemsAreReportedForAHalfFinishedCard()
        {
            var card = (AbilityCard)commands.CreateCard(CardType.Ability);
            edits.SetName(card, "");
            edits.SetNumber(card, CardField.DefaultCopies, 0);

            var fields = CardProblems.Of(card, catalog).Select(problem => problem.Field).ToArray();

            CollectionAssert.AreEquivalent(
                new[] { CardField.Name, CardField.Effects, CardField.DefaultCopies }, fields);
        }

        [Test]
        public void ValuesOutOfRangeAreBroughtIntoIt()
        {
            var card = (MonsterCard)commands.CreateCard(CardType.Monster);

            edits.SetNumber(card, CardField.Health, 0);
            edits.SetNumber(card, CardField.DefaultCopies, 9);

            Assert.AreEqual(1, card.Health);
            Assert.AreEqual(catalog.CopyLimit(CardType.Monster), card.defaultCopies);
        }

        [Test]
        public void ChangingAnEffectChangesTheCardsThatUseIt()
        {
            var effect = catalog.Effects.Single(other => other.displayName == "Damage");
            var card = catalog.Cards.First(other => other.effects.Any(entry => entry.effect == effect));

            edits.SetText(effect, "Burns for {amount}");

            StringAssert.StartsWith("Burns for ", card.BuildDescription());
        }
    }
}
