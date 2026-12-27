using UnityEngine;

namespace Game.Combat
{
    /// <summary>A hero or a monster in a fight. Its stats are its own copy, so a fight never changes a card.</summary>
    public abstract class Piece
    {
        protected Piece(int pieceNumber, CombatSide side, int maximumHealth, int attackDamage, int moveDistance,
            int attackRange)
        {
            PieceNumber = pieceNumber;
            Side = side;
            MaximumHealth = maximumHealth;
            Health = maximumHealth;
            AttackDamage = attackDamage;
            MoveDistance = moveDistance;
            AttackRange = attackRange;
        }

        /// <summary>The order the piece was placed in, counted from 1. The lower number was placed first.</summary>
        public int PieceNumber { get; }

        public CombatSide Side { get; }

        /// <summary>Column and row, counted from 1. Row 1 is the player's side.</summary>
        public Vector2Int Square { get; internal set; }

        public int Health { get; internal set; }
        public int MaximumHealth { get; internal set; }
        public int AttackDamage { get; internal set; }
        public int MoveDistance { get; internal set; }
        public int AttackRange { get; internal set; }

        public bool IsDefeated => Health <= 0;

        /// <summary>A separate piece with the same values, for a copy of the fight.</summary>
        internal Piece Copy() => (Piece)MemberwiseClone();
    }
}
