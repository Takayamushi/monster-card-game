using UnityEngine;

namespace Game.Combat
{
    /// <summary>What one ability card is being used on.</summary>
    internal class AbilityTargets
    {
        internal AbilityTargets(HeroPiece hero, int rangeFromHero, Piece targetPiece, Vector2Int targetSquare,
            Piece chosenTarget)
        {
            Hero = hero;
            RangeFromHero = rangeFromHero;
            TargetPiece = targetPiece;
            TargetSquare = targetSquare;
            ChosenTarget = chosenTarget;
        }

        /// <summary>The hero playing the card.</summary>
        internal HeroPiece Hero { get; }

        internal int RangeFromHero { get; }

        /// <summary>Null when no piece has the number asked for.</summary>
        internal Piece TargetPiece { get; }

        /// <summary>Only for cards that move to a square.</summary>
        internal Vector2Int TargetSquare { get; }

        /// <summary>Only for cards that steer a monster: the opponent it is to attack.</summary>
        internal Piece ChosenTarget { get; }
    }
}
