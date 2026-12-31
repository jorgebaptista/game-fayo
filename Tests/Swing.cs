// Start Main in Play Mode, leave the controls idle and run
// unity command script eval --file Tests/Swing.cs
using UnityEngine;
using System.Linq;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var joint = player.GetComponent<DistanceJoint2D>();
var animator = player.GetComponent<Animator>();
var branch = GameObject.Find("Branch").GetComponent<Rigidbody2D>();
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && animator.GetBool("Is Grounded"), timeoutMs: 6000);
var floor = body.position.y;
var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
var manager = UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>();
var sounds = (Sound[])typeof(AudioManagerScript).GetField("sounds", flags).GetValue(manager);
var tones = sounds.Single(sound => sound.name == "MelodicJump");
var cursor = typeof(Sound).GetField("nextVariation", flags);
var grab = typeof(PlayerScript).GetMethod("TryGrabBranch", flags);
if (grab == null) throw new System.Exception("No branch acquisition on press.");
grab.Invoke(player, null);
if (joint.enabled || player.BranchCollider || body.linearVelocity.y > 0.1f)
    throw new System.Exception("An out-of-range grab interrupted movement.");

// Reuse the same scarf and player across casts, including a return arc.
foreach (string attempt in new[] { "ground", "rising", "falling", "return" })
{
    body.position = new Vector2(51.2f, floor);
    body.linearVelocity = Vector2.zero;
    // Audio reads the interpolated transform, which can trail the body after teleporting.
    await Wait.Until(() => Mathf.Abs(player.transform.position.x - 51.2f) < 0.05f &&
        animator.GetBool("Is Grounded") && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 3000);
    if (attempt == "rising" || attempt == "falling")
    {
        animator.SetTrigger("Jump");
        await Wait.Until(() => body.position.y > floor + 0.6f, timeoutMs: 700);
        if (attempt == "falling")
            await Wait.Until(() => body.linearVelocity.y < -1f, timeoutMs: 800);
    }
    int beforeCast = (int)cursor.GetValue(tones);
    float start = Time.time;
    grab.Invoke(player, null);
    await Wait.Until(() => joint.enabled, timeoutMs: 600, pollMs: 1);
    if (joint.connectedBody != branch || Time.time - start > 0.18f)
        throw new System.Exception("Branch catch missed its timing window.");
    await Wait.Until(() => body.position.x > branch.position.x, timeoutMs: 2200, pollMs: 1);
    if (!animator.GetCurrentAnimatorClipInfo(0).Any(clip => clip.clip.name.Contains("Swing")))
        throw new System.Exception("Player left the swing animation while still attached.");
    if (body.linearVelocity.x < 3f) throw new System.Exception("No forward swing from rest.");
    int beforeRelease = (int)cursor.GetValue(tones);
    bool groundCast = attempt == "ground" || attempt == "return";
    if ((beforeRelease != beforeCast) != groundCast)
        throw new System.Exception($"Expected one takeoff sound only on ground casts, failed on {attempt}.");
    float direction = attempt == "return" ? -1f : 1f;
    if (direction < 0f)
        await Wait.Until(() => body.position.x < branch.position.x && body.linearVelocity.x < -3f,
            timeoutMs: 4400, pollMs: 1);
    player.AttachToBranch(false);
    if ((int)cursor.GetValue(tones) == beforeRelease)
        throw new System.Exception("Missing release sound.");
    if (joint.enabled || joint.connectedBody || player.BranchCollider ||
        body.linearVelocity.x * direction < 3f || body.linearVelocity.y < 4f)
        throw new System.Exception("Release lost momentum or left a connection behind.");
    // Put the player back over solid ground after checking the launch.
    body.position = new Vector2(46f, floor + 0.7f);
    body.linearVelocity = Vector2.zero;
    await Wait.Until(() => animator.GetBool("Is Grounded") && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 3200);
    if (player.GetComponents<Collider2D>().Any(c => !c.enabled))
        throw new System.Exception("Landing did not restore player collisions.");
}
return "Miss, ground and air grabs, both release directions and landing passed.";
