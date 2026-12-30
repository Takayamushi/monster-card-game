using Game.Data;
using SharedEngine.Abilities;

namespace Game.Cards.Editor
{
    /// <summary>What the window calls the values of cards and effects.</summary>
    public static class CardNames
    {
        public static string Of(CardStatus status) => status switch
        {
            CardStatus.StartingValue => "Starting value",
            CardStatus.CardAgreed => "Card agreed",
            _ => status.ToString()
        };

        public static string Of(AllowedTarget target) => target switch
        {
            AllowedTarget.AnyEnemy => "Any enemy",
            AllowedTarget.HeroOrOwnMonster => "Hero or own monster",
            AllowedTarget.AnyPiece => "Any piece",
            AllowedTarget.OwnMonster => "Own monster",
            AllowedTarget.EnemyMonster => "Enemy monster",
            _ => target.ToString()
        };

        public static string Of(StatChangeType statChange) =>
            statChange == StatChangeType.SetToZero ? "Set to 0" : statChange.ToString();

        public static string Of(AbilityEffectDurationType durationType) => durationType switch
        {
            AbilityEffectDurationType.Instant => "At once",
            AbilityEffectDurationType.Timed => "Turns",
            _ => "While held"
        };

        public static string Cards(CardType cardType) => cardType switch
        {
            CardType.Monster => "Monsters",
            CardType.Equipment => "Equipment",
            _ => "Abilities"
        };

        public static string Effects(CardType cardType) => cardType switch
        {
            CardType.Monster => "For monsters",
            CardType.Equipment => "For equipment",
            _ => "For ability cards"
        };

        public static string CardsThatUse(CardType cardType) => cardType switch
        {
            CardType.Monster => "Monster cards",
            CardType.Equipment => "Equipment cards",
            _ => "Ability cards"
        };
    }
}
