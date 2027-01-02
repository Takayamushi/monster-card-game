namespace Game.OverworldMenu.Controller
{
    /// <summary>What a key or gamepad button asks of the overworld menu.</summary>
    public enum OverworldMenuCommand
    {
        None,
        Up,
        Down,
        Left,
        Right,
        PreviousScreen,
        NextScreen,
        Confirm,

        /// <summary>Esc: one step back, and what opens the menu.</summary>
        Escape,

        /// <summary>B: one step back.</summary>
        Back,

        /// <summary>The gamepad's Menu button: opens the menu, and closes it from anywhere.</summary>
        Menu
    }
}
