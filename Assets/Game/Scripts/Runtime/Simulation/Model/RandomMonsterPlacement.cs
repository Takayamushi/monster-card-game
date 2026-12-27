using System;
using System.Collections.Generic;
using Game.Combat;
using UnityEngine;
using Random = System.Random;

namespace Game.Simulation
{
    /// <summary>Stands in for bad placement: the same card, on any square it is allowed to go.</summary>
    public static class RandomMonsterPlacement
    {
        public static PlayMonsterAction Move(Encounter encounter, PlayMonsterAction playMonsterAction, Random random)
        {
            var heroPieceNumber = encounter.TurnOrder.ActivePieceNumber;
            var allowedActions = new List<PlayMonsterAction>();
            for (var column = 1; column <= encounter.Grid.Width; column++)
            for (var row = 1; row <= encounter.Grid.Height; row++)
            {
                var candidate = new PlayMonsterAction(heroPieceNumber, playMonsterAction.CardNumber,
                    new Vector2Int(column, row));
                if (encounter.CheckAction(candidate) == ActionRefusal.None)
                    allowedActions.Add(candidate);
            }

            return allowedActions.Count > 0 ? allowedActions[random.Next(allowedActions.Count)] : playMonsterAction;
        }
    }
}
