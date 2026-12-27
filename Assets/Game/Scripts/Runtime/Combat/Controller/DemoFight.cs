using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Combat.Controller
{
    /// <summary>
    /// Stands in for the player until the controls exist: picks the hero's next action by a fixed, simple order, so
    /// that the same line-up always plays the same fight. It asks the rules what is allowed and holds none itself.
    /// </summary>
    public class DemoFight
    {
        private const int RoundCount = 6;

        public DemoFight()
        {
            var gameDatabase = GameDatabase.Load();
            var cards = gameDatabase.monsters.Cast<CardDefinition>()
                .Concat(gameDatabase.equipment)
                .Concat(gameDatabase.abilities)
                .Take(gameDatabase.settings.deckSizeLimit)
                .ToList();
            PlayerDeck = new DeckList(cards,
                cards.Take(DeckRules.StartingHandSize(cards.Count, gameDatabase.settings)));
        }

        public DeckList PlayerDeck { get; }

        /// <summary>Null when the demo is over.</summary>
        public CombatAction NextAction(Encounter encounter)
        {
            if (encounter.IsOver || encounter.TurnOrder.Round > RoundCount)
                return null;

            var activePiece = encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber);
            if (!(activePiece is HeroPiece hero))
                return new TakeMonsterTurnAction();

            return FindCardPlay(encounter, hero)
                   ?? FindAttack(encounter, hero)
                   ?? FindMove(encounter, hero)
                   ?? new EndHeroTurnAction(hero.PieceNumber);
        }

        /// <summary>The first card in hand that can be played on anything.</summary>
        private static CombatAction FindCardPlay(Encounter encounter, HeroPiece hero) =>
            encounter.CardsOf(hero.Side).Piles.Hand
                .SelectMany(card => ListCardPlays(encounter, hero, card))
                .FirstOrDefault(cardPlay => encounter.CheckAction(cardPlay) == ActionRefusal.None);

        private static IEnumerable<CombatAction> ListCardPlays(Encounter encounter, HeroPiece hero,
            CardInstance card)
        {
            // Opponents first for harmful cards; the rules refuse the targets a card does not allow.
            var pieces = encounter.Pieces.OrderBy(piece => piece.Side == hero.Side ? 1 : 0).ToList();
            var opponents = pieces.Where(piece => piece.Side != hero.Side).ToList();
            switch (card.Card)
            {
                case MonsterCard _:
                    return ListSquares(encounter)
                        .OrderBy(square => DistanceToNearest(square, opponents))
                        .Select(square => new PlayMonsterAction(hero.PieceNumber, card.CardNumber, square));
                case EquipmentCard _:
                    return pieces.Where(piece => piece.Side == hero.Side && piece.Equipment.Count == 0)
                        .Select(piece => new PlayEquipmentAction(hero.PieceNumber, card.CardNumber,
                            piece.PieceNumber));
                default:
                    return pieces.Where(piece => piece.Side != hero.Side || piece.LostHealth > 0)
                        .SelectMany(piece => new[] { 0 }
                            .Concat(opponents.Select(opponent => opponent.PieceNumber))
                            .Select(chosenTarget => (CombatAction)new PlayAbilityAction(hero.PieceNumber,
                                card.CardNumber, piece.PieceNumber, chosenTarget)))
                        .Concat(ListSquares(encounter)
                            .OrderBy(square => DistanceToNearest(square, opponents))
                            .Select(square => new PlayAbilityAction(hero.PieceNumber, card.CardNumber, square)));
            }
        }

        private static CombatAction FindAttack(Encounter encounter, HeroPiece hero)
        {
            if (encounter.TurnOrder.HasAttacked)
                return null;
            var targetPieceNumbers = encounter.FindAttackTargets(hero.PieceNumber);
            return targetPieceNumbers.Count == 0
                ? null
                : new AttackAction(hero.PieceNumber,
                    targetPieceNumbers.OrderBy(number => encounter.FindPiece(number).Health).First());
        }

        /// <summary>A step towards the nearest opponent, when one brings the hero closer.</summary>
        private static CombatAction FindMove(Encounter encounter, HeroPiece hero)
        {
            if (encounter.TurnOrder.HasMoved)
                return null;
            var opponents = encounter.Pieces.Where(piece => piece.Side != hero.Side).ToList();
            var reachableSquares = encounter.FindReachableSquares(hero.PieceNumber);
            if (reachableSquares.Count == 0)
                return null;
            var destination = reachableSquares.OrderBy(square => DistanceToNearest(square, opponents)).First();
            return DistanceToNearest(destination, opponents) < DistanceToNearest(hero.Square, opponents)
                ? new MoveAction(hero.PieceNumber, destination)
                : null;
        }

        private static IEnumerable<Vector2Int> ListSquares(Encounter encounter)
        {
            for (var column = 1; column <= encounter.Grid.Width; column++)
            {
                for (var row = 1; row <= encounter.Grid.Height; row++)
                    yield return new Vector2Int(column, row);
            }
        }

        private static int DistanceToNearest(Vector2Int square, IReadOnlyCollection<Piece> pieces) =>
            pieces.Count == 0 ? 0 : pieces.Min(piece => CombatGrid.Distance(square, piece.Square));
    }
}
