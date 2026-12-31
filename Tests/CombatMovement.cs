// Start Main in Play Mode with idle controls. Run via Unity Pipeline.
using UnityEngine;
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var anim = player.GetComponent<Animator>();
var box = player.transform.Find("Attack Trigger").GetComponent<Collider2D>();
var input = typeof(PlayerScript).GetField("horizontal",
    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 6500);
float Step(float direction)
{
    input.SetValue(player, direction);
    player.SendMessage("FixedUpdate");
    input.SetValue(player, 0f);
    return body.linearVelocity.x;
}
float full = Step(1f);
if (full <= 0f) throw new System.Exception("Expected a moving start.");
player.SendMessage("Attack", true);
if (body.linearVelocity.x != 0f || Step(1f) != 0f) throw new System.Exception("Heavy windup slid.");
await Wait.Until(() => box.enabled, timeoutMs: 600, pollMs: 1);
if (Step(-1f) != 0f) throw new System.Exception("Could reverse during heavy contact.");
player.SendMessage("QueueStrike", true);
await Wait.Until(() => !box.enabled, timeoutMs: 500, pollMs: 1);
if (Step(1f) != 0f) throw new System.Exception("Moved between buffered heavy strikes.");
float windup = Time.time;
await Wait.Until(() => Time.time >= windup + .12f, timeoutMs: 600, pollMs: 1);
if (box.enabled || Step(-1f) != 0f)
    throw new System.Exception("Lost the movement lock during the second heavy windup.");
await Wait.Until(() => box.enabled, timeoutMs: 600, pollMs: 1);
if (Step(1f) != 0f) throw new System.Exception("Moved during repeated heavy strike.");
await Wait.Until(() => !box.enabled, timeoutMs: 500);
await System.Threading.Tasks.Task.Delay(35);
if (Step(1f) != full) throw new System.Exception("Still planted on recovery.");
await Wait.Until(() => anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 1500);
foreach (float ratio in new[] { 1f, .8f, .65f, .65f })
{
    player.SendMessage("Attack", false);
    await Wait.Until(() => box.enabled, timeoutMs: 450, pollMs: 1);
    float speed = Step(1f);
    if (!Mathf.Approximately(speed, full * ratio)) throw new System.Exception($"Expected {ratio} of run speed, got {speed/full}.");
    await Wait.Until(() => !box.enabled, timeoutMs: 500, pollMs: 1);
}
await Wait.Until(() => anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 1500);
await System.Threading.Tasks.Task.Delay(510);
player.SendMessage("Attack", false);
if (Step(-1f) != -full) throw new System.Exception("Fresh light strike lost movement.");
return "Heavy plant, recovery, light chain speed, cap and reset passed.";
