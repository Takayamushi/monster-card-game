using System.Collections.Generic;

namespace Game.Combat
{
    /// <summary>Plays the monsters of the hero whose turn it is on a copy, to tell what they will do.</summary>
    internal static class MonsterTurnPreviews
    {
        /// <summary>
        /// In the order the monsters act, so each one counts what the ones before it do. Empty when it is no hero's
        /// turn. Stops before the other side acts.
        /// </summary>
        internal static IReadOnlyList<MonsterTurnPreview> Create(Encounter encounter)
        {
            var previews = new List<MonsterTurnPreview>();
            if (!(encounter.FindPiece(encounter.TurnOrder.ActivePieceNumber) is HeroPiece hero))
                return previews;

            var copy = encounter.Copy();
            copy.TurnOrder.Advance(copy, new List<CombatResult>());
            while (copy.FindPiece(copy.TurnOrder.ActivePieceNumber) is MonsterPiece monster
                   && monster.Side == hero.Side)
            {
                var combatResults = new List<CombatResult>();
                var monsterPlan = MonsterTurn.Perform(copy, monster, combatResults);
                previews.Add(new MonsterTurnPreview(monsterPlan, combatResults));
                if (copy.IsOver)
                    break;
                copy.TurnOrder.Advance(copy, new List<CombatResult>());
            }

            return previews;
        }
    }
}
