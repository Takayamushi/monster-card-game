# PR Viewer

An editor toolbar button for the checked-out branch's pull request, and a picker that switches between open pull requests.

Uses no other system.

It is editor-only and works in any project: keep it so.

Assemblies: `SharedEngine.PRViewer.Editor`.

Tests: `SharedEngine.PRViewer.EditModeTests`.

## Code map

Update it in the same change that adds a script or changes what one does.

| Script | Role |
| --- | --- |
| `Editor/GitCheckout.cs` | Reads the checked-out branch, default branch, commit and GitHub repository from Git's files |
| `Editor/PullRequest.cs` | A pull request from GitHub, reading lists of them, and which one a branch shows |
| `Editor/PullRequestBranch.cs` | One end of a pull request: branch and repository |
| `Editor/PullRequestRepository.cs` | A repository in GitHub's answer |
| `Editor/PullRequestList.cs` | Asks GitHub for the open pull requests and keeps them for a minute |
| `Editor/PullRequestToolbar.cs` | Editor toolbar button for the checked-out branch's pull request, and the arrow that opens the picker |
| `Editor/PullRequestPicker.cs` | The list of open pull requests and the default branch; its layout is the .uxml and .uss beside it |
| `Editor/BranchSwitchController.cs` | Stops for Play, offers to save or revert unsaved work, asks and reports in dialogs, and refreshes Unity |
| `Editor/BranchSwitch.cs` | The Git steps of switching; never resets, stashes or forces |
| `Editor/SwitchResult.cs` | The outcome of a switch and what Git said |
| `Editor/SwitchOutcome.cs` | Switched, cancelled, refused, diverged or not updated |
| `Editor/GitCommand.cs` | Runs the git program without freezing Unity |
| `Editor/GitResult.cs` | How one run of git ended |
| `Editor/UnsavedWork.cs` | Finds, saves and reverts what is unsaved in Unity |
| `Editor/UnsavedItem.cs` | Base of one thing with unsaved changes |
| `Editor/UnsavedScene.cs` | An unsaved open scene |
| `Editor/UnsavedPrefab.cs` | Unsaved changes in prefab mode |
| `Editor/UnsavedAsset.cs` | An unsaved asset or settings file |
| `Editor/UnsavedImportSettings.cs` | Unsaved import settings |
| `Editor/UnsavedWindow.cs` | An editor window with unsaved changes |
| `Editor/DialogList.cs` | A list of names that fits in a dialog |
| `Tests/EditMode/PullRequestToolbarTests.cs` | Branch reading, pull request lists and choice |
| `Tests/EditMode/BranchSwitchTests.cs` | Switching in temporary repositories |
| `Tests/EditMode/UnsavedWorkTests.cs` | What is listed, saving, reverting and the dialog list |
| `Tests/EditMode/TestRepository.cs` | The temporary repositories |
