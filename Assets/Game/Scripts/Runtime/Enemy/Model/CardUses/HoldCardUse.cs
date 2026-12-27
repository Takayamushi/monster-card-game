using System.Linq;
using Game.Cards;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>
    /// Holds the monster with the most attack that could hit somebody next turn by walking, and cannot from where it
    /// stands.
    /// </summary>
    internal class HoldCardUse : CardUse
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook, CardInstance card) => outlook.Opponents
            .OfType<MonsterPiece>()
            .Where(monster => monster.TurnsHeld == 0 && HasToWalkToHit(outlook, monster))
            .OrderByDescending(monster => monster.AttackDamage)
            .Select(monster => new PlayAbilityAction(outlook.Hero.PieceNumber, card.CardNumber, monster.PieceNumber))
            .FirstOrDefault(outlook.IsAllowed);

        private static bool HasToWalkToHit(HeroOutlook outlook, MonsterPiece monster)
        {
            var ownPieces = outlook.OwnMonsters.Prepend<Piece>(outlook.Hero).ToList();
            return ownPieces.Any(piece => DangerEstimate.CanReach(monster, piece.Square))
                && ownPieces.All(piece => CombatGrid.Distance(monster.Square, piece.Square) > monster.AttackRange);
        }
    }
}
