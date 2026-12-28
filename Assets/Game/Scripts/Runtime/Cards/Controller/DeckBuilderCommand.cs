namespace Game.Cards.Controller
{
    /// <summary>What a key or gamepad button asks of the deck builder.</summary>
    public enum DeckBuilderCommand
    {
        None,
        Up,
        Down,
        Left,
        Right,
        Press,
        RemoveCopy,
        AddToHand,
        PreviousFilter,
        NextFilter,
        SwitchArea,
        Save,
        Back
    }
}
