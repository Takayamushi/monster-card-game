using Game.Data;

namespace Game.Combat
{
    /// <summary>Decides whether a fight is won, lost or still going.</summary>
    public static class EncounterOutcome
    {
        /// <summary>
        /// Lost when the player's hero is gone. A Wild Encounter is won when no enemy monster is left, a Leader
        /// Encounter when the enemy hero is gone.
        /// </summary>
        public static EncounterPhase Decide(Encounter encounter)
        {
            if (encounter.FindHero(CombatSide.Player) == null)
                return EncounterPhase.Lost;

            var enemyStillStands = encounter.EncounterType == EncounterType.Leader
                ? encounter.FindHero(CombatSide.Enemy) != null
                : HasMonster(encounter, CombatSide.Enemy);
            return enemyStillStands ? EncounterPhase.Fighting : EncounterPhase.Won;
        }

        private static bool HasMonster(Encounter encounter, CombatSide side)
        {
            foreach (var piece in encounter.Pieces)
            {
                if (piece is MonsterPiece && piece.Side == side)
                    return true;
            }

            return false;
        }
    }
}
