// Start Main in the forest with idle controls.
// unity command script eval --file Tests/ForestDrift.cs
using UnityEngine;
using System.Linq;
using System.Reflection;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var drift = UnityEngine.Object.FindFirstObjectByType<ForestDrift>();
if (!drift || !drift.GetComponent<LevelAmbience>())
    throw new System.Exception("Expected ForestDrift on the LevelAmbience owner.");
await Wait.Until(() => Time.timeSinceLevelLoad > 3f && Time.timeScale > 0f, timeoutMs: 6000);
var sprites = drift.GetComponentsInChildren<SpriteRenderer>()
    .Where(r => r.name.StartsWith("Drift ")).ToArray();
var leaves = sprites.Where(r => r.name == "Drift leaf").ToArray();
var dust = sprites.Except(leaves).ToArray();
if (leaves.Length != 3 || dust.Length != 18 ||
    sprites.Any(r => !r.sprite || r.GetComponent<Collider2D>() || r.GetComponent<Rigidbody2D>()))
    throw new System.Exception("Unexpected drift pool or physics.");
var blade = leaves[0].transform;
var start = blade.position;
await Wait.Until(() => blade.position.y < start.y - 0.02f, timeoutMs: 1500);

var scale = Time.timeScale;
try
{
    Time.timeScale = 0f;
    await Wait.Until(() => Time.deltaTime == 0f, timeoutMs: 1500);
    var frozen = sprites.Select(r => r.transform.localToWorldMatrix).ToArray();
    await System.Threading.Tasks.Task.Delay(160);
    if (!sprites.Select(r => r.transform.localToWorldMatrix).SequenceEqual(frozen))
        throw new System.Exception("Drift moved during pause.");
}
finally
{
    Time.timeScale = scale;
}

// Probe the pooled sprites synchronously without moving the real camera or player.
var step = typeof(ForestDrift).GetMethod("Drift", BindingFlags.Instance | BindingFlags.NonPublic);
var camera = Camera.main;
Vector2 center = camera.transform.position;
var span = 2f * camera.orthographicSize * new Vector2(camera.aspect, 1f) + Vector2.one * 2f;
var far = center + Vector2.right * 100f;
var mote = dust.OrderBy(r => Vector2.Distance(r.transform.position, center)).First();
var anchor = mote.transform.position;
try
{
    step.Invoke(drift, new object[] { center + Vector2.right, span, far, Vector2.zero, 0f });
    if (mote.transform.position != anchor || mote.color.r <= mote.color.b)
        throw new System.Exception("Forest pollen followed the camera or lost its warm tint.");

    // At rest even the fastest leaf moves horizontally by less than 0.01 in 10 ms.
    var before = blade.position;
    step.Invoke(drift, new object[] { center, span, (Vector2)before, Vector2.right * 3f, 0.01f });
    if (blade.position.x - before.x <= 0.01f)
        throw new System.Exception("Nearby leaf did not stir.");

    var cave = new Vector2(center.x + 70f, -32f);
    step.Invoke(drift, new object[] { cave, span, far, Vector2.zero, 0f });
    if (leaves.Any(r => r.color.a > 0f) ||
        dust.Any(r => r.color.b <= r.color.r || r.color.a <= 0f || r.color.a > 0.37f) ||
        sprites.Any(r => Mathf.Abs(r.transform.position.x - cave.x) > span.x / 2f ||
                         Mathf.Abs(r.transform.position.y - cave.y) > span.y / 2f))
        throw new System.Exception("Expected only faint cool dust across the cave view.");
}
finally
{
    step.Invoke(drift, new object[] { center, span, far, Vector2.zero, 0f });
}
return "Forest drift, pause, world anchoring, leaf reaction and cave recycling passed.";
