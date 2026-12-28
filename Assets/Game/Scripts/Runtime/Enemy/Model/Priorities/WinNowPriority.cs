using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Combat;
using Game.Data;

namespace Game.Enemy
{
    /// <summary>
    /// Defeats the opposing hero this turn when its attack and the cards it can pay for are enough together. Every
    /// step is tried on a copy of the fight, so the plan is only followed when it works.
    /// </summary>
    internal class WinNowPriority : HeroPriority
    {
        internal override CombatAction ChooseAction(HeroOutlook outlook)
        {
            if (outlook.OpposingHero == null)
                return null;

            return CardSets(outlook)
                .OrderBy(cards => cards.Count)
                .Where(cards => MostDamage(outlook, cards) >= outlook.OpposingHero.Health)
                .Select(cards => FirstActionOfWin(outlook, cards))
                .FirstOrDefault(combatAction => combatAction != null);
        }

        /// <summary>Every set of useful cards the hero can pay for, the empty set included.</summary>
        private static IReadOnlyList<List<CardInstance>> CardSets(HeroOutlook outlook)
        {
            var cardSets = new List<List<CardInstance>> { new List<CardInstance>() };
            foreach (var card in outlook.Hand.Where(IsUseful))
            {
                cardSets.AddRange(cardSets
                    .Where(cards => cards.Sum(other => other.ManaCost) + card.ManaCost <= outlook.Mana)
                    .Select(cards => cards.Append(card).ToList())
                    .ToList());
            }

            return cardSets;
        }

        private static bool IsUseful(CardInstance card) => AbilityPurposes.Of(card.Card).Any(cardPurpose =>
            cardPurpose.AbilityPurpose == AbilityPurpose.Damage
            || cardPurpose.AbilityPurpose == AbilityPurpose.AttackBonus
            || cardPurpose.AbilityPurpose == AbilityPurpose.RangeBonus
            || cardPurpose.AbilityPurpose == AbilityPurpose.MoveBonus);

        /// <summary>What the cards and the attack do when all of them reach. Saves trying hopeless sets.</summary>
        private static int MostDamage(HeroOutlook outlook, List<CardInstance> cards)
        {
            var purposes = cards.SelectMany(card => AbilityPurposes.Of(card.Card)).ToList();
            var attackDamage = outlook.Hero.AttackDamage
                + purposes.Where(cardPurpose => cardPurpose.AbilityPurpose == AbilityPurpose.AttackBonus)
                    .Sum(cardPurpose => cardPurpose.Amount);
            var cardDamage = purposes.Where(cardPurpose => cardPurpose.AbilityPurpose == AbilityPurpose.Damage)
                .Sum(cardPurpose => DangerEstimate.DamageOfOneHit(cardPurpose.Amount, outlook.OpposingHero));
            return cardDamage + (outlook.HasAttacked
                ? 0
                : DangerEstimate.DamageOfOneHit(attackDamage, outlook.OpposingHero));
        }

        private static CombatAction FirstActionOfWin(HeroOutlook outlook, List<CardInstance> cards)
        {
            var hero = outlook.Hero.PieceNumber;
            var target = outlook.OpposingHero.PieceNumber;
            var equipmentActions = cards.Where(card => card.Card is EquipmentCard)
                .Select(card => (CombatAction)new PlayEquipmentAction(hero, card.CardNumber, hero)).ToList();
            var damageActions = cards.Where(card => card.Card is AbilityCard)
                .Select(card => (CombatAction)new PlayAbilityAction(hero, card.CardNumber, target)).ToList();
            if (!outlook.HasAttacked)
                damageActions.Add(new AttackAction(hero, target));

            var equipped = AfterAll(outlook, equipmentActions);
            if (equipped == null)
                return null;

            foreach (var square in equipped.SquaresToWalkTo().Prepend(outlook.Hero.Square))
            {
                var actions = equipmentActions.ToList();
                if (square != outlook.Hero.Square)
                    actions.Add(new MoveAction(hero, square));
                actions.AddRange(damageActions);
                if (AfterAll(outlook, actions)?.HasWon == true)
                    return actions[0];
            }

            return null;
        }

        /// <summary>Null when one of the actions is refused or defeats the hero before the fight is won.</summary>
        private static HeroOutlook AfterAll(HeroOutlook outlook, IEnumerable<CombatAction> combatActions)
        {
            foreach (var combatAction in combatActions)
            {
                // The rest is not needed once the opposing hero is defeated.
                if (outlook.HasWon)
                    return outlook;
                outlook = outlook.After(combatAction);
                if (outlook?.Hero == null)
                    return null;
            }

            return outlook;
        }
    }
}
