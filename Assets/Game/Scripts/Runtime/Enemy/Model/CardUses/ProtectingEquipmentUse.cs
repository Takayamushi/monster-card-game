using Game.Cards;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>Health and block damage go to the hero, because losing the hero loses the fight.</summary>
    internal class ProtectingEquipmentUse : CardUse
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook, CardInstance card) =>
            new PlayEquipmentAction(outlook.Hero.PieceNumber, card.CardNumber, outlook.Hero.PieceNumber);
    }
}
