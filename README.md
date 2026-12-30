# game-fayo
Fayo game

## Movement audio in Main

Fayo starts with grass sounds for steps, takeoffs and landings. The Audio Manager's **Melodic Movement Range** fades in the original tonal effects from world X = 16 to X = 176 near the cave lever. Grass stays at 45% of its opening level at the end. Movement cues share the furthest mix reached. Backtracking keeps it and a restart clears it.

### One movement playtest

Run from idle, stop, reverse, jump, double jump, drop onto a platform and restart. The first step plays only on forward playback of the shared start and stop clip. Listen for two contacts per running loop and no extra step on release. The fall itself is silent until landing.

In the Editor or a player built with the `FAYO_AUDIO_PREVIEW` scripting define, **F1** selects grass, **F2** the midpoint, **F3** the cave, and **F4** returns to automatic progression. Overrides change the next cue without teleporting the player. A scene restart restores automatic progression. Normal builds omit the shortcuts.

With Unity Pipeline installed, enter Play Mode in Main and run `unity command script eval --file Tests/PlayerAudio.cs` from the project root without touching the controls. This checks the cues at several positions and restarts the scene.
