namespace Game.Data
{
    /// <summary>An equipment card. Its effects apply to whoever holds it.</summary>
    public class EquipmentCard : CardDefinition
    {
        public override CardType CardType => CardType.Equipment;
    }
}
