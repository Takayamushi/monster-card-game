namespace Game.Data
{
    /// <summary>
    /// The sheet entries that code depends on. A new behaviour, keyword or effect needs code,
    /// here and in Tools/export_balancing_sheet.py.
    /// </summary>
    public static class KnownIds
    {
        public static readonly string[] Behaviours = { "BEH-001", "BEH-002", "BEH-003", "BEH-004", "BEH-005" };
        public static readonly string[] Keywords = { "KEY-001", "KEY-002" };
        public static readonly string[] Effects = { "Damage", "Heal", "Jump", "Push", "ChooseTarget", "Hold" };
    }

    /// <summary>IDs on the Settings tab.</summary>
    public static class SettingIds
    {
        public const int Count = 33;

        public const string HeroHealth = "SET-001";
        public const string HeroAttack = "SET-002";
        public const string HeroMove = "SET-003";
        public const string HeroRange = "SET-004";
        public const string GridWidth = "SET-005";
        public const string GridHeight = "SET-006";
        public const string PlacementDistance = "SET-007";
        public const string MonstersOnGridAtFirst = "SET-008";
        public const string MonstersOnGridAtEnd = "SET-009";
        public const string StartingMana = "SET-010";
        public const string ManaPerTurn = "SET-011";
        public const string HighestMana = "SET-012";
        public const string DeckSizeLimit = "SET-013";
        public const string StartingHand = "SET-014";
        public const string CardsPerTurn = "SET-015";
        public const string HeroStartRows = "SET-023";
        public const string CopiesOfEachMonster = "SET-033";

        public static string At(int number) => $"SET-{number:000}";
    }
}
