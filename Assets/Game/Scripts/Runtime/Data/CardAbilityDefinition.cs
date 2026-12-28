using SharedEngine.Abilities;

namespace Game.Data
{
    /// <summary>One ability of one card, saved inside the card's file.</summary>
    public class CardAbilityDefinition : AbilityDefinition
    {
        /// <summary>The text shown to the player, with the card's numbers filled in. Empty when there is none.</summary>
        public string description;

        /// <summary>A number for a script that changes no stats, such as how far to push.</summary>
        public int effectAmount;

        /// <summary>How many turns a script that changes no stats lasts.</summary>
        public int durationInTurns;
    }
}
