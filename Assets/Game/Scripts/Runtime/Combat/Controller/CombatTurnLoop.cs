using Game.Data;
using Game.Enemy;

namespace Game.Combat.Controller
{
    /// <summary>What happens without the player after their turn: monsters act and the enemy Cardmancer plays.</summary>
    public static class CombatTurnLoop
    {
        /// <summary>The next action nobody has to choose. Null on the player's hero turn and when the fight is over.</summary>
        public static CombatAction NextAutomaticAction(Encounter encounter, EnemyAiTemplate enemyAiTemplate)
        {
            if (encounter.IsOver)
                return null;
            var activePiece = encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber);
            if (activePiece is MonsterPiece)
                return new TakeMonsterTurnAction();
            if (activePiece is HeroPiece hero && hero.Side == CombatSide.Enemy)
                return HeroPlanner.ChooseNextAction(encounter, enemyAiTemplate);
            return null;
        }
    }
}
