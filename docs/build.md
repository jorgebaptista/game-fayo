# Build Fayo for Windows

Use Unity **6000.3.31f1** with Windows x86-64 player support (Mono). The first import restores packages from the Unity registry. The game uses the legacy Input Manager and ships its own music and sound effects.

## In the editor

1. Add the repository root in Unity Hub. Open [Main](../Assets/Scenes/Main.unity) and press Play to begin in the forest.
2. In **File → Build Profiles**, choose Windows, Intel 64-bit. Keep Main as the only scene. Leave Development Build off and scripting defines empty.
3. Build into a fresh folder outside Assets and name the executable **Fayo.exe**. The Windows player starts at the studio card. The [player guide](playing.md) describes the controls and editor checks.

## From PowerShell

Run this in a clean checkout with the project closed. Set `UNITY_EDITOR` to the full path of the pinned editor's `Unity.exe`. Use a new destination for each build to avoid packaging stale files.

```powershell
$out = Join-Path $PWD 'Builds/Windows'
New-Item -ItemType Directory -Path $out -ErrorAction Stop | Out-Null
$exe = Join-Path $out 'Fayo.exe'
$log = Join-Path $PWD 'Builds/Windows.log'
$argsForUnity = @('-batchmode', '-nographics', '-quit', '-projectPath', ('"' + $PWD.Path + '"'),
    '-buildTarget', 'Win64', '-buildWindows64Player', ('"' + $exe + '"'), '-logFile', ('"' + $log + '"'))
$build = Start-Process -FilePath $env:UNITY_EDITOR -ArgumentList $argsForUnity -WindowStyle Hidden -PassThru
if (!$build.WaitForExit(1800000)) { throw "Unity still running after 30 minutes. See $log" }
if ($build.ExitCode -ne 0 -or !(Test-Path -LiteralPath $exe)) { throw "See $log" }
Copy-Item -LiteralPath CREDITS.md -Destination $out
```

Keep the executable, data folder, Mono runtime, Unity runtime files and [credits](../CREDITS.md) together. Exclude debugging symbols and folders marked `DoNotShip` or `DoNotShipWithIt` from the ZIP. Extract into a fresh folder and launch the extracted copy.

## Checks

- Check the studio card, title, controls, pause and retry. Listen to the forest and cave mix, recover after a death, grab the key and play again. Check controller prompts with a physical controller.
- For an automated check, use a **separate disposable copy** of the project. Copy [ReleaseSmoke.cs](../Tests/ReleaseSmoke.cs) into its Assets folder and build a second player. Run that player with `-batchmode -logFile smoke.log`. It mutes playback, advances the menus, probes the music mix, moves Fayo to the key and exits after replay. Require exit code 0, `FAYO SMOKE PASSED` and no failures or exceptions in the log. Check for any audio-device skip. Only package the original player.

The two streamed tracks are both 154.125 seconds long. They start together and crossfade with altitude between Y = −6 and Y = −24. In the editor, **F9** fades the music off and back on while keeping effects audible.
