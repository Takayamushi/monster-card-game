namespace Game.Data
{
    /// <summary>How an enemy hero decides what to do. Several enemies can share one.</summary>
    public class EnemyAiTemplate : DataDefinition
    {
        /// <summary>Most important first. A priority that is left out is never considered.</summary>
        public HeroPriorityType[] heroPriorities;

        /// <summary>From this round on it takes risks, so that a fight comes to an end.</summary>
        public int stopsProtectingItselfFromRound;
    }
}
