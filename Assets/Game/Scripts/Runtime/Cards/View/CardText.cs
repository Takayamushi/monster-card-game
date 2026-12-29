using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.Cards.View
{
    /// <summary>The words a card shows: its kind line, its rules and a monster's values.</summary>
    public static class CardText
    {
        public static string KindLine(CardDefinition card)
        {
            var kinds = new List<string> { CardTypeLook.NameOf(card) };
            if (card is MonsterCard monsterCard)
            {
                if (monsterCard.behaviour != null)
                    kinds.Add(monsterCard.behaviour.displayName);
                if (monsterCard.keyword != null)
                    kinds.Add(monsterCard.keyword.displayName);
            }

            return string.Join(" \u00B7 ", kinds);
        }

        /// <summary>Each rule with its name, or a null name, and its text ending in a full stop.</summary>
        public static IEnumerable<(string ruleName, string ruleText)> Rules(CardDefinition card)
        {
            var rules = new List<(string, string)>();
            if (card is MonsterCard monsterCard)
            {
                if (monsterCard.behaviour != null)
                    rules.Add((monsterCard.behaviour.displayName, monsterCard.behaviour.description));
                if (monsterCard.keyword != null)
                    rules.Add((monsterCard.keyword.displayName, monsterCard.keyword.description));
                rules.AddRange(monsterCard.creatureAbilities
                    .Select(cardAbility => ((string)null, cardAbility.description)));
            }
            else
            {
                rules.Add((null, card.BuildDescription()));
            }

            return rules.Where(rule => !string.IsNullOrEmpty(rule.Item2))
                .Select(rule => (rule.Item1, rule.Item2.EndsWith(".") ? rule.Item2 : rule.Item2 + "."));
        }

        public static IEnumerable<(string statName, string statValue)> Stats(MonsterCard monsterCard) => new[]
        {
            ("Health", monsterCard.Health.ToString()),
            ("Attack", monsterCard.AttackDamage.ToString()),
            ("Move", monsterCard.MoveDistance.ToString()),
            ("Range", monsterCard.AttackRange.ToString()),
            ("Speed", monsterCard.Speed.ToString())
        };
    }
}
