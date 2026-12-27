using System;
using System.Linq;
using Game.Data;
using NUnit.Framework;

namespace Game.Simulation.Tests
{
    /// <summary>A small session on the sheet's data.</summary>
    public class PlaytestSessionTests
    {
        private static PlaytestPlan SmallPlan() => new PlaytestPlan
        {
            MainFightCount = 6, FightCountPerVariant = 2, RandomPlacementFightCount = 4
        };

        private static PlaytestResult Run() => new PlaytestSession(GameDatabase.Load(), SmallPlan()).Run();

        private static string Json(PlaytestResult result) =>
            PlaytestJson.Write(result, new DateTime(2026, 1, 1), "abc", "note");

        [Test]
        public void TheSameSeedsGiveTheSameResults() => Assert.AreEqual(Json(Run()), Json(Run()));

        [Test]
        public void TheTotalsMatchTheFightsPlayed()
        {
            var result = Run();
            Assert.AreEqual(6, result.FightCount);
            Assert.AreEqual(6, result.FightsByLastRound.Values.Sum() + result.NeverEndedCount);
            Assert.AreEqual(0, result.RefusedActionCount);
            Assert.AreEqual(10, result.RivalWinsPercentByVariant.Count);
        }

        [Test]
        public void AStoppedSessionHasNoResult() =>
            Assert.IsNull(new PlaytestSession(GameDatabase.Load(), SmallPlan()).Run(progress => progress < 0.5f));

        [Test]
        public void TheFileSaysWhatChanged()
        {
            var json = PlaytestJson.Write(Run(), new DateTime(2026, 3, 4), "abc", "a \"new\" card");
            StringAssert.Contains("\"date\":\"2026-03-04\"", json);
            StringAssert.Contains("\"note\":\"a \\\"new\\\" card\"", json);
        }
    }
}
