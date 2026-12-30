// Enter Play Mode in Main and leave the controls idle.
// unity command script eval --file Tests/PlayerAudio.cs
using UnityEngine;
using System.Linq;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var source = UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>().GetComponent<AudioSource>();
if (source.playOnAwake || source.loop || source.spatialize || source.spatialBlend != 0f)
    throw new System.Exception("Player effects must be 2D one-shots.");

var animator = player.GetComponent<Animator>();
var clips = animator.runtimeAnimatorController.animationClips;
var run = clips.First(c => c.name == "Fayo_Run");
var land = clips.First(c => c.name == "Fayo_Land");
if (run.events.Count(e => e.functionName == "PlayFootstep") != 2 ||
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
return "Idle, footstep, attack, jump and landing passed.";
