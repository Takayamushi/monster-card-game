namespace Game.Combat.View
{
    /// <summary>A button or gesture, and what it does.</summary>
    public class AimPrompt
    {
        public AimPrompt(string buttonName, string actionName, bool isRound = false)
        {
            ButtonName = buttonName;
            ActionName = actionName;
            IsRound = isRound;
        }

        public string ButtonName { get; }
        public string ActionName { get; }

        /// <summary>Whether the button is drawn round, as the face buttons of a gamepad are.</summary>
        public bool IsRound { get; }
    }
}
