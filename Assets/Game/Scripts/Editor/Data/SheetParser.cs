using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>Checks every entry of the sheet. Throws SheetException listing all the bad ones.</summary>
    public class SheetParser
    {
        private readonly Dictionary<string, SortedDictionary<int, Dictionary<string, string>>> tabs;
        private readonly List<string> problems = new();

        // Every card of the three card tabs, by name, so the Card effects tab can point at any of them.
        private readonly Dictionary<string, CardInSheet> cards = new();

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
            var effects = ParseEffects(data);
            var monsters = ParseMonsters(data, behaviours, keywords);
            ParseEquipment(data);
            ParseAbilities(data);
            ParseCardEffects(effects);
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
                    asset.monsterBehaviour = (MonsterBehaviour)index;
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
                    asset.monsterKeyword = (MonsterKeyword)index;
                    asset.description = description;
                }));
            }

            return ByName(rows);
        }

        private Dictionary<string, EffectInSheet> ParseEffects(SheetData data)
        {
            var classes = typeof(CardEffect).Assembly.GetTypes()
                .Where(type => !type.IsAbstract && typeof(CardEffect).IsAssignableFrom(type))
                .ToDictionary(type => type.GetCustomAttribute<SheetEffectAttribute>().Id);
            var effects = new Dictionary<string, EffectInSheet>();

            foreach (var row in Entries("Effects", "EFF", "Effect", "Description"))
            {
                var template = row.Text("Description");
                if (!classes.TryGetValue(row.Id, out var type))
                {
                    row.Problem("this effect has no code yet");
                    continue;
                }

                var numbers = type.GetCustomAttribute<SheetEffectAttribute>();
                foreach (Match blank in Regex.Matches(template, @"\{[^}]*\}"))
                {
                    var known = blank.Value switch
                    {
                        "{amount}" or "{bonus}" => numbers.UsesAmount,
                        "{turns}" => numbers.UsesDuration,
                        "{range}" => true,
                        _ => false
                    };
                    if (!known)
                    {
                        row.Problem($"the description cannot use {blank.Value}");
                    }
                }

                effects[row.Name] = new EffectInSheet { Id = row.Id, Type = type, Numbers = numbers };
                var entry = row.Entry<CardEffect>((asset, _) => asset.descriptionTemplate = template);
                entry.AssetType = type;
                data.Effects.Add(entry);
            }

            return effects;
        }

        private Dictionary<string, string> ParseMonsters(
            SheetData data, Dictionary<string, string> behaviours, Dictionary<string, string> keywords)
        {
            var points = new Dictionary<string, SheetRow>();
            foreach (var row in Table("Monster checks", "Monster", "Points"))
            {
                points[row.Text("Monster", false)] = row;
            }

            var rows = Entries("Monsters", "MON", "Name", "Behaviour", "Cost", "Health", "Attack", "Move", "Range",
                "Speed", "Keyword", "Defeats to earn");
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
                var defeats = row.Whole("Defeats to earn", minimum: 1);
                var worth = check?.Decimal("Points") ?? 0f;
                var effectRows = AddCard(row, typeof(MonsterAbilityEffect));

                data.Monsters.Add(row.Entry<MonsterCard>((asset, links) =>
                {
                    asset.behaviour = links.Get<BehaviourDefinition>(behaviour);
                    asset.keyword = links.Get<KeywordDefinition>(keyword);
                    asset.manaCost = cost;
                    asset.health = health;
                    asset.attackDamage = attack;
                    asset.moveDistance = move;
                    asset.attackRange = range;
                    asset.speed = speed;
                    asset.defeatsToEarnCard = defeats;
                    asset.balancePoints = worth;
                    asset.cardEffects = Link(effectRows, links);
                }));
            }

            return ByName(rows);
        }

        private void ParseEquipment(SheetData data)
        {
            foreach (var row in Entries("Equipment", "EQP", "Name", "Cost"))
            {
                var cost = row.Whole("Cost");
                var effectRows = AddCard(row, typeof(WhileHeldEffect));

                data.Equipment.Add(row.Entry<EquipmentCard>((asset, links) =>
                {
                    asset.manaCost = cost;
                    asset.cardEffects = Link(effectRows, links);
                }));
            }
        }

        private void ParseAbilities(SheetData data)
        {
            foreach (var row in Entries("Abilities", "ABL", "Name", "Cost", "Type", "Target", "Reach"))
            {
                var cost = row.Whole("Cost");
                var type = row.Text("Type");
                var target = Target(row);
                var reach = row.Whole("Reach", false);
                var effectRows = AddCard(row, typeof(OneTimeEffect));

                data.Abilities.Add(row.Entry<AbilityCard>((asset, links) =>
                {
                    asset.manaCost = cost;
                    asset.abilityCategory = type;
                    asset.allowedTarget = target;
                    asset.rangeFromHero = reach;
                    asset.cardEffects = Link(effectRows, links);
                }));
            }
        }

        private static AllowedTarget Target(SheetRow row)
        {
            var targetName = row.Text("Target");
            switch (targetName)
            {
                case "Any enemy": return AllowedTarget.AnyEnemy;
                case "Hero or own monster": return AllowedTarget.HeroOrOwnMonster;
                case "Hero": return AllowedTarget.Hero;
                case "Any piece": return AllowedTarget.AnyPiece;
                case "Own monster": return AllowedTarget.OwnMonster;
                case "Enemy monster": return AllowedTarget.EnemyMonster;
                default:
                    if (targetName != "")
                    {
                        row.Problem($"unknown target '{targetName}'");
                    }

                    return default;
            }
        }

        private List<CardEffectRow> AddCard(SheetRow row, Type allowedEffect)
        {
            var card = new CardInSheet { Row = row, AllowedEffect = allowedEffect };
            if (row.Name != "" && !cards.TryAdd(row.Name, card))
            {
                row.Problem($"another card is also called '{row.Name}'");
            }

            return card.Effects;
        }

        /// <summary>Reads the Card effects tab, whose rows give each card its effects in order.</summary>
        private void ParseCardEffects(Dictionary<string, EffectInSheet> effects)
        {
            foreach (var row in Table("Card effects", "Card", "Effect", "Amount", "Turns"))
            {
                var cardName = row.Text("Card");
                var effectName = row.Text("Effect");
                if (!cards.TryGetValue(cardName, out var card))
                {
                    if (cardName != "")
                    {
                        row.Problem($"unknown card '{cardName}'");
                    }

                    continue;
                }

                if (!effects.TryGetValue(effectName, out var effect))
                {
                    if (effectName != "")
                    {
                        row.Problem($"unknown effect '{effectName}'");
                    }

                    continue;
                }

                if (!card.AllowedEffect.IsAssignableFrom(effect.Type))
                {
                    row.Problem($"'{cardName}' cannot have the effect '{effectName}'");
                }

                var numbers = effect.Numbers;
                var amount = 0;
                if (numbers.UsesAmount)
                {
                    amount = row.Whole("Amount", minimum: numbers.MinimumAmount);
                    if (row.Has("Amount") && amount == 0)
                    {
                        row.Problem("'Amount' cannot be 0");
                    }
                }
                else if (row.Has("Amount"))
                {
                    row.Problem($"'{effectName}' takes no amount");
                }

                var turns = 0;
                if (numbers.UsesDuration)
                {
                    turns = row.Whole("Turns", minimum: 1);
                }
                else if (row.Has("Turns"))
                {
                    row.Problem($"'{effectName}' takes no turns");
                }

                card.Effects.Add(new CardEffectRow { EffectId = effect.Id, EffectAmount = amount, DurationInTurns = turns });
            }

            foreach (var card in cards.Values.Where(card => card.AllowedEffect != typeof(MonsterAbilityEffect)))
            {
                if (card.Effects.Count == 0)
                {
                    card.Row.Problem("has no effect on the Card effects tab");
                }
            }
        }

        private static CardEffectEntry[] Link(List<CardEffectRow> effectRows, AssetLinks links) =>
            effectRows.Select(row => new CardEffectEntry
            {
                effect = links.Get<CardEffect>(row.EffectId),
                effectAmount = row.EffectAmount,
                durationInTurns = row.DurationInTurns
            }).ToArray();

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
                    asset.encounterType = type;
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
        private static Vector2Int Square(SheetRow row, string column, int width, int height, HashSet<Vector2Int> used)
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

        private static Dictionary<string, string> ByName(List<SheetRow> rows)
        {
            var result = new Dictionary<string, string>();
            foreach (var row in rows)
            {
                result[row.Name] = row.Id;
            }

            return result;
        }

        /// <summary>Rows below the header row, read by header text. Extra columns are ignored.</summary>
        private List<SheetRow> Table(string tab, params string[] columns)
        {
            var result = new List<SheetRow>();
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
                    result.Add(new SheetRow(problems, tab, row.Key, values));
                }
            }

            return result;
        }

        /// <summary>A table whose rows each need a name in the first column and a unique ID.</summary>
        private List<SheetRow> Entries(string tab, string prefix, params string[] columns)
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
    }
}
