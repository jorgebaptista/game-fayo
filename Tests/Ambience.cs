// Start Main in Play Mode with idle controls. This test collects the key and restarts.
// unity command script eval --file Tests/Ambience.cs
using UnityEngine;
using System.Linq;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var manager = UnityEngine.Object.FindFirstObjectByType<AudioManagerScript>();
var sources = manager.GetComponentsInChildren<AudioSource>();
var wind = sources.Single(s => s.clip && s.clip.name == "audio_amb_wind1");
var pickup = sources.Single(s => s.clip && s.clip.name == "audio_char_interactENDLVL");
if (!wind.loop || pickup.loop || pickup.isPlaying || wind == manager.GetComponent<AudioSource>())
    throw new System.Exception("Unexpected ambience routing or startup playback.");
await Wait.Until(() => wind.isPlaying && wind.volume > 0.6f, timeoutMs: 5000);
var glow = GameObject.Find("caveluz2").GetComponent<SpriteRenderer>();
var start = glow.transform.localPosition;
float alpha = glow.color.a;
await Wait.Until(() => Mathf.Abs(glow.color.a - alpha) > 0.005f &&
    Vector3.Distance(start, glow.transform.localPosition) > 0.003f, timeoutMs: 3000);

// Probe the mix at cave depth without moving Fayo past any triggers.
var probe = new GameObject("Depth probe");
var ambience = manager.GetComponent<LevelAmbience>();
var follow = typeof(LevelAmbience).GetField("player",
    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
var player = (Transform)follow.GetValue(ambience);
try
{
    probe.transform.position = Vector3.down * 28f;
    follow.SetValue(ambience, probe.transform);
    await Wait.Until(() => wind.volume < 0.15f, timeoutMs: 3500);
    if (!wind.isPlaying) throw new System.Exception("Wind stopped during descent.");
}
finally
{
    follow.SetValue(ambience, player);
    UnityEngine.Object.Destroy(probe);
}
await Wait.Until(() => wind.volume > 0.6f, timeoutMs: 3500);
var key = UnityEngine.Object.FindFirstObjectByType<EndTriggerScript>();
UnityEngine.Object.FindFirstObjectByType<TriggerCaveFirstCamScript>()
    .SendMessage("OnTriggerEnter2D", player.GetComponent<Collider2D>());
Camera.main.GetComponent<CameraScript>().SetupRealLimits(Camera.main,
    new Vector2(207f, -24.8f), new Vector2(89.84f, -34.82f));
var body = player.GetComponent<Rigidbody2D>();
body.position = new Vector2(201f, -31.8f);
body.WakeUp();
await Wait.Until(() => player.position.x > 200f, timeoutMs: 1500);
if (pickup.isPlaying) throw new System.Exception("The pickup cue played before Grab.");
player.SendMessage("TryGrabKey");
await Wait.Until(() => pickup.isPlaying && !key.gameObject.activeSelf, timeoutMs: 1500);
GameManager.instance.RestartScene();
await Wait.Until(() => !wind && !pickup && UnityEngine.Object.FindFirstObjectByType<LevelAmbience>() != null,
    timeoutMs: 6000);
return "Wind fade, cave shimmer, key cue and scene teardown passed.";
