using System.Collections.Generic;
using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Plays an ability card. It goes to the discard pile, then its effects happen in order. Reach is counted from the
    /// hero.
    /// </summary>
    public class PlayAbilityAction : PlayCardAction
    {
        /// <summary>For a card used on a piece.</summary>
        public PlayAbilityAction(int heroPieceNumber, int cardNumber, int targetPieceNumber,
            int chosenTargetPieceNumber = 0) : base(heroPieceNumber, cardNumber)
        {
            TargetPieceNumber = targetPieceNumber;
            ChosenTargetPieceNumber = chosenTargetPieceNumber;
        }

        /// <summary>For a card that moves the hero to a square.</summary>
        public PlayAbilityAction(int heroPieceNumber, int cardNumber, Vector2Int targetSquare)
            : base(heroPieceNumber, cardNumber)
        {
            TargetPieceNumber = heroPieceNumber;
            TargetSquare = targetSquare;
        }

        public int TargetPieceNumber { get; }
        public Vector2Int TargetSquare { get; }

        /// <summary>The opponent a steered monster is to attack, or 0.</summary>
        public int ChosenTargetPieceNumber { get; }

        private protected override bool IsRightCardType(CardInstance card) => card.Card is AbilityCard;

        private protected override ActionRefusal CheckPlay(Encounter encounter, HeroPiece hero, CardInstance card)
        {
            var abilityCard = (AbilityCard)card.Card;
            var targets = FindTargets(encounter, hero, card);
            var targetRefusal = CheckTarget(targets, abilityCard, card.RangeFromHero);
            if (targetRefusal != ActionRefusal.None)
                return targetRefusal;

            foreach (var entry in abilityCard.cardEffects)
            {
                var effectRefusal = CardEffectResolvers.For(entry.effect).Check(encounter, targets, entry);
                if (effectRefusal != ActionRefusal.None)
                    return effectRefusal;
            }

            return ActionRefusal.None;
        }

        private protected override void PerformPlay(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults)
        {
            var abilityCard = (AbilityCard)card.Card;
            var targets = FindTargets(encounter, hero, card);
            encounter.DiscardCard(hero.Side, card, combatResults);
            foreach (var entry in abilityCard.cardEffects)
            {
                // The rest of the effects are lost with their target, or when the fight is over.
                if (encounter.IsOver || targets.TargetPiece.IsDefeated)
                    return;
                CardEffectResolvers.For(entry.effect).Apply(encounter, targets, entry, combatResults);
            }
        }

        private AbilityTargets FindTargets(Encounter encounter, HeroPiece hero, CardInstance card) =>
            new AbilityTargets(hero, card.RangeFromHero, encounter.FindPiece(TargetPieceNumber), TargetSquare,
                encounter.FindPiece(ChosenTargetPieceNumber));

        private static ActionRefusal CheckTarget(AbilityTargets targets, AbilityCard abilityCard,
            int rangeFromHero)
        {
            var target = targets.TargetPiece;
            if (target == null)
                return ActionRefusal.PieceNotOnGrid;

            var isOwn = target.Side == targets.Hero.Side;
            var isAllowed = abilityCard.allowedTarget switch
            {
                AllowedTarget.AnyEnemy => !isOwn,
                AllowedTarget.HeroOrOwnMonster => isOwn,
                AllowedTarget.Hero => target == targets.Hero,
                AllowedTarget.AnyPiece => true,
                AllowedTarget.OwnMonster => isOwn && target is MonsterPiece,
                AllowedTarget.EnemyMonster => !isOwn && target is MonsterPiece,
                _ => false
            };
            if (!isAllowed)
                return ActionRefusal.TargetNotAllowed;
            return CombatGrid.Distance(targets.Hero.Square, target.Square) > rangeFromHero
                ? ActionRefusal.TargetOutOfRange
                : ActionRefusal.None;
        }
    }
}
