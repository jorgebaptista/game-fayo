# Fayo

Fayo is a hand-drawn platformer where a scarf doubles as a grappling hook and a weapon. Cross the river, open the cave door and find the key.

Team Fayo won **Best Children’s Game** (Melhor Jogo Infantil) and received a **Best Game** nomination at the 2018 PlayStation Talents awards in Portugal. [Full results at PróximoNível](https://proximonivel.pt/keo-vence-os-premios-playstation-talents-em-portugal/) · [2018 awards ceremony and winners](https://canoticias.pt/premios-playstation-2018-gala-completa-playstation/)

## Visuals

Leaves and pollen stir as Fayo passes. Blue motes take over underground, where the original cave artwork lights the descent and lever room. Look for a white flourish on the second jump and soft shadows under Fayo and the Crystal Critters. The new menu lettering follows the painted buttons.

See the [art inventory and visual checks](docs/visuals.md) for the recovered artwork and unused poses. Run `Tests/ContactShadows.cs`, `Tests/ForestDrift.cs`, `Tests/MenuLettering.cs` and `Tests/VisualPolish.cs` in separate fresh runs of Main.

## Menus and retries

Choose **How to Play** on the title or pause menu. The diagram and hints follow keyboard and gamepad input. Keyboard labels use Windows or Mac conventions according to the operating system. Click a tab or press **Left/Right** to preview any diagram. **Esc** or **Back** returns to the previous menu.

On Windows, move with the left stick. Jump with **A / ×**, use **X / □** for a light attack and **Y / △** for a heavy attack, grab with **B / ○** and dash with **LB / L1**. Press **Menu / Options** to pause. Unity identifies pads by the name the driver reports. A PlayStation pad presented as XInput uses Xbox prompts. Unknown models default to Xbox. Mac keyboard labels and simulated controller reports have been checked in the Windows editor. Native macOS and physical controllers still need playtesting.

At the river, a swing hint appears after four seconds standing still within reach. Once you catch the branch, it stays hidden for the rest of that run. The tree and lever also wait four seconds before offering help. A strike dismisses the tree hint.

Changing rows or tabs plays a quiet grass rustle. A higher tone confirms a choice and a lower tone signals Back or Resume. The menu reuses three original footstep recordings on its own audio source, leaving the movement sound sequence intact.

Run `Tests/InputDevices.cs`, `Tests/Controls.cs`, `Tests/MenuAudio.cs` and `Tests/Hints.cs` separately in fresh Main Play Mode sessions with Unity Pipeline to check device selection, bindings, menus, sound cues and delayed prompts.

The skippable opening shows Blue Deer, followed by the PlayStation win and the four laurels from the team’s 2018 promotional banner. Press **Enter** or **Space** on the title to play. Use **Esc** to pause or resume. Navigate with **W/S** or **Up/Down**, then confirm with **Enter** or **Space**. You can also click an option. Restart reloads the level. Main Menu discards the current run.

Fayo blinks occasionally at the title and nods once when you choose Play, then walks into the forest. The 2018 trailer shows the walk before gameplay and the frontal scarf strike before the final logo. This version uses the strike when you collect the key. Press **Enter**, **Space**, **Esc** or click to skip a sequence. The game clock stays frozen during playback. Restarts bypass the title and studio card.

In the final chamber, approach the glowing key and press **Grab** (**E**, **B** or **○**) to pull it in with the scarf. A hint appears after three seconds in reach. Walking past the key leaves it in place. After the skippable close-up, **Demo Complete** offers Play Again, Main Menu and Quit.

After defeat or victory, press **R** to retry immediately or choose an option. After defeat, you return to your last safe landing on the far bank or at the cave entrance. Restart from Pause and replay after victory both start at the beginning. Neither results screen times out.

Run `Tests/KeyEnding.cs`, `Tests/Ambience.cs` and `Tests/Menus.cs` in separate fresh runs of Main to verify the pickup, sound, ending and replay.

Unity Editor Play Mode starts directly in Main. To see the title, pause and choose Main Menu. With Unity Pipeline installed, run `unity command script eval --file Tests/Menus.cs` and `unity command script eval --file Tests/Restart.cs` in separate fresh runs of Main. Leave the controls idle.

## Movement controls

Move with **A/D** or the arrow keys. Press **Space** to jump and press it again in the air for a stronger second jump. Both takeoffs use the first frame of the animation. Fayo falls faster after the apex. The extra gravity only applies on the way down and leaves swinging unchanged.

Press **Left Shift** on the ground to dash in the held direction, or in the direction Fayo faces if no direction is held. The dash starts fast and slows over 0.14 seconds, covering about 2.65 units on open ground. Jump to interrupt it. The next dash is available 0.3 seconds after the last one started.

For a regression check, start Main in Play Mode with Unity Pipeline installed and run `unity command script eval --file Tests/Movement.cs` from the project root. Leave the controls idle. The test checks takeoff timing, jump heights, descent time, jumping again on landing, dash speed and range in both directions, and the fading trail.

## Scarf swing

At the tree with the purple scarf, hold **D** toward the water and tap **E** near the edge. Fayo can catch the branch from a run, a standstill or a jump. Steer with **A/D**. Press **Space** or tap **E** again as you swing up the far side to launch. You can jump once more in the air. Outside the branch's reach, **E** leaves movement alone. It still operates the lever in the lever room.

In the Editor and builds with `FAYO_SWING_PREVIEW`, **F5** restarts at the crossing and keeps retries there. **F6** restarts at the beginning. Normal builds omit these shortcuts.

To check the catch, both release directions and repeat attempts, start Main in Play Mode and run `unity command script eval --file Tests/Swing.cs` with the controls idle.

## Gameplay effects

The Audio Manager plays short effects on a separate 2D source so they can overlap footsteps and attacks. The seven clips in `Assets/Audio/Interact` below are edits of the team's recordings. Volumes can be adjusted independently in Main.

| Cue | Trigger | Original material |
| --- | --- | --- |
| EnemyHit / EnemyBreak | A surviving hit or a finishing blow | Tree fall and landing, with attack and fire-out textures on the break |
| PlayerHurt | Fayo takes damage | Landing, attack, tree fall and fire-out |
| Dash | The dash starts | Grass, fire-out and tree fall |
| ScarfCatch / SwingPass | The scarf connects, then passes quickly under the branch | Grass, tree fall and attack for the catch, ambient wind for the rush |
| CaveDoor | The lever opens the door | Tree fall, attack and fire-out |

In a fresh Main Play Mode session, run `unity command script eval --file Tests/GameplayAudio.cs` with controls idle. The test exercises the lever and combat through defeat. Restart Main afterwards.

## Movement audio in Main

The third grass contact uses `GrassStepMatched.wav`, a trimmed and equalized edit of `audio_char_stepsgrass03.wav`. Keep its onset and bass close to the first two takes when adjusting the mix.

Fayo starts with grass sounds for steps, takeoffs and landings. The Audio Manager's **Melodic Movement Range** fades in the original tonal effects from world X = 16 to X = 176 near the cave lever. Grass stays at 45% of its opening level at the end. Movement cues share the furthest mix reached. Backtracking keeps it and a restart clears it.

### One movement playtest

Run from idle, stop, reverse, jump, double jump, drop onto a platform and restart. The first step plays only on forward playback of the shared start and stop clip. Listen for two contacts per running loop and no extra step on release. The fall itself is silent until landing.

In the Editor or a player built with the `FAYO_AUDIO_PREVIEW` scripting define, **F1** selects grass, **F2** the midpoint, **F3** the cave, and **F4** returns to automatic progression. Overrides change the next cue without teleporting the player. A scene restart restores automatic progression. Normal builds omit the shortcuts.

With Unity Pipeline installed, enter Play Mode in Main and run `unity command script eval --file Tests/PlayerAudio.cs` from the project root without touching the controls. This checks the cues at several positions and restarts the scene.
