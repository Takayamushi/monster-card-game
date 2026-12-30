# SimpleDialogueSystem

Shows a dialogue, a list of entries, one after the other with no branching, and tells the game when the last one has been read. It has no UI: each game makes its own dialogue screen.

Uses no other system: copy this folder alone.

Assemblies: `SharedEngine.SimpleDialogueSystem.Model`.

Tests: `SharedEngine.SimpleDialogueSystem.EditModeTests`, `SharedEngine.SimpleDialogueSystem.TestScene` (the hand-try scene).

## Code map

Update it in the same change that adds a script or changes what one does.

| Script | Role |
| --- | --- |
| `Model/Dialogue.cs` | What is said, as a list of entries, as an asset |
| `Model/DialogueEntry.cs` | One thing said: its speaker and text, with the speaker's name and icon |
| `Model/DialogueSpeaker.cs` | A speaker asset: name and icon |
| `Model/DialogueSystem.cs` | Shows one dialogue at a time, entry by entry, through events; no UI |
| `Model/AssemblyInfo.cs` | Lets the dialogue tests give the system a fresh start |
| `Tests/EditMode/DialogueTestData.cs` | Made-up speakers and dialogues |
| `Tests/EditMode/DialogueEntryTests.cs` | Names and icons with and without a speaker |
| `Tests/EditMode/DialogueSystemTests.cs` | Order, ending, cancelling, a second dialogue and the fresh start |
| `Tests/EditMode/MistakeTests.cs` | Each mistake is reported |
| `Tests/Scene/DialogueTester.cs` | Tries dialogue by hand in `DialogueTest.unity` beside it, from its component menu |
