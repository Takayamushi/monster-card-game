namespace Game.Settings.Controller
{
    /// <summary>What a key or gamepad button asks of the Settings screen.</summary>
    public enum SettingsCommand
    {
        None,
        Up,
        Down,
        Left,
        Right,
        Press,
        Back,

        /// <summary>The gamepad's Menu button: leaves Settings and whatever menu opened it.</summary>
        LeaveMenus
    }
}
