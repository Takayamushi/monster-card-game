namespace Game.Data
{
    /// <summary>A kind of thing a card does, shared by every card that uses it. A new kind needs a class.</summary>
    public abstract class CardEffect : DataDefinition
    {
        /// <summary>The text shown to the player, with blanks: {amount}, {bonus}, {turns} and {range}.</summary>
        public string descriptionTemplate;

        /// <summary>The template filled with one card's numbers. {bonus} is the amount with its sign.</summary>
        public string Describe(int effectAmount, int durationInTurns, int rangeFromHero) => descriptionTemplate
            .Replace("{amount}", effectAmount.ToString())
            .Replace("{bonus}", effectAmount.ToString("+0;-0"))
            .Replace("{turns}", durationInTurns.ToString())
            .Replace("{range}", rangeFromHero.ToString());
    }
}
