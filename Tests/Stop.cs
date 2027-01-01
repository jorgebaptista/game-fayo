// Fresh Main Play Mode. Leave the controls idle.
using UnityEngine;
using System.Linq;
using System.Threading.Tasks;

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var animator = player.GetComponent<Animator>();
var sprite = player.GetComponent<SpriteRenderer>();
var horizontal = typeof(PlayerScript).GetField("horizontal",
    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
bool In(string state) => animator.GetCurrentAnimatorStateInfo(0).IsName(state);
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && In("Idle"), timeoutMs: 6500);
var clip = animator.runtimeAnimatorController.animationClips.Single(c => c.name == "Fayo_Run_End");
var binding = UnityEditor.AnimationUtility.GetObjectReferenceCurveBindings(clip).Single();
var keys = UnityEditor.AnimationUtility.GetObjectReferenceCurve(clip, binding);
if (binding.propertyName != "m_Sprite" || binding.path != "" || clip.events.Length != 0 ||
    UnityEditor.AnimationUtility.GetCurveBindings(clip).Length != 0 || !Mathf.Approximately(clip.length, .25f) ||
    !keys.Select(key => key.value.name).SequenceEqual(Enumerable.Range(0, 6).Select(i => "Fayo_Run_End_" + i)))
    throw new System.Exception("Expected six original poses, no movement curves or extra footsteps.");
await Task.Delay(150);

async Task Stop()
{
    await Wait.Until(() => In("Idle") && animator.GetBool("Is Grounded"), timeoutMs: 3500);
    // Feed the same axis field read by FixedUpdate, then let go after a real run.
    await Wait.Until(() =>
    {
        horizontal.SetValue(player, 1f);
        return In("Base Layer.Run.Run") && body.linearVelocity.x > 4f;
    }, timeoutMs: 1800, pollMs: 1);
    horizontal.SetValue(player, 0f);
    await Wait.Until(() => In("Base Layer.Run.End"), timeoutMs: 900, pollMs: 1);
    if (Mathf.Abs(body.linearVelocity.x) > .01f)
        throw new System.Exception("Fayo slid into the stop.");
}

await Stop();
float stoppedAt = body.position.x;
float start = Time.time;
var seen = new System.Collections.Generic.List<string>();
await Wait.Until(() =>
{
    if (!In("Base Layer.Run.End")) return true;
    if (!seen.Contains(sprite.sprite.name)) seen.Add(sprite.sprite.name);
    return false;
}, timeoutMs: 800, pollMs: 1);
float duration = Time.time - start;
if (seen.Count < 2 || !seen.All(s => s.StartsWith("Fayo_Run_End_")) ||
    !seen.SequenceEqual(seen.OrderBy(s => s)))
    throw new System.Exception("Stop poses missing or playing backwards.");
if (!In("Idle") || Mathf.Abs(body.position.x - stoppedAt) > .01f || Mathf.Abs(duration - .25f) > .055f)
    throw new System.Exception($"Stop changed position or duration ({duration} s).");

await Stop();
start = Time.time;
await Wait.Until(() =>
{
    horizontal.SetValue(player, -1f);
    return body.linearVelocity.x < -4f && !In("Base Layer.Run.End");
}, timeoutMs: 600, pollMs: 1);
horizontal.SetValue(player, 0f);
float reverse = Time.time - start;

await Stop();
start = Time.time;
animator.SetTrigger("Jump");
await Wait.Until(() => body.linearVelocity.y > 4f && !In("Base Layer.Run.End"), timeoutMs: 600, pollMs: 1);
float jump = Time.time - start;

await Stop();
start = Time.time;
player.SendMessage("Dash");
await Wait.Until(() => body.linearVelocity.x > 10f && !In("Base Layer.Run.End"), timeoutMs: 600, pollMs: 1);
float dash = Time.time - start;
if (Mathf.Max(reverse, jump, dash) > .08f)
    throw new System.Exception($"Slow stop interruption (reverse {reverse}, jump {jump}, dash {dash}).");
return new { duration, reverse, jump, dash, frames = seen.ToArray() };
