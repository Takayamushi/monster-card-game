using UnityEngine;

namespace Game.Combat
{
    /// <summary>One thing the player could do, told apart by what it is aimed at.</summary>
    public class PlayerActionOption
    {
        internal PlayerActionOption(CombatAction combatAction, Vector2Int square, int pieceNumber = 0,
            int chosenTargetPieceNumber = 0, Vector2Int chosenTargetSquare = default)
        {
            CombatAction = combatAction;
            Square = square;
            PieceNumber = pieceNumber;
            ChosenTargetPieceNumber = chosenTargetPieceNumber;
            ChosenTargetSquare = chosenTargetSquare;
        }

        public CombatAction CombatAction { get; }

        /// <summary>The square aimed at: the target's own when it is a piece.</summary>
        public Vector2Int Square { get; }

        /// <summary>The piece aimed at, or 0 when the target is a free square.</summary>
        public int PieceNumber { get; }

        /// <summary>The second choice of cards that steer a monster: the opponent it is to attack. Else 0.</summary>
        public int ChosenTargetPieceNumber { get; }

        /// <summary>Where that opponent stands.</summary>
        public Vector2Int ChosenTargetSquare { get; }
    }
}
