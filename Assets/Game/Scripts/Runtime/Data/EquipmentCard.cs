namespace Game.Data
{
    /// <summary>An equipment card. The bonuses are added to whoever holds it.</summary>
    public class EquipmentCard : CardDefinition
    {
        public int copiesPerDeck;
        public string effectDescription;
        public int healthBonus;
        public int attackBonus;
        public int moveBonus;
        public int rangeBonus;
        public int damageBlockedPerHit;
    }
}
