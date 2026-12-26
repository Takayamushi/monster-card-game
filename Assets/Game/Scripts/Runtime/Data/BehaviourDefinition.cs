namespace Game.Data
{
    /// <summary>How a monster acts. In the order of the IDs BEH-001 onwards. A new behaviour needs code.</summary>
    public enum MonsterBehaviour
    {
        Hunter,
        Guardian,
        Sniper,
        Stalker,
        Supporter
    }

    public class BehaviourDefinition : DataDefinition
    {
        public MonsterBehaviour kind;
        public string description;
    }
}
