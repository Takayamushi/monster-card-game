using System;
using System.Collections.Generic;
using System.Linq;
using Game.Cards;
using Game.Data;
using UnityEngine;

namespace Game.Simulation
{
    /// <summary>
    /// The fixed set of fights of a playtest, with fixed seeds, so that two sessions differ only by what changed in
    /// the game.
    /// </summary>
    public class PlaytestSession
    {
        private const int LateRound = 20;

        private readonly GameDatabase database;
        private readonly PlaytestPlan playtestPlan;
        private readonly EncounterDefinition leaderEncounter;
        private readonly FightSimulator fightSimulator;

        private Func<float, bool> continueAfter;
        private int fightsPlayed;
        private int totalFightCount;

        public PlaytestSession(GameDatabase database, PlaytestPlan playtestPlan)
        {
            this.database = database;
            this.playtestPlan = playtestPlan;
            leaderEncounter = database.encounters.First(entry => entry.encounterType == EncounterType.Leader);
            fightSimulator = new FightSimulator(leaderEncounter, database.settings, playtestPlan.RoundLimit);
        }

        /// <param name="shouldContinue">Told how far the session is, from 0 to 1. False stops it.</param>
        /// <returns>Null when the session was stopped: part of a session has no result.</returns>
        public PlaytestResult Run(Func<float, bool> shouldContinue = null)
        {
            continueAfter = shouldContinue;
            fightsPlayed = 0;
            var variants = PlaytestVariants.Of(leaderEncounter.enemyAiTemplate);
            totalFightCount = playtestPlan.TotalFightCount(variants.Count);
            var result = new PlaytestResult
            {
                FightCountPerVariant = playtestPlan.FightCountPerVariant,
                RandomPlacementFightCount = playtestPlan.RandomPlacementFightCount
            };

            var mainFights = PlayFights(playtestPlan.MainFightCount, MainSetup, result);
            if (mainFights == null)
                return null;
            Summarise(mainFights, result);

            foreach (var variant in variants)
            {
                var variantFights = PlayFights(playtestPlan.FightCountPerVariant,
                    fightNumber => EqualDecksSetup(fightNumber, variant.EnemyAiTemplate, false), result);
                if (variantFights == null)
                    return null;
                result.RivalWinsPercentByVariant[variant.VariantName] = RivalWinsPercent(variantFights);
            }

            var randomPlacementFights = PlayFights(playtestPlan.RandomPlacementFightCount,
                fightNumber => EqualDecksSetup(fightNumber, leaderEncounter.enemyAiTemplate, true), result);
            if (randomPlacementFights == null)
                return null;
            result.RivalWinsPercentAgainstRandomPlacement = RivalWinsPercent(randomPlacementFights);
            return result;
        }

        private List<FightOutcome> PlayFights(int fightCount, Func<int, FightSetup> setupFor, PlaytestResult result)
        {
            var outcomes = new List<FightOutcome>(fightCount);
            for (var fightNumber = 0; fightNumber < fightCount; fightNumber++)
            {
                if (continueAfter != null && !continueAfter((float)fightsPlayed / totalFightCount))
                    return null;

                var outcome = fightSimulator.Play(setupFor(fightNumber));
                fightsPlayed++;
                if (outcome.HadRefusedAction)
                    result.RefusedActionCount++;
                else if (!outcome.HasEnded)
                    result.NeverEndedCount++;
                outcomes.Add(outcome);
            }

            return outcomes;
        }

        /// <summary>Half of the player's decks are the rival's own, half are random.</summary>
        private FightSetup MainSetup(int fightNumber)
        {
            var standard = leaderEncounter.enemyAiTemplate;
            return new FightSetup
            {
                PlayerDeck = fightNumber % 2 == 0
                    ? DeckList.Of(leaderEncounter.enemyDeck)
                    : RandomDeck.Create(database, fightNumber),
                RandomSeed = fightNumber,
                PlayerHeroSquare = new Vector2Int(1 + fightNumber % 7, 1 + fightNumber % 2),
                PlayerAiTemplate = standard,
                RivalAiTemplate = standard
            };
        }

        private FightSetup EqualDecksSetup(int fightNumber, EnemyAiTemplate rivalAiTemplate,
            bool playerPlacesAtRandom) =>
            new FightSetup
            {
                PlayerDeck = DeckList.Of(leaderEncounter.enemyDeck),
                RandomSeed = fightNumber,
                PlayerHeroSquare = new Vector2Int(1 + fightNumber % 7, 1 + fightNumber / 7 % 2),
                PlayerAiTemplate = leaderEncounter.enemyAiTemplate,
                RivalAiTemplate = rivalAiTemplate,
                PlayerPlacesAtRandom = playerPlacesAtRandom
            };

        private static double RivalWinsPercent(List<FightOutcome> outcomes) =>
            outcomes.Count == 0 ? 0 : Math.Round(100.0 * outcomes.Count(outcome => outcome.RivalWon) / outcomes.Count, 2);

        private static void Summarise(List<FightOutcome> mainFights, PlaytestResult result)
        {
            result.FightCount = mainFights.Count;
            result.RivalWinsPercent = RivalWinsPercent(mainFights);

            var lastRounds = mainFights.Where(outcome => outcome.HasEnded).Select(outcome => outcome.LastRound)
                .OrderBy(round => round).ToList();
            if (lastRounds.Count > 0)
            {
                result.MedianRounds = lastRounds[lastRounds.Count / 2];
                result.NinetiethPercentileRounds = lastRounds[lastRounds.Count * 9 / 10];
                result.LongestRounds = lastRounds[lastRounds.Count - 1];
                result.FightsReachingLateRounds = lastRounds.Count(round => round >= LateRound);
            }

            foreach (var round in lastRounds)
            {
                result.FightsByLastRound.TryGetValue(round, out var count);
                result.FightsByLastRound[round] = count + 1;
            }

            foreach (var cardName in mainFights.SelectMany(outcome => outcome.CardsPlayedByRival))
            {
                result.CardsPlayedByRival.TryGetValue(cardName, out var count);
                result.CardsPlayedByRival[cardName] = count + 1;
            }
        }
    }
}
