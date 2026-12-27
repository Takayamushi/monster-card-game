namespace Game.Cards
{
    /// <summary>Why a deck is not allowed. None when it is allowed.</summary>
    public enum DeckProblem
    {
        None,
        TooManyCards,
        TooFewCards,
        TooManyCopies,
        StartingHandWrongSize,
        StartingHandNotInDeck
    }
}
