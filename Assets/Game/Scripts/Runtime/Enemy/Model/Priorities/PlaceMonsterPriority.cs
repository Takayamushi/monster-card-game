using System.Collections.Generic;
using System.Linq;
using Game.Combat;
using Game.Data;
using UnityEngine;

namespace Game.Enemy
{
    /// <summary>
    /// Places the monster with the highest cost it can pay, then the one held longest. It never saves mana, because
    /// what is left is lost.
    /// </summary>
    internal class PlaceMonsterPriority : HeroPriority
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook)
        {
            if (!outlook.HasRoomForMonster)
                return null;

            var card = outlook.Hand
                .Where(cardInHand => cardInHand.Card is MonsterCard && cardInHand.Card.manaCost <= outlook.Mana)
                .OrderByDescending(cardInHand => cardInHand.Card.manaCost)
                .FirstOrDefault();
            var squares = outlook.FreeSquaresForMonsters().ToList();
            return card == null || squares.Count == 0
                ? null
                : new PlayMonsterAction(outlook.Hero.PieceNumber, card.CardNumber,
                    ChooseSquare(outlook, (MonsterCard)card.Card, squares));
        }

        /// <summary>
        /// A monster that fights side by side goes closest to the opposing hero. One that hits from further away goes
        /// furthest from every opponent.
        /// </summary>
        private static Vector2Int ChooseSquare(HeroOutlook outlook, MonsterCard monsterCard, List<Vector2Int> squares)
        {
            if (monsterCard.attackRange > 1)
                return squares.OrderByDescending(square => DistanceToNearestOpponent(outlook, square)).First();
            return outlook.OpposingHero == null
                ? squares.OrderBy(square => DistanceToNearestOpponent(outlook, square)).First()
                : squares.OrderBy(square => CombatGrid.Distance(square, outlook.OpposingHero.Square)).First();
        }

        private static int DistanceToNearestOpponent(HeroOutlook outlook, Vector2Int square) => outlook.Opponents
            .Select(opponent => CombatGrid.Distance(square, opponent.Square))
            .DefaultIfEmpty()
            .Min();
    }
}
