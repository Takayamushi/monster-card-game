using SharedEngine.Stats;
using UnityEngine;

namespace Game.Data
{
    /// <summary>Names each stat of heroes, creatures and cards for code.</summary>
    [CreateAssetMenu(menuName = "Game/Combat stat definitions")]
    public class CombatStatDefinitions : ScriptableObject
    {
        public const string ResourceName = "CombatStatDefinitions";

        [Header("Heroes and creatures")]
        public StatDefinition maximumHealth;
        public StatDefinition health;
        public StatDefinition attackDamage;
        public StatDefinition moveDistance;
        public StatDefinition attackRange;
        public StatDefinition blockedDamage;

        [Header("Creatures")]
        public StatDefinition speed;

        [Header("Heroes")]
        public StatDefinition mana;
        public StatDefinition startingMana;
        public StatDefinition manaPerTurn;
        public StatDefinition maximumMana;

        [Header("Cards")]
        public StatDefinition manaCost;
        public StatDefinition rangeFromHero;

        private static CombatStatDefinitions loadedDefinitions;

        public static CombatStatDefinitions Load() => loadedDefinitions != null
            ? loadedDefinitions
            : loadedDefinitions = Resources.Load<CombatStatDefinitions>(ResourceName);
    }
}
