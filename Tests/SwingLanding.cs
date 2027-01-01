// Fresh Main Play Mode with idle controls. Cross the river without teleporting the landing.
using UnityEngine;
using System.Linq;
using System.Threading.Tasks;
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var joint = player.GetComponent<DistanceJoint2D>();
var animator = player.GetComponent<Animator>();
var sprite = player.GetComponent<SpriteRenderer>();
var branch = GameObject.Find("Branch").transform;
var horizontal = typeof(PlayerScript).GetField("horizontal",
    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
bool In(string state) => animator.GetCurrentAnimatorStateInfo(0).IsName(state);
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && In("Idle"), timeoutMs: 6500);
float floor = body.position.y;
async Task Cast()
{
    body.position = new Vector2(51.2f, floor);
    body.linearVelocity = Vector2.zero;
    await Wait.Until(() => Mathf.Abs(player.transform.position.x - 51.2f) < .05f &&
        animator.GetBool("Is Grounded") && In("Idle"), timeoutMs: 3200);
    await Task.Delay(350);
    player.SendMessage("TryGrabBranch");
    await Wait.Until(() => joint.enabled, timeoutMs: 600, pollMs: 1);
    // Simulate the ground probe grazing a bank while the scarf is still attached.
    await Wait.Until(() => In("Base Layer.Swing.Attach"), timeoutMs: 500, pollMs: 1);
    animator.SetBool("Is Grounded", true);
    animator.SetFloat("Vertical", 0f);
    animator.Update(.001f);
    if (!In("Base Layer.Swing.Attach") || !joint.enabled)
        throw new System.Exception("Fayo landed while still on the scarf.");
    await Wait.Until(() =>
    {
        horizontal.SetValue(player, 1f);
        return body.position.x > branch.position.x + 2.4f;
    }, timeoutMs: 2700, pollMs: 1);
    horizontal.SetValue(player, 0f);
    player.AttachToBranch(false);
}

var clips = animator.runtimeAnimatorController.animationClips;
var land = clips.Single(c => c.name == "Fayo_Swing_Land");
var release = clips.Single(c => c.name == "Fayo_Swing_Release");
if (!Mathf.Approximately(land.length, .25f) || land.events.Length != 1 ||
    land.events[0].functionName != "PlayLanding" || land.events[0].time != 0 ||
    !Mathf.Approximately(release.length, 1f / 6f) || release.events.Length != 0)
    throw new System.Exception("Unexpected swing timing or sound events.");

var timings = new System.Collections.Generic.Dictionary<string, float>();
foreach (var action in new[] { "idle", "run", "jump", "dash", "double" })
{
    await Cast();
    if (joint.enabled || body.linearVelocity.y < 4f)
        throw new System.Exception("Release did not launch immediately.");
    await Wait.Until(() => In("Base Layer.Swing.Start Fall"), timeoutMs: 500, pollMs: 1);
    float start = Time.time;
    if (action == "double")
    {
        animator.SetTrigger("Jump");
        await Wait.Until(() => In("Base Layer.Jump.Double Jump"), timeoutMs: 600, pollMs: 1);
        timings[action] = Time.time - start;
        await Wait.Until(() => In("Base Layer.Jump.Land"), timeoutMs: 3500, pollMs: 1);
    }
    else if (action == "run")
    {
        float touchdown = -1f;
        await Wait.Until(() =>
        {
            horizontal.SetValue(player, 1f);
            if (animator.GetBool("Is Grounded") && touchdown < 0f) touchdown = Time.time;
            return In("Base Layer.Run.Run") && body.linearVelocity.x > 4f;
        }, timeoutMs: 3200, pollMs: 1);
        horizontal.SetValue(player, 0f);
        if (touchdown < 0 || body.position.x < 64f) throw new System.Exception("Missed the far bank.");
        timings[action] = Time.time - touchdown;
    }
    else
    {
        await Wait.Until(() => In("Base Layer.Swing.Land"), timeoutMs: 3000, pollMs: 1);
        if (body.position.x < 64f || !animator.GetBool("Is Grounded"))
            throw new System.Exception("Landing before the far bank.");
        start = Time.time;
        if (action == "idle")
        {
            var poses = new System.Collections.Generic.List<string>();
            await Wait.Until(() =>
            {
                if (!In("Base Layer.Swing.Land")) return true;
                if (!poses.Contains(sprite.sprite.name)) poses.Add(sprite.sprite.name);
                return false;
            }, timeoutMs: 800, pollMs: 1);
            if (!In("Idle") || Mathf.Abs(body.linearVelocity.x) > .01f ||
                !poses.SequenceEqual(Enumerable.Range(23, 4).Select(i => "Fayo_Swing_" + i)))
                throw new System.Exception("Unexpected swing recovery: " + string.Join(", ", poses));
        }
        else
        {
            if (action == "jump") animator.SetTrigger("Jump");
            else player.SendMessage("Dash");
            await Wait.Until(() => !In("Base Layer.Swing.Land") &&
                (action == "jump" ? body.linearVelocity.y > 4f : body.linearVelocity.x > 10f),
                timeoutMs: 600, pollMs: 1);
            timings[action] = Time.time - start;
        }
    }
    await Wait.Until(() => In("Idle") && animator.GetBool("Is Grounded"), timeoutMs: 3500);
}
if (timings.Values.Any(seconds => seconds > .08f))
    throw new System.Exception("Slow swing interruption: " + string.Join(", ", timings));
return new { run = timings["run"], jump = timings["jump"], dash = timings["dash"], doubleJump = timings["double"] };
