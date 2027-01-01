# Fayo art inventory

## In the game

The Crystal Cave object in Main references three paintings from `Assets/Sprites/Scenery/Crystal Cave` through `CaveLighting`. The placement, fading and pulsing are new.

| Artwork | Where to see it |
| --- | --- |
| `Lights/light_2layer_crystal.png` | Backdrop behind the upper chamber and the gaps around the lever room |
| `Lights/caveluz.png` | Blue light as Fayo descends and behind the lever |
| `lever/luzes_0002_Layer-1.png` | Two warm lights over the lever |

The existing `caveluz2` still marks the key. The butterflies still use the five original poses. Leaves, pollen, shadows and the double-jump strokes are new effects. The new lettering complements the original Resume, Restart and Quit paintings.

## Unused artwork

To reproduce the inventory, inspect dependencies of `Assets/Scenes/Main.unity` with `AssetDatabase.GetDependencies` and compare individual sprites against `EditorUtility.CollectDependencies` on the Main scene asset. Account for runtime loads from Resources, especially the menu textures. Static references show what Main can load, not which frames a particular playthrough reaches.

Nine PNGs outside Resources still have no dependency from Main.

| Location under `Assets/Sprites` | What remains |
| --- | --- |
| `Player/---temp` | `Fayo_Run_End.png` has six sliced poses. A short stop animation could cancel immediately on input. |
| `Scenery/Forest/Stones` | `Stones_01.png` contains mossy rocks. |
| `Scenery/Crystal Cave/Crystals` | `Crystals_Far.png`, `assets_crystal.png` and `crystal_lighting5.png` are sheets of cave artwork. |
| `Scenery/Crystal Cave/Lights` | Layers 1, 3 and 4 of `light_*layer_crystal.png` remain available for other lighting treatments. |
| `Scenery/Crystal Cave` | `lever_crystal.png` is separate from the active lever. |

Three animation clips are also unlinked. `Fayo_Swing_Detach` and `Fayo_Swing_End` reference a retired sprite GUID from `Source/Fayo/Assets/--hook/swing normal.png` in commit `db15975`. That sheet survives in Git, but the original frame mapping is missing. `Scarf_Static` has empty sprite references.

Unity also reports 37 unreferenced slices on sheets still in use. These are potential alternative poses, some of which look similar.

| Sheet | Zero-based frame numbers outside Main |
| --- | --- |
| Fayo_Jump | 0, 10–11 |
| Fayo_Swing | 15–18, 22–26 |
| Fayo_Swing_02 | 0–15, 19–27 |

The archived promotional images include a green forest, a red bridge and a masked figure in `scarf_switch.png`. They show possible art directions. No playable versions of those scenes were identified.

## Checks

With Unity Pipeline, start Main in Play Mode and run `unity command script eval --file Tests/VisualPolish.cs`. Start fresh for each additional script below and leave the controls idle.

| Script | Coverage |
| --- | --- |
| VisualPolish | Second jump, pause and fade, cave depth and lever pulse |
| ForestDrift | Fixed pool, motion, response to Fayo, pause and cave transition |
| ContactShadows | Actor placement, dash alignment, uneven support, water, pits and death |
| MenuLettering | Generated textures, caching and space for the selection marker |

Follow Fayo's rendered transform for visual alignment. The physics body can lead the interpolated sprite during a dash. Check the cave entrance in motion and compare the warm lever lights with the brighter key glow.
