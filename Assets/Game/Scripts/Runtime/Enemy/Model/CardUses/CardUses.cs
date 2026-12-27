using System;
using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;

namespace Game.Enemy
{
    /// <summary>
    /// The rule of each kind of effect, the one to play first at the top. A new kind of effect is added here. A card
    /// with several effects is judged by its first one.
    /// </summary>
    internal static class CardUses
    {
        private static readonly List<(Type effectType, CardUse cardUse)> UsesInOrder =
            new List<(Type effectType, CardUse cardUse)>
            {
                (typeof(DamageEffect), new DamageCardUse()),
                (typeof(ChooseTargetEffect), new ChooseTargetCardUse()),
                (typeof(HoldEffect), new HoldCardUse()),
                (typeof(HealEffect), new HealCardUse()),
                (typeof(AttackBonusEffect), new FightingEquipmentUse()),
                (typeof(MoveBonusEffect), new FightingEquipmentUse()),
                (typeof(RangeBonusEffect), new FightingEquipmentUse()),
                (typeof(HealthBonusEffect), new ProtectingEquipmentUse()),
                (typeof(BlockDamageEffect), new ProtectingEquipmentUse()),
                (typeof(PushEffect), new EscapeCardUse()),
                (typeof(JumpEffect), new EscapeCardUse())
            };

        internal static CardUse For(CardInstance card) => UsesInOrder[OrderOf(card)].cardUse;

        /// <summary>The place in the order of what the card is for. Lower is played first.</summary>
        internal static int OrderOf(CardInstance card) => OrderOf(MainEffectOf(card)?.effect.GetType());

        /// <summary>False for monster cards, which are not played for their effect.</summary>
        internal static bool HasRuleFor(CardInstance card) => OrderOf(card) >= 0;

        internal static bool HasRuleFor(Type effectType) => OrderOf(effectType) >= 0;

        /// <summary>Null for a card without effects.</summary>
        internal static CardEffectEntry MainEffectOf(CardInstance card) => card.Card.cardEffects.FirstOrDefault();

        private static int OrderOf(Type effectType) => UsesInOrder.FindIndex(use => use.effectType == effectType);
    }
}
