// Start Main in Play Mode and leave the controls idle.
// unity command script eval --file Tests/ContactShadows.cs
using UnityEngine;
using System.Linq;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var enemies = UnityEngine.Object.FindObjectsByType<EnemyScript>(FindObjectsSortMode.None);
if (!player || enemies.Length == 0) throw new System.Exception("Missing Fayo or Crystal Critters.");
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && player.GetComponent<Animator>().GetBool("Is Grounded"),
    timeoutMs: 6000);

var actors = enemies.Cast<Component>().Append(player);
foreach (var actor in actors)
{
    var shadow = actor.GetComponentsInChildren<ContactShadow>().Single();
    var ink = shadow.GetComponent<SpriteRenderer>();
    var sprite = actor.GetComponent<SpriteRenderer>();
    if (!ink.enabled || !ink.sprite || ink.color.a <= 0f || ink.color.a > .35f ||
        ink.sortingLayerID != sprite.sortingLayerID || ink.sortingOrder >= sprite.sortingOrder ||
        shadow.GetComponent<Collider2D>() || shadow.GetComponent<Rigidbody2D>())
        throw new System.Exception($"Invalid contact shadow on {actor.name}.");
    var floor = Physics2D.Raycast(actor.transform.position, Vector2.down, 2f, LayerMask.GetMask("Ground"));
    if (!floor || Mathf.Abs(floor.point.y - shadow.transform.position.y) > .06f)
        throw new System.Exception($"Shadow detached from the ground on {actor.name}.");
}

// At dash speed the interpolated sprite can trail the physics body by half a unit.
var feet = player.GetComponent<CircleCollider2D>();
var shade = player.GetComponentInChildren<ContactShadow>().GetComponent<SpriteRenderer>();
float startX = player.transform.position.x;
float maxError = 0;
int samples = 0;
// Slow the game clock to sample multiple rendered frames even in a background Editor.
float scale = Time.timeScale;
try
{
    Time.timeScale = .25f;
    player.SendMessage("Dash");
    await Wait.Until(() =>
    {
        float travel = Mathf.Abs(player.transform.position.x - startX);
        if (travel > .05f && shade.enabled)
        {
            float error = Mathf.Abs(shade.transform.position.x - feet.transform.TransformPoint(feet.offset).x);
            maxError = Mathf.Max(maxError, error);
            samples++;
        }
        return travel > 2.2f;
    }, timeoutMs: 2000, pollMs: 1);
}
finally { Time.timeScale = scale; }
if (samples < 2 || maxError > .01f)
    throw new System.Exception($"Shadow drifted {maxError} during dash ({samples} samples).");

var platform = new GameObject("Shadow test platform");
var clone = UnityEngine.Object.Instantiate(enemies[0], new Vector3(0, 1000, 0), Quaternion.identity);
try
{
    platform.layer = LayerMask.NameToLayer("Ground");
    platform.transform.position = new Vector3(0, 998.75f, 0);
    var surface = platform.AddComponent<BoxCollider2D>();
    surface.size = new Vector2(3f, 1f);
    var ink = clone.GetComponentsInChildren<ContactShadow>().Single().GetComponent<SpriteRenderer>();
    await Wait.Until(() => ink.enabled, timeoutMs: 2000);
    surface.size = new Vector2(.6f, 1f);
    await Wait.Until(() => !ink.enabled, timeoutMs: 2000);
    surface.size = new Vector2(3f, 1f);
    platform.layer = LayerMask.NameToLayer("Water");
    int frame = Time.frameCount;
    await Wait.Until(() => Time.frameCount > frame + 2, timeoutMs: 2000);
    if (ink.enabled) throw new System.Exception("Shadow on water.");
    platform.layer = LayerMask.NameToLayer("Ground");
    await Wait.Until(() => ink.enabled, timeoutMs: 2000);
    platform.SetActive(false);
    await Wait.Until(() => !ink.enabled, timeoutMs: 2000);
    platform.SetActive(true);
    await Wait.Until(() => ink.enabled, timeoutMs: 2000);
    clone.SendMessage("Die");
    await Wait.Until(() => !ink.enabled, timeoutMs: 2000);
}
finally
{
    UnityEngine.Object.Destroy(clone.gameObject);
    UnityEngine.Object.Destroy(platform);
}
return $"Shadows passed for Fayo and {enemies.Length} critters, ledges, water, pits and death. Max dash error {maxError}.";
