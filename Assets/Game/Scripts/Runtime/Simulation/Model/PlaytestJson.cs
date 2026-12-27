using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Game.Simulation
{
    /// <summary>A result as the file the dashboard is filled from. Its names are the dashboard's names.</summary>
    public static class PlaytestJson
    {
        public static string Write(PlaytestResult result, DateTime date, string codeVersion, string note)
        {
            var fields = new (string name, string value)[]
            {
                ("date", Text(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))),
                ("code_version", Text(codeVersion)),
                ("note", Text(note)),
                ("fights", Number(result.FightCount)),
                ("rival_wins_percent", Number(result.RivalWinsPercent)),
                ("median_rounds", Number(result.MedianRounds)),
                ("p90_rounds", Number(result.NinetiethPercentileRounds)),
                ("longest_rounds", Number(result.LongestRounds)),
                ("reached_round_20", Number(result.FightsReachingLateRounds)),
                ("never_ended", Number(result.NeverEndedCount)),
                ("refused_actions", Number(result.RefusedActionCount)),
                ("variant_fights", Number(result.FightCountPerVariant)),
                ("random_placement_fights", Number(result.RandomPlacementFightCount)),
                ("random_placement_wins_percent", Number(result.RivalWinsPercentAgainstRandomPlacement)),
                ("rounds", Map(result.FightsByLastRound.Select(pair => (pair.Key.ToString(), Number(pair.Value))))),
                ("cards", Map(result.CardsPlayedByRival.Select(pair => (pair.Key, Number(pair.Value))))),
                ("variants", Map(result.RivalWinsPercentByVariant.Select(pair => (pair.Key, Number(pair.Value)))))
            };
            return Map(fields) + "\n";
        }

        private static string Map(IEnumerable<(string name, string value)> fields) =>
            "{" + string.Join(",", fields.Select(field => Text(field.name) + ":" + field.value)) + "}";

        private static string Number(double number) => number.ToString(CultureInfo.InvariantCulture);

        private static string Text(string text)
        {
            var json = new StringBuilder("\"");
            foreach (var character in text ?? "")
            {
                if (character == '"' || character == '\\')
                    json.Append('\\').Append(character);
                else if (character < ' ')
                    json.Append("\\u").Append(((int)character).ToString("x4"));
                else
                    json.Append(character);
            }

            return json.Append('"').ToString();
        }
    }
}
