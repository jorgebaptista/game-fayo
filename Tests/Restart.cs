// In Main, enter Play Mode and run from the project root with Pipeline installed:
// unity command script eval --file Tests/Restart.cs
// Leave controls idle. Confirm the default retry option programmatically.
using UnityEngine;
using Menu = UIManagerScript.Menu;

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
    var screen = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
    await Wait.Until(() => screen.Current == Menu.Defeat, timeoutMs: 5000);
    if (Time.timeScale != 0f || !GameManager.instance.BlocksInput)
        throw new System.Exception("Death did not freeze gameplay.");
    screen.Confirm();
    await Wait.Until(() => player == null, timeoutMs: 5000);
    await Wait.Until(() => UnityEngine.Object.FindFirstObjectByType<PlayerScript>() != null, timeoutMs: 5000);
    if (Time.timeScale != 1f || UnityEngine.Object.FindFirstObjectByType<UIManagerScript>().Current != Menu.Playing)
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
    if (failed || Time.timeScale != 1f || UnityEngine.Object.FindFirstObjectByType<UIManagerScript>().Current != Menu.Playing)
        throw new System.Exception("Game over fired during a scene restart.");
}
finally
{
    Application.logMessageReceived -= check;
}
return "Two consecutive restarts and a reload during death passed.";
