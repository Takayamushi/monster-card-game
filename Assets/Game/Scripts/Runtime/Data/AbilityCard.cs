namespace Game.Data
{
    /// <summary>An ability card.</summary>
    public class AbilityCard : CardDefinition
    {
        public int copiesPerDeck;
        public AbilityEffect effect;
        public string effectDescription;
        public string abilityCategory;
        public string allowedTarget;
        public int effectAmount;
        public int rangeFromHero;
        public int durationInTurns;
    }
}
