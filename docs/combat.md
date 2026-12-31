# Scarf combat

Tap **Left Ctrl** for a quick strike. Tap again during the swing to chain into a second pose. Fayo remembers one press for up to 190 ms. Turning as you press chooses the direction. Each swing can hit each enemy once.

The first light swing keeps full running speed. During a chain of ground swings, movement drops to 80% on the second and 65% on subsequent swings. Leave 480 ms between attack starts to reset the chain. Try **Left Ctrl** in the air. The swipe keeps jump momentum and becomes available again on landing.

Use **Left Alt** on the ground for a heavy strike with longer reach. Start it as the enemy approaches. The scarf takes about 300 ms to connect, compared with about 95 ms for a light strike up close. Fayo plants both feet until the scarf retracts.

Crystal Critters have 50 HP. A light strike deals 25 damage on the ground or in the air. A heavy strike deals 50 damage. Queuing another attack leaves the current strike's damage unchanged.

In the Editor or a build with `FAYO_COMBAT_PREVIEW`, press **F7** on open ground to place a Crystal Critter ahead of Fayo. Take a short step toward it and tap **Left Ctrl** twice as it approaches. Press **F7** again for a new opponent and try one well-timed **Left Alt**. The shortcut is absent from regular builds.

For regression checks, run Main in Play Mode with Unity Pipeline and leave controls idle. Run `unity command script eval --file Tests/Combat.cs` to check attack timing, buffering, damage, aerial movement, reach, interruption and recovery. Run `Tests/Melee.cs` and `Tests/CombatMovement.cs` in separate fresh runs to check direction changes and movement during repeated strikes. Run `Tests/StrikeDamage.cs` to verify both attack types against fresh critters using the actual scarf colliders.
