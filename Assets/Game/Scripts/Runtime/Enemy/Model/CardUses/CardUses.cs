using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;

namespace Game.Enemy
{
    /// <summary>
    /// The rule of each purpose a card can have, the one to play first at the top. A new purpose is added here and in
    /// <see cref="AbilityPurposes"/>. A card with several is judged by its first one.
    /// </summary>
    internal static class CardUses
    {
        private static readonly List<(AbilityPurpose abilityPurpose, CardUse cardUse)> UsesInOrder =
            new List<(AbilityPurpose abilityPurpose, CardUse cardUse)>
            {
                (AbilityPurpose.Damage, new DamageCardUse()),
                (AbilityPurpose.ChooseTarget, new ChooseTargetCardUse()),
                (AbilityPurpose.Hold, new HoldCardUse()),
                (AbilityPurpose.Heal, new HealCardUse()),
                (AbilityPurpose.AttackBonus, new FightingEquipmentUse()),
                (AbilityPurpose.MoveBonus, new FightingEquipmentUse()),
                (AbilityPurpose.RangeBonus, new FightingEquipmentUse()),
                (AbilityPurpose.HealthBonus, new ProtectingEquipmentUse()),
                (AbilityPurpose.BlockDamage, new ProtectingEquipmentUse()),
                (AbilityPurpose.Push, new EscapeCardUse()),
                (AbilityPurpose.Jump, new EscapeCardUse())
            };

        internal static CardUse For(CardInstance card) => UsesInOrder[OrderOf(card)].cardUse;

        /// <summary>The place in the order of what the card is for. Lower is played first.</summary>
        internal static int OrderOf(CardInstance card)
        {
            var mainPurpose = AbilityPurposes.MainOf(card.Card);
            return mainPurpose == null ? -1 : OrderOf(mainPurpose.Value.AbilityPurpose);
        }

        /// <summary>False for monster cards, which are not played for an effect.</summary>
        internal static bool HasRuleFor(CardInstance card) => OrderOf(card) >= 0;

        internal static bool HasRuleFor(AbilityPurpose abilityPurpose) => OrderOf(abilityPurpose) >= 0;

        private static int OrderOf(AbilityPurpose abilityPurpose) =>
            UsesInOrder.FindIndex(use => use.abilityPurpose == abilityPurpose);
    }
}
