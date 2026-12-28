using System.Collections.Generic;
using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>Puts a monster card from hand on a free square near the hero.</summary>
    public class PlayMonsterAction : PlayCardAction
    {
        public PlayMonsterAction(int heroPieceNumber, int cardNumber, Vector2Int square)
            : base(heroPieceNumber, cardNumber)
        {
            Square = square;
        }

        public Vector2Int Square { get; }

        private protected override bool IsRightCardType(CardInstance card) => card.Card is MonsterCard;

        private protected override ActionRefusal CheckPlay(Encounter encounter, HeroPiece hero, CardInstance card) =>
            CheckAbilities(CreateContext(encounter, hero, card, null));

        private protected override void PerformPlay(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults) =>
            RunAbilities(CreateContext(encounter, hero, card, combatResults));

        private CombatAbilityContext CreateContext(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults) =>
            new CombatAbilityContext(encounter, hero, card, null, Square, null, combatResults);
    }
}
