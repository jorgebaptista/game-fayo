# Fayo art inventory

## In the game

The Crystal Cave object in Main references three paintings from `Assets/Sprites/Scenery/Crystal Cave` through `CaveLighting`. The placement, fading and pulsing are new.

| Artwork | Where to see it |
| --- | --- |
| `Lights/light_2layer_crystal.png` | Backdrop behind the upper chamber and the gaps around the lever room |
| `Lights/caveluz.png` | Blue light as Fayo descends and behind the lever |
| `lever/luzes_0002_Layer-1.png` | Two warm lights over the lever |

The existing `caveluz2` still marks the key. The butterflies still use the five original poses. Leaves, pollen, shadows and the double-jump strokes are new effects. The new lettering complements the original Resume, Restart and Quit paintings.

## Stopping

The existing Run → End state plays the six original poses in `Player/---temp/Fayo_Run_End.png` at 24 fps. This keeps the previous quarter-second duration. The clip changes only the sprite. Its transitions still accept movement, jump and dash without waiting for the last frame. Run `Tests/Stop.cs` to check the poses, stationary physics body and interruptions. Check the placement of the drawn feet visually as Fayo settles into Idle.

## Swing and landing

The first swing sheet supplies seven additional poses. Frame 15 closes the attachment without extending its duration. Frames 18 and 22 show Fayo letting go while the branch scarf retracts. Frames 23–26 show the landing dust and the scarf settling. These timings and the choice of poses are new.

On a direct release, the Swing state machine keeps the looping fall until ground contact. Touch down with the direction released to see the full quarter-second landing. Continuing to move, jumping or dashing can interrupt it. A double jump during the release switches to the regular jump path and its usual landing. Keep the swing landing's interrupts, double-jump reset and single sound cue in sync with the regular landing.

## Unused artwork

To reproduce the inventory, inspect dependencies of `Assets/Scenes/Main.unity` with `AssetDatabase.GetDependencies` and compare individual sprites against `EditorUtility.CollectDependencies` on the Main scene asset. Account for runtime loads from Resources, especially the menu textures. Static references show what Main can load, not which frames a particular playthrough reaches.

Eight PNGs outside Resources still have no dependency from Main.

| Location under `Assets/Sprites` | What remains |
| --- | --- |
| `Scenery/Forest/Stones` | `Stones_01.png` contains mossy rocks. |
| `Scenery/Crystal Cave/Crystals` | `Crystals_Far.png`, `assets_crystal.png` and `crystal_lighting5.png` are sheets of cave artwork. |
| `Scenery/Crystal Cave/Lights` | Layers 1, 3 and 4 of `light_*layer_crystal.png` remain available for other lighting treatments. |
| `Scenery/Crystal Cave` | `lever_crystal.png` is separate from the active lever. |

Three animation clips are also unlinked. `Fayo_Swing_Detach` and `Fayo_Swing_End` reference a retired sprite GUID from `Source/Fayo/Assets/--hook/swing normal.png` in commit `db15975`. That sheet survives in Git, but the original frame mapping is missing. `Scarf_Static` has empty sprite references.

Unity also reports 30 unreferenced slices on sheets still in use.

| Sheet | Zero-based frame numbers outside Main |
| --- | --- |
| Fayo_Jump | 0, 10–11 |
| Fayo_Swing | 16–17 |
| Fayo_Swing_02 | 0–15, 19–27 |

The remaining 27 spare swing slices duplicate drawings used from the other sheet. The retired sheet has the same final five drawings at 19–23.

The archived promotional images include a green forest, a red bridge and a masked figure in `scarf_switch.png`. They show possible art directions. No playable versions of those scenes were identified.

## Checks

With Unity Pipeline, start Main in Play Mode and run `unity command script eval --file Tests/VisualPolish.cs`. Start fresh for each additional script below and leave the controls idle.

| Script | Coverage |
| --- | --- |
| VisualPolish | Second jump, pause and fade, cave depth and lever pulse |
| ForestDrift | Fixed pool, motion, response to Fayo, pause and cave transition |
| ContactShadows | Actor placement, dash alignment, uneven support, water, pits and death |
| MenuLettering | Generated textures, caching and space for the selection marker |
| Stop | Running stop, reversal, jump and dash |
| SwingLanding | Actual crossings, landing, continued run, jump, dash and mid-release double jump |

Follow Fayo's rendered transform for visual alignment. The physics body can lead the interpolated sprite during a dash. Check the cave entrance in motion and compare the warm lever lights with the brighter key glow.
