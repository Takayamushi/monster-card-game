using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// Every allowed thing the player could do with the open card or their hero, by target. Everything is asked of the
    /// rules' own checks, so a lit target is always one that works.
    /// </summary>
    public static class PlayerActionOptions
    {
        /// <summary>The squares the hero can start on.</summary>
        public static IReadOnlyList<PlayerActionOption> ForPlacement(Encounter encounter) =>
            ListSquares(encounter.Grid)
                .Select(square => new PlayerActionOption(new PlaceHeroAction(square), square))
                .Where(option => IsAllowed(encounter, option))
                .ToList();

        /// <summary>The walks and attacks the hero can make now.</summary>
        public static IReadOnlyList<PlayerActionOption> ForHero(Encounter encounter, int heroPieceNumber)
        {
            var moves = ListSquares(encounter.Grid).Select(square =>
                new PlayerActionOption(new MoveAction(heroPieceNumber, square), square));
            var attacks = encounter.Pieces.Select(piece => new PlayerActionOption(
                new AttackAction(heroPieceNumber, piece.PieceNumber), piece.Square, piece.PieceNumber));
            return attacks.Concat(moves).Where(option => IsAllowed(encounter, option)).ToList();
        }

        /// <summary>The ways a card in hand can be played now.</summary>
        public static IReadOnlyList<PlayerActionOption> ForCard(Encounter encounter, int heroPieceNumber,
            int cardNumber)
        {
            var hero = encounter.FindPiece(heroPieceNumber) as HeroPiece;
            var card = hero == null ? null : encounter.CardsOf(hero.Side).Piles.FindInHand(cardNumber);
            return card == null
                ? new List<PlayerActionOption>()
                : ListCardPlays(encounter, hero, card).Where(option => IsAllowed(encounter, option)).ToList();
        }

        /// <summary>Why the hero cannot start on a square, or None.</summary>
        public static ActionRefusal RefusalForPlacementAt(Encounter encounter, Vector2Int square) =>
            encounter.CheckAction(new PlaceHeroAction(square));

        /// <summary>Why the hero can neither walk to a square nor attack what stands on it, or None.</summary>
        public static ActionRefusal RefusalForHeroAt(Encounter encounter, int heroPieceNumber, Vector2Int square)
        {
            var piece = encounter.Grid.PieceAt(square);
            if (piece == null)
                return encounter.CheckAction(new MoveAction(heroPieceNumber, square));
            return piece.PieceNumber == heroPieceNumber
                ? ActionRefusal.None
                : encounter.CheckAction(new AttackAction(heroPieceNumber, piece.PieceNumber));
        }

        /// <summary>
        /// Why a card cannot be aimed at a square, or None when it can or there is nothing to say about that square.
        /// The first choice is the piece already chosen by a card that needs two, or 0.
        /// </summary>
        public static ActionRefusal RefusalForCardAt(Encounter encounter, int heroPieceNumber, int cardNumber,
            Vector2Int square, int firstChoicePieceNumber = 0)
        {
            var hero = encounter.FindPiece(heroPieceNumber) as HeroPiece;
            var card = hero == null ? null : encounter.CardsOf(hero.Side).Piles.FindInHand(cardNumber);
            if (card == null)
                return ActionRefusal.None;

            var refusal = ActionRefusal.None;
            foreach (var option in ListCardPlays(encounter, hero, card))
            {
                var isThere = firstChoicePieceNumber == 0
                    ? option.Square == square
                    : option.PieceNumber == firstChoicePieceNumber && option.ChosenTargetPieceNumber != 0
                                                                   && option.ChosenTargetSquare == square;
                if (!isThere)
                    continue;
                var optionRefusal = encounter.CheckAction(option.CombatAction);
                if (optionRefusal == ActionRefusal.None)
                    return ActionRefusal.None;
                // A missing second choice says less than any other reason.
                if (refusal == ActionRefusal.None || refusal == ActionRefusal.ChosenTargetNotAllowed)
                    refusal = optionRefusal;
            }

            return refusal;
        }

        /// <summary>Whether the card is aimed at a square rather than at a piece.</summary>
        public static bool UsesSquare(CardDefinition card) =>
            card is MonsterCard || card.cardAbilities.Any(cardAbility =>
                cardAbility.abilityScript is CombatAbilityScript combatAbilityScript
                && combatAbilityScript.UsesSquare);

        /// <summary>
        /// Every way of aiming a card, allowed or not. A card that needs a second choice has one entry for each pair;
        /// the others have one for each target.
        /// </summary>
        internal static IEnumerable<PlayerActionOption> ListCardPlays(Encounter encounter, HeroPiece hero,
            CardInstance card)
        {
            var heroPieceNumber = hero.PieceNumber;
            var cardNumber = card.CardNumber;
            if (card.Card is MonsterCard)
                return ListSquares(encounter.Grid).Select(square => new PlayerActionOption(
                    new PlayMonsterAction(heroPieceNumber, cardNumber, square), square));
            if (card.Card is EquipmentCard)
                return encounter.Pieces.Select(piece => new PlayerActionOption(
                    new PlayEquipmentAction(heroPieceNumber, cardNumber, piece.PieceNumber), piece.Square,
                    piece.PieceNumber));
            if (UsesSquare(card.Card))
                return ListSquares(encounter.Grid).Select(square => new PlayerActionOption(
                    new PlayAbilityAction(heroPieceNumber, cardNumber, square), square));
            return encounter.Pieces.SelectMany(piece => ListPiecePlays(encounter, heroPieceNumber, cardNumber, piece));
        }

        private static IEnumerable<PlayerActionOption> ListPiecePlays(Encounter encounter, int heroPieceNumber,
            int cardNumber, Piece piece)
        {
            var playAlone = new PlayAbilityAction(heroPieceNumber, cardNumber, piece.PieceNumber);
            if (encounter.CheckAction(playAlone) != ActionRefusal.ChosenTargetNotAllowed)
                return new[] { new PlayerActionOption(playAlone, piece.Square, piece.PieceNumber) };
            return encounter.Pieces.Select(chosenTarget => new PlayerActionOption(
                new PlayAbilityAction(heroPieceNumber, cardNumber, piece.PieceNumber, chosenTarget.PieceNumber),
                piece.Square, piece.PieceNumber, chosenTarget.PieceNumber, chosenTarget.Square));
        }

        private static bool IsAllowed(Encounter encounter, PlayerActionOption option) =>
            encounter.CheckAction(option.CombatAction) == ActionRefusal.None;

        private static IEnumerable<Vector2Int> ListSquares(CombatGrid grid)
        {
            for (var column = 1; column <= grid.Width; column++)
            {
                for (var row = 1; row <= grid.Height; row++)
                    yield return new Vector2Int(column, row);
            }
        }
    }
}
