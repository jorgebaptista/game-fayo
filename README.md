# game-fayo
Fayo game

## Footsteps in Main

Fayo starts with grass footsteps. The Audio Manager's **Melodic Step Range** controls the fade by world X position. After X = 16, six original melodic effects rotate over the three grass sounds. By X = 176 near the cave lever, the tones reach full gain and grass stays at 45% of its opening level. Only grounded footfalls advance the mix. It holds when Fayo turns back and resets on scene reload.

The start and stop animations share a clip. Its first footstep should play only in the forward direction. From idle, hold **D** for a second, release, then repeat with **A**. Listen for an immediate step, two contacts per run loop and no extra step on release.

With Unity Pipeline installed, enter Play Mode in Main and run `unity command script eval --file Tests/PlayerAudio.cs` from the project root without touching the controls. The test checks the sounds, samples the mix at several positions and restarts the scene.
