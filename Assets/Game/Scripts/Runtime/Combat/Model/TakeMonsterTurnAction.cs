using System.Collections.Generic;

namespace Game.Combat
{
    /// <summary>Lets the monster whose turn it is act. Monsters pass until their behaviours are built.</summary>
    public class TakeMonsterTurnAction : CombatAction
    {
        internal override ActionRefusal Check(Encounter encounter)
        {
            if (encounter.Phase == EncounterPhase.PlacingHero)
                return ActionRefusal.HeroNotPlaced;
            return encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber) is MonsterPiece
                ? ActionRefusal.None
                : ActionRefusal.NoMonsterTurn;
        }

        internal override void Perform(Encounter encounter, List<CombatResult> combatResults) =>
            encounter.TurnOrder.Advance(encounter, combatResults);
    }
}
