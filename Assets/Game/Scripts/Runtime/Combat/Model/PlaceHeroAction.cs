using System.Collections.Generic;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>Puts the player's hero on a starting square, which starts the fighting.</summary>
    public class PlaceHeroAction : CombatAction
    {
        public PlaceHeroAction(Vector2Int square)
        {
            Square = square;
        }

        public Vector2Int Square { get; }

        internal override ActionRefusal Check(Encounter encounter)
        {
            if (encounter.Phase != EncounterPhase.PlacingHero)
                return ActionRefusal.HeroAlreadyPlaced;
            if (!encounter.Grid.Contains(Square))
                return ActionRefusal.SquareOutsideGrid;
            if (Square.y > encounter.Settings.heroStartRows)
                return ActionRefusal.SquareOutsideStartRows;
            if (!encounter.Grid.IsFree(Square))
                return ActionRefusal.SquareTaken;
            return ActionRefusal.None;
        }

        internal override void Perform(Encounter encounter, List<CombatResult> combatResults)
        {
            combatResults.Add(encounter.AddHero(CombatSide.Player,
                HeroStartingValues.OfPlayer(encounter.Settings), Square));
            encounter.Phase = EncounterPhase.Fighting;
            encounter.TurnOrder.Start(encounter, combatResults);
        }
    }
}
