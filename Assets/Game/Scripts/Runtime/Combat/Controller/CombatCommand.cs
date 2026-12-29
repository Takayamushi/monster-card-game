namespace Game.Combat.Controller
{
    /// <summary>What a key or gamepad button asks for.</summary>
    public enum CombatCommand
    {
        None,
        PreviousCard,
        NextCard,
        Up,
        Down,
        Left,
        Right,
        Close,
        EndTurn,
        Back,
        Confirm,

        /// <summary>The Esc key: goes back one step, and opens the menu when nothing is open.</summary>
        Escape,

        /// <summary>The gamepad's Menu button.</summary>
        Menu
    }
}
