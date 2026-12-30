using System;
using System.Collections.Generic;
using System.Linq;
using Game.Data;
using Game.Data.Editor;
using SharedEngine.Items;
using UnityEngine.UIElements;

namespace Game.Cards.Editor
{
    /// <summary>
    /// What the window works out about the selected card: its text, its balance, what the sheet gives it and where it
    /// is used. Nothing here is edited.
    /// </summary>
    public class CardFactsView
    {
        private const string HiddenClass = "card-editor__hidden";

        public CardFactsView(VisualElement parent)
        {
            Root = new VisualElement();
            parent.Add(Root);
            CardEditorLayouts.CloneInto(Root, "CardFacts");
            Root.Q<Button>("open-sheet").clicked += () => OpenSheetRequested?.Invoke();
        }

        public event Action OpenSheetRequested;

        public VisualElement Root { get; }

        public void Show(CardDefinition card, CardCatalog catalog)
        {
            var text = card.BuildDescription();
            Root.Q<Label>("card-text").text = text == "" ? "No text" : $"“{text}”";

            var monster = card as MonsterCard;
            Root.Q("balance").EnableInClassList(HiddenClass, monster == null);
            Root.Q("drops-row").EnableInClassList(HiddenClass, monster == null);
            if (monster != null)
            {
                ShowBalance(monster, catalog);
                Root.Q<Label>("drops").text = monster.drops.Length == 0
                    ? "None"
                    : string.Join(", ", monster.drops.Select(drop => $"{drop.count} {drop.itemData.displayName}"));
            }

            var recipe = CardUsage.Recipe(card, catalog.Database);
            Root.Q<Label>("recipe").text = recipe != null
                ? string.Join(", ", recipe.inputItems.Select(input => $"{input.count} {input.itemData.displayName}"))
                : card.defaultCopies == 0 ? "⚠ None yet" : "None, it is a default card";

            var uses = CardUsage.Of(card, catalog.Database);
            Root.Q<Label>("used-in").text = uses.Count == 0 ? "Nothing yet" : string.Join(" · ", uses);
            Root.Q("used-in-hint").EnableInClassList(HiddenClass, uses.Count == 0);
        }

        private void ShowBalance(MonsterCard monster, CardCatalog catalog)
        {
            var settings = catalog.Database.settings;
            var monsters = catalog.Cards.OfType<MonsterCard>().ToList();
            var average = MonsterBalance.AveragePointsPerMana(monsters, settings);
            var verdict = MonsterBalance.Verdict(monster, average, settings) switch
            {
                BalanceVerdict.InLine => "✓ In line",
                BalanceVerdict.Strong => "▲ Strong for its cost",
                BalanceVerdict.Weak => "▼ Weak for its cost",
                _ => "Set a cost"
            };
            var points = MonsterBalance.Points(monster, settings);
            var perMana = MonsterBalance.PointsPerMana(monster, settings);
            Root.Q<Label>("verdict").text = $"{verdict}   {points:0.#} points, {perMana:0.0} per mana";
            Root.Q<Label>("average").text = $"Average {average:0.0} per mana. In line means within "
                + $"{settings.allowedBalancePointsDifference * 100:0}%";

            var others = monsters.Where(other => other != monster).ToList();
            var hits = Root.Q<ScrollView>("hits");
            hits.Clear();
            hits.Add(TableRow("", others.Select(ShortName).Prepend("Hero")));
            hits.Add(TableRow("Its hits to defeat", others
                .Select(other => Hits(other.Health, monster.AttackDamage))
                .Prepend(Hits(settings.heroHealth, monster.AttackDamage))));
            hits.Add(TableRow("Hits to defeat it", others
                .Select(other => Hits(monster.Health, other.AttackDamage))
                .Prepend(Hits(monster.Health, settings.heroAttackDamage))));
        }

        private static string ShortName(MonsterCard monster) =>
            monster.displayName.Split(' ').LastOrDefault() ?? "";

        private static string Hits(int health, int attackDamage)
        {
            var hits = MonsterBalance.HitsToDefeat(health, attackDamage);
            return hits == 0 ? "Never" : hits.ToString();
        }

        private static VisualElement TableRow(string heading, IEnumerable<string> cells)
        {
            var row = new VisualElement();
            row.AddToClassList("card-facts__table-row");
            var headingCell = Cell(heading);
            headingCell.AddToClassList("card-facts__cell--heading");
            row.Add(headingCell);
            foreach (var cell in cells)
            {
                row.Add(Cell(cell));
            }

            return row;
        }

        private static Label Cell(string text)
        {
            var cell = new Label(text);
            cell.AddToClassList("card-facts__cell");
            return cell;
        }
    }
}
