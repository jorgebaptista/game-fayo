// Enter Play Mode in Main and leave the controls idle.
// unity command script eval --file Tests/PlayerAudio.cs
using UnityEngine;
using System.Linq;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var manager = UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>();
var source = manager.GetComponent<AudioSource>();
if (source.playOnAwake || source.loop || source.spatialize || source.spatialBlend != 0f)
    throw new System.Exception("Player effects must be 2D one-shots.");

var animator = player.GetComponent<Animator>();
var clips = animator.runtimeAnimatorController.animationClips;
var start = clips.First(c => c.name == "Fayo_Run_Start");
var run = clips.First(c => c.name == "Fayo_Run");
var land = clips.First(c => c.name == "Fayo_Land");
if (start.events.Count(e => e.functionName == "PlayFirstFootstep" && e.time < 0.1f) != 1 ||
    run.events.Count(e => e.functionName == "PlayFootstep") != 2 ||
    land.events.Count(e => e.functionName == "PlayLanding") != 1)
    throw new System.Exception("Run or landing audio events missing.");

await Wait.Until(() => Time.timeSinceLevelLoad > 3 && animator.GetBool("Is Grounded"), timeoutMs: 6000);
if (source.isPlaying) throw new System.Exception("Unexpected sound while idle.");
player.SendMessage("PlayFootstep");
if (!source.isPlaying) throw new System.Exception("Footstep was silent.");
await Wait.Until(() => !source.isPlaying, timeoutMs: 1200);
player.SendMessage("Attack", false);
if (!source.isPlaying) throw new System.Exception("Attack was silent.");
player.ToggleAttack(false);
await Wait.Until(() => !source.isPlaying, timeoutMs: 1200);
animator.SetTrigger("Jump");
await Wait.Until(() => source.isPlaying, timeoutMs: 1200);
await Wait.Until(() => !animator.GetBool("Is Grounded") && !source.isPlaying, timeoutMs: 1800);
await Wait.Until(() => animator.GetBool("Is Grounded") && source.isPlaying, timeoutMs: 3000);
await Wait.Until(() => !source.isPlaying, timeoutMs: 1500);
// Exercise the real cues without moving the player past any level triggers.
var sounds = (Sound[])manager.GetType().GetField("sounds",
    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(manager);
var grass = sounds.Single(s => s.name == "Footstep");
var tones = sounds.Single(s => s.name == "MelodicFootstep");
if (grass.variations.Length != 3 || tones.variations.Length != 6 ||
    grass.variations.Concat(tones.variations).Any(v => !v.clip || v.gain <= 0))
    throw new System.Exception("Incomplete footstep recordings.");
var probe = new GameObject("Footstep test");
try
{
    var cursor = typeof(Sound).GetField("nextVariation",
        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
    var expected = new[] { 0f, 0.275f, 0.65f, 0.65f, 1f, 1f, 1f };
    int index = 0;
    foreach (float x in new[] { 10f, 60f, 120f, 50f, 180f, 200f, 202f })
    {
        probe.transform.position = Vector3.right * x;
        manager.PlayFootstep(probe);
        float mix = manager.FootstepProgress;
        if (!source.isPlaying || Mathf.Abs(mix - expected[index]) > 0.001f ||
            (int)cursor.GetValue(tones) != index % 6 || (int)cursor.GetValue(grass) != (index + 2) % 3)
            throw new System.Exception($"Incorrect footstep layers at {x}, mix {mix}.");
        index++;
        await Wait.Until(() => !source.isPlaying, timeoutMs: 1200);
    }
}
finally
{
    UnityEngine.Object.Destroy(probe);
}
GameManager.instance.RestartScene();
await Wait.Until(() => !manager && UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>() != null,
    timeoutMs: 6000);
if (UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>().FootstepProgress != 0f)
    throw new System.Exception("Restart retained melodic footsteps.");
return "Idle, footstep, attack, jump, landing, progression and reset passed.";
