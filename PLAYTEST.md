# Playtest session

Dashboard: https://claude.ai/artifact/GfCKT6SkE2FkmFVdkaAgym. It only ever holds whole sessions.

1. Close the Unity editor. Commit, so the code version is right. Write one line on what changed since the last session.
2. Run:
   `Unity -batchmode -quit -projectPath . -executeMethod Game.Simulation.Editor.PlaytestRunner.RunFromCommandLine -playtestNote "<line>" -logFile ClaudeTests/playtest.log`
3. No new file in `Playtests/` means it failed. Fix it and run the whole session again. Never add partial data.
4. Commit the new file.
5. Add it to the dashboard with `db_write`: `set` `data/team/sessions/session-NNN` to the file's content plus `"number": N`, the next free number.
6. Report the rival's win rate, typical length, fights that never ended, refused actions, and what moved since the last session.

The fights and seeds are fixed in `PlaytestSession`. Changing them, or a variant's name, breaks comparison with earlier sessions.
