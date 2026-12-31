// Fresh Main Play Mode with idle controls. Exercise the same trigger as the scarf.
using UnityEngine;
var bridge = GameObject.Find("Bridge").transform;
var animator = bridge.GetComponent<Animator>();
var trunk = bridge.Find("Bridge_Top");
var deck = bridge.Find("Bridge Collider").gameObject;
var barrier = bridge.Find("Bridge_Bot/Collision").gameObject;
var trigger = bridge.Find("Bridge_Bot").GetComponent<BridgeScript>();
var scarf = GameObject.FindGameObjectWithTag("PlayerAttack").GetComponent<Collider2D>();
if (animator.enabled || deck.activeSelf || !barrier.activeSelf)
    throw new System.Exception("Tree should start upright with the crossing blocked.");
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var playerAnim = player.GetComponent<Animator>();
await Wait.Until(() => Time.timeSinceLevelLoad > 3, timeoutMs: 6500);
player.GetComponent<Rigidbody2D>().position = new Vector2(83.05f, -2.8f);
await System.Threading.Tasks.Task.Delay(1000);
playerAnim.SetTrigger("Melee");
player.SendMessage("Attack", false);
var sound = bridge.GetComponent<AudioSource>();
// Wait for physics to report the real strike before simulating a duplicate contact.
await Wait.Until(() => scarf.enabled && sound && sound.isPlaying, timeoutMs: 900, pollMs: 1);
trigger.SendMessage("OnTriggerEnter2D", scarf);
if (!sound || !sound.isPlaying || !sound.clip || sound.clip.name != "audio_interact_treefall" || sound.loop)
    throw new System.Exception("Missing wood crack on the first strike.");
await System.Threading.Tasks.Task.Delay(420);
if (animator.enabled || deck.activeSelf || !barrier.activeSelf || sound.isPlaying ||
    Mathf.Abs(Mathf.DeltaAngle(trunk.localEulerAngles.z, -2.6f)) > .2f)
    throw new System.Exception("A single light impact should leave a leaning, solid tree.");
await Wait.Until(() => !scarf.enabled && !playerAnim.IsInTransition(0) &&
    playerAnim.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 1800);
playerAnim.SetTrigger("Melee");
player.SendMessage("Attack", false);
await Wait.Until(() => scarf.enabled, timeoutMs: 900, pollMs: 1);
await Wait.Until(() => animator.enabled, timeoutMs: 400, pollMs: 1);
float start = Time.time;
float angle = 0f;
bool repeated = false;
while (!deck.activeSelf && Time.time - start < 1.4f)
{
    float fall = Mathf.DeltaAngle(trunk.localEulerAngles.z, 0f);
    if (fall < angle - .2f || fall > 84f) throw new System.Exception($"Trunk bounced through {fall} degrees.");
    angle = fall;
    if (!repeated && Time.time - start > .24f)
    {
        float playback = sound.time;
        trigger.SendMessage("OnTriggerEnter2D", scarf);
        if (sound.time < playback - .03f || bridge.GetComponents<AudioSource>().Length != 1)
            throw new System.Exception("Repeated contact restarted the sound.");
        float scale = Time.timeScale;
        try
        {
            Time.timeScale = 0f;
            await System.Threading.Tasks.Task.Delay(130);
            if (sound.isPlaying || Mathf.Abs(sound.time - playback) > .09f)
                throw new System.Exception("Tree sound continued during pause.");
        }
        finally { Time.timeScale = scale; }
        await Wait.Until(() => sound.isPlaying, timeoutMs: 500);
        repeated = true;
    }
    await System.Threading.Tasks.Task.Delay(10);
}
float landed = Time.time - start;
if (!repeated || !deck.activeSelf || barrier.activeSelf || landed < .79f || landed > 1f ||
    Mathf.Abs(Mathf.DeltaAngle(trunk.localEulerAngles.z, -83.5f)) > .2f ||
    Vector2.Distance(trunk.localPosition, new Vector2(88.61f, -6.05f)) > .02f)
    throw new System.Exception($"Bridge collision or final pose failed at {landed}.");
await Wait.Until(() => !sound.isPlaying, timeoutMs: 2600);
trigger.SendMessage("OnTriggerEnter2D", scarf);
if (sound.isPlaying) throw new System.Exception("Landed tree replayed its sound.");
var camera = Camera.main.GetComponent<CameraScript>();
var offset = typeof(CameraScript).GetField("lastOffsetPosition",
    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
if (((Vector3)offset.GetValue(camera)).sqrMagnitude > .00001f)
    throw new System.Exception("Shake left a persistent camera offset.");
GameManager.instance.RestartScene();
await Wait.Until(() => !player && Time.timeSinceLevelLoad > 3, timeoutMs: 7000);
player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
player.GetComponent<Rigidbody2D>().position = new Vector2(81.9f, -2.8f);
await System.Threading.Tasks.Task.Delay(1000);
deck = GameObject.Find("Bridge").transform.Find("Bridge Collider").gameObject;
player.GetComponent<Animator>().SetTrigger("Ranged");
player.SendMessage("Attack", true);
await Wait.Until(() => deck.activeSelf, timeoutMs: 2200, pollMs: 1);
camera = Camera.main.GetComponent<CameraScript>();
await Wait.Until(() => ((Vector3)offset.GetValue(camera)).magnitude > .13f, timeoutMs: 250, pollMs: 1);
return new { landed, heavy = deck.activeSelf, kick = ((Vector3)offset.GetValue(camera)).magnitude };
