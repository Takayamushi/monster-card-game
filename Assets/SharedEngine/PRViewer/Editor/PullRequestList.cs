using System;
using UnityEditor;
using UnityEngine.Networking;

namespace SharedEngine.PRViewer
{
    /// <summary>The open pull requests of a repository, asked from GitHub and kept for a minute.</summary>
    public static class PullRequestList
    {
        private const double SecondsKept = 60;

        private static string askedFor = "";
        private static double answeredAt;
        private static UnityWebRequest request;

        /// <summary>Raised when an answer arrives.</summary>
        public static event Action Changed;

        /// <summary>Null until GitHub has answered.</summary>
        public static PullRequest[] Open { get; private set; }

        public static bool Failed { get; private set; }

        public static bool IsAsking => request != null;

        /// <summary>Asks GitHub, unless the last answer is for this repository and still fresh.</summary>
        public static void Ask(string repository, bool evenIfFresh = false)
        {
            if (repository != askedFor)
            {
                Cancel();
                askedFor = repository;
                Open = null;
                Failed = false;
            }

            bool fresh = Open != null && !Failed && EditorApplication.timeSinceStartup - answeredAt < SecondsKept;
            if (request != null || (fresh && !evenIfFresh))
                return;

            Failed = false;
            UnityWebRequest sent = UnityWebRequest.Get(
                $"https://api.github.com/repos/{repository}/pulls?state=open&sort=created&direction=desc&per_page=100");
            sent.timeout = 15;
            request = sent;
            sent.SendWebRequest().completed += _ =>
            {
                if (request == sent)
                    Receive();
            };
        }

        private static void Receive()
        {
            Failed = request.result != UnityWebRequest.Result.Success;
            if (!Failed)
                Open = PullRequest.ReadList(request.downloadHandler.text);
            answeredAt = EditorApplication.timeSinceStartup;
            Cancel();
            Changed?.Invoke();
        }

        private static void Cancel()
        {
            // Set to null first: disposing can call the completed event.
            UnityWebRequest old = request;
            request = null;
            old?.Dispose();
        }
    }
}
