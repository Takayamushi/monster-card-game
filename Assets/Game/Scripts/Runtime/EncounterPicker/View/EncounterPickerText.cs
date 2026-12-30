using System.Linq;
using Game.Data;

namespace Game.EncounterPicker.View
{
    /// <summary>Every word of the picker that depends on what is picked.</summary>
    public static class EncounterPickerText
    {
        public static string Summary(EncounterDefinition encounterDefinition)
        {
            if (encounterDefinition.encounterType == EncounterType.Leader)
                return "Leader";
            var count = encounterDefinition.monsters.Length;
            return $"Wild \u00B7 {count} {(count == 1 ? "monster" : "monsters")}";
        }

        public static string Kind(EncounterType encounterType) =>
            encounterType == EncounterType.Leader ? "Leader Encounter" : "Wild Encounter";

        public static string Goal(EncounterType encounterType) => encounterType == EncounterType.Leader
            ? "Defeat the enemy hero to win."
            : "Defeat every enemy monster to win.";

        public static string EnemiesTitle(EncounterType encounterType) =>
            encounterType == EncounterType.Leader ? "Enemy" : "Enemies";

        public static string LimitNote(EncounterType encounterType) => encounterType == EncounterType.Leader
            ? "The most monsters each hero can have on the board."
            : "The most monsters you can have on the board.";

        public static string MonsterName(MonsterCard monsterCard, int count) =>
            count > 1 ? $"{monsterCard.displayName} \u00D7{count}" : monsterCard.displayName;

        public static string MonsterKind(MonsterCard monsterCard)
        {
            var behaviour = monsterCard.behaviour == null ? "" : monsterCard.behaviour.displayName;
            var keywordNames = monsterCard.keywords.Select(keyword => keyword.displayName);
            return string.Join(" \u00B7 ", keywordNames.Prepend(behaviour));
        }

        public static string HeroKind(int deckSize) => $"Hero \u00B7 deck of {deckSize} cards";

        public static string Limit(string text, bool isChosen) => isChosen ? $"\u2713 {text}" : text;

        public static string UsualLimit(int monsterLimit) => $"Usual: {monsterLimit}";
    }
}
