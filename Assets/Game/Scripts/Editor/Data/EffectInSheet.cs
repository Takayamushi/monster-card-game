using SharedEngine.Abilities;
using SharedEngine.Stats;

namespace Game.Data.Editor
{
    /// <summary>A checked row of the Effects tab: what one ability or effect is made of.</summary>
    public class EffectInSheet
    {
        public string Name;
        public SheetCardType CardType;
        public string Description;
        public SheetScriptAttribute Script;

        /// <summary>Null for a script that changes no stats.</summary>
        public StatDefinition StatDefinition;

        public StatModifierOperation Operation;

        /// <summary>-1 for a row that subtracts its amount.</summary>
        public int AmountSign = 1;

        public AbilityEffectDurationType DurationType;

        public bool UsesAmount;
        public int MinimumAmount = 1;
        public bool UsesDuration;
    }
}
