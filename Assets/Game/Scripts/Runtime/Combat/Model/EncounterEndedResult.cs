namespace Game.Combat
{
    /// <summary>The fight is over.</summary>
    public class EncounterEndedResult : CombatResult
    {
        internal EncounterEndedResult(CombatSide winningSide)
        {
            WinningSide = winningSide;
        }

        public CombatSide WinningSide { get; }
    }
}
