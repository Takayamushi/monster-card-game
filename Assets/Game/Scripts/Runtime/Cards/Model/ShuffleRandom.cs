using System.Collections.Generic;

namespace Game.Cards
{
    /// <summary>Random numbers from a seed. It can be copied, so a copy of a fight shuffles the same way.</summary>
    public class ShuffleRandom
    {
        private uint state;

        public ShuffleRandom(int randomSeed)
        {
            // Xorshift never leaves zero, so a seed that lands on it is moved off.
            state = unchecked((uint)randomSeed * 2654435761u + 1u);
            if (state == 0)
                state = 1;
        }

        private ShuffleRandom(ShuffleRandom original)
        {
            state = original.state;
        }

        public ShuffleRandom Copy() => new ShuffleRandom(this);

        public void Shuffle<T>(IList<T> items)
        {
            for (var index = items.Count - 1; index > 0; index--)
            {
                var other = Next(index + 1);
                (items[index], items[other]) = (items[other], items[index]);
            }
        }

        /// <summary>A number from 0 up to, but not including, the bound.</summary>
        private int Next(int exclusiveBound)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            return (int)(state % (uint)exclusiveBound);
        }
    }
}
