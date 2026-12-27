namespace Game.Simulation
{
    /// <summary>How many fights each part of a playtest session plays.</summary>
    public class PlaytestPlan
    {
        public int MainFightCount = 1000;
        public int FightCountPerVariant = 400;
        public int RandomPlacementFightCount = 1000;

        /// <summary>A fight that reaches this round counts as one that never ends.</summary>
        public int RoundLimit = 100;

        public int TotalFightCount(int variantCount) =>
            MainFightCount + FightCountPerVariant * variantCount + RandomPlacementFightCount;
    }
}
