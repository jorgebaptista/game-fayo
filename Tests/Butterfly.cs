// Enter Play Mode in Main and run from the project root:
// unity command script eval --file Tests/Butterfly.cs
using UnityEngine;
using System.Linq;

if (!Application.isPlaying ||
    UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var butterfly = UnityEngine.Object.FindObjectsByType<Butterfly>(FindObjectsSortMode.None)
    .OrderBy(b => b.transform.position.x).FirstOrDefault();
if (!butterfly)
    throw new System.Exception("Place one Butterfly in Main and assign its frames.");

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
if (!player)
    throw new System.Exception("Player was not found.");

var body = player.GetComponent<Rigidbody2D>();
var renderer = butterfly.GetComponent<SpriteRenderer>();
if (!renderer || renderer.sprite == null)
    throw new System.Exception("Butterfly needs a SpriteRenderer and an assigned frame.");

await Wait.Until(() => Time.timeSinceLevelLoad > 3f, timeoutMs: 6000);
var original = body.position;
var home = butterfly.transform.position;

try
{
    body.position = new Vector2(home.x - 0.6f, body.position.y);
    body.linearVelocity = Vector2.zero;
    await Wait.Until(() =>
        Vector2.Distance(butterfly.transform.position, home) > 0.5f &&
        butterfly.transform.position.y > home.y + 0.2f,
        timeoutMs: 2000, pollMs: 1);

    var firstSprite = renderer.sprite;
    await Wait.Until(() => renderer.sprite != firstSprite,
        timeoutMs: 1000, pollMs: 1);

    await Wait.Until(() => butterfly.transform.position.x > home.x + 1.6f,
        timeoutMs: 2000, pollMs: 1);
    await System.Threading.Tasks.Task.Delay(900);
    if (butterfly.transform.position.x < home.x + 1.6f)
        throw new System.Exception("Butterfly returned while the player was still nearby.");

    body.position = original;
    body.linearVelocity = Vector2.zero;
    await Wait.Until(() =>
        Mathf.Abs(butterfly.transform.position.x - home.x) < 0.03f &&
        Mathf.Abs(butterfly.transform.position.y - home.y) < 0.13f,
        timeoutMs: 4000, pollMs: 1);
}
finally
{
    body.position = original;
    body.linearVelocity = Vector2.zero;
}

if (butterfly.GetComponent<Rigidbody2D>() || butterfly.GetComponent<Collider2D>())
    throw new System.Exception("Butterfly unexpectedly has physics.");

return "Butterfly arc, wing change and return passed.";
