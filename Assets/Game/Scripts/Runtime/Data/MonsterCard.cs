namespace Game.Data
{
    public class MonsterCard : CardDefinition
    {
        public BehaviourDefinition behaviour;
        public KeywordDefinition keyword;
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
}
