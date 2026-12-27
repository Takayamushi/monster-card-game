using System.Collections.Generic;
using Game.Cards;
using Game.Data;
using SharedEngine.Stats;
using UnityEngine;

namespace Game.Combat
{
    /// <summary>
    /// A hero or a monster in a fight. Its stats start from its stat set and its equipment modifies them, so a
    /// fight never changes a card.
    /// </summary>
    public abstract class Piece
    {
        /// <summary>Not readonly, so that a copy of the piece can get its own.</summary>
        private StatCollection statCollection;

        private List<CardInstance> equipment = new List<CardInstance>();

        protected Piece(int pieceNumber, CombatSide side, StatSet statSet)
        {
            PieceNumber = pieceNumber;
            Side = side;
            statCollection = new StatCollection(statSet);
        }

        private protected static StatReferences StatReferences => StatReferences.Load();

        /// <summary>The order the piece was placed in, counted from 1. The lower number was placed first.</summary>
        public int PieceNumber { get; }

        public CombatSide Side { get; }

        /// <summary>Column and row, counted from 1. Row 1 is the player's side.</summary>
        public Vector2Int Square { get; internal set; }

        public int Health
        {
            get => ValueOf(StatReferences.health);
            internal set => SetBaseValue(StatReferences.health, value);
        }

        public int MaximumHealth => ValueOf(StatReferences.maximumHealth);
        public int AttackDamage => ValueOf(StatReferences.attackDamage);
        public int MoveDistance => ValueOf(StatReferences.moveDistance);
        public int AttackRange => ValueOf(StatReferences.attackRange);

        /// <summary>How much less damage each hit does.</summary>
        public int BlockedDamage => ValueOf(StatReferences.blockedDamage);

        /// <summary>The equipment cards it holds, in the order they were played.</summary>
        public IReadOnlyList<CardInstance> Equipment => equipment.AsReadOnly();

        public int LostHealth => MaximumHealth - Health;
        public bool IsDefeated => Health <= 0;

        /// <summary>Health gained or lost with the maximum is gained or lost from the current health too.</summary>
        internal void Equip(CardInstance equipmentCard)
        {
            var maximumHealthBefore = MaximumHealth;
            var healthBefore = Health;
            equipment.Add(equipmentCard);
            foreach (var entry in equipmentCard.Card.cardEffects)
            {
                var statDefinition = StatRaisedBy(entry.effect);
                if (statDefinition != null)
                    statCollection.AddModifier(new StatModifier(statDefinition, StatModifierOperation.Add,
                        entry.effectAmount, equipmentCard));
            }

            Health = healthBefore + MaximumHealth - maximumHealthBefore;
        }

        /// <summary>A separate piece with the same values, for a copy of the fight.</summary>
        internal Piece Copy()
        {
            var copy = (Piece)MemberwiseClone();
            copy.statCollection = statCollection.Copy();
            copy.equipment = new List<CardInstance>(equipment);
            return copy;
        }

        private protected int ValueOf(StatDefinition statDefinition) =>
            (int)statCollection.GetCurrentValue(statDefinition);

        private protected void SetBaseValue(StatDefinition statDefinition, int baseValue) =>
            statCollection.SetBaseValue(statDefinition, baseValue);

        /// <summary>The stat an equipment effect adds to, or null when it changes none.</summary>
        private static StatDefinition StatRaisedBy(CardEffect cardEffect) => cardEffect switch
        {
            HealthBonusEffect _ => StatReferences.maximumHealth,
            AttackBonusEffect _ => StatReferences.attackDamage,
            MoveBonusEffect _ => StatReferences.moveDistance,
            RangeBonusEffect _ => StatReferences.attackRange,
            BlockDamageEffect _ => StatReferences.blockedDamage,
            _ => null
        };
    }
}
