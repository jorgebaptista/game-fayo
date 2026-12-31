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
float start = Time.time;
trigger.SendMessage("OnTriggerEnter2D", scarf);
var sound = bridge.GetComponent<AudioSource>();
if (!sound || !sound.isPlaying || !sound.clip || sound.clip.name != "audio_interact_treefall" || sound.loop)
    throw new System.Exception("Expected one tree fall recording on the first strike.");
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
            throw new System.Exception("Second strike restarted the sound.");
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
return new { landed, angle = trunk.localEulerAngles.z, recording = sound.clip.name };
