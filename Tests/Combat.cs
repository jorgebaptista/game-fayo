// Run in a freshly started Main. Keep controls idle.
// unity command script eval --file Tests/Combat.cs
using UnityEngine;
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var anim = player.GetComponent<Animator>();
var box = player.transform.Find("Attack Trigger").GetComponent<Collider2D>();
var strike = typeof(PlayerScript).GetField("strikeDamage",
    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
void ExpectDamage(float expected)
{
    if (strike == null || (float)strike.GetValue(player) != expected)
        throw new System.Exception($"Expected {expected} damage on this swing.");
}
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 6500);
await System.Threading.Tasks.Task.Delay(100);
float start = Time.time;
anim.SetTrigger("Melee");
player.SendMessage("Attack", false);
await Wait.Until(() => box.enabled, timeoutMs: 600, pollMs: 1);
float contact = Time.time - start;
ExpectDamage(25f);
if (contact > .15f) throw new System.Exception($"Slow first hit: {contact:F3}s.");
player.SendMessage("QueueStrike", false);
player.SendMessage("QueueStrike", false);
await Wait.Until(() => !box.enabled, timeoutMs: 400, pollMs: 1);
await Wait.Until(() => box.enabled, timeoutMs: 500, pollMs: 1);
float second = Time.time - start;
ExpectDamage(25f);
if (second > .50f) throw new System.Exception("Late follow-up.");
await Wait.Until(() => anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 1200);
await System.Threading.Tasks.Task.Delay(120);
if (box.enabled || !anim.GetCurrentAnimatorStateInfo(0).IsName("Idle")) throw new System.Exception("Extra attack.");

float floor = body.position.y;
anim.SetTrigger("Jump");
await Wait.Until(() => body.position.y > floor + .3f, timeoutMs: 1000);
player.SendMessage("QueueStrike", false);
await Wait.Until(() => box.enabled, timeoutMs: 400, pollMs: 1);
if (body.linearVelocity.y <= 0f) throw new System.Exception("Aerial strike lost upward momentum.");
ExpectDamage(25f);
await Wait.Until(() => !box.enabled, timeoutMs: 500, pollMs: 1);
await Wait.Until(() => anim.GetCurrentAnimatorStateInfo(0).IsName("Rise") ||
    anim.GetCurrentAnimatorStateInfo(0).IsName("Fall") ||
    anim.GetCurrentAnimatorStateInfo(0).IsName("Start Fall"), timeoutMs: 480);
anim.SetTrigger("Jump");
await Wait.Until(() => body.linearVelocity.y > 5.2f, timeoutMs: 400);
await Wait.Until(() => anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 2600);

start = Time.time;
anim.SetTrigger("Ranged");
player.SendMessage("Attack", true);
await Wait.Until(() => box.enabled, timeoutMs: 650, pollMs: 1);
float reach = Mathf.Abs(box.bounds.center.x - body.position.x);
float ranged = Time.time - start;
player.SendMessage("QueueStrike", false);
ExpectDamage(50f);
if (reach < 2.5f || ranged < .265f || ranged > .36f || ranged - contact < .15f)
    throw new System.Exception($"Heavy strike reach {reach}, windup {ranged:F3}s vs light {contact:F3}s.");
await Wait.Until(() => anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 1600);

// Damage interrupts an active swing and clears the buffered follow-up.
player.SendMessage("QueueStrike", false);
await Wait.Until(() => box.enabled, timeoutMs: 450, pollMs: 1);
player.SendMessage("QueueStrike", false);
player.TakeDamage(25f);
if (box.enabled) throw new System.Exception("Hitbox active during hurt.");
await Wait.Until(() => anim.GetCurrentAnimatorClipInfo(0)[0].clip.name == "Fayo_Hurt_End", timeoutMs: 700, pollMs: 1);
player.TakeDamage(10f);
await Wait.Until(() => anim.GetCurrentAnimatorClipInfo(0)[0].clip.name == "Fayo_Hurt_Start", timeoutMs: 700, pollMs: 1);
player.SendMessage("Attack", false);
await System.Threading.Tasks.Task.Delay(115);
if (box.enabled || anim.GetCurrentAnimatorClipInfo(0)[0].clip.name != "Fayo_Hurt_End")
    throw new System.Exception("An attack cancelled the second hit reaction.");
await Wait.Until(() => anim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 1800);
player.SendMessage("QueueStrike", false);
await Wait.Until(() => box.enabled, timeoutMs: 450, pollMs: 1);
return new { contact, second, ranged, reach };
