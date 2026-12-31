using System.Collections.Generic;
using System.Linq;
using Game.Data;

namespace Game.Cards.Editor
{
    /// <summary>
    /// What is wrong with a card or an effect. The window shows it, and a data test and a build check stop on it.
    /// </summary>
    public static class CardProblems
    {
        public static List<CardProblem> Of(CardDefinition card, CardCatalog catalog)
        {
            var problems = new List<CardProblem>();
            void Problem(CardField field, string message) => problems.Add(new CardProblem(field, message));

            if (string.IsNullOrWhiteSpace(card.displayName))
            {
                Problem(CardField.Name, "It has no name.");
            }
            else if (catalog.Cards.Any(other => other != card && other.displayName == card.displayName))
            {
                Problem(CardField.Name, $"Another card is also called '{card.displayName}'.");
            }

            if (catalog.Cards.Any(other => other != card && other.id == card.id))
            {
                Problem(CardField.Name, $"Another card also has the ID {card.id}.");
            }

            void AtLeast(CardField field, string name, int value, int minimum)
            {
                if (value < minimum)
                {
                    Problem(field, $"{name} must be at least {minimum}.");
                }
            }

            AtLeast(CardField.ManaCost, "Mana cost", card.ManaCost, 0);
            AtLeast(CardField.RangeFromHero, "Range from hero", card.RangeFromHero, 0);
            if (card is MonsterCard monster)
            {
                AtLeast(CardField.Health, "Health", monster.Health, 1);
                AtLeast(CardField.Attack, "Attack", monster.AttackDamage, 0);
                AtLeast(CardField.Move, "Move", monster.MoveDistance, 0);
                AtLeast(CardField.AttackRange, "Range", monster.AttackRange, 1);
                AtLeast(CardField.Speed, "Speed", monster.Speed, 0);
                if (monster.behaviour == null)
                {
                    Problem(CardField.Behaviour, "It has no behaviour.");
                }
                else if (monster.behaviour.monsterBehaviour != MonsterBehaviour.Supporter && card.effects.Length > 0)
                {
                    Problem(CardField.Effects, "Only a Supporter heals, so its effect never happens. "
                        + "Remove it or make the monster a Supporter.");
                }
            }
            else if (card.effects.Length == 0)
            {
                Problem(CardField.Effects, "It does nothing yet. Add an effect.");
            }

            var copyLimit = catalog.CopyLimit(card.CardType);
            if (card.defaultCopies < 0 || card.defaultCopies > copyLimit)
            {
                Problem(CardField.DefaultCopies,
                    $"It starts with {card.defaultCopies} copies, not 0 to {copyLimit}.");
            }
            else if (card.defaultCopies == 0 && CardUsage.Recipe(card, catalog.Database) == null)
            {
                Problem(CardField.DefaultCopies, "It starts with 0 copies and has no recipe in the balancing sheet.");
            }

            foreach (var entry in card.effects)
            {
                var effect = entry.effect;
                if (effect == null)
                {
                    Problem(CardField.Effects, "One of its effects is missing.");
                    continue;
                }

                if (effect.cardType != card.CardType)
                {
                    Problem(CardField.Effects, $"It cannot have the effect '{effect.displayName}'.");
                }

                if (CardEffectRules.Problems(effect).Any())
                {
                    Problem(CardField.Effects, $"The effect '{effect.displayName}' has a problem.");
                }

                if (effect.UsesAmount && (entry.effectAmount == 0 || entry.effectAmount < effect.MinimumAmount))
                {
                    Problem(CardField.Effects,
                        $"The amount of '{effect.displayName}' cannot be {entry.effectAmount}.");
                }

                if (effect.UsesDuration && entry.durationInTurns < 1)
                {
                    Problem(CardField.Effects, $"'{effect.displayName}' must last at least 1 turn.");
                }
            }

            return problems;
        }

        public static List<CardProblem> Of(CardEffectDefinition effect, CardCatalog catalog)
        {
            var problems = CardEffectRules.Problems(effect).ToList();
            if (string.IsNullOrWhiteSpace(effect.displayName))
            {
                problems.Add(new CardProblem(CardField.Name, "It has no name."));
            }
            else if (catalog.Effects.Any(other => other != effect && other.displayName == effect.displayName))
            {
                problems.Add(new CardProblem(CardField.Name,
                    $"Another effect is also called '{effect.displayName}'."));
            }

            if (catalog.Effects.Any(other => other != effect && other.id == effect.id))
            {
                problems.Add(new CardProblem(CardField.Name, $"Another effect also has the ID {effect.id}."));
            }

            return problems;
        }

        /// <summary>Every problem of every card and effect, each starting with its ID and name.</summary>
        public static List<string> All(CardCatalog catalog) => catalog.Cards
            .SelectMany(card => Of(card, catalog)
                .Select(problem => $"{card.id} {card.displayName}: {problem.Message}"))
            .Concat(catalog.Effects.SelectMany(effect => Of(effect, catalog)
                .Select(problem => $"{effect.id} {effect.displayName}: {problem.Message}")))
            .ToList();
    }
}
