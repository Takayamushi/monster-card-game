namespace Game.Combat
{
    /// <summary>Goes for the nearest opponent.</summary>
    internal class HunterRules : BehaviourRules
    {
        internal override MonsterGoal ChooseGoal(MonsterOutlook outlook) => GoFor(outlook, outlook.NearestOpponent());
    }
}
