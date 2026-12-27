using System.Linq;
using Game.Cards;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>
    /// Attack, move and range go to its monster with the most health, or to the hero when it has no monster.
    /// </summary>
    internal class FightingEquipmentUse : CardUse
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook, CardInstance card)
        {
            var holder = outlook.OwnMonsters.OrderByDescending(monster => monster.Health).FirstOrDefault()
                ?? (Piece)outlook.Hero;
            return new PlayEquipmentAction(outlook.Hero.PieceNumber, card.CardNumber, holder.PieceNumber);
        }
    }
}
