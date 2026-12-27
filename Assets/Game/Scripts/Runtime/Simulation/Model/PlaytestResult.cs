using System.Collections.Generic;

namespace Game.Simulation
{
    /// <summary>The numbers of one whole playtest session.</summary>
    public class PlaytestResult
    {
        public int FightCount;
        public double RivalWinsPercent;
        public int MedianRounds;

        /// <summary>Nine fights in ten are over by this round.</summary>
        public int NinetiethPercentileRounds;

        public int LongestRounds;
        public int FightsReachingLateRounds;
        public int NeverEndedCount;
        public int RefusedActionCount;
        public int FightCountPerVariant;
        public int RandomPlacementFightCount;
        public double RivalWinsPercentAgainstRandomPlacement;
        public readonly SortedDictionary<int, int> FightsByLastRound = new SortedDictionary<int, int>();
        public readonly SortedDictionary<string, int> CardsPlayedByRival = new SortedDictionary<string, int>();
        public readonly Dictionary<string, double> RivalWinsPercentByVariant = new Dictionary<string, double>();
    }
}
