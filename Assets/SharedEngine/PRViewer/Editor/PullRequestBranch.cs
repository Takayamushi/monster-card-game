using System;

namespace SharedEngine.PRViewer
{
    /// <summary>One end of a pull request, with the field names that GitHub uses.</summary>
    [Serializable]
    public sealed class PullRequestBranch
    {
        public string @ref;
        public PullRequestRepository repo;
    }
}
