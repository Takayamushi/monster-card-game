using System.Collections.Generic;

namespace Game.Combat
{
    /// <summary>Ends a hero's turn.</summary>
    public class EndHeroTurnAction : CombatAction
    {
        public EndHeroTurnAction(int pieceNumber)
        {
            PieceNumber = pieceNumber;
        }

        public int PieceNumber { get; }

        internal override ActionRefusal Check(Encounter encounter) => encounter.CheckHeroTurn(PieceNumber);

        internal override void Perform(Encounter encounter, List<CombatResult> combatResults) =>
            encounter.TurnOrder.Advance(encounter, combatResults);
    }
}
