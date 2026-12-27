using SharedEngine.Stats;
using UnityEngine;

namespace Game.Data
{
    /// <summary>
    /// The stats code knows and the sets that heroes, creatures and cards have. Their starting values come from the
    /// settings, the encounter or the card.
    /// </summary>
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

        [Header("Stat sets")]
        public StatSet heroStatSet;
        public StatSet creatureStatSet;
        public StatSet cardStatSet;

        private static CombatStatDefinitions loadedDefinitions;

        public static CombatStatDefinitions Load() => loadedDefinitions != null
            ? loadedDefinitions
            : loadedDefinitions = Resources.Load<CombatStatDefinitions>(ResourceName);
    }
}
