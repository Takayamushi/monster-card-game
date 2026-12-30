using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>What a monster is worth for its mana, and how many hits its fights take.</summary>
    public static class MonsterBalance
    {
        public static float Points(MonsterCard monster, GameSettings settings) =>
            monster.Health * settings.balancePointsPerHealth
            + monster.AttackDamage * settings.balancePointsPerAttack
            + monster.MoveDistance * settings.balancePointsPerMove
            + Mathf.Max(0, monster.AttackRange - 1) * settings.balancePointsPerExtraRange
            + monster.Speed * settings.balancePointsPerSpeed
            + monster.effects.Sum(entry => entry.effectAmount) * settings.balancePointsPerEffectAmount
            + (monster.keyword == null ? 0 : monster.keyword.balancePoints);

        /// <summary>0 for a monster that costs nothing.</summary>
        public static float PointsPerMana(MonsterCard monster, GameSettings settings) =>
            monster.ManaCost > 0 ? Points(monster, settings) / monster.ManaCost : 0;

        public static float AveragePointsPerMana(IEnumerable<MonsterCard> monsters, GameSettings settings)
        {
            var values = monsters.Where(monster => monster.ManaCost > 0)
                .Select(monster => PointsPerMana(monster, settings)).ToList();
            return values.Count == 0 ? 0 : values.Average();
        }

        public static BalanceVerdict Verdict(MonsterCard monster, float average, GameSettings settings)
        {
            if (monster.ManaCost <= 0 || average <= 0)
            {
                return BalanceVerdict.NoCost;
            }

            var difference = PointsPerMana(monster, settings) / average - 1;
            if (difference > settings.allowedBalancePointsDifference)
            {
                return BalanceVerdict.Strong;
            }

            return difference < -settings.allowedBalancePointsDifference ? BalanceVerdict.Weak : BalanceVerdict.InLine;
        }

        /// <summary>0 when the attacker can never do it.</summary>
        public static int HitsToDefeat(int health, int attackDamage) =>
            attackDamage <= 0 ? 0 : Mathf.CeilToInt(health / (float)attackDamage);
    }
}
