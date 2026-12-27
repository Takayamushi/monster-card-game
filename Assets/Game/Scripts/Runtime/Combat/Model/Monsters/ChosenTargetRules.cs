namespace Game.Combat
{
    /// <summary>Goes for the opponent an ability card chose, whatever the monster's own behaviour is.</summary>
    internal class ChosenTargetRules : BehaviourRules
    {
        private readonly Piece chosenTarget;

        internal ChosenTargetRules(Piece chosenTarget)
        {
            this.chosenTarget = chosenTarget;
        }

        internal override MonsterGoal ChooseGoal(MonsterOutlook outlook) => GoFor(outlook, chosenTarget);
    }
}
