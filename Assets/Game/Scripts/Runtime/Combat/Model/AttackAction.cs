using System.Collections.Generic;

namespace Game.Combat
{
    /// <summary>A hero attacks an opponent within its range.</summary>
    public class AttackAction : CombatAction
    {
        public AttackAction(int attackerPieceNumber, int targetPieceNumber)
        {
            AttackerPieceNumber = attackerPieceNumber;
            TargetPieceNumber = targetPieceNumber;
        }

        public int AttackerPieceNumber { get; }
        public int TargetPieceNumber { get; }

        internal override ActionRefusal Check(Encounter encounter)
        {
            var turnRefusal = encounter.CheckHeroTurn(AttackerPieceNumber);
            if (turnRefusal != ActionRefusal.None)
                return turnRefusal;
            if (encounter.TurnOrder.HasAttacked)
                return ActionRefusal.AlreadyAttacked;

            var attacker = encounter.FindPiece(AttackerPieceNumber);
            var target = encounter.FindPiece(TargetPieceNumber);
            if (target == null)
                return ActionRefusal.PieceNotOnGrid;
            if (target.Side == attacker.Side)
                return ActionRefusal.TargetOnOwnSide;
            return CombatGrid.Distance(attacker.Square, target.Square) > attacker.AttackRange
                ? ActionRefusal.TargetOutOfRange
                : ActionRefusal.None;
        }

        internal override void Perform(Encounter encounter, List<CombatResult> combatResults)
        {
            var attacker = encounter.FindPiece(AttackerPieceNumber);
            var target = encounter.FindPiece(TargetPieceNumber);
            encounter.TurnOrder.HasAttacked = true;
            encounter.DamagePiece(target, attacker.AttackDamage, combatResults);
        }
    }
}
