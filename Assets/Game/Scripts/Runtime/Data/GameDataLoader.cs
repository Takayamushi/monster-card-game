using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Data
{
    public class GameDataException : Exception
    {
        public IReadOnlyList<string> Problems { get; }

        public GameDataException(IReadOnlyList<string> problems)
            : base("Bad game data:\n" + string.Join("\n", problems))
        {
            Problems = problems;
        }
    }

    /// <summary>Reads the data files from Assets/Game/Data/Resources/GameData.</summary>
    public static class GameDataLoader
    {
        [Serializable]
        private class FileContents<T>
        {
            public T[] items;
        }

        /// <summary>Loads and checks the data. Throws GameDataException listing every bad entry.</summary>
        public static GameData Load()
        {
            var problems = new List<string>();
            var data = new GameData
            {
                Monsters = Read<MonsterDefinition>("monsters", problems),
                Equipment = Read<EquipmentDefinition>("equipment", problems),
                Abilities = Read<AbilityDefinition>("abilities", problems),
                Encounters = Read<EncounterDefinition>("encounters", problems),
                Keywords = Read<KeywordDefinition>("keywords", problems),
                Behaviours = Read<BehaviourDefinition>("behaviours", problems),
                Settings = Read<SettingDefinition>("settings", problems)
            };

            if (problems.Count == 0)
            {
                problems.AddRange(GameDataValidator.Validate(data));
            }

            if (problems.Count > 0)
            {
                throw new GameDataException(problems);
            }

            return data;
        }

        public static T[] Parse<T>(string file, string json, List<string> problems)
        {
            try
            {
                var contents = JsonUtility.FromJson<FileContents<T>>(json);
                if (contents?.items != null)
                {
                    return contents.items;
                }

                problems.Add($"{file}: has no \"items\" list");
            }
            catch (ArgumentException error)
            {
                problems.Add($"{file}: cannot be read ({error.Message})");
            }

            return Array.Empty<T>();
        }

        private static T[] Read<T>(string file, List<string> problems)
        {
            var asset = Resources.Load<TextAsset>("GameData/" + file);
            if (asset != null)
            {
                return Parse<T>(file, asset.text, problems);
            }

            problems.Add($"{file}: file is missing");
            return Array.Empty<T>();
        }
    }
}
