namespace SharedEngine.PRViewer
{
    /// <summary>How a switch to another branch ended.</summary>
    public enum SwitchOutcome
    {
        /// <summary>The branch is checked out and has what GitHub has.</summary>
        Switched,
        /// <summary>The uncommitted changes were not to be brought along. Nothing changed.</summary>
        Cancelled,
        /// <summary>Git refused before switching. Nothing changed.</summary>
        Refused,
        /// <summary>Switched, but both the branch and GitHub have new commits, so it was not updated.</summary>
        Diverged,
        /// <summary>Switched, but Git refused to update the branch.</summary>
        NotUpdated
    }
}
