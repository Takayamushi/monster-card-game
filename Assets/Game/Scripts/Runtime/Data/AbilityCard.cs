namespace Game.Data
{
    /// <summary>An ability card.</summary>
    public class AbilityCard : CardDefinition
    {
        public int copiesPerDeck;
        public string abilityCategory;
        public string allowedTarget;
        public int rangeFromHero;

        public override int RangeFromHero => rangeFromHero;
    }
}
