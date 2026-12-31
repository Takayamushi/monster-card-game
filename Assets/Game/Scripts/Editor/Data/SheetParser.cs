using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using SharedEngine.Crafting;
using SharedEngine.Items;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>Checks every entry of the sheet. Throws SheetException listing all the bad ones.</summary>
    public class SheetParser
    {
        private readonly Dictionary<string, SortedDictionary<int, Dictionary<string, string>>> tabs;
        private readonly List<string> problems = new();

        // Every card of the project, by ID. Cards are not on the sheet; other tabs only name them.
        private readonly Dictionary<string, CardInSheet> cards = new();

        private SheetParser(Dictionary<string, SortedDictionary<int, Dictionary<string, string>>> tabs,
            IEnumerable<CardDefinition> projectCards)
        {
            this.tabs = tabs;
            foreach (var card in projectCards)
            {
                if (!cards.TryAdd(card.id, new CardInSheet { Card = card }))
                {
                    problems.Add($"Cards: two cards have the ID {card.id}");
                }
            }
        }

        public static SheetData Parse(string path, IEnumerable<CardDefinition> projectCards) =>
            new SheetParser(XlsxReader.Read(path), projectCards).Parse();

        private SheetData Parse()
        {
            var data = new SheetData();
            ParseBehaviours(data);
            ParseKeywords(data);
            var gameItems = ParseGameItems(data);
            ParseSettings(data);
            ParseMonsterDrops(data, gameItems);
            ParseRecipes(data, gameItems);
            var decks = ParseEnemyDecks(data);
            var aiTemplates = ParseEnemyAiTemplates(data);
            ParseEncounters(data, decks, aiTemplates);

            if (problems.Count > 0)
            {
                throw new SheetException(problems);
            }

            return data;
        }

        private void ParseBehaviours(SheetData data)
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
        }

        private void ParseKeywords(SheetData data)
        {
            var rows = Entries("Keywords", "KEY", "Keyword", "What it does", "Points");
            foreach (var row in rows)
            {
                var index = Number(row.Id) - 1;
                if (!Enum.IsDefined(typeof(MonsterKeyword), index))
                {
                    row.Problem("this keyword has no code yet");
                }

                var description = row.Text("What it does");
                var points = row.Decimal("Points");
                data.Keywords.Add(row.Entry<KeywordDefinition>((asset, _) =>
                {
                    asset.monsterKeyword = (MonsterKeyword)index;
                    asset.description = description;
                    asset.balancePoints = points;
                }));
            }
        }

        private Dictionary<string, GameItemInSheet> ParseGameItems(SheetData data)
        {
            var gameItems = new Dictionary<string, GameItemInSheet>();
            foreach (var row in Entries("Items", "ITM", "Name", "Category", "Description"))
            {
                var categoryName = row.Text("Category");
                var category = Category(categoryName);
                if (category == null && categoryName != "")
                {
                    row.Problem($"category must be Monster part, Magical item or Material item, not '{categoryName}'");
                }

                var gameItemCategory = category ?? default;
                var description = row.Text("Description");
                gameItems[row.Name] = new GameItemInSheet { Id = row.Id, Category = gameItemCategory };
                data.GameItems.Add(row.Entry<GameItemDefinition>((asset, _) =>
                {
                    asset.gameItemCategory = gameItemCategory;
                    asset.description = description;
                }));
            }

            return gameItems;
        }

        private static GameItemCategory? Category(string categoryName) => categoryName switch
        {
            "Monster part" => GameItemCategory.MonsterPart,
            "Magical item" => GameItemCategory.MagicalItem,
            "Material item" => GameItemCategory.MaterialItem,
            _ => null
        };

        /// <summary>
        /// A card written as "MON-001 Gravehound". Only the ID counts, so renaming a card breaks nothing. Null, and
        /// reported, when there is no such card.
        /// </summary>
        private CardInSheet Card(SheetRow row, string column, string what, bool required = true)
        {
            var text = row.Text(column, required);
            if (text == "")
            {
                return null;
            }

            if (cards.TryGetValue(text.Split(' ')[0], out var card))
            {
                return card;
            }

            row.Problem($"unknown {what} '{text}'");
            return null;
        }

        /// <summary>Reads the Monster drops tab, whose rows each give a monster an item it drops.</summary>
        private void ParseMonsterDrops(SheetData data, Dictionary<string, GameItemInSheet> gameItems)
        {
            foreach (var row in Table("Monster drops", "Monster", "Item", "Count"))
            {
                var gameItemName = row.Text("Item");
                var count = row.Whole("Count", minimum: 1);
                var card = Card(row, "Monster", "monster");
                if (card != null && card.Card is not MonsterCard)
                {
                    row.Problem($"unknown monster '{row.Text("Monster")}'");
                    card = null;
                }

                if (!gameItems.TryGetValue(gameItemName, out var item))
                {
                    if (gameItemName != "")
                    {
                        row.Problem($"unknown item '{gameItemName}'");
                    }

                    continue;
                }

                if (item.Category == GameItemCategory.MaterialItem)
                {
                    row.Problem($"a monster cannot drop the material item '{gameItemName}'");
                }

                if (card == null)
                {
                    continue;
                }

                if (card.Drops.Any(drop => drop.GameItemId == item.Id))
                {
                    row.Problem($"'{gameItemName}' is listed twice for '{card.Card.displayName}'");
                    continue;
                }

                card.Drops.Add(new GameItemCountRow { GameItemId = item.Id, Count = count });
                data.MonsterDrops[card.Card.id] = card.Drops;
            }
        }

        /// <summary>
        /// Reads the Recipes tab, whose rows each give a card an item it needs, and makes one recipe for each card
        /// with rows. A crafted card without rows is allowed: the Card Editor and the build check report it.
        /// </summary>
        private void ParseRecipes(SheetData data, Dictionary<string, GameItemInSheet> gameItems)
        {
            foreach (var row in Table("Recipes", "Card", "Item", "Count"))
            {
                var gameItemName = row.Text("Item");
                var problemsBefore = problems.Count;
                var count = row.Whole("Count", minimum: 1);
                var card = Card(row, "Card", "card");
                if (card == null)
                {
                    continue;
                }

                if (!gameItems.TryGetValue(gameItemName, out var item))
                {
                    if (gameItemName != "")
                    {
                        row.Problem($"unknown item '{gameItemName}'");
                    }

                    continue;
                }

                var cardName = card.Card.displayName;
                var cardType = card.Card.CardType;
                if (item.Category != CategoryFor(cardType))
                {
                    row.Problem($"'{gameItemName}' is of the wrong category for the {cardType} card '{cardName}'");
                }

                if (card.RecipeGameItems.Any(recipeGameItem => recipeGameItem.GameItemId == item.Id))
                {
                    row.Problem($"'{gameItemName}' is listed twice for '{cardName}'");
                }

                if (problems.Count > problemsBefore)
                {
                    continue;
                }

                card.RecipeGameItems.Add(new GameItemCountRow { GameItemId = item.Id, Count = count });
            }

            foreach (var card in cards.Values.Where(card => card.RecipeGameItems.Count > 0)
                         .OrderBy(card => card.Card.id, StringComparer.Ordinal))
            {
                data.Recipes.Add(Recipe(card));
            }
        }

        private static GameItemCategory CategoryFor(CardType cardType) => cardType switch
        {
            CardType.Monster => GameItemCategory.MonsterPart,
            CardType.Equipment => GameItemCategory.MaterialItem,
            _ => GameItemCategory.MagicalItem
        };

        /// <summary>A recipe takes its ID and name from its card.</summary>
        private static SheetEntry<CraftingRecipe> Recipe(CardInSheet card)
        {
            var cardId = card.Card.id;
            var cardName = card.Card.displayName;
            var recipeId = $"REC-{cardId}";
            var recipeGameItems = card.RecipeGameItems;
            return new SheetEntry<CraftingRecipe>
            {
                Id = recipeId,
                Name = cardName,
                Apply = (asset, links) =>
                {
                    asset.inputItems = GameItemCounts(recipeGameItems, links)
                        .Select(itemCount => new CraftingItem(itemCount.itemData, itemCount.count))
                        .ToList();

                    // Filled again when it exists, so an unchanged recipe keeps the same object.
                    var existing = asset.outputItems.Select(output => output.itemData).OfType<CardGameItemData>()
                        .FirstOrDefault();
                    var cardGameItem = existing != null ? existing : ScriptableObject.CreateInstance<CardGameItemData>();
                    cardGameItem.name = $"{recipeId} card";
                    cardGameItem.displayName = cardName;
                    cardGameItem.card = links.Get<CardDefinition>(cardId);
                    asset.outputItems = new List<CraftingItem> { new(cardGameItem, 1) };
                }
            };
        }

        private static ItemCount[] GameItemCounts(List<GameItemCountRow> rows, AssetLinks links) => rows
            .Select(row => new ItemCount(links.Get<GameItemDefinition>(row.GameItemId), row.Count))
            .ToArray();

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

        private Dictionary<string, string> ParseEnemyDecks(SheetData data)
        {
            var rows = Entries("Enemy decks", "DCK", "Name");
            var decks = new Dictionary<string, DeckInSheet>();
            foreach (var row in rows)
            {
                decks[row.Name] = new DeckInSheet { Row = row };
            }

            var hasUnknownDeck = ParseEnemyDeckCards(data, decks);
            foreach (var row in rows)
            {
                var deck = decks[row.Name];

                // A row without a known deck may belong to this one, so its totals would mislead.
                if (!hasUnknownDeck && !deck.HasBadCardRow)
                {
                    CheckDeckSize(data, deck);
                }

                var deckCards = deck.Cards;
                data.EnemyDecks.Add(row.Entry<EnemyDeck>((asset, links) =>
                {
                    asset.cards = deckCards.Select(entry => new EnemyDeckCard
                    {
                        card = links.Get<CardDefinition>(entry.CardId),
                        copiesInDeck = entry.CopiesInDeck,
                        copiesInStartingHand = entry.CopiesInStartingHand
                    }).ToArray();
                }));
            }

            return ByName(rows);
        }

        /// <summary>Reads the Enemy deck cards tab. Returns whether a row names no known deck.</summary>
        private bool ParseEnemyDeckCards(SheetData data, Dictionary<string, DeckInSheet> decks)
        {
            var hasUnknownDeck = false;
            foreach (var row in Table("Enemy deck cards", "Deck", "Card", "Copies", "In starting hand"))
            {
                var deckName = row.Text("Deck");
                if (!decks.TryGetValue(deckName, out var deck))
                {
                    if (deckName != "")
                    {
                        row.Problem($"unknown deck '{deckName}'");
                    }

                    hasUnknownDeck = true;
                }

                var card = Card(row, "Card", "card");
                var problemsBefore = problems.Count;
                var copiesInDeck = row.Whole("Copies", minimum: 1);
                var copiesAreValid = problems.Count == problemsBefore;
                var copiesInStartingHand = row.Whole("In starting hand", false);
                if (copiesAreValid && copiesInStartingHand > copiesInDeck)
                {
                    row.Problem($"'In starting hand' is {copiesInStartingHand}, more than 'Copies' ({copiesInDeck})");
                }

                var isBadRow = card == null || problems.Count > problemsBefore;
                if (deck == null)
                {
                    continue;
                }

                if (card != null && deck.Cards.Any(entry => entry.CardId == card.Card.id))
                {
                    row.Problem($"'{card.Card.displayName}' is listed twice for '{deckName}'");
                    isBadRow = true;
                }

                if (isBadRow)
                {
                    deck.HasBadCardRow = true;
                    continue;
                }

                var copyLimit = CopyLimit(data, card);
                if (copiesInDeck > copyLimit)
                {
                    row.Problem($"'{card.Card.displayName}' has {copiesInDeck} copies, at most {copyLimit}");
                }

                deck.Cards.Add(new DeckCardRow
                {
                    CardId = card.Card.id,
                    CopiesInDeck = copiesInDeck,
                    CopiesInStartingHand = copiesInStartingHand
                });
            }

            return hasUnknownDeck;
        }

        /// <summary>The most copies a deck may have of this card. Null when the setting is missing.</summary>
        private static int? CopyLimit(SheetData data, CardInSheet card)
        {
            if (card.Card.CardType == CardType.Monster)
            {
                return Setting(data, "SET-033");
            }

            return Setting(data, card.Card.CardType == CardType.Equipment ? "SET-034" : "SET-035");
        }

        private static void CheckDeckSize(SheetData data, DeckInSheet deck)
        {
            var cardCount = deck.Cards.Sum(entry => entry.CopiesInDeck);
            var deckSizeLimit = Setting(data, "SET-013");
            if (cardCount > deckSizeLimit)
            {
                deck.Row.Problem($"has {cardCount} cards, at most {deckSizeLimit}");
            }

            var cardsInStartingHand = deck.Cards.Sum(entry => entry.CopiesInStartingHand);
            var startingHand = Setting(data, "SET-014");
            if (startingHand != null && cardsInStartingHand != startingHand)
            {
                deck.Row.Problem($"the starting hand has {cardsInStartingHand} cards, not {startingHand}");
            }
        }

        /// <summary>A whole-number setting. Null when it is missing, which is already reported.</summary>
        private static int? Setting(SheetData data, string id) =>
            data.Settings.TryGetValue(id, out var value) ? (int)value : null;

        private Dictionary<string, string> ParseEnemyAiTemplates(SheetData data)
        {
            var priorityColumns = Enumerable.Range(1, 6).Select(number => $"Priority {number}").ToArray();
            var columns = priorityColumns.Prepend("Name").Append("Stops protecting itself from round").ToArray();
            var rows = Entries("Enemy AI", "EAI", columns);
            foreach (var row in rows)
            {
                var priorities = new List<HeroPriorityType>();
                foreach (var column in priorityColumns.Where(row.Has))
                {
                    var priorityName = row.Text(column);
                    var priority = Priority(priorityName);
                    if (priority == null)
                    {
                        row.Problem($"unknown priority '{priorityName}'");
                    }
                    else if (priorities.Contains(priority.Value))
                    {
                        row.Problem($"priority '{priorityName}' is listed twice");
                    }
                    else
                    {
                        priorities.Add(priority.Value);
                    }
                }

                if (!priorityColumns.Any(row.Has))
                {
                    row.Problem("needs at least one priority");
                }

                var round = row.Whole("Stops protecting itself from round", minimum: 1);
                data.EnemyAiTemplates.Add(row.Entry<EnemyAiTemplate>((asset, _) =>
                {
                    asset.heroPriorities = priorities.ToArray();
                    asset.stopsProtectingItselfFromRound = round;
                }));
            }

            return ByName(rows);
        }

        private static HeroPriorityType? Priority(string priorityName) => priorityName switch
        {
            "Win now" => HeroPriorityType.WinNow,
            "Stay alive" => HeroPriorityType.StayAlive,
            "Place a monster" => HeroPriorityType.PlaceMonster,
            "Play a card" => HeroPriorityType.PlayCard,
            "Attack" => HeroPriorityType.Attack,
            "Walk closer" => HeroPriorityType.WalkCloser,
            _ => null
        };

        private void ParseEncounters(
            SheetData data,
            Dictionary<string, string> decks,
            Dictionary<string, string> aiTemplates)
        {
            var width = data.Settings.TryGetValue("SET-005", out var x) ? (int)x : 0;
            var height = data.Settings.TryGetValue("SET-006", out var y) ? (int)y : 0;

            var enemyStatColumns = new[]
            {
                "Enemy hero attack", "Enemy hero move", "Enemy hero range", "Enemy hero starting mana",
                "Enemy hero mana per turn", "Enemy hero maximum mana"
            };
            var rows = Entries("Encounters", "ENC", new[]
            { "Name", "Type", "Player monster limit", "Monster 1", "Square 1",
                "Monster 2", "Square 2", "Monster 3", "Square 3", "Enemy hero health", "Enemy hero square", "Enemy deck",
                "Enemy AI" }.Concat(enemyStatColumns).ToArray());
            foreach (var row in rows)
            {
                var typeName = row.Text("Type");
                var type = typeName == "Leader" ? EncounterType.Leader : EncounterType.Wild;
                var used = new HashSet<Vector2Int>();
                var placed = new List<(string monster, Vector2Int square)>();
                if (typeName == "Leader")
                {
                    if (Enumerable.Range(1, 3).Any(slot => row.Has($"Monster {slot}") || row.Has($"Square {slot}")))
                    {
                        row.Problem("a Leader encounter starts without monsters");
                    }
                }
                else
                {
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
                        var card = Card(row, $"Monster {slot}", "monster", false);
                        if (card != null && card.Card is not MonsterCard)
                        {
                            row.Problem($"unknown monster '{row.Text($"Monster {slot}")}'");
                            card = null;
                        }

                        var monster = card?.Card.id;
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
                }

                var heroHealth = 0;
                var heroStats = new int[enemyStatColumns.Length];
                var heroSquare = default(Vector2Int);
                string deck = null;
                string aiTemplate = null;
                if (typeName == "Leader")
                {
                    if (!row.Has("Enemy deck"))
                    {
                        row.Problem("a Leader encounter needs an enemy deck");
                    }

                    if (!row.Has("Enemy AI"))
                    {
                        row.Problem("a Leader encounter needs an enemy AI");
                    }

                    deck = row.Reference("Enemy deck", decks, "enemy deck", false);
                    aiTemplate = row.Reference("Enemy AI", aiTemplates, "enemy AI", false);
                    if (!row.Has("Enemy hero health") || !row.Has("Enemy hero square"))
                    {
                        row.Problem("a Leader encounter needs an enemy hero health and square");
                    }
                    else
                    {
                        heroHealth = row.Whole("Enemy hero health", minimum: 1);
                        heroSquare = Square(row, "Enemy hero square", width, height, used);
                    }

                    heroStats = enemyStatColumns.Select(column => row.Whole(column)).ToArray();
                }
                else if (typeName == "Wild")
                {
                    if (row.Has("Enemy hero health") || row.Has("Enemy hero square") || enemyStatColumns.Any(row.Has))
                    {
                        row.Problem("a Wild encounter cannot have an enemy hero");
                    }

                    if (row.Has("Enemy deck") || row.Has("Enemy AI"))
                    {
                        row.Problem("a Wild encounter cannot have an enemy deck or AI");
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
                    asset.enemyHeroStatSet = type == EncounterType.Leader
                        ? CombatStatSets.Hero(asset.enemyHeroStatSet, heroHealth, heroStats[0], heroStats[1],
                            heroStats[2], heroStats[3], heroStats[4], heroStats[5])
                        : null;
                    asset.enemyHeroSquare = heroSquare;
                    asset.enemyDeck = links.Get<EnemyDeck>(deck);
                    asset.enemyAiTemplate = links.Get<EnemyAiTemplate>(aiTemplate);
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
