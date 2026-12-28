namespace Game.Combat.View
{
    /// <summary>Every word of the preview, in one place so that it can be translated.</summary>
    internal static class MonsterPreviewText
    {
        internal const string StaysWhereItIs = "Stays where it is";
        internal const string CannotMove = "Held: it cannot move";
        internal const string DoesNotAttack = "Does not attack";
        internal const string WaitsForNextRound = "Acts from the next round";
        internal const string NextRound = "Next round";

        internal static string Tag(MonsterPreviewTagType monsterPreviewTagType) =>
            monsterPreviewTagType == MonsterPreviewTagType.NextRound
                ? NextRound
                : monsterPreviewTagType.ToString();

        internal static string Outcome(MonsterPreviewOutcome monsterPreviewOutcome) =>
            monsterPreviewOutcome == MonsterPreviewOutcome.Won ? "You win" : "Defeated";

        internal static string Ordinal(int number)
        {
            var lastTwoDigits = number % 100;
            var lastDigit = number % 10;
            if (lastDigit == 1 && lastTwoDigits != 11)
                return number + "st";
            if (lastDigit == 2 && lastTwoDigits != 12)
                return number + "nd";
            return lastDigit == 3 && lastTwoDigits != 13 ? number + "rd" : number + "th";
        }

        internal static string Acts(int turnNumber) => "Acts " + Ordinal(turnNumber);

        internal static string Walks(int squareCount) =>
            squareCount == 1 ? "Walks 1 square" : $"Walks {squareCount} squares";

        internal static string Attacks(string targetName, int damage, MonsterPreviewOutcome monsterPreviewOutcome)
        {
            var attack = $"Attacks {targetName} for {damage}";
            if (monsterPreviewOutcome == MonsterPreviewOutcome.Defeated)
                return attack + " and defeats it";
            return monsterPreviewOutcome == MonsterPreviewOutcome.Won ? attack + " and wins the fight" : attack;
        }

        internal static string Heals(string targetName, int healthRestored) =>
            $"Heals {targetName} for {healthRestored}";

        internal static string HitByWatchful(string watcherName, int damage, bool defeated) =>
            $"{watcherName} hits it for {damage} on the way" + (defeated ? " and defeats it" : string.Empty);

        internal static string Behaviour(string behaviourName, string behaviourDescription) =>
            $"{behaviourName}: {behaviourDescription}";

        internal static string ToldToAttack(string targetName) => $"A card told it to go for {targetName}";
    }
}
