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
        public BehaviourDefinition[] behaviours;
        public KeywordDefinition[] keywords;
        public GameSettings settings;

        public static GameDatabase Load() => Resources.Load<GameDatabase>(ResourceName);
    }
}
