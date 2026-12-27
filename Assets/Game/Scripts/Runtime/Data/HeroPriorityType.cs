namespace Game.Data
{
    /// <summary>What an enemy hero can want on its turn. A new priority needs code.</summary>
    public enum HeroPriorityType
    {
        WinNow,
        StayAlive,
        PlaceMonster,
        PlayCard,
        Attack,
        WalkCloser
    }
}
