namespace Game.Data
{
    /// <summary>An ability card.</summary>
    public class AbilityCard : CardDefinition
    {
        public string abilityCategory;
        public AllowedTarget allowedTarget;

        public override CardType CardType => CardType.Ability;
    }
}
