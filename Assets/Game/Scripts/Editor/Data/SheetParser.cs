using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Game.Data.Editor
{
    public class SheetException : Exception
    {
        public IReadOnlyList<string> Problems { get; }

        public SheetException(IReadOnlyList<string> problems)
            : base("Nothing was changed. Problems in the balancing sheet:\n" + string.Join("\n", problems))
        {
            Problems = problems;
        }
    }

    /// <summary>Checks every entry of the sheet. Throws SheetException listing all the bad ones.</summary>
    public class SheetParser
    {
        private readonly Dictionary<string, SortedDictionary<int, Dictionary<string, string>>> tabs;
        private readonly List<string> problems = new();

        private SheetParser(Dictionary<string, SortedDictionary<int, Dictionary<string, string>>> tabs)
        {
            this.tabs = tabs;
        }

        public static SheetData Parse(string path) => new SheetParser(XlsxReader.Read(path)).Parse();

        private SheetData Parse()
        {
            var data = new SheetData();
            var behaviours = ParseBehaviours(data);
            var keywords = ParseKeywords(data);
            var monsters = ParseMonsters(data, behaviours, keywords);
            ParseEquipment(data);
            ParseAbilities(data);
            ParseSettings(data);
            ParseEncounters(data, monsters);

            if (problems.Count > 0)
            {
                throw new SheetException(problems);
            }

            return data;
        }

        private Dictionary<string, string> ParseBehaviours(SheetData data)
        {
            var rows = Entries("Behaviours", "BEH", "Behaviour", "What the monster does");
            foreach (var row in rows)
            {
                var index = Number(row.Id) - 1;
                if (!Enum.IsDefined(typeof(MonsterBehaviour), index))
                {
                    row.Problem("this behaviour has no code yet");
                }

                var description = row.Text("What the monster does");
                data.Behaviours.Add(row.Entry<BehaviourDefinition>((asset, _) =>
                {
                    asset.kind = (MonsterBehaviour)index;
                    asset.description = description;
                }));
            }

            return ByName(rows);
        }

        private Dictionary<string, string> ParseKeywords(SheetData data)
        {
            var rows = Entries("Keywords", "KEY", "Keyword", "What it does");
            foreach (var row in rows)
            {
                var index = Number(row.Id) - 1;
                if (!Enum.IsDefined(typeof(MonsterKeyword), index))
                {
                    row.Problem("this keyword has no code yet");
                }

                var description = row.Text("What it does");
                data.Keywords.Add(row.Entry<KeywordDefinition>((asset, _) =>
                {
                    asset.kind = (MonsterKeyword)index;
                    asset.description = description;
                }));
            }

            return ByName(rows);
        }

        private Dictionary<string, string> ParseMonsters(
            SheetData data, Dictionary<string, string> behaviours, Dictionary<string, string> keywords)
        {
            var points = new Dictionary<string, Row>();
            foreach (var row in Table("Monster checks", "Monster", "Points"))
            {
                points[row.Text("Monster", false)] = row;
            }

            var rows = Entries("Monsters", "MON", "Name", "Behaviour", "Cost", "Health", "Attack", "Move", "Range",
                "Speed", "Keyword", "Effect", "Effect amount", "Defeats to earn");
            foreach (var row in rows)
            {
                if (!points.TryGetValue(row.Name, out var check))
                {
                    row.Problem("has no row on the Monster checks tab");
                }

                var behaviour = row.Reference("Behaviour", behaviours, "behaviour");
                var keyword = row.Reference("Keyword", keywords, "keyword", false);
                var cost = row.Whole("Cost");
                var health = row.Whole("Health", minimum: 1);
                var attack = row.Whole("Attack");
                var move = row.Whole("Move");
                var range = row.Whole("Range", minimum: 1);
                var speed = row.Whole("Speed");
                var effectAmount = row.Whole("Effect amount", false);
                var effectText = row.Text("Effect", false);
                var defeats = row.Whole("Defeats to earn", minimum: 1);
                var worth = check?.Decimal("Points") ?? 0f;

                data.Monsters.Add(row.Entry<MonsterCard>((asset, links) =>
                {
                    asset.behaviour = links.Get<BehaviourDefinition>(behaviour);
                    asset.keyword = links.Get<KeywordDefinition>(keyword);
                    asset.cost = cost;
                    asset.health = health;
                    asset.attack = attack;
                    asset.move = move;
                    asset.range = range;
                    asset.speed = speed;
                    asset.effectAmount = effectAmount;
                    asset.effectText = effectText;
                    asset.defeatsToEarn = defeats;
                    asset.points = worth;
                }));
            }

            return ByName(rows);
        }

        private void ParseEquipment(SheetData data)
        {
            var rows = Entries("Equipment", "EQP", "Name", "Cost", "Copies", "Effect", "Health", "Attack", "Move",
                "Range", "Damage blocked");
            foreach (var row in rows)
            {
                var cost = row.Whole("Cost");
                var copies = row.Whole("Copies");
                var effectText = row.Text("Effect", false);
                var health = row.Whole("Health", false, -99);
                var attack = row.Whole("Attack", false, -99);
                var move = row.Whole("Move", false, -99);
                var range = row.Whole("Range", false, -99);
                var blocked = row.Whole("Damage blocked", false);

                data.Equipment.Add(row.Entry<EquipmentCard>((asset, _) =>
                {
                    asset.cost = cost;
                    asset.copies = copies;
                    asset.effectText = effectText;
                    asset.health = health;
                    asset.attack = attack;
                    asset.move = move;
                    asset.range = range;
                    asset.damageBlocked = blocked;
                }));
            }
        }

        private void ParseAbilities(SheetData data)
        {
            // The dropdown says "Choose target"; the code says ChooseTarget.
            var effects = Enum.GetNames(typeof(AbilityEffect)).ToDictionary(
                name => name == nameof(AbilityEffect.ChooseTarget) ? "Choose target" : name, name => name);

            var rows = Entries("Abilities", "ABL", "Name", "Cost", "Copies", "Effect", "Type", "Target", "Amount",
                "Reach", "Lasts (turns)", "Effect code");
            foreach (var row in rows)
            {
                var cost = row.Whole("Cost");
                var copies = row.Whole("Copies");
                var effect = row.Reference("Effect code", effects, "effect code");
                var effectText = row.Text("Effect", false);
                var type = row.Text("Type");
                var target = row.Text("Target");
                var amount = row.Whole("Amount", false);
                var reach = row.Whole("Reach", false);
                var lasts = row.Whole("Lasts (turns)", false);

                data.Abilities.Add(row.Entry<AbilityCard>((asset, _) =>
                {
                    asset.cost = cost;
                    asset.copies = copies;
                    asset.effect = (AbilityEffect)Enum.Parse(typeof(AbilityEffect), effect);
                    asset.effectText = effectText;
                    asset.type = type;
                    asset.target = target;
                    asset.amount = amount;
                    asset.reach = reach;
                    asset.lastsTurns = lasts;
                }));
            }
        }

        private void ParseSettings(SheetData data)
        {
            var fields = typeof(GameSettings).GetFields()
                .Where(field => field.GetCustomAttribute<SheetSettingAttribute>() != null)
                .ToDictionary(field => field.GetCustomAttribute<SheetSettingAttribute>().Id);

            foreach (var row in Entries("Settings", "SET", "Setting", "Value"))
            {
                if (!fields.TryGetValue(row.Id, out var field))
                {
                    row.Problem("this setting has no code yet");
                    continue;
                }

                data.Settings[row.Id] = field.FieldType == typeof(int) ? row.Whole("Value") : row.Decimal("Value");
            }

            foreach (var id in fields.Keys.Where(id => !data.Settings.ContainsKey(id)).OrderBy(id => id))
            {
                problems.Add($"Settings: {id} is missing");
            }
        }

        private void ParseEncounters(SheetData data, Dictionary<string, string> monsters)
        {
            var width = data.Settings.TryGetValue("SET-005", out var x) ? (int)x : 0;
            var height = data.Settings.TryGetValue("SET-006", out var y) ? (int)y : 0;

            var rows = Entries("Encounters", "ENC", "Name", "Type", "Player monster limit", "Monster 1", "Square 1",
                "Monster 2", "Square 2", "Monster 3", "Square 3", "Enemy hero health", "Enemy hero square");
            foreach (var row in rows)
            {
                var used = new HashSet<Vector2Int>();
                var placed = new List<(string monster, Vector2Int square)>();
                var named = 0;
                for (var slot = 1; slot <= 3; slot++)
                {
                    var hasMonster = row.Has($"Monster {slot}");
                    var hasSquare = row.Has($"Square {slot}");
                    if (hasMonster != hasSquare)
                    {
                        row.Problem($"monster {slot} or its square is missing");
                    }

                    var square = hasSquare ? Square(row, $"Square {slot}", width, height, used) : default;
                    var monster = row.Reference($"Monster {slot}", monsters, "monster", false);
                    named += hasMonster ? 1 : 0;
                    if (monster != null)
                    {
                        placed.Add((monster, square));
                    }
                }

                if (named == 0)
                {
                    row.Problem("has no monster");
                }

                var typeName = row.Text("Type");
                var type = typeName == "Leader" ? EncounterType.Leader : EncounterType.Wild;
                var heroHealth = 0;
                var heroSquare = default(Vector2Int);
                if (typeName == "Leader")
                {
                    if (!row.Has("Enemy hero health") || !row.Has("Enemy hero square"))
                    {
                        row.Problem("a Leader encounter needs an enemy hero health and square");
                    }
                    else
                    {
                        heroHealth = row.Whole("Enemy hero health", minimum: 1);
                        heroSquare = Square(row, "Enemy hero square", width, height, used);
                    }
                }
                else if (typeName == "Wild")
                {
                    if (row.Has("Enemy hero health") || row.Has("Enemy hero square"))
                    {
                        row.Problem("a Wild encounter cannot have an enemy hero");
                    }
                }
                else if (typeName != "")
                {
                    row.Problem($"type must be Wild or Leader, not '{typeName}'");
                }

                var limit = row.Whole("Player monster limit");
                data.Encounters.Add(row.Entry<EncounterDefinition>((asset, links) =>
                {
                    asset.type = type;
                    asset.playerMonsterLimit = limit;
                    asset.monsters = placed.Select(entry => new EncounterMonster
                    {
                        monster = links.Get<MonsterCard>(entry.monster),
                        square = entry.square
                    }).ToArray();
                    asset.enemyHeroHealth = heroHealth;
                    asset.enemyHeroSquare = heroSquare;
                }));
            }
        }

        /// <summary>A square such as D6 as column and row, counted from 1.</summary>
        private static Vector2Int Square(Row row, string column, int width, int height, HashSet<Vector2Int> used)
        {
            var text = row.Text(column);
            var match = Regex.Match(text, "^([A-Z])([1-9][0-9]?)$");
            var square = match.Success
                ? new Vector2Int(match.Groups[1].Value[0] - 'A' + 1, int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture))
                : default;
            if (!match.Success || square.x > width || square.y > height)
            {
                row.Problem($"square '{text}' is not on the grid");
            }
            else if (!used.Add(square))
            {
                row.Problem($"square '{text}' is used twice");
            }

            return square;
        }

        private static int Number(string id)
        {
            var match = Regex.Match(id, "[0-9]+$");
            return match.Success && int.TryParse(match.Value, out var number) ? number : 0;
        }

        private static Dictionary<string, string> ByName(List<Row> rows)
        {
            var result = new Dictionary<string, string>();
            foreach (var row in rows)
            {
                result[row.Name] = row.Id;
            }

            return result;
        }

        /// <summary>Rows below the header row, read by header text. Extra columns are ignored.</summary>
        private List<Row> Table(string tab, params string[] columns)
        {
            var result = new List<Row>();
            if (!tabs.TryGetValue(tab, out var rows))
            {
                problems.Add($"Tab '{tab}' is missing");
                return result;
            }

            var header = rows.FirstOrDefault(row => row.Value.TryGetValue("A", out var first) && first == columns[0]);
            if (header.Value == null)
            {
                problems.Add($"{tab}: no header row starting with '{columns[0]}'");
                return result;
            }

            var missing = columns.Where(column => !header.Value.ContainsValue(column)).ToList();
            if (missing.Count > 0)
            {
                problems.Add($"{tab}: missing column(s) {string.Join(", ", missing)}");
                return result;
            }

            foreach (var row in rows.Where(row => row.Key > header.Key))
            {
                var values = new Dictionary<string, string>();
                foreach (var cell in row.Value)
                {
                    if (header.Value.TryGetValue(cell.Key, out var name))
                    {
                        values[name] = cell.Value;
                    }
                }

                if (values.Count > 0)
                {
                    result.Add(new Row(problems, tab, row.Key, values));
                }
            }

            return result;
        }

        /// <summary>A table whose rows each need a name in the first column and a unique ID.</summary>
        private List<Row> Entries(string tab, string prefix, params string[] columns)
        {
            var rows = Table(tab, columns.Append("ID").ToArray());
            var ids = new HashSet<string>();
            var names = new HashSet<string>();
            foreach (var row in rows)
            {
                row.Name = row.Text(columns[0]);
                row.Id = row.Text("ID");
                if (row.Id != "" && !Regex.IsMatch(row.Id, $"^{prefix}-[0-9]{{3,}}$"))
                {
                    row.Problem($"ID must look like {prefix}-001");
                }

                if (!ids.Add(row.Id))
                {
                    row.Problem("ID is used twice");
                }

                if (row.Name != "" && !names.Add(row.Name))
                {
                    row.Problem($"'{row.Name}' is used twice");
                }
            }

            return rows;
        }

        private class Row
        {
            private readonly List<string> problems;
            private readonly string tab;
            private readonly int number;
            private readonly Dictionary<string, string> values;

            public string Id = "";
            public string Name = "";

            public Row(List<string> problems, string tab, int number, Dictionary<string, string> values)
            {
                this.problems = problems;
                this.tab = tab;
                this.number = number;
                this.values = values;
            }

            public void Problem(string message)
            {
                var label = values.TryGetValue("ID", out var id) ? id : "no ID";
                problems.Add($"{tab} row {number} ({label}): {message}");
            }

            public bool Has(string column) => values.ContainsKey(column);

            public string Text(string column, bool required = true)
            {
                if (values.TryGetValue(column, out var value))
                {
                    return value;
                }

                if (required)
                {
                    Problem($"'{column}' is empty");
                }

                return "";
            }

            public float Decimal(string column, bool required = true, float minimum = 0)
            {
                var text = Text(column, required);
                if (text == "")
                {
                    return 0;
                }

                if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                {
                    Problem($"'{column}' must be a number, not '{text}'");
                    return 0;
                }

                if (value < minimum)
                {
                    Problem($"'{column}' must be at least {minimum}, not {text}");
                }

                return value;
            }

            public int Whole(string column, bool required = true, int minimum = 0)
            {
                var value = Decimal(column, required, minimum);
                if (value != Mathf.Floor(value))
                {
                    Problem($"'{column}' must be a whole number");
                }

                return (int)value;
            }

            /// <summary>Looks up a name. Returns null when empty or unknown.</summary>
            public string Reference(string column, Dictionary<string, string> byName, string what, bool required = true)
            {
                var name = Text(column, required);
                if (name == "")
                {
                    return null;
                }

                if (byName.TryGetValue(name, out var id))
                {
                    return id;
                }

                Problem($"unknown {what} '{name}'");
                return null;
            }

            public SheetData.Entry<T> Entry<T>(Action<T, SheetData.Links> apply) where T : DataDefinition =>
                new() { Id = Id, Name = Name, Apply = apply };
        }
    }
}
