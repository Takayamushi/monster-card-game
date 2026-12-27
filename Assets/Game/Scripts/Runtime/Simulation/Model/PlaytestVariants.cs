using System.Collections.Generic;
using System.Linq;
using Game.Data;
using UnityEngine;

namespace Game.Simulation
{
    /// <summary>
    /// The variants of every session, made from the standard template. Their names are how sessions are compared,
    /// so renaming one breaks the comparison with earlier sessions.
    /// </summary>
    public static class PlaytestVariants
    {
        private static readonly (HeroPriorityType heroPriorityType, string variantName)[] LeftOutNames =
        {
            (HeroPriorityType.WinNow, "Without winning now"),
            (HeroPriorityType.StayAlive, "Without staying alive"),
            (HeroPriorityType.PlaceMonster, "Without summoning"),
            (HeroPriorityType.PlayCard, "Without playing cards"),
            (HeroPriorityType.Attack, "Without attacking"),
            (HeroPriorityType.WalkCloser, "Without walking closer")
        };

        public static IReadOnlyList<PlaytestVariant> Of(EnemyAiTemplate standard)
        {
            var variants = new List<PlaytestVariant>
            {
                new PlaytestVariant("Standard", standard),
                Variant(standard, "Dumb: summon, attack, walk", HeroPriorityType.PlaceMonster,
                    HeroPriorityType.Attack, HeroPriorityType.WalkCloser)
            };

            foreach (var (leftOut, variantName) in LeftOutNames)
                variants.Add(Variant(standard, variantName,
                    standard.heroPriorities.Where(heroPriorityType => heroPriorityType != leftOut).ToArray()));

            variants.Add(Variant(standard, "Cards before monsters", HeroPriorityType.WinNow,
                HeroPriorityType.StayAlive, HeroPriorityType.PlayCard, HeroPriorityType.PlaceMonster,
                HeroPriorityType.Attack, HeroPriorityType.WalkCloser));
            variants.Add(Variant(standard, "Attack before summoning and cards", HeroPriorityType.WinNow,
                HeroPriorityType.StayAlive, HeroPriorityType.Attack, HeroPriorityType.PlaceMonster,
                HeroPriorityType.PlayCard, HeroPriorityType.WalkCloser));
            return variants;
        }

        private static PlaytestVariant Variant(EnemyAiTemplate standard, string variantName,
            params HeroPriorityType[] heroPriorities)
        {
            var enemyAiTemplate = ScriptableObject.CreateInstance<EnemyAiTemplate>();
            enemyAiTemplate.heroPriorities = heroPriorities;
            enemyAiTemplate.stopsProtectingItselfFromRound = standard.stopsProtectingItselfFromRound;
            return new PlaytestVariant(variantName, enemyAiTemplate);
        }
    }
}
