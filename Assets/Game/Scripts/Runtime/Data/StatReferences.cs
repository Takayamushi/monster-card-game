using SharedEngine.Stats;
using UnityEngine;

namespace Game.Data
{
    /// <summary>Names each stat of heroes, creatures and cards for code.</summary>
    [CreateAssetMenu(menuName = "Game/Stat references")]
    public class StatReferences : ScriptableObject
    {
        public const string ResourceName = "StatReferences";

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

        private static StatReferences loadedReferences;

        public static StatReferences Load() => loadedReferences != null
            ? loadedReferences
            : loadedReferences = Resources.Load<StatReferences>(ResourceName);
    }
}
