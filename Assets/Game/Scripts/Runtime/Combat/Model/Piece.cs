using System.Collections.Generic;
using Game.Cards;
using Game.Data;
using SharedEngine.Abilities;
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
        private List<CardInstance> equipment = new List<CardInstance>();

        protected Piece(int pieceNumber, CombatSide side, StatSet statSet)
        {
            PieceNumber = pieceNumber;
            Side = side;
            AbilityOwner = new PieceAbilityOwner(statSet);
        }

        /// <summary>Its abilities, running effects and stats.</summary>
        internal PieceAbilityOwner AbilityOwner { get; private set; }

        private protected AbilitySystem AbilitySystem => AbilityOwner.AbilitySystem;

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

        /// <summary>How far equipment and effects have moved the attack from the piece's own value.</summary>
        public int AttackDamageChange => ChangeOf(StatReferences.attackDamage);

        public int MoveDistanceChange => ChangeOf(StatReferences.moveDistance);
        public int AttackRangeChange => ChangeOf(StatReferences.attackRange);

        /// <summary>The equipment cards it holds, in the order they were played.</summary>
        public IReadOnlyList<CardInstance> Equipment => equipment.AsReadOnly();

        public int LostHealth => MaximumHealth - Health;
        public bool IsDefeated => Health <= 0;

        /// <summary>
        /// Holds an equipment card, with its effects until it is removed. Health gained or lost with the maximum is
        /// gained or lost from the current health too.
        /// </summary>
        internal void Equip(CardInstance equipmentCard, IEnumerable<AbilityEffect> abilityEffects)
        {
            var maximumHealthBefore = MaximumHealth;
            var healthBefore = Health;
            equipment.Add(equipmentCard);
            foreach (var abilityEffect in abilityEffects)
                AbilitySystem.ApplyEffect(abilityEffect, equipmentCard);

            Health = healthBefore + MaximumHealth - maximumHealthBefore;
        }

        /// <summary>Counts down what lasts a number of its turns. Called when its turn ends.</summary>
        internal virtual void EndOwnTurn() => AbilitySystem.AdvanceTime(1);

        /// <summary>A separate piece with the same values, for a copy of the fight.</summary>
        internal Piece Copy()
        {
            var copy = (Piece)MemberwiseClone();
            copy.AbilityOwner = AbilityOwner.Copy();
            copy.equipment = new List<CardInstance>(equipment);
            return copy;
        }

        private protected int ValueOf(StatDefinition statDefinition) =>
            (int)AbilitySystem.StatCollection.GetCurrentValue(statDefinition);

        private int ChangeOf(StatDefinition statDefinition) =>
            ValueOf(statDefinition) - (int)AbilitySystem.StatCollection.GetBaseValue(statDefinition);

        private protected void SetBaseValue(StatDefinition statDefinition, int baseValue) =>
            AbilitySystem.StatCollection.SetBaseValue(statDefinition, baseValue);
    }
}
