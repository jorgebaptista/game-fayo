// Run in a fresh Main Play Mode session with idle controls.
using UnityEngine;
using System.Linq;
using System.Reflection;
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var joint = player.GetComponent<DistanceJoint2D>();
var manager = UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>();
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var source = (AudioSource)typeof(AudioManagerScript).GetField("sFXAudioSource", flags).GetValue(manager);
if (!source || source == manager.GetComponent<AudioSource>() || source.loop || source.spatialBlend != 0f)
    throw new System.Exception("Gameplay effects need a separate non-looping 2D source.");
var bank = (Sound[])typeof(AudioManagerScript).GetField("sounds", flags).GetValue(manager);
var effects = bank.Where(s => s.type == AudioType.Sfx).ToDictionary(s => s.name);
var cursor = typeof(Sound).GetField("nextVariation", flags);
var names = new[]{"EnemyHit","EnemyBreak","PlayerHurt","Dash","ScarfCatch","SwingPass","CaveDoor"};
foreach (var name in names)
{
    var effect = effects[name];
    var take = effect.variations.Single();
    if (!take.clip || take.clip.name != name || take.gain <= 0f || effect.volume <= 0f ||
        typeof(Sound).GetField("audioSource", flags).GetValue(effect) as AudioSource != source)
        throw new System.Exception("Misconfigured " + name);
    // Duplicate the same take so the existing variation cursor counts calls even after playback ends.
    effect.variations = Enumerable.Repeat(take, 16).ToArray();
}
void Check(string name, int expected)
{
    int actual = (int)cursor.GetValue(effects[name]);
    if (actual != expected) throw new System.Exception($"{name} played {actual} times, expected {expected}.");
}
try
{
    var animator = player.GetComponent<Animator>();
    await Wait.Until(()=>Time.timeSinceLevelLoad > 3 && animator.GetBool("Is Grounded"), timeoutMs:6000);
    float floor = body.position.y;
    player.SendMessage("TryGrabBranch");
    Check("ScarfCatch", 0);
    player.SendMessage("Dash");
    player.SendMessage("Dash");
    Check("Dash", 1);
    if (!source.isPlaying) throw new System.Exception("Dash did not start playback.");
    await System.Threading.Tasks.Task.Delay(450);
    var lever = UnityEngine.Object.FindFirstObjectByType<LeverScript>();
    lever.SendMessage("OnTriggerEnter2D", player.GetComponent<Collider2D>());
    Check("CaveDoor", 0);
    var push = GameObject.FindGameObjectWithTag("Lever Trigger").GetComponent<Collider2D>();
    lever.SendMessage("OnTriggerEnter2D", push);
    lever.SendMessage("OnTriggerEnter2D", push);
    Check("CaveDoor", 1);
    body.position = new Vector2(51.2f, floor);
    body.linearVelocity = Vector2.zero;
    await Wait.Until(()=>Mathf.Abs(player.transform.position.x-51.2f)<.05f && animator.GetBool("Is Grounded")
        && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs:3200);
    player.SendMessage("TryGrabBranch");
    await Wait.Until(()=>joint.enabled, timeoutMs:1000, pollMs:1);
    Check("ScarfCatch", 1);
    await Wait.Until(()=>body.position.x > joint.connectedBody.position.x + .25f, timeoutMs:2600);
    Check("SwingPass", 1);
    player.AttachToBranch(false);
    Check("ScarfCatch", 1);
    var enemy = UnityEngine.Object.FindFirstObjectByType<EnemyScript>();
    enemy.TakeDamage(25f);
    Check("EnemyHit", 1);
    Check("EnemyBreak", 0);
    enemy.TakeDamage(25f);
    enemy.TakeDamage(25f);
    Check("EnemyHit", 1);
    Check("EnemyBreak", 1);
    player.TakeDamage(10f);
    Check("PlayerHurt", 1);
    player.TakeDamage(999f);
    player.TakeDamage(10f);
    Check("PlayerHurt", 2);
    manager.StopAllSounds();
    if (source.isPlaying) throw new System.Exception("Gameplay effects survived StopAllSounds.");
}
finally
{
    foreach (var name in names)
    {
        var effect = effects[name];
        effect.variations = new[]{effect.variations[0]};
        cursor.SetValue(effect, 0);
    }
}
return "Gameplay sound routing, dash cooldown, scarf catch, arc, damage, door and stop passed.";
