using System.Collections.Generic;
using Game.Cards;
using Game.Data;

namespace Game.Combat
{
    /// <summary>Gives an equipment card from hand to the hero or one of their monsters, at any distance.</summary>
    public class PlayEquipmentAction : PlayCardAction
    {
        public PlayEquipmentAction(int heroPieceNumber, int cardNumber, int targetPieceNumber)
            : base(heroPieceNumber, cardNumber)
        {
            TargetPieceNumber = targetPieceNumber;
        }

        public int TargetPieceNumber { get; }

        private protected override bool IsRightCardType(CardInstance card) => card.Card is EquipmentCard;

        private protected override ActionRefusal CheckPlay(Encounter encounter, HeroPiece hero, CardInstance card)
        {
            var target = encounter.FindPiece(TargetPieceNumber);
            if (target == null)
                return ActionRefusal.PieceNotOnGrid;
            return target.Side == hero.Side ? ActionRefusal.None : ActionRefusal.TargetNotAllowed;
        }

        private protected override void PerformPlay(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults)
        {
            var target = encounter.FindPiece(TargetPieceNumber);
            target.Equip(card);
            combatResults.Add(new CardEquippedResult(TargetPieceNumber, card));
            // A card that lowers health can defeat its holder.
            if (target.IsDefeated)
                encounter.DefeatPiece(target, combatResults);
        }
    }
}
