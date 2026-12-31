// Start Main in Play Mode with idle controls, then run
// unity command script eval --file Tests/SwingCamera.cs
using UnityEngine;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var camera = Camera.main;
var tree = GameObject.Find("Tree Swing").GetComponent<SpriteRenderer>();
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var joint = player.GetComponent<DistanceJoint2D>();
var branch = GameObject.Find("Branch").transform;
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && player.GetComponent<Animator>().GetBool("Is Grounded"), timeoutMs: 6000);
body.position = new Vector2(51.2f, body.position.y);
await Wait.Until(() => Mathf.Abs(camera.transform.position.x - body.position.x) < 0.05f, timeoutMs: 3000);
float low = camera.transform.position.y;
player.SendMessage("TryGrabBranch");
await Wait.Until(() => joint.enabled, timeoutMs: 700);
// Hold the joint at the high end of its arc until the camera settles.
var constraints = body.constraints;
body.constraints = RigidbodyConstraints2D.FreezeAll;
try
{
    body.position = (Vector2)branch.position + Vector2.right * joint.distance;
    await System.Threading.Tasks.Task.Delay(1100);
    if (camera.transform.position.y > low + 0.15f)
        throw new System.Exception("Camera should hold steady up to branch height.");
    if (Mathf.Abs(camera.transform.position.x - body.position.x) > 0.1f)
        throw new System.Exception("Horizontal follow stopped on the swing.");
    body.position = (Vector2)branch.position + new Vector2(0.955f, 0.296f) * joint.distance;
    await System.Threading.Tasks.Task.Delay(900);
    float peak = camera.transform.position.y;
    if (peak > low + 0.86f || peak + camera.orthographicSize < body.position.y + 1.35f)
        throw new System.Exception($"High arc exceeded its cap or clipped Fayo at {peak:F2}.");
    body.position = (Vector2)branch.position + Vector2.right * joint.distance;
    await System.Threading.Tasks.Task.Delay(900);
}
finally
{
    body.constraints = constraints;
}
player.AttachToBranch(false);
await Wait.Until(() => body.linearVelocity.y <= 0f, timeoutMs: 1400, pollMs: 1);
float top = camera.transform.position.y + camera.orthographicSize;
if (top >= tree.bounds.max.y || top < body.position.y + 1.2f)
    throw new System.Exception($"High release clipping. View top {top}, tree top {tree.bounds.max.y}, player {body.position.y}.");
return new { low, top, treeTop = tree.bounds.max.y, apex = body.position.y };
