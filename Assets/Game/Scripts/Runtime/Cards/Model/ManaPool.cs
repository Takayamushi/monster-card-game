using System;
using Game.Data;

namespace Game.Cards
{
    /// <summary>The mana one side can spend this turn. It refills each turn and what is left is lost.</summary>
    public class ManaPool
    {
        public ManaPool()
        {
        }

        private ManaPool(ManaPool original)
        {
            Mana = original.Mana;
        }

        public int Mana { get; private set; }

        public ManaPool Copy() => new ManaPool(this);

        public bool CanPay(int manaCost) => manaCost <= Mana;

        /// <summary>Fills up for a side's turn, counted from 1.</summary>
        public void Refill(int turnNumber, GameSettings settings) => Mana = Math.Min(settings.maximumMana,
            settings.startingMana + settings.manaPerTurn * (turnNumber - 1));

        public void Spend(int manaCost)
        {
            if (!CanPay(manaCost))
                throw new InvalidOperationException($"{manaCost} mana cannot be paid with {Mana}.");
            Mana -= manaCost;
        }
    }
}
