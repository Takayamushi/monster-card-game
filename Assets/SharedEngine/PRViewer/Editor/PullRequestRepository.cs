using System;

namespace SharedEngine.PRViewer
{
    /// <summary>A repository on GitHub, with the field names that GitHub uses.</summary>
    [Serializable]
    public sealed class PullRequestRepository
    {
        public string full_name;
        public string default_branch;
    }
}
