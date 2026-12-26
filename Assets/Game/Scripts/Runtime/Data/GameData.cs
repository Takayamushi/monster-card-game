using System;
using System.Linq;

namespace Game.Data
{
    /// <summary>Everything exported from the balancing sheet.</summary>
    public class GameData
    {
        public MonsterDefinition[] Monsters = Array.Empty<MonsterDefinition>();
        public EquipmentDefinition[] Equipment = Array.Empty<EquipmentDefinition>();
        public AbilityDefinition[] Abilities = Array.Empty<AbilityDefinition>();
        public EncounterDefinition[] Encounters = Array.Empty<EncounterDefinition>();
        public KeywordDefinition[] Keywords = Array.Empty<KeywordDefinition>();
        public BehaviourDefinition[] Behaviours = Array.Empty<BehaviourDefinition>();
        public SettingDefinition[] Settings = Array.Empty<SettingDefinition>();

        public MonsterDefinition Monster(string id) => Monsters.First(monster => monster.id == id);

        public EncounterDefinition Encounter(string id) => Encounters.First(encounter => encounter.id == id);

        public float Setting(string id) => Settings.First(setting => setting.id == id).value;

        public int WholeSetting(string id) => (int)Math.Round(Setting(id));
    }
}
