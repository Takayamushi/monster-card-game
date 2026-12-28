namespace SharedEngine.PRViewer
{
    /// <summary>The outcome of a switch, with Git's message when it refused.</summary>
    public readonly struct SwitchResult
    {
        public readonly SwitchOutcome Outcome;
        public readonly string GitMessage;

        public SwitchResult(SwitchOutcome outcome, string gitMessage = "")
        {
            Outcome = outcome;
            GitMessage = gitMessage;
        }
    }
}
