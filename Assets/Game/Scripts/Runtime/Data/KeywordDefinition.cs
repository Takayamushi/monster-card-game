namespace Game.Data
{
    /// <summary>In the order of the IDs KEY-001 onwards. A new keyword needs code.</summary>
    public enum MonsterKeyword
    {
        BattleReady,
        Watchful
    }

    public class KeywordDefinition : DataDefinition
    {
        public MonsterKeyword kind;
        public string description;
    }
}
