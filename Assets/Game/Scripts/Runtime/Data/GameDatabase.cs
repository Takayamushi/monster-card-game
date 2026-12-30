using SharedEngine.Crafting;
using UnityEngine;

namespace Game.Data
{
    /// <summary>Every data asset. The game gets its cards, encounters and settings from here.</summary>
    public class GameDatabase : ScriptableObject
    {
        public const string ResourceName = "GameDatabase";

        public MonsterCard[] monsters;
        public EquipmentCard[] equipment;
        public AbilityCard[] abilities;
        public EncounterDefinition[] encounters;
        public EnemyDeck[] enemyDecks;
        public EnemyAiTemplate[] enemyAiTemplates;
        public BehaviourDefinition[] behaviours;
        public KeywordDefinition[] keywords;
        public CardAbilityScript[] abilityScripts;
        public GameItemDefinition[] gameItems;
        public CraftingRecipe[] recipes;
        public GameSettings settings;

        public static GameDatabase Load() => Resources.Load<GameDatabase>(ResourceName);
    }
}
