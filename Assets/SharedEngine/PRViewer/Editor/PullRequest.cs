using System;
using UnityEngine;

namespace SharedEngine.PRViewer
{
    /// <summary>A pull request, with the field names that GitHub uses.</summary>
    [Serializable]
    public sealed class PullRequest
    {
        public int number;
        public string title;
        public string state;
        public string merged_at;
        public string html_url;
        public bool draft;
        public PullRequestBranch head;
        public PullRequestBranch @base;

        public bool IsOpen => state == "open";

        public string Status => IsOpen ? "open" : string.IsNullOrEmpty(merged_at) ? "closed" : "merged";

        /// <summary>
        /// The toolbar cuts off long texts, so the number comes first and the title last.
        /// Open is the usual status, so only the others are named.
        /// </summary>
        public string Label => IsOpen ? $"PR {number}: {title}" : $"PR {number} ({Status}): {title}";

        /// <summary>The name of the branch it asks to merge.</summary>
        public string Branch => head?.@ref ?? "";

        /// <summary>True when its branch is in another repository, or in one that was deleted.</summary>
        public bool IsFromFork =>
            !string.Equals(head?.repo?.full_name, @base?.repo?.full_name, StringComparison.OrdinalIgnoreCase);

        /// <summary>Reads GitHub's answer, a list of pull requests with the newest first.</summary>
        public static PullRequest[] ReadList(string json)
        {
            // JsonUtility cannot read a list that is not inside an object.
            PullRequest[] all = JsonUtility.FromJson<Answer>("{\"items\":" + json + "}").items;
            return all ?? Array.Empty<PullRequest>();
        }

        /// <summary>
        /// Picks the pull request of a branch from GitHub's answer.
        /// A branch can be used again after a merge, so an open one comes before the others.
        /// Returns null if the branch has none.
        /// </summary>
        public static PullRequest Pick(string json)
        {
            PullRequest[] all = ReadList(json);
            if (all.Length == 0)
                return null;
            return Array.Find(all, pullRequest => pullRequest.IsOpen) ?? all[0];
        }

        [Serializable]
        private sealed class Answer
        {
            public PullRequest[] items;
        }
    }
}
