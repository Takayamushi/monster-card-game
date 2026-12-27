using System;
using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// A hero or a monster in a fight. Its stats are its own values plus its equipment, so a fight never changes a
    /// card.
    /// </summary>
    public abstract class Piece
    {
        private readonly int baseMaximumHealth;
        private readonly int baseAttackDamage;
        private readonly int baseMoveDistance;
        private readonly int baseAttackRange;

        /// <summary>Not readonly, so that a copy of the piece can get its own list.</summary>
        private List<CardInstance> equipment = new List<CardInstance>();

        protected Piece(int pieceNumber, CombatSide side, int maximumHealth, int attackDamage, int moveDistance,
            int attackRange)
        {
            PieceNumber = pieceNumber;
            Side = side;
            baseMaximumHealth = maximumHealth;
            baseAttackDamage = attackDamage;
            baseMoveDistance = moveDistance;
            baseAttackRange = attackRange;
            Health = maximumHealth;
        }

        /// <summary>The order the piece was placed in, counted from 1. The lower number was placed first.</summary>
        public int PieceNumber { get; }

        public CombatSide Side { get; }

        /// <summary>Column and row, counted from 1. Row 1 is the player's side.</summary>
        public Vector2Int Square { get; internal set; }

        public int Health { get; internal set; }
        public int MaximumHealth => baseMaximumHealth + Bonus<HealthBonusEffect>();
        public int AttackDamage => Math.Max(0, baseAttackDamage + Bonus<AttackBonusEffect>());
        public int MoveDistance => Math.Max(0, baseMoveDistance + Bonus<MoveBonusEffect>());
        public int AttackRange => Math.Max(0, baseAttackRange + Bonus<RangeBonusEffect>());

        /// <summary>How much less damage each hit does.</summary>
        public int BlockedDamage => Bonus<BlockDamageEffect>();

        /// <summary>The equipment cards it holds, in the order they were played.</summary>
        public IReadOnlyList<CardInstance> Equipment => equipment.AsReadOnly();

        public int LostHealth => MaximumHealth - Health;
        public bool IsDefeated => Health <= 0;

        internal void Equip(CardInstance equipmentCard)
        {
            var maximumHealthBefore = MaximumHealth;
            equipment.Add(equipmentCard);
            Health = Math.Min(MaximumHealth, Health + MaximumHealth - maximumHealthBefore);
        }

        /// <summary>A separate piece with the same values, for a copy of the fight.</summary>
        internal Piece Copy()
        {
            var copy = (Piece)MemberwiseClone();
            copy.equipment = new List<CardInstance>(equipment);
            return copy;
        }

        private int Bonus<TEffect>() where TEffect : WhileHeldEffect =>
            equipment.SelectMany(equipmentCard => equipmentCard.Card.cardEffects)
                .Where(entry => entry.effect is TEffect)
                .Sum(entry => entry.effectAmount);
    }
}
