namespace Game.Data
{
    /// <summary>An ability card.</summary>
    public class AbilityCard : CardDefinition
    {
        public string abilityCategory;
        public AllowedTarget allowedTarget;
        public int rangeFromHero;

        public override int RangeFromHero => rangeFromHero;
    }
}
