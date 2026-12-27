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

        private protected override ActionRefusal CheckPlay(Encounter encounter, HeroPiece hero, CardInstance card)
        {
            if (!encounter.Grid.Contains(Square))
                return ActionRefusal.SquareOutsideGrid;
            if (CombatGrid.Distance(hero.Square, Square) > encounter.Settings.monsterPlacementDistanceFromHero)
                return ActionRefusal.TooFarFromHero;
            if (!encounter.Grid.IsFree(Square))
                return ActionRefusal.SquareTaken;
            return encounter.CountMonsters(hero.Side) >= encounter.MonsterLimit
                ? ActionRefusal.MonsterLimitReached
                : ActionRefusal.None;
        }

        private protected override void PerformPlay(Encounter encounter, HeroPiece hero, CardInstance card,
            List<CombatResult> combatResults) =>
            combatResults.Add(encounter.AddMonster(hero.Side, (MonsterCard)card.Card, Square, card));
    }
}
