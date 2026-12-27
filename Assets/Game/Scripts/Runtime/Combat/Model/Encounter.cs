using System;
using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// A running fight. It only changes through <see cref="PerformAction"/>, and the same start with the same
    /// actions always gives the same results.
    /// </summary>
    public class Encounter
    {
        /// <summary>Pieces on the grid. New pieces have the highest number, so the list stays in number order.</summary>
        private readonly List<Piece> pieces = new List<Piece>();

        private int lastPieceNumber;

        /// <summary>Starts a fight with the enemy pieces on their squares and the player's hero still to place.</summary>
        public Encounter(EncounterDefinition encounterDefinition, GameSettings settings)
        {
            Settings = settings;
            EncounterType = encounterDefinition.encounterType;
            TurnOrder = new TurnOrder();
            Grid = new CombatGrid(settings.gridWidth, settings.gridHeight);
            Phase = EncounterPhase.PlacingHero;

            if (encounterDefinition.encounterType == EncounterType.Leader)
                AddHero(CombatSide.Enemy, encounterDefinition.enemyHeroHealth, encounterDefinition.enemyHeroSquare);
            foreach (var encounterMonster in encounterDefinition.monsters)
                AddMonster(CombatSide.Enemy, encounterMonster.monster, encounterMonster.square);
        }

        private Encounter(Encounter original)
        {
            Settings = original.Settings;
            EncounterType = original.EncounterType;
            TurnOrder = original.TurnOrder.Copy();
            Grid = new CombatGrid(original.Grid.Width, original.Grid.Height);
            Phase = original.Phase;
            foreach (var piece in original.pieces)
                AddPiece(piece.Copy(), piece.Square);
            lastPieceNumber = original.lastPieceNumber;
        }

        /// <summary>Only read, and shared between copies of the fight.</summary>
        public GameSettings Settings { get; }

        public EncounterType EncounterType { get; }
        public CombatGrid Grid { get; }
        public TurnOrder TurnOrder { get; }
        public EncounterPhase Phase { get; internal set; }
        public bool IsOver => Phase == EncounterPhase.Won || Phase == EncounterPhase.Lost;

        /// <summary>The pieces on the grid, in the order they were placed.</summary>
        public IReadOnlyList<Piece> Pieces => pieces.AsReadOnly();

        private int NextPieceNumber => lastPieceNumber + 1;

        /// <summary>The piece with this number, or null when it is not on the grid.</summary>
        public Piece FindPiece(int pieceNumber) => pieces.Find(piece => piece.PieceNumber == pieceNumber);

        /// <summary>The hero of a side, or null when it has none on the grid.</summary>
        public HeroPiece FindHero(CombatSide side) =>
            (HeroPiece)pieces.Find(piece => piece is HeroPiece && piece.Side == side);

        /// <summary>The squares a piece could stop on if it moved from where it stands.</summary>
        public IReadOnlyList<Vector2Int> FindReachableSquares(int pieceNumber)
        {
            var piece = FindPiece(pieceNumber);
            return piece == null ? Array.Empty<Vector2Int>() : PathFinder.ReachableSquares(Grid, piece);
        }

        /// <summary>The numbers of the opponents within a piece's attack range, from where it stands.</summary>
        public IReadOnlyList<int> FindAttackTargets(int pieceNumber)
        {
            var targetPieceNumbers = new List<int>();
            var attacker = FindPiece(pieceNumber);
            if (attacker == null)
                return targetPieceNumbers;

            foreach (var piece in pieces)
            {
                if (piece.Side != attacker.Side
                    && CombatGrid.Distance(attacker.Square, piece.Square) <= attacker.AttackRange)
                    targetPieceNumbers.Add(piece.PieceNumber);
            }

            return targetPieceNumbers;
        }

        /// <summary>Why an action is not allowed now, or None. Changes nothing.</summary>
        public ActionRefusal CheckAction(CombatAction combatAction) =>
            IsOver ? ActionRefusal.EncounterOver : combatAction.Check(this);

        /// <summary>Checks an action and performs it when it is allowed. A refused action changes nothing.</summary>
        public ActionReport PerformAction(CombatAction combatAction)
        {
            var actionRefusal = CheckAction(combatAction);
            if (actionRefusal != ActionRefusal.None)
                return new ActionReport(actionRefusal);

            var combatResults = new List<CombatResult>();
            combatAction.Perform(this, combatResults);
            return new ActionReport(combatResults);
        }

        /// <summary>A separate fight in the same state. Actions on it leave this one untouched.</summary>
        public Encounter Copy() => new Encounter(this);

        internal PiecePlacedResult AddHero(CombatSide side, int maximumHealth, Vector2Int square) =>
            AddPiece(new HeroPiece(NextPieceNumber, side, maximumHealth, Settings), square);

        internal PiecePlacedResult AddMonster(CombatSide side, MonsterCard monsterCard, Vector2Int square) =>
            AddPiece(new MonsterPiece(NextPieceNumber, side, monsterCard) { PlacedInRound = TurnOrder.Round }, square);

        /// <summary>Why a hero cannot be commanded now, or None.</summary>
        internal ActionRefusal CheckHeroTurn(int pieceNumber)
        {
            if (Phase == EncounterPhase.PlacingHero)
                return ActionRefusal.HeroNotPlaced;
            var piece = FindPiece(pieceNumber);
            if (piece == null)
                return ActionRefusal.PieceNotOnGrid;
            if (TurnOrder.ActivePieceNumber != pieceNumber)
                return ActionRefusal.NotThisPiecesTurn;
            return piece is HeroPiece ? ActionRefusal.None : ActionRefusal.PieceActsOnItsOwn;
        }

        /// <summary>Takes a defeated piece off the grid, and ends the fight if that decides it.</summary>
        internal void DefeatPiece(Piece piece, List<CombatResult> combatResults)
        {
            RemovePiece(piece);
            combatResults.Add(new PieceDefeatedResult(piece.PieceNumber, piece.Side, piece.Square));

            Phase = EncounterOutcome.Decide(this);
            if (!IsOver)
                return;
            TurnOrder.Stop();
            combatResults.Add(new EncounterEndedResult(
                Phase == EncounterPhase.Won ? CombatSide.Player : CombatSide.Enemy));
        }

        /// <summary>Takes a piece off the grid. Its number is not used again.</summary>
        internal void RemovePiece(Piece piece)
        {
            Grid.Remove(piece);
            pieces.Remove(piece);
        }

        private PiecePlacedResult AddPiece(Piece piece, Vector2Int square)
        {
            Grid.Add(piece, square);
            pieces.Add(piece);
            lastPieceNumber = piece.PieceNumber;
            return new PiecePlacedResult(piece.PieceNumber, piece.Side, square);
        }
    }
}
