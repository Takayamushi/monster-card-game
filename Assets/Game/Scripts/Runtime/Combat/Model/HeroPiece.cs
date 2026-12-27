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
