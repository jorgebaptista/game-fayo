// In Main, enter Play Mode and run from the project root with Pipeline installed:
// unity command script eval --file Tests/Restart.cs
// Press a key at the first prompt to test input, or wait for both timeouts.
using UnityEngine;
using System.Linq;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

for (int cycle = 0; cycle < 2; cycle++)
{
    // Test a normal death, then an airborne death during the next spawn.
    float delay = cycle == 0 ? 3f : 0.8f;
    await Wait.Until(() => Time.timeSinceLevelLoad > delay, timeoutMs: 7000);
    var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
    if (cycle == 1 && player.GetComponent<Animator>().GetBool("Is Grounded"))
        throw new System.Exception("Expected to test death in mid-air.");
    player.TakeDamage(float.MaxValue);
    await Wait.Until(() => UnityEngine.Object.FindFirstObjectByType<GameOverScript>() != null, timeoutMs: 5000);
    var screen = UnityEngine.Object.FindFirstObjectByType<GameOverScript>();
    await Wait.Until(() => screen.GetComponentsInChildren<UnityEngine.UI.Text>()
        .Any(label => label.text.Contains("restart")), timeoutMs: 4000);
    await Wait.Until(() => player == null, timeoutMs: 12000);
    await Wait.Until(() => UnityEngine.Object.FindFirstObjectByType<PlayerScript>() != null, timeoutMs: 5000);
    if (Time.timeScale != 1f || UnityEngine.Object.FindFirstObjectByType<GameOverScript>() != null)
        throw new System.Exception("Restart left the game paused or the game-over screen visible.");
}
// Reload during the death animation, before it can show the game-over screen.
await Wait.Until(() => Time.timeSinceLevelLoad > 3f, timeoutMs: 6000);
var dying = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var previous = GameManager.instance;
bool failed = false;
Application.LogCallback check = (message, stack, type) =>
{
    if (type == LogType.Exception && stack.Contains("GameOver")) failed = true;
};
Application.logMessageReceived += check;
try
{
    dying.TakeDamage(float.MaxValue);
    await System.Threading.Tasks.Task.Delay(100);
    previous.RestartScene();
    await Wait.Until(() => !dying && GameManager.instance && GameManager.instance != previous,
        timeoutMs: 6000);
    if (failed || UnityEngine.Object.FindFirstObjectByType<GameOverScript>() != null)
        throw new System.Exception("Game over fired during a scene restart.");
}
finally
{
    Application.logMessageReceived -= check;
}
return "Two consecutive restarts and a reload during death passed.";
