using Game.Data;

namespace Game.Combat
{
    /// <summary>What a hero starts a fight with.</summary>
    internal struct HeroStartingValues
    {
        internal int MaximumHealth;
        internal int AttackDamage;
        internal int MoveDistance;
        internal int AttackRange;
        internal int StartingMana;
        internal int ManaPerTurn;
        internal int MaximumMana;

        /// <summary>The player's hero. The settings stand for level 1 until heroes gain levels.</summary>
        internal static HeroStartingValues OfPlayer(GameSettings settings) => new HeroStartingValues
        {
            MaximumHealth = settings.heroHealth,
            AttackDamage = settings.heroAttackDamage,
            MoveDistance = settings.heroMoveDistance,
            AttackRange = settings.heroAttackRange,
            StartingMana = settings.startingMana,
            ManaPerTurn = settings.manaPerTurn,
            MaximumMana = settings.maximumMana
        };

        /// <summary>The enemy hero of a Leader Encounter.</summary>
        internal static HeroStartingValues OfEnemy(EncounterDefinition encounterDefinition) => new HeroStartingValues
        {
            MaximumHealth = encounterDefinition.enemyHeroHealth,
            AttackDamage = encounterDefinition.enemyHeroAttackDamage,
            MoveDistance = encounterDefinition.enemyHeroMoveDistance,
            AttackRange = encounterDefinition.enemyHeroAttackRange,
            StartingMana = encounterDefinition.enemyHeroStartingMana,
            ManaPerTurn = encounterDefinition.enemyHeroManaPerTurn,
            MaximumMana = encounterDefinition.enemyHeroMaximumMana
        };
    }
}
