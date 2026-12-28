namespace Game.Combat.Controller
{
    /// <summary>The line under a card's details when something other than mana stops it.</summary>
    public static class CardReason
    {
        /// <summary>Empty when there is nothing to say: the card can be played, or its look says why not.</summary>
        public static string Of(Encounter encounter, ActionRefusal actionRefusal, int rangeFromHero)
        {
            switch (actionRefusal)
            {
                case ActionRefusal.MonsterLimitReached:
                    return "Can\u2019t play now. You already have " +
                           $"{encounter.CountMonsters(CombatSide.Player)} of {encounter.MonsterLimit} " +
                           "monsters on the grid.";
                case ActionRefusal.TargetNotAllowed:
                    return rangeFromHero > 0
                        ? $"Can\u2019t play now. No target within {rangeFromHero} squares of your hero."
                        : "Can\u2019t play now. There is nothing to use it on.";
                default:
                    return "";
            }
        }
    }
}
