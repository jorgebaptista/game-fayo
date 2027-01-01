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
foreach (string name in new[] { "Fayo_Jump_Start", "Fayo_Jump_Double" })
    if (clips.First(c => c.name == name).events.Count(e => e.functionName == "Jump") != 1)
        throw new System.Exception($"Missing takeoff event in {name}.");
// Ground casts play on input. A clip event would replay the jump on an air grab.
if (clips.First(c => c.name == "Fayo_Swing_Start").events.Any(e => e.functionName == "Jump"))
    throw new System.Exception("Swing animation repeats takeoff. Check cast and release audio in Tests/Swing.cs.");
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
// Compare the imported takes at playback gain. A late, bass-heavy take breaks the running cadence.
var onsets = new System.Collections.Generic.List<float>();
var bassLevels = new System.Collections.Generic.List<float>();
var levels = new System.Collections.Generic.List<float>();
foreach (var take in grass.variations)
{
    var clip = take.clip;
    var samples = new float[clip.samples * clip.channels];
    if (!clip.GetData(samples, 0)) throw new System.Exception("Cannot read " + clip.name);
    int start = System.Array.FindIndex(samples, s => Mathf.Abs(s) * take.gain > .015f);
    if (start < 0) throw new System.Exception("Silent grass step " + clip.name);
    onsets.Add((float)start / clip.channels / clip.frequency);
    levels.Add(take.gain * Mathf.Sqrt(samples.Average(s => s * s)));
    // A five-millisecond moving average isolates the low thud below about 200 Hz.
    int window = (clip.frequency / 200) * clip.channels;
    float sum = 0f, energy = 0f;
    for (int i = 0; i < samples.Length; i++)
    {
        sum += samples[i] - (i < window ? 0f : samples[i - window]);
        energy += sum * sum;
    }
    bassLevels.Add(take.gain * Mathf.Sqrt(energy / samples.Length) / window);
}
if (onsets.Max() - onsets.Min() > .015f || bassLevels.Max() > 2f * bassLevels.Min() ||
    levels.Max() > 1.3f * levels.Min())
    throw new System.Exception($"Grass steps differ in timing or level. Onsets {string.Join(", ", onsets)}. Bass {string.Join(", ", bassLevels)}. RMS {string.Join(", ", levels)}.");
foreach (var pair in new[] { ("Jump", "UP"), ("Landing", "DOWN") })
{
    string prefix = "audio_char_jump" + pair.Item2;
    var dry = sounds.Single(s => s.name == pair.Item1).variations;
    var notes = sounds.Single(s => s.name == "Melodic" + pair.Item1).variations;
    if (dry.Single().clip.name != prefix + "03" ||
        !notes.Select(v => v.clip.name).SequenceEqual(new[] { prefix + "01", prefix + "02" }))
        throw new System.Exception($"Incorrect {pair.Item1} recordings.");
}
var probe = new GameObject("Footstep test");
try
{
    var cursor = typeof(Sound).GetField("nextVariation",
        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
    var jumpTones = sounds.Single(s => s.name == "MelodicJump");
    var landingTones = sounds.Single(s => s.name == "MelodicLanding");
    if ((int)cursor.GetValue(jumpTones) != 0 || (int)cursor.GetValue(landingTones) != 0)
        throw new System.Exception("An opening movement advanced a melodic cue.");
    var expected = new[] { 0f, 0.275f, 0.65f, 0.65f, 1f, 1f, 1f };
    int index = 0;
    foreach (float x in new[] { 10f, 60f, 120f, 50f, 180f, 200f, 202f })
    {
        probe.transform.position = Vector3.right * x;
        foreach (var cue in new[] { "Footstep", "Jump", "Landing" })
        {
            manager.PlayMovement(cue, "Melodic" + cue, probe);
            if (!source.isPlaying) throw new System.Exception($"Silent {cue} at {x}.");
            await Wait.Until(() => !source.isPlaying, timeoutMs: 1200);
        }
        float mix = manager.MovementProgress;
        if (Mathf.Abs(mix - expected[index]) > 0.001f ||
            (int)cursor.GetValue(tones) != index % 6 || (int)cursor.GetValue(grass) != (index + 2) % 3 ||
            (int)cursor.GetValue(jumpTones) != index % 2 || (int)cursor.GetValue(landingTones) != index % 2)
            throw new System.Exception($"Incorrect movement layers at {x}, mix {mix}. " +
                $"Grass {cursor.GetValue(grass)}, tones {cursor.GetValue(tones)}, " +
                $"jump {cursor.GetValue(jumpTones)}, landing {cursor.GetValue(landingTones)}, player {player.transform.position}.");
        index++;
    }
}
finally
{
    UnityEngine.Object.Destroy(probe);
}
GameManager.instance.RestartScene();
await Wait.Until(() => !manager && UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>() != null,
    timeoutMs: 6000);
if (UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>().MovementProgress != 0f)
    throw new System.Exception("Restart retained melodic movement.");
return "Idle, footstep, attack, jump, landing, progression and reset passed.";
