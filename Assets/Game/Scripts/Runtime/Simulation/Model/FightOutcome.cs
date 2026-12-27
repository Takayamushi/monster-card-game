using System.Collections.Generic;

namespace Game.Simulation
{
    /// <summary>How one simulated fight went.</summary>
    public class FightOutcome
    {
        public bool HasEnded;
        public bool RivalWon;
        public bool HadRefusedAction;
        public int LastRound;

        /// <summary>The names of the cards the rival played, one entry for each time.</summary>
        public readonly List<string> CardsPlayedByRival = new List<string>();
    }
}
