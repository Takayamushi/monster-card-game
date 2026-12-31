using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using SharedEngine.Crafting;
using SharedEngine.Items;
using UnityEditor;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>
    /// Creates and updates the data assets from checked sheet data. An asset is matched by its ID and updated
    /// in place, so references to it survive. An asset whose row is gone is deleted.
    /// </summary>
    public class GameDataBuilder
    {
        private readonly string root;
        private readonly AssetLinks links = new();
        private readonly List<string> changes = new();

        private GameDataBuilder(string root)
        {
            this.root = root;
        }

        /// <summary>Returns what changed. Throws SheetException, changing nothing, if the sheet has bad entries.</summary>
        public static List<string> Build(string sheetPath, string root)
        {
            var cards = CardAssets.Cards(root);
            var data = SheetParser.Parse(sheetPath, cards);
            var builder = new GameDataBuilder(root);
            builder.Build(data, cards);
            return builder.changes;
        }

        private void Build(SheetData data, List<CardDefinition> cards)
        {
            var behaviours = BuildSheetAssets("Behaviours", data.Behaviours);
            var keywords = BuildSheetAssets("Keywords", data.Keywords);
            var abilityScripts = BuildAbilityScripts();
            var gameItems = BuildSheetAssets("GameItems", data.GameItems);
            var settings = Write<GameSettings>($"{root}/GameSettings.asset", "settings", settings =>
            {
                foreach (var field in typeof(GameSettings).GetFields()
                             .Where(field => field.GetCustomAttribute<SheetSettingAttribute>() != null))
                {
                    var id = field.GetCustomAttribute<SheetSettingAttribute>().Id;
                    var value = data.Settings[id];
                    field.SetValue(settings, field.FieldType == typeof(int) ? (object)(int)value : value);
                }

                settings.playerHeroStatSet = CombatStatSets.Hero(settings.playerHeroStatSet, settings.heroHealth,
                    settings.heroAttackDamage, settings.heroMoveDistance, settings.heroAttackRange,
                    settings.startingMana, settings.manaPerTurn, settings.maximumMana);
            });

            UpdateCards(data, cards, settings);
            var recipes = BuildRecipes(data.Recipes);
            var enemyDecks = BuildSheetAssets("Enemies/Decks", data.EnemyDecks);
            var enemyAiTemplates = BuildSheetAssets("Enemies/AI", data.EnemyAiTemplates);
            var encounters = BuildSheetAssets("Encounters", data.Encounters);

            Write<GameDatabase>($"{root}/Resources/{GameDatabase.ResourceName}.asset", "database", database =>
            {
                database.behaviours = behaviours;
                database.keywords = keywords;
                database.abilityScripts = abilityScripts;
                CardAssets.List(database, cards);
                database.encounters = encounters;
                database.enemyDecks = enemyDecks;
                database.enemyAiTemplates = enemyAiTemplates;
                database.gameItems = gameItems;
                database.recipes = recipes;
                database.settings = settings;
            });

            AssetDatabase.SaveAssets();
        }

        /// <summary>One asset for each script in code, which every card that uses it shares.</summary>
        private CardAbilityScript[] BuildAbilityScripts()
        {
            var abilityScripts = new List<CardAbilityScript>();
            var scriptTypes = TypeCache.GetTypesDerivedFrom<CardAbilityScript>()
                .Select(type => (type, script: type.GetCustomAttribute<CardScriptAttribute>()))
                .Where(entry => entry.script != null)
                .OrderBy(entry => entry.script.ScriptName);
            foreach (var (type, script) in scriptTypes)
            {
                var path = $"{root}/AbilityScripts/{script.ScriptName}.asset";
                var abilityScript = AssetDatabase.LoadAssetAtPath<CardAbilityScript>(path);
                if (abilityScript == null)
                {
                    CreateFolder($"{root}/AbilityScripts");
                    abilityScript = (CardAbilityScript)ScriptableObject.CreateInstance(type);
                    AssetDatabase.CreateAsset(abilityScript, path);
                    changes.Add($"added script {script.ScriptName}");
                }

                links.AbilityScripts[script.ScriptName] = abilityScript;
                abilityScripts.Add(abilityScript);
            }

            return abilityScripts.ToArray();
        }

        /// <summary>
        /// Cards are made in the Card Editor. The import only gives a monster its drops and balance points, and
        /// builds each card's abilities again, which completes a card changed outside the window.
        /// </summary>
        private void UpdateCards(SheetData data, List<CardDefinition> cards, GameSettings settings)
        {
            foreach (var card in cards)
            {
                links.Assets[card.id] = card;
            }

            foreach (var card in cards)
            {
                Update(card, $"{card.id} {card.displayName}", () =>
                {
                    if (card is MonsterCard monster)
                    {
                        monster.drops = data.MonsterDrops.TryGetValue(card.id, out var drops)
                            ? drops.Select(drop => new ItemCount(
                                links.Get<GameItemDefinition>(drop.GameItemId), drop.Count)).ToArray()
                            : System.Array.Empty<ItemCount>();
                        monster.balancePoints = MonsterBalance.Points(monster, settings);
                    }

                    CardAbilityAssets.Rebuild(card, links.AbilityScripts);
                });
            }
        }

        private T[] BuildSheetAssets<T>(string folder, List<SheetEntry<T>> entries)
            where T : ScriptableObject, ISheetAsset =>
            BuildAll(folder, entries, asset => asset.SheetId, (asset, id, displayName) =>
            {
                asset.SheetId = id;
                asset.SheetName = displayName;
            });

        /// <summary>A recipe has no ID field, so its file name starts with it.</summary>
        private CraftingRecipe[] BuildRecipes(List<SheetEntry<CraftingRecipe>> entries) =>
            BuildAll("Recipes", entries, recipe => recipe.name.Split(' ')[0],
                (recipe, _, displayName) => recipe.displayName = displayName);

        private T[] BuildAll<T>(string folder, List<SheetEntry<T>> entries, System.Func<T, string> idOf,
            System.Action<T, string, string> identify) where T : ScriptableObject
        {
            var path = $"{root}/{folder}";
            CreateFolder(path);

            var existing = new Dictionary<string, T>();
            var wanted = entries.GroupBy(entry => entry.Id).ToDictionary(group => group.Key, group => group.First().AssetType);
            // A file with stat sets inside it can be found more than once.
            foreach (var guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { path }).Distinct())
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
                if (asset == null)
                {
                    continue;
                }

                if (wanted.TryGetValue(idOf(asset), out var type) && asset.GetType() == type
                    && !existing.ContainsKey(idOf(asset)))
                {
                    existing.Add(idOf(asset), asset);
                }
                else
                {
                    changes.Add($"removed {asset.name}");
                    AssetDatabase.DeleteAsset(assetPath);
                }
            }

            var result = new List<T>();
            foreach (var entry in entries)
            {
                var fileName = string.Concat($"{entry.Id} {entry.Name}".Split(Path.GetInvalidFileNameChars()));
                void Apply(T target)
                {
                    identify(target, entry.Id, entry.Name);
                    entry.Apply(target, links);
                }

                if (!existing.TryGetValue(entry.Id, out var asset))
                {
                    asset = Create<T>($"{path}/{fileName}.asset", entry.AssetType, Apply);
                    changes.Add($"added {entry.Id} {entry.Name}");
                }
                else
                {
                    if (asset.name != fileName)
                    {
                        AssetDatabase.RenameAsset(AssetDatabase.GetAssetPath(asset), fileName);
                    }

                    Update(asset, $"{entry.Id} {entry.Name}", () => Apply(asset));
                }

                links.Assets[entry.Id] = asset;
                result.Add(asset);
            }

            return result.ToArray();
        }

        private void Update(Object asset, string label, System.Action apply)
        {
            var before = OwnedSubAssets.Snapshot(asset);
            apply();
            OwnedSubAssets.Save(asset);
            if (OwnedSubAssets.Snapshot(asset) != before)
            {
                EditorUtility.SetDirty(asset);
                // Saved at once: creating later assets can reload this one and drop unsaved values.
                AssetDatabase.SaveAssetIfDirty(asset);
                changes.Add($"updated {label}");
            }
        }

        private T Write<T>(string path, string label, System.Action<T> apply) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
                asset = Create(path, typeof(T), apply);
                changes.Add($"added {label}");
            }
            else
            {
                Update(asset, label, () => apply(asset));
            }

            return asset;
        }

        // The values are set before the file is written, so a new asset is never on disk without them.
        private static T Create<T>(string path, System.Type type, System.Action<T> apply) where T : ScriptableObject
        {
            var asset = (T)ScriptableObject.CreateInstance(type);
            apply(asset);
            AssetDatabase.CreateAsset(asset, path);
            OwnedSubAssets.Save(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
            return asset;
        }

        private static void CreateFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            CreateFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
