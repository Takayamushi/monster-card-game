@echo off
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0update-game-data.ps1" %*
set result=%errorlevel%
pause
exit /b %result%
