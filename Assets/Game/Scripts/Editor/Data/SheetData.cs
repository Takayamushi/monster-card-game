using System.Collections.Generic;

namespace Game.Data.Editor
{
    /// <summary>The checked content of the sheet. Links between entries are still IDs.</summary>
    public class SheetData
    {
        public readonly List<SheetEntry<BehaviourDefinition>> Behaviours = new();
        public readonly List<SheetEntry<KeywordDefinition>> Keywords = new();
        public readonly List<SheetEntry<MonsterCard>> Monsters = new();
        public readonly List<SheetEntry<EquipmentCard>> Equipment = new();
        public readonly List<SheetEntry<AbilityCard>> Abilities = new();
        public readonly List<SheetEntry<EnemyDeck>> EnemyDecks = new();
        public readonly List<SheetEntry<EnemyAiTemplate>> EnemyAiTemplates = new();
        public readonly List<SheetEntry<EncounterDefinition>> Encounters = new();
        public readonly List<SheetEntry<ItemDefinition>> Items = new();
        public readonly List<SheetEntry<CardRecipe>> Recipes = new();
        public readonly Dictionary<string, float> Settings = new();
    }
}
