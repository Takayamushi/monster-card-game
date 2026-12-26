namespace Game.Data
{
    /// <summary>A monster card.</summary>
    public class MonsterCard : CardDefinition
    {
        public BehaviourDefinition behaviour;
        public KeywordDefinition keyword;
        public int health;
        public int attackDamage;
        public int moveDistance;
        public int attackRange;
        public int speed;
        public int healAmount;
        public string effectDescription;
        public int defeatsToEarnCard;
        public float balancePoints;
    }
}
