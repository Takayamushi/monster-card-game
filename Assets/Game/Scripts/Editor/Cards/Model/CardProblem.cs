namespace Game.Cards.Editor
{
    /// <summary>Something wrong with a card or an effect.</summary>
    public class CardProblem
    {
        public readonly CardField Field;
        public readonly string Message;

        public CardProblem(CardField field, string message)
        {
            Field = field;
            Message = message;
        }
    }
}
