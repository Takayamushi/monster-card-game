---
name: build-for-android
description: Use when asked to build the Unity game for Android. Checks what would go into the game, builds only if the checks pass, then checks the finished build.
---

# Build for Android

Build on the person's PC, in the game's project folder (the one with `Tools/build-game.ps1`). From a cloud session, reach the PC with Remote Control. The script does the work, so a small model such as Haiku is enough.

1. Build the branch that is checked out. Never switch branches, pull or commit. If the script is missing, say which branch is checked out and stop.
2. If Unity has this project open, always ask before closing it, every time, and wait for the answer. Then close it normally (ask the window to close; never kill the process). If Unity then asks to save or the game is in Play mode, stop and tell the person. If Unity is already closed, start at once.
3. Run the build. It can take longer than a command may run in the foreground, so run it in the background and wait for it.

   ```
   powershell -ExecutionPolicy Bypass -File Tools/build-game.ps1 -Platform Android
   ```

4. Report the build's folder, its size, the size of all builds, how long it took, the branch and commit, and the result of each check. Copy the APK in the folder to a phone to install it. An Android build also switches Unity back to Windows afterwards.

## When a check stops the build

Exit code 2 means a check stopped it and nothing was built. Exit code 4 means the finished build failed its check, and its folder is marked FAILED.

- Say what was found and how to fix it, and offer the fix as a pull request. Change nothing without a yes.
- Only when the person answers "build anyway", run again with `-SkipChecks <ids>`, naming only the checks they mean. The ids are in square brackets in the report. It holds for that one build.

Exit code 3 means Unity could not build: report the errors the script printed. Exit code 5 means the project is still open in Unity (step 2). `-CheckOnly` runs the checks without building.
