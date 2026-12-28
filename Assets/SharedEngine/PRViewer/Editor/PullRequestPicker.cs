using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace SharedEngine.PRViewer
{
    /// <summary>The list under the toolbar's arrow: the open pull requests and the default branch.</summary>
    public sealed class PullRequestPicker : PopupWindowContent
    {
        // Found by its ID, so the folder can be anywhere in a project.
        private const string LayoutGuid = "7b1f0c5a9e3d4a62b8c4f2a6d1e90537";
        private const string RowClass = "picker__row";

        private Button refreshButton;
        private Button retryButton;
        private Label message;
        private ScrollView rows;
        private string shownBlocker;

        public override Vector2 GetWindowSize() => new Vector2(460, 360);

        public override VisualElement CreateGUI()
        {
            var root = new VisualElement();
            root.AddToClassList("picker");
            var layout = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(AssetDatabase.GUIDToAssetPath(LayoutGuid));
            layout.CloneTree(root);

            message = root.Q<Label>("message");
            rows = root.Q<ScrollView>("rows");
            refreshButton = root.Q<Button>("refresh");
            retryButton = root.Q<Button>("retry");
            refreshButton.clicked += AskAgain;
            retryButton.clicked += AskAgain;
            root.RegisterCallback<NavigationMoveEvent>(MoveBetweenRows, TrickleDown.TrickleDown);
            root.RegisterCallback<KeyDownEvent>(CloseOnEscape, TrickleDown.TrickleDown);

            Show();
            root.schedule.Execute(FocusFirstRow);
            return root;
        }

        public override void OnOpen()
        {
            PullRequestList.Changed += Show;
            BranchSwitchController.Changed += Show;
            EditorApplication.update += ShowIfBlockerChanged;
            if (GitCheckout.TryRead(ProjectFolder, out GitCheckout checkout) && checkout.Repository != "")
                PullRequestList.Ask(checkout.Repository);
        }

        public override void OnClose()
        {
            PullRequestList.Changed -= Show;
            BranchSwitchController.Changed -= Show;
            EditorApplication.update -= ShowIfBlockerChanged;
        }

        private static string ProjectFolder => Path.GetDirectoryName(Application.dataPath);

        private void AskAgain()
        {
            if (!GitCheckout.TryRead(ProjectFolder, out GitCheckout checkout))
                return;

            PullRequestList.Ask(checkout.Repository, true);
            Show();
        }

        private void ShowIfBlockerChanged()
        {
            if (BranchSwitchController.Blocker != shownBlocker)
                Show();
        }

        private void Show()
        {
            // OnOpen can run before the layout exists.
            if (rows == null)
                return;

            GitCheckout.TryRead(ProjectFolder, out GitCheckout checkout);
            PullRequest[] open = PullRequestList.Open;
            shownBlocker = BranchSwitchController.Blocker;

            string text = shownBlocker;
            if (text == "" && PullRequestList.IsAsking && open == null)
                text = "Asking GitHub...";
            else if (text == "" && PullRequestList.Failed)
                text = "GitHub could not be reached, or has had too many requests this hour.";
            else if (text == "" && open != null && open.Length == 0)
                text = "No open pull requests.";
            message.text = text;
            message.EnableInClassList("picker__hidden", text == "");
            retryButton.EnableInClassList("picker__hidden", !PullRequestList.Failed);
            refreshButton.SetEnabled(!PullRequestList.IsAsking);

            rows.Clear();
            string defaultBranch = GitCheckout.ReadDefaultBranch(ProjectFolder);
            foreach (PullRequest pullRequest in open ?? System.Array.Empty<PullRequest>())
            {
                if (defaultBranch == "")
                    defaultBranch = pullRequest.@base?.repo?.default_branch ?? "";
                AddPullRequest(pullRequest, checkout);
            }

            if (defaultBranch == "")
                defaultBranch = "main";
            bool onDefault = checkout.Branch == defaultBranch;
            AddRow(
                defaultBranch,
                onDefault ? "Default branch · checked out" : "Go back to the default branch",
                defaultBranch,
                onDefault,
                true);
        }

        private void AddPullRequest(PullRequest pullRequest, GitCheckout checkout)
        {
            if (pullRequest.IsFromFork)
            {
                AddRow(pullRequest.Label, "From a fork, can't be switched to here", "", false, false);
                return;
            }

            bool checkedOut = pullRequest.Branch == checkout.Branch;
            string details = pullRequest.Branch;
            if (pullRequest.draft)
                details += " · draft";
            if (checkedOut)
                details += " · checked out";
            AddRow(pullRequest.Label, details, pullRequest.Branch, checkedOut, true);
        }

        private void AddRow(string title, string details, string branch, bool checkedOut, bool canSwitch)
        {
            var row = new Button(() => BranchSwitchController.SwitchTo(branch));
            row.AddToClassList(RowClass);
            row.Add(Text(checkedOut ? "✓" : "", "picker__tick"));
            var texts = new VisualElement();
            texts.AddToClassList("picker__texts");
            texts.Add(Text(title, "picker__row-title"));
            texts.Add(Text(details, "picker__row-details"));
            row.Add(texts);
            row.SetEnabled(canSwitch && shownBlocker == "");
            rows.Add(row);
        }

        private static Label Text(string text, string className)
        {
            var label = new Label(text) { enableRichText = false };
            label.AddToClassList(className);
            return label;
        }

        private void FocusFirstRow()
        {
            Button first = rows.Query<Button>(className: RowClass).Where(row => row.enabledSelf).First();
            (first ?? refreshButton).Focus();
        }

        private void MoveBetweenRows(NavigationMoveEvent moveEvent)
        {
            bool up = moveEvent.direction == NavigationMoveEvent.Direction.Up;
            if (!up && moveEvent.direction != NavigationMoveEvent.Direction.Down)
                return;

            var enabledRows = rows.Query<Button>(className: RowClass).Where(row => row.enabledSelf).ToList();
            if (enabledRows.Count == 0)
                return;

            int current = enabledRows.IndexOf(moveEvent.target as Button);
            int next = current < 0 ? 0 : Mathf.Clamp(current + (up ? -1 : 1), 0, enabledRows.Count - 1);
            enabledRows[next].Focus();
            rows.ScrollTo(enabledRows[next]);
            // Stops UI Toolkit from moving the focus a second time.
            enabledRows[next].focusController.IgnoreEvent(moveEvent);
            moveEvent.StopPropagation();
        }

        private void CloseOnEscape(KeyDownEvent keyEvent)
        {
            if (keyEvent.keyCode != KeyCode.Escape)
                return;

            keyEvent.StopPropagation();
            editorWindow.Close();
        }
    }
}
