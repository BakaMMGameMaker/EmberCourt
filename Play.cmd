@echo off
cd /d "%~dp0"
set "engine=..\Godot_v4.8-stable_mono_win64\Godot_v4.8-stable_mono_win64.exe"
dotnet build EmberCourt.csproj || goto failed
if not exist ".godot\imported\combat.png-*.ctex" (
    start "" /wait "%engine%" --headless --import || goto failed
)
start "" "%engine%" --path .
exit /b
:failed
pause
exit /b 1
