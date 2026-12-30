// Start Main in Play Mode and leave the controls idle.
// unity command script eval --file Tests/Movement.cs
using UnityEngine;
using System.Linq;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var animator = player.GetComponent<Animator>();
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"),
    timeoutMs: 6000);
float floor = body.position.y;
float first = 0f, second = 0f, repeat = 0f, secondHeight = 0f;
// Let the frame that compiled this editor script finish before timing a press.
await System.Threading.Tasks.Task.Delay(100);
for (int i = 0; i < 3; i++)
{
    // Interrupt the initial takeoff with a second press, then jump on landing.
    if (i == 1)
        await Wait.Until(() => body.position.y > floor + 0.3f && !animator.GetBool("Is Grounded"), timeoutMs: 600);
    if (i == 2)
        await Wait.Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Land") &&
            Mathf.Abs(body.linearVelocity.y) < 0.01f, timeoutMs: 3000);
    float requested = Time.time;
    float takeoffY = body.position.y;
    animator.SetTrigger("Jump");
    float threshold = i == 1 ? 5.2f : 4f;
    await Wait.Until(() => body.linearVelocity.y > threshold, timeoutMs: 800, pollMs: 1);
    float delay = Time.time - requested;
    if (delay > 0.08f)
        throw new System.Exception($"Takeoff {i + 1} took {delay * 1000:F0} ms.");
    if (i == 0) first = delay;
    if (i == 1)
    {
        second = delay;
        await Wait.Until(() => body.linearVelocity.y <= 0f, timeoutMs: 1500);
        secondHeight = body.position.y - takeoffY;
        if (Mathf.Abs(secondHeight - 1.78f) > 0.12f)
            throw new System.Exception($"Unexpected double jump height {secondHeight}.");
    }
    if (i == 2) repeat = delay;
}

await Wait.Until(() => body.linearVelocity.y <= 0f, timeoutMs: 1500, pollMs: 1);
float apex = Time.fixedTime;
float height = body.position.y - floor;
if (Mathf.Abs(height - 1.22f) > 0.06f)
    throw new System.Exception($"Unexpected single jump height {height}.");
await Wait.Until(() => body.position.y <= floor + 0.02f, timeoutMs: 1200, pollMs: 1);
float descent = Time.fixedTime - apex;
if (descent < 0.39f || descent > 0.47f)
    throw new System.Exception($"Unexpected descent time {descent:F3} seconds.");
await Wait.Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 2000);

// From rest, dash forward, then press left and dash on the same frame.
var horizontal = typeof(PlayerScript).GetField("horizontal",
    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
var echoes = player.GetComponentsInChildren<SpriteRenderer>().Where(s => s.name == "Dash echo").ToArray();
if (echoes.Length != 3 || echoes.Any(s => s.enabled))
    throw new System.Exception("Unexpected dash trail before the first dash.");
float startX = body.position.x;
foreach (float direction in new[] { 1f, -1f })
{
    float before = body.position.x;
    float requested = Time.time;
    horizontal.SetValue(player, direction > 0f ? 0f : -1f);
    player.SendMessage("Dash");
    await Wait.Until(() => body.linearVelocity.x * direction > 10f, timeoutMs: 500, pollMs: 1);
    if (Time.time - requested > 0.08f) throw new System.Exception("Late dash.");
    float launchSpeed = body.linearVelocity.x * direction;
    await Wait.Until(() => (body.position.x - before) * direction > 2.1f, timeoutMs: 400, pollMs: 1);
    if (!echoes.Any(s => s.enabled && s.sprite))
        throw new System.Exception("No visible dash trail.");
    if (launchSpeed < 24f || body.linearVelocity.x * direction >= launchSpeed * 0.8f)
        throw new System.Exception("Expected a burst followed by deceleration.");
    await Wait.Until(() => Mathf.Abs(body.linearVelocity.x) < 0.1f, timeoutMs: 600);
    float distance = (body.position.x - before) * direction;
    if (Mathf.Abs(distance - 2.65f) > 0.1f)
        throw new System.Exception($"Unexpected dash distance {distance}.");
    await Wait.Until(() => Time.time - requested > 0.5f, timeoutMs: 1000);
    if (echoes.Any(s => s.enabled)) throw new System.Exception("Dash trail did not fade.");
}
if (Mathf.Abs(body.position.x - startX) > 0.1f)
    throw new System.Exception("Opposite dashes did not return to the start.");
return new { first, second, repeat, height, secondHeight, descent };
