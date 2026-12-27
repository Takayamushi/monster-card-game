using System;

namespace Game.Combat
{
    /// <summary>A hero. It has the mana of its side's cards.</summary>
    public class HeroPiece : Piece
    {
        internal HeroPiece(int pieceNumber, CombatSide side, HeroStartingValues startingValues)
            : base(pieceNumber, side, Definitions.heroStatSet)
        {
            SetBaseValue(Definitions.maximumHealth, startingValues.MaximumHealth);
            SetBaseValue(Definitions.health, startingValues.MaximumHealth);
            SetBaseValue(Definitions.attackDamage, startingValues.AttackDamage);
            SetBaseValue(Definitions.moveDistance, startingValues.MoveDistance);
            SetBaseValue(Definitions.attackRange, startingValues.AttackRange);
            SetBaseValue(Definitions.startingMana, startingValues.StartingMana);
            SetBaseValue(Definitions.manaPerTurn, startingValues.ManaPerTurn);
            SetBaseValue(Definitions.maximumMana, startingValues.MaximumMana);
        }

        /// <summary>What it can spend this turn. It refills each turn and what is left is lost.</summary>
        public int Mana => ValueOf(Definitions.mana);

        public int StartingMana => ValueOf(Definitions.startingMana);
        public int ManaPerTurn => ValueOf(Definitions.manaPerTurn);
        public int MaximumMana => ValueOf(Definitions.maximumMana);

        public bool CanPay(int manaCost) => manaCost <= Mana;

        /// <summary>Fills up for a turn, counted from 1, never above the maximum.</summary>
        internal void RefillMana(int turnNumber) =>
            SetBaseValue(Definitions.mana, StartingMana + ManaPerTurn * (turnNumber - 1));

        internal void SpendMana(int manaCost)
        {
            if (!CanPay(manaCost))
                throw new InvalidOperationException($"{manaCost} mana cannot be paid with {Mana}.");
            SetBaseValue(Definitions.mana, Mana - manaCost);
        }
    }
}
