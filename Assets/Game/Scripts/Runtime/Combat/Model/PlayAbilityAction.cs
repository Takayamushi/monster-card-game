using System.Collections.Generic;
using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Plays an ability card. It goes to the discard pile, then its abilities run in order. Reach is counted from the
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
            var context = CreateContext(encounter, hero, card, null);
            var targetRefusal = CheckTarget(context, (AbilityCard)card.Card);
            return targetRefusal != ActionRefusal.None ? targetRefusal : CheckAbilities(context);
        }

        private protected override void PerformPlay(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults)
        {
            var context = CreateContext(encounter, hero, card, combatResults);
            encounter.DiscardCard(hero.Side, card, combatResults);
            RunAbilities(context);
        }

        private CombatAbilityContext CreateContext(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults) =>
            new CombatAbilityContext(encounter, hero, card, encounter.FindPiece(TargetPieceNumber), TargetSquare,
                encounter.FindPiece(ChosenTargetPieceNumber), combatResults);

        private static ActionRefusal CheckTarget(CombatAbilityContext context, AbilityCard abilityCard)
        {
            var target = context.TargetPiece;
            if (target == null)
                return ActionRefusal.PieceNotOnGrid;

            var isOwn = target.Side == context.User.Side;
            var isAllowed = abilityCard.allowedTarget switch
            {
                AllowedTarget.AnyEnemy => !isOwn,
                AllowedTarget.HeroOrOwnMonster => isOwn,
                AllowedTarget.Hero => target == context.User,
                AllowedTarget.AnyPiece => true,
                AllowedTarget.OwnMonster => isOwn && target is MonsterPiece,
                AllowedTarget.EnemyMonster => !isOwn && target is MonsterPiece,
                _ => false
            };
            if (!isAllowed)
                return ActionRefusal.TargetNotAllowed;
            return CombatGrid.Distance(context.User.Square, target.Square) > context.Card.RangeFromHero
                ? ActionRefusal.TargetOutOfRange
                : ActionRefusal.None;
        }
    }
}
