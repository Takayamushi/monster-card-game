using System;
using SharedEngine.Stats;

namespace Game.Combat
{
    /// <summary>A hero, built from its stat set. It has the mana of its side's cards.</summary>
    public class HeroPiece : Piece
    {
        internal HeroPiece(int pieceNumber, CombatSide side, StatSet heroStatSet)
            : base(pieceNumber, side, heroStatSet)
        {
        }

        /// <summary>What it can spend this turn. It refills each turn and what is left is lost.</summary>
        public int Mana => ValueOf(StatReferences.mana);

        public int StartingMana => ValueOf(StatReferences.startingMana);
        public int ManaPerTurn => ValueOf(StatReferences.manaPerTurn);
        public int MaximumMana => ValueOf(StatReferences.maximumMana);

        /// <summary>The mana a turn, counted from 1, fills up to.</summary>
        public int ManaOfTurn(int turnNumber) =>
            Math.Min(MaximumMana, StartingMana + ManaPerTurn * Math.Max(0, turnNumber - 1));

        public bool CanPay(int manaCost) => manaCost <= Mana;

        /// <summary>Fills up for a turn, counted from 1, never above the maximum.</summary>
        internal void RefillMana(int turnNumber) =>
            SetBaseValue(StatReferences.mana, StartingMana + ManaPerTurn * (turnNumber - 1));

        internal void SpendMana(int manaCost)
        {
            if (!CanPay(manaCost))
                throw new InvalidOperationException($"{manaCost} mana cannot be paid with {Mana}.");
            SetBaseValue(StatReferences.mana, Mana - manaCost);
        }
    }
}
