namespace Game.Data
{
    /// <summary>What an ability does. A new effect needs code.</summary>
    public enum AbilityEffect
    {
        Damage,
        Heal,
        Jump,
        Push,
        ChooseTarget,
        Hold
    }

    public class AbilityCard : CardDefinition
    {
        public int copies;
        public AbilityEffect effect;
        public string effectText;
        public string type;
        public string target;
        public int amount;
        public int reach;
        public int lastsTurns;
    }
}
