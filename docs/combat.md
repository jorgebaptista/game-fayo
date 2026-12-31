# Scarf combat

Tap **Left Ctrl** for a quick strike. Tap again during the swing to chain into a second pose. Fayo remembers one press for up to 190 ms. Turning as you press chooses the direction. Each swing can hit each enemy once.

Try **Left Ctrl** in the air. The swipe keeps jump momentum and becomes available again on landing.

Use **Left Alt** on the ground for a heavy strike with longer reach. Start it as the enemy approaches. The scarf takes about 300 ms to connect, compared with about 95 ms for a light strike up close.

In the Editor or a build with `FAYO_COMBAT_PREVIEW`, press **F7** on open ground to place a Crystal Critter ahead of Fayo. Take a short step toward it and tap **Left Ctrl** twice as it approaches. Press **F7** again for a new opponent. The shortcut is absent from regular builds.

For regression checks, run Main in Play Mode with Unity Pipeline and leave controls idle. Run `unity command script eval --file Tests/Combat.cs` to check attack timing, buffering, aerial movement, reach, interruption and recovery. Run `Tests/Melee.cs` the same way after restarting Main to check direction changes.
