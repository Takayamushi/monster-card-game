using System;

// Field names match the keys in the exported JSON files.
namespace Game.Data
{
    [Serializable]
    public class MonsterDefinition
    {
        public string id;
        public string name;
        public string behaviourId;
        public string keywordId;
        public int cost;
        public int health;
        public int attack;
        public int move;
        public int range;
        public int speed;
        public int effectAmount;
        public string effectText;
        public int defeatsToEarn;
        public float points;
    }

    [Serializable]
    public class EquipmentDefinition
    {
        public string id;
        public string name;
        public int cost;
        public int copies;
        public string effectText;
        public int health;
        public int attack;
        public int move;
        public int range;
        public int damageBlocked;
    }

    [Serializable]
    public class AbilityDefinition
    {
        public string id;
        public string name;
        public int cost;
        public int copies;
        public string effect;
        public string effectText;
        public string type;
        public string target;
        public int amount;
        public int reach;
        public int lastsTurns;
    }

    [Serializable]
    public class EncounterDefinition
    {
        public string id;
        public string name;
        public string type;
        public int playerMonsterLimit;
        public EncounterMonster[] monsters;
        public int enemyHeroHealth;
        public string enemyHeroSquare;

        public bool IsLeader => type == "Leader";
    }

    [Serializable]
    public class EncounterMonster
    {
        public string monsterId;
        public string square;
    }

    [Serializable]
    public class KeywordDefinition
    {
        public string id;
        public string name;
        public string description;
    }

    [Serializable]
    public class BehaviourDefinition
    {
        public string id;
        public string name;
        public string description;
    }

    [Serializable]
    public class SettingDefinition
    {
        public string id;
        public string name;
        public float value;
    }
}
