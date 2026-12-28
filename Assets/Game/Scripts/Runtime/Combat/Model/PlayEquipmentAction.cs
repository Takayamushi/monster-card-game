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

        private protected override ActionRefusal CheckPlay(Encounter encounter, HeroPiece hero, CardInstance card) =>
            CheckAbilities(CreateContext(encounter, hero, card, null));

        private protected override void PerformPlay(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults) =>
            RunAbilities(CreateContext(encounter, hero, card, combatResults));

        private CombatAbilityContext CreateContext(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults) =>
            new CombatAbilityContext(encounter, hero, card, encounter.FindPiece(TargetPieceNumber), default, null,
                combatResults);
    }
}
