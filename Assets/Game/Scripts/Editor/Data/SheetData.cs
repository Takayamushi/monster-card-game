using System.Collections.Generic;
using UnityEngine;

namespace Game.Data.Editor
{
    /// <summary>The checked content of the sheet. Links between entries are still IDs.</summary>
    public class SheetData
    {
        public readonly List<Entry<BehaviourDefinition>> Behaviours = new();
        public readonly List<Entry<KeywordDefinition>> Keywords = new();
        public readonly List<Entry<MonsterCard>> Monsters = new();
        public readonly List<Entry<EquipmentCard>> Equipment = new();
        public readonly List<Entry<AbilityCard>> Abilities = new();
        public readonly List<Entry<EncounterDefinition>> Encounters = new();
        public readonly Dictionary<string, float> Settings = new();

        /// <summary>One row: its ID and name, and how to copy its values onto its asset.</summary>
        public class Entry<T> where T : DataDefinition
        {
            public string Id;
            public string Name;
            public System.Action<T, Links> Apply;
        }

        /// <summary>The assets built so far, by ID.</summary>
        public class Links
        {
            public readonly Dictionary<string, DataDefinition> Assets = new();

            public T Get<T>(string id) where T : DataDefinition =>
                string.IsNullOrEmpty(id) ? null : (T)Assets[id];
        }
    }
}
