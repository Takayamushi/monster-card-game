using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
            var data = SheetParser.Parse(sheetPath);
            var builder = new GameDataBuilder(root);
            builder.Build(data);
            return builder.changes;
        }

        private void Build(SheetData data)
        {
            var behaviours = BuildAll("Behaviours", data.Behaviours);
            var keywords = BuildAll("Keywords", data.Keywords);
            var effects = BuildAll("Effects", data.Effects);
            var monsters = BuildAll("Cards/Monsters", data.Monsters);
            var equipment = BuildAll("Cards/Equipment", data.Equipment);
            var abilities = BuildAll("Cards/Abilities", data.Abilities);
            var enemyDecks = BuildAll("Enemies/Decks", data.EnemyDecks);
            var enemyAiTemplates = BuildAll("Enemies/AI", data.EnemyAiTemplates);
            var encounters = BuildAll("Encounters", data.Encounters);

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

            Write<GameDatabase>($"{root}/Resources/{GameDatabase.ResourceName}.asset", "database", database =>
            {
                database.behaviours = behaviours;
                database.keywords = keywords;
                database.effects = effects;
                database.monsters = monsters;
                database.equipment = equipment;
                database.abilities = abilities;
                database.encounters = encounters;
                database.enemyDecks = enemyDecks;
                database.enemyAiTemplates = enemyAiTemplates;
                database.settings = settings;
            });

            AssetDatabase.SaveAssets();
        }

        private T[] BuildAll<T>(string folder, List<SheetEntry<T>> entries) where T : DataDefinition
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

                if (wanted.TryGetValue(asset.id, out var type) && asset.GetType() == type && !existing.ContainsKey(asset.id))
                {
                    existing.Add(asset.id, asset);
                }
                else
                {
                    changes.Add($"removed {asset.id} {asset.displayName}");
                    AssetDatabase.DeleteAsset(assetPath);
                }
            }

            var result = new List<T>();
            foreach (var entry in entries)
            {
                var fileName = string.Concat($"{entry.Id} {entry.Name}".Split(Path.GetInvalidFileNameChars()));
                void Apply(T target)
                {
                    target.id = entry.Id;
                    target.displayName = entry.Name;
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
            var before = Snapshot(asset);
            apply();
            StatSetAssets.Save(asset);
            if (Snapshot(asset) != before)
            {
                EditorUtility.SetDirty(asset);
                // Saved at once: creating later assets can reload this one and drop unsaved values.
                AssetDatabase.SaveAssetIfDirty(asset);
                changes.Add($"updated {label}");
            }
        }

        /// <summary>An asset's values, with those of the stat sets inside it.</summary>
        private static string Snapshot(Object asset) => string.Join("\n",
            StatSetAssets.With(asset).Select(EditorJsonUtility.ToJson));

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
            StatSetAssets.Save(asset);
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
