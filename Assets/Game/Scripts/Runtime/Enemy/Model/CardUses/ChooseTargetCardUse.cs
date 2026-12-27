using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>
    /// Steers a monster when it would then hit the opposing hero or defeat a piece, and would not have done so on its
    /// own. Both are found by playing the monsters' turns on a copy of the fight.
    /// </summary>
    internal class ChooseTargetCardUse : CardUse
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook, CardInstance card)
        {
            var busyMonsters = MonstersWithAGoodTurn(outlook);
            return outlook.OwnMonsters
                .Where(monster => !busyMonsters.Contains(monster.PieceNumber))
                .SelectMany(monster => TargetsInOrder(outlook).Select(target => (monster,
                    play: new PlayAbilityAction(outlook.Hero.PieceNumber, card.CardNumber, monster.PieceNumber,
                        target.PieceNumber))))
                .Where(option => outlook.IsAllowed(option.play)
                    && MonstersWithAGoodTurn(outlook.After(option.play)).Contains(option.monster.PieceNumber))
                .Select(option => option.play)
                .FirstOrDefault();
        }

        /// <summary>The hero first, then the weakest.</summary>
        private static IEnumerable<Piece> TargetsInOrder(HeroOutlook outlook) => outlook.Opponents
            .OrderByDescending(opponent => opponent is HeroPiece)
            .ThenBy(opponent => opponent.Health);

        private static HashSet<int> MonstersWithAGoodTurn(HeroOutlook outlook) => new HashSet<int>(
            outlook.PreviewOwnMonsters().Where(preview => IsGood(outlook, preview))
                .Select(preview => preview.MonsterPlan.PieceNumber));

        private static bool IsGood(HeroOutlook outlook, MonsterTurnPreview preview) => preview.CombatResults.Any(
            combatResult => combatResult switch
            {
                PieceAttackedResult attack => attack.AttackerPieceNumber == preview.MonsterPlan.PieceNumber
                    && attack.TargetPieceNumber == outlook.OpposingHero?.PieceNumber,
                PieceDefeatedResult defeat => defeat.Side != outlook.Hero.Side,
                _ => false
            });
    }
}
