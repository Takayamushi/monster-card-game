namespace Game.Data
{
    /// <summary>A monster keyword and the text shown to the player.</summary>
    public class KeywordDefinition : DataDefinition
    {
        public MonsterKeyword monsterKeyword;
        public string description;

        /// <summary>What the keyword is worth in the balance check.</summary>
        public float balancePoints;
    }
}
