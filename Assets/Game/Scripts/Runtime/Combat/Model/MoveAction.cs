using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>Moves a hero to a square, along the shortest path.</summary>
    public class MoveAction : CombatAction
    {
        public MoveAction(int pieceNumber, Vector2Int destination)
        {
            PieceNumber = pieceNumber;
            Destination = destination;
        }

        public int PieceNumber { get; }
        public Vector2Int Destination { get; }

        internal override ActionRefusal Check(Encounter encounter)
        {
            var turnRefusal = encounter.CheckHeroTurn(PieceNumber);
            if (turnRefusal != ActionRefusal.None)
                return turnRefusal;
            if (encounter.TurnOrder.HasMoved)
                return ActionRefusal.AlreadyMoved;
            if (!encounter.Grid.Contains(Destination))
                return ActionRefusal.SquareOutsideGrid;
            if (!encounter.Grid.IsFree(Destination))
                return ActionRefusal.SquareTaken;
            return PathFinder.ShortestPath(encounter.Grid, encounter.FindPiece(PieceNumber), Destination) == null
                ? ActionRefusal.SquareOutOfReach
                : ActionRefusal.None;
        }

        internal override void Perform(Encounter encounter, List<CombatResult> combatResults)
        {
            var piece = encounter.FindPiece(PieceNumber);
            var path = PathFinder.ShortestPath(encounter.Grid, piece, Destination);
            encounter.Grid.Move(piece, Destination);
            encounter.TurnOrder.HasMoved = true;
            combatResults.Add(new PieceMovedResult(PieceNumber, path));
        }
    }
}
