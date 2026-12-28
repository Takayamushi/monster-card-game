using System.Linq;
using Game.Cards;
using Game.Combat;

namespace Game.Enemy
{
    /// <summary>Defeats a piece, the hero before monsters. Otherwise it hits the hero, and never just a monster.</summary>
    internal class DamageCardUse : CardUse
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook, CardInstance card)
        {
            var damage = AbilityPurposes.MainOf(card.Card).Value.Amount;
            return outlook.Opponents
                .Select(target => (target,
                    isDefeated: DangerEstimate.DamageOfOneHit(damage, target) >= target.Health))
                .Where(option => option.isDefeated || option.target is HeroPiece)
                .OrderByDescending(option => option.isDefeated)
                .ThenByDescending(option => option.target is HeroPiece)
                .ThenByDescending(option => option.target.AttackDamage)
                .Select(option => new PlayAbilityAction(outlook.Hero.PieceNumber, card.CardNumber,
                    option.target.PieceNumber))
                .FirstOrDefault(outlook.IsAllowed);
        }
    }
}
