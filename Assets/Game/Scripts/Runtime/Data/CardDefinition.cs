using UnityEngine;

namespace Game.Data
{
    /// <summary>A sheet entry stored as an asset. Assets are written by the import; edit the sheet instead.</summary>
    public abstract class DataDefinition : ScriptableObject
    {
        public string id;
        public string displayName;
    }

    /// <summary>What monster, equipment and ability cards share.</summary>
    public abstract class CardDefinition : DataDefinition
    {
        public int cost;
    }
}
