using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Data
{
    /// <summary>Lists every bad entry. An empty list means the data can be used.</summary>
    public static class GameDataValidator
    {
        public static List<string> Validate(GameData data)
        {
            var problems = new List<string>();

            CheckIds("monsters", data.Monsters.Select(entry => entry.id), problems);
            CheckIds("equipment", data.Equipment.Select(entry => entry.id), problems);
            CheckIds("abilities", data.Abilities.Select(entry => entry.id), problems);
            CheckIds("encounters", data.Encounters.Select(entry => entry.id), problems);
            CheckIds("keywords", data.Keywords.Select(entry => entry.id), problems);
            CheckIds("behaviours", data.Behaviours.Select(entry => entry.id), problems);
            CheckIds("settings", data.Settings.Select(entry => entry.id), problems);

            foreach (var behaviour in data.Behaviours.Where(entry => !KnownIds.Behaviours.Contains(entry.id)))
            {
                problems.Add($"{behaviour.id}: this behaviour has no code yet");
            }

            foreach (var keyword in data.Keywords.Where(entry => !KnownIds.Keywords.Contains(entry.id)))
            {
                problems.Add($"{keyword.id}: this keyword has no code yet");
            }

            foreach (var monster in data.Monsters)
            {
                if (data.Behaviours.All(entry => entry.id != monster.behaviourId))
                {
                    problems.Add($"{monster.id}: unknown behaviour '{monster.behaviourId}'");
                }

                if (!string.IsNullOrEmpty(monster.keywordId) && data.Keywords.All(entry => entry.id != monster.keywordId))
                {
                    problems.Add($"{monster.id}: unknown keyword '{monster.keywordId}'");
                }

                if (monster.health < 1 || monster.range < 1)
                {
                    problems.Add($"{monster.id}: health and range must be at least 1");
                }

                if (monster.cost < 0 || monster.attack < 0 || monster.move < 0 || monster.speed < 0)
                {
                    problems.Add($"{monster.id}: cost, attack, move and speed cannot be negative");
                }
            }

            foreach (var card in data.Equipment.Where(entry => entry.cost < 0 || entry.copies < 0))
            {
                problems.Add($"{card.id}: cost and copies cannot be negative");
            }

            foreach (var card in data.Abilities)
            {
                if (!KnownIds.Effects.Contains(card.effect))
                {
                    problems.Add($"{card.id}: unknown effect '{card.effect}'");
                }

                if (card.cost < 0 || card.copies < 0)
                {
                    problems.Add($"{card.id}: cost and copies cannot be negative");
                }
            }

            var missing = Enumerable.Range(1, SettingIds.Count)
                .Select(SettingIds.At)
                .Where(id => data.Settings.All(setting => setting.id != id))
                .ToList();
            problems.AddRange(missing.Select(id => $"settings: {id} is missing"));

            if (missing.Count == 0)
            {
                foreach (var encounter in data.Encounters)
                {
                    CheckEncounter(data, encounter, problems);
                }
            }

            return problems;
        }

        private static void CheckIds(string file, IEnumerable<string> ids, List<string> problems)
        {
            var seen = new HashSet<string>();
            foreach (var id in ids)
            {
                if (string.IsNullOrEmpty(id))
                {
                    problems.Add($"{file}: an entry has no ID");
                }
                else if (!seen.Add(id))
                {
                    problems.Add($"{file}: {id} is used twice");
                }
            }

            if (seen.Count == 0)
            {
                problems.Add($"{file}: has no entries");
            }
        }

        private static void CheckEncounter(GameData data, EncounterDefinition encounter, List<string> problems)
        {
            var used = new HashSet<string>();
            var monsters = encounter.monsters ?? Array.Empty<EncounterMonster>();

            if (encounter.type != "Wild" && encounter.type != "Leader")
            {
                problems.Add($"{encounter.id}: type must be Wild or Leader");
            }

            if (monsters.Length == 0)
            {
                problems.Add($"{encounter.id}: has no monster");
            }

            foreach (var placed in monsters)
            {
                if (data.Monsters.All(monster => monster.id != placed.monsterId))
                {
                    problems.Add($"{encounter.id}: unknown monster '{placed.monsterId}'");
                }

                CheckSquare(data, encounter.id, placed.square, used, problems);
            }

            bool hasHero = encounter.enemyHeroHealth > 0 || !string.IsNullOrEmpty(encounter.enemyHeroSquare);
            if (encounter.IsLeader)
            {
                if (encounter.enemyHeroHealth < 1)
                {
                    problems.Add($"{encounter.id}: a Leader encounter needs an enemy hero");
                }

                CheckSquare(data, encounter.id, encounter.enemyHeroSquare, used, problems);
            }
            else if (hasHero)
            {
                problems.Add($"{encounter.id}: a Wild encounter cannot have an enemy hero");
            }
        }

        private static void CheckSquare(GameData data, string id, string text, HashSet<string> used, List<string> problems)
        {
            if (!GridSquare.TryParse(text, out var square)
                || square.Column > data.WholeSetting(SettingIds.GridWidth)
                || square.Row > data.WholeSetting(SettingIds.GridHeight))
            {
                problems.Add($"{id}: square '{text}' is not on the grid");
            }
            else if (!used.Add(text))
            {
                problems.Add($"{id}: square '{text}' is used twice");
            }
        }
    }
}
