# Playing Fayo

[Back to Fayo](../README.md) · [Building the game](build.md) · [Play Mode checks](#play-mode-checks)

## Browser controls

Open [Fayo on itch.io](https://jorgebaptista.itch.io/fayo) in a desktop browser. Click inside the game for sound and keyboard focus. Use **J** for light strikes, **K** for heavy strikes and **P** to pause or resume. Escape may leave fullscreen. The other keyboard controls match Windows.

## Windows controls

| Action | Keyboard | Xbox | PlayStation |
| --- | --- | --- | --- |
| Move and steer | A / D or ← / → | Left stick | Left stick |
| Jump, then double jump | Space | A | × |
| Dash on the ground | Left Shift | LB | L1 |
| Light strike | Left Ctrl | X | □ |
| Heavy strike | Left Alt | Y | △ |
| Grab or push | E | B | ○ |
| Release a swing | Space or E | A or B | × or ○ |
| Pause or resume | Esc | Menu | Options |

Choose **How to Play** on the title or pause menu. The diagram and hints follow keyboard and gamepad input. Keyboard labels use Windows or Mac conventions according to the operating system. Click a tab or press **Left/Right** to preview any diagram. **Esc** or **Back** returns to the previous menu.

Unity identifies pads by the name the driver reports. A PlayStation pad presented as XInput uses Xbox prompts. Unknown models default to Xbox. The Windows editor checks cover simulated controller reports and Mac keyboard labels. Physical controllers and native macOS remain unverified.

## Crossing the river

At the tree with the purple scarf, hold **D** toward the water and tap **E** near the edge. Fayo can catch the branch from a run, a standstill or a jump. Steer with **A/D**. Press **Space** or tap **E** again as you swing up the far side to launch. You can jump once more in the air. Outside the branch's reach, **E** leaves movement alone.

At the river, a swing hint appears after four seconds standing still within reach. Once you catch the branch, it stays hidden for the rest of that run. The tree and lever also wait four seconds before offering help. A strike dismisses the tree hint.

## Menus, the ending and retries

The skippable opening shows Blue Deer, followed by the PlayStation win and the four laurels from the team’s 2018 promotional banner. Press **Enter** or **Space** on the title to play. Use **Esc** to pause or resume. Navigate with **W/S** or **Up/Down**, then confirm with **Enter** or **Space**. You can also click an option. Restart reloads the level. Main Menu discards the current run.

Fayo blinks occasionally at the title and nods once when you choose Play, then walks into the forest. Press **Enter**, **Space**, **Esc** or click to skip a sequence. The game clock stays frozen during playback. Restarts bypass the title and studio card.

In the cave, press **Grab** to push the lever and open the door. In the final chamber, approach the glowing key and press **Grab** again to pull it in with the scarf. A hint appears after three seconds in reach. Walking past the key leaves it in place. After the skippable close-up, **Demo Complete** offers Play Again, Main Menu and Quit.

After defeat or victory, press **R** to retry immediately or choose an option. A defeat retry starts at the most recent checkpoint you reached by landing on the far bank or at the cave entrance. Before the first checkpoint, you return to the start. Restart from Pause and replay after victory both start at the beginning. Neither results screen times out.

## Movement and combat

Move with **A/D** or the arrow keys. Press **Space** to jump and press it again in the air for a stronger second jump. Both takeoffs use the first frame of the animation. Fayo falls faster after the apex. The extra gravity only applies on the way down and leaves swinging unchanged.

Press **Left Shift** on the ground to dash in the held direction, or in the direction Fayo faces if no direction is held. The dash starts fast and slows over 0.14 seconds, covering about 2.65 units on open ground. Jump to interrupt it. The next dash is available 0.3 seconds after the last one started.

Two quick strikes or one well-timed heavy strike will defeat a Crystal Critter. You can also use a light strike in midair. See [scarf combat](combat.md) for reach, timing and damage.

## Gameplay effects

Changing rows or tabs plays a quiet grass rustle. A higher tone confirms a choice and a lower tone signals Back or Resume. The menu reuses three original footstep recordings on its own audio source, leaving the movement sound sequence intact.

The Audio Manager plays short effects on a separate 2D source so they can overlap footsteps and attacks. The seven clips in `Assets/Audio/Interact` below are edits of the team's recordings. Volumes can be adjusted independently in Main.

| Cue | Trigger | Original material |
| --- | --- | --- |
| EnemyHit / EnemyBreak | A surviving hit or a finishing blow | Tree fall and landing, with attack and fire-out textures on the break |
| PlayerHurt | Fayo takes damage | Landing, attack, tree fall and fire-out |
| Dash | The dash starts | Grass, fire-out and tree fall |
| ScarfCatch / SwingPass | The scarf connects, then passes quickly under the branch | Grass, tree fall and attack for the catch, ambient wind for the rush |
| CaveDoor | The lever opens the door | Tree fall, attack and fire-out |

## Music and movement audio in Main

[`LevelAmbience`](../Assets/Scripts/Managers/LevelAmbience.cs) starts the forest and cave loops together. As Fayo descends from Y = −6 to Y = −24, the wind drops and the cave theme replaces the forest theme. In the editor or a build with `FAYO_AUDIO_PREVIEW`, press **F9** to toggle music while checking the footstep mix.

The third grass contact uses `GrassStepMatched.wav`, a trimmed and equalized edit of `audio_char_stepsgrass03.wav`. Keep its onset and bass close to the first two takes when adjusting the mix.

Fayo starts with grass sounds for steps, takeoffs and landings. The Audio Manager's **Melodic Movement Range** fades in the original tonal effects from world X = 16 to X = 176 near the cave lever. Grass stays at 45% of its opening level at the end. Movement cues share the furthest mix reached. Backtracking keeps it and a restart clears it.

### One movement playtest

Run from idle, stop, reverse, jump, double jump, drop onto a platform and restart. The first step plays only on forward playback of the shared start and stop clip. Listen for two contacts per running loop and no extra step on release. The fall itself is silent until landing.

In the Editor or a player built with the `FAYO_AUDIO_PREVIEW` scripting define, **F1** selects grass, **F2** the midpoint, **F3** the cave, and **F4** returns to automatic progression. Overrides change the next cue without teleporting the player. A scene restart restores automatic progression. Normal builds omit the shortcuts.

## Play Mode checks

Open [Main](../Assets/Scenes/Main.unity) and enter Play Mode. The editor starts directly in gameplay. To see the title, pause and choose **Main Menu**. In the editor and builds with `FAYO_SWING_PREVIEW`, **F5** restarts at the crossing and keeps retries there. **F6** restarts at the beginning. Normal builds omit these shortcuts.

With Unity Pipeline installed, start a fresh Play Mode session for each [test script](../Tests) and leave the controls idle. From the project root, substitute the desired filename in this command.

```sh
unity command script eval --file Tests/Movement.cs
```

| Scripts | What to check |
| --- | --- |
| `Movement.cs` | Takeoff timing, jump heights, descent, jumping on landing, dash range, speed and trail |
| `Swing.cs`, `SwingCamera.cs`, `SwingLanding.cs` | Catch, both release directions, framing, landing and repeated attempts |
| `InputDevices.cs`, `Controls.cs`, `Hints.cs` | Device selection, bindings, diagrams and delayed prompts |
| `Menus.cs`, `MenuAudio.cs`, `Restart.cs`, `Checkpoints.cs` | Menu actions, sound cues, restarts and safe landings |
| `KeyEnding.cs` | Key pickup, ending and replay |
| `Ambience.cs`, `GameplayAudio.cs`, `PlayerAudio.cs` | Background sound, lever, combat through defeat, movement mix and reset |

See the [art inventory and visual checks](visuals.md) for lighting, shadows, movement poses and lettering, and [combat checks](combat.md) for scarf collisions and damage.
