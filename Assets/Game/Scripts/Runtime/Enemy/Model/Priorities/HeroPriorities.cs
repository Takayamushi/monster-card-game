using System.Collections.Generic;
using Game.Data;

namespace Game.Enemy
{
    /// <summary>Finds the rules of each priority. A new priority is added here.</summary>
    internal static class HeroPriorities
    {
        private static readonly Dictionary<HeroPriorityType, HeroPriority> PrioritiesByType =
            new Dictionary<HeroPriorityType, HeroPriority>
            {
                { HeroPriorityType.WinNow, new WinNowPriority() },
                { HeroPriorityType.StayAlive, new StayAlivePriority() },
                { HeroPriorityType.PlaceMonster, new PlaceMonsterPriority() },
                { HeroPriorityType.PlayCard, new PlayCardPriority() },
                { HeroPriorityType.Attack, new AttackPriority() },
                { HeroPriorityType.WalkCloser, new WalkCloserPriority() }
            };

        internal static HeroPriority For(HeroPriorityType heroPriorityType) => PrioritiesByType[heroPriorityType];

        internal static bool Has(HeroPriorityType heroPriorityType) => PrioritiesByType.ContainsKey(heroPriorityType);
    }
}
