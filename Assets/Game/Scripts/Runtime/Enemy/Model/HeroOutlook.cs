using System;
using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Combat;
using Game.Data;
using UnityEngine;

namespace Game.Enemy
{
    /// <summary>
    /// What a hero may know on its turn: the grid, its own hand and its own mana. The other hand and the order of the
    /// decks stay hidden, so the fight itself is never handed out.
    /// </summary>
    internal class HeroOutlook
    {
        private readonly Encounter encounter;
        private readonly EnemyAiTemplate enemyAiTemplate;
        private readonly int heroPieceNumber;

        internal HeroOutlook(Encounter encounter, int heroPieceNumber, EnemyAiTemplate enemyAiTemplate)
        {
            this.encounter = encounter;
            this.heroPieceNumber = heroPieceNumber;
            this.enemyAiTemplate = enemyAiTemplate;
            Hero = (HeroPiece)encounter.FindPiece(heroPieceNumber);
            if (Hero == null)
                return;

            Opponents = encounter.Pieces.Where(piece => piece.Side != Hero.Side).ToList();
            OpposingHero = Opponents.OfType<HeroPiece>().FirstOrDefault();
            OwnMonsters = encounter.Pieces.OfType<MonsterPiece>().Where(piece => piece.Side == Hero.Side).ToList();
        }

        /// <summary>Null when the hero was defeated, which only happens in <see cref="After"/>.</summary>
        internal HeroPiece Hero { get; }

        internal IReadOnlyList<Piece> Opponents { get; }

        /// <summary>Null in a Wild Encounter, and once it is defeated.</summary>
        internal HeroPiece OpposingHero { get; }

        internal IReadOnlyList<MonsterPiece> OwnMonsters { get; }

        /// <summary>The card held longest first.</summary>
        internal IReadOnlyList<CardInstance> Hand => encounter.CardsOf(Hero.Side).Piles.Hand;

        internal int Mana => encounter.CardsOf(Hero.Side).ManaPool.Mana;
        internal bool HasMoved => encounter.TurnOrder.HasMoved;
        internal bool HasAttacked => encounter.TurnOrder.HasAttacked;
        internal bool HasRoomForMonster => encounter.CountMonsters(Hero.Side) < encounter.MonsterLimit;
        internal bool HasWon => encounter.IsOver && Hero != null;

        /// <summary>Whether the hero still avoids danger. From a set round on it takes risks.</summary>
        internal bool IsCareful => encounter.TurnOrder.Round < enemyAiTemplate.stopsProtectingItselfFromRound;

        /// <summary>The most damage the opponents could do to the hero next round.</summary>
        internal int DamageInReach => DangerEstimate.DamageNextRound(Hero, Hero.Square, Opponents);

        /// <summary>Whether the opponents could defeat the hero next round.</summary>
        internal bool IsInDanger => DamageInReach >= Hero.Health;

        /// <summary>The squares the hero can still walk to this turn, nearest first.</summary>
        internal IReadOnlyList<Vector2Int> SquaresToWalkTo() =>
            HasMoved ? Array.Empty<Vector2Int>() : encounter.FindReachableSquares(heroPieceNumber);

        /// <summary>The numbers of the opponents the hero can still attack from where it stands.</summary>
        internal IReadOnlyList<int> AttackTargets() =>
            HasAttacked ? Array.Empty<int>() : encounter.FindAttackTargets(heroPieceNumber);

        /// <summary>The shortest walk to where the hero can attack a piece, or null.</summary>
        internal IReadOnlyList<Vector2Int> PathIntoRangeOf(Piece target) =>
            encounter.FindPathIntoRange(heroPieceNumber, target.PieceNumber);

        /// <summary>The free squares at most this far from the hero, column by column.</summary>
        internal IEnumerable<Vector2Int> FreeSquaresNearHero(int distanceFromHero) =>
            from column in Enumerable.Range(1, encounter.Grid.Width)
            from row in Enumerable.Range(1, encounter.Grid.Height)
            let square = new Vector2Int(column, row)
            where encounter.Grid.IsFree(square) && CombatGrid.Distance(Hero.Square, square) <= distanceFromHero
            select square;

        internal IEnumerable<Vector2Int> FreeSquaresForMonsters() =>
            FreeSquaresNearHero(encounter.Settings.monsterPlacementDistanceFromHero);

        internal bool IsAllowed(CombatAction combatAction) =>
            encounter.CheckAction(combatAction) == ActionRefusal.None;

        /// <summary>What the hero would see after an action. Null when the action is not allowed.</summary>
        internal HeroOutlook After(CombatAction combatAction)
        {
            var copy = encounter.Copy();
            return copy.PerformAction(combatAction).IsAllowed
                ? new HeroOutlook(copy, heroPieceNumber, enemyAiTemplate)
                : null;
        }

        /// <summary>What each of its own monsters will do when the hero ends its turn now.</summary>
        internal IReadOnlyList<MonsterTurnPreview> PreviewOwnMonsters() => encounter.PreviewMonsterTurns();
    }
}
