// Start Main in Editor Play Mode and leave controls idle.
// unity command script eval --file Tests/Menus.cs
using UnityEngine;
using Menu = UIManagerScript.Menu;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
if (ui.Current != Menu.Playing || Time.timeScale != 1f)
    throw new System.Exception("Editor should enter gameplay.");

// Exercise the standalone startup in the Editor without changing its fast path.
var portrait = typeof(UIManagerScript).Assembly.GetType("TitleSequence").GetMethod("PortraitPose",
    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
if (portrait == null) throw new System.Exception("Missing portrait timing.");
int Pose(float t, bool play) => (int)portrait.Invoke(null, new object[] { t, play });
int blinks = 0;
bool closed = false;
for (int i = 0; i < 1200; ++i)
{
    int pose = Pose(i / 100f, false);
    if (pose < 0 || pose > 5) throw new System.Exception("Nod during idle.");
    bool blink = pose == 3 || pose == 4;
    if (blink && !closed) ++blinks;
    closed = blink;
}
if (blinks != 3 || Pose(0, true) != 6 || Pose(.10f, true) != 7 || Pose(.20f, true) != 8)
    throw new System.Exception("Expected occasional blinks and a single nod on Play.");
ui.SendMessage("Show", Menu.Studio);
if (Time.timeScale != 0f || ui.Current != Menu.Studio) throw new System.Exception("Missing studio card.");
float cardStarted = Time.unscaledTime;
var sequence = typeof(UIManagerScript).GetField("title", System.Reflection.BindingFlags.Instance |
    System.Reflection.BindingFlags.NonPublic).GetValue(ui);
var banner = sequence.GetType().GetProperty("FestivalBanner", System.Reflection.BindingFlags.Instance |
    System.Reflection.BindingFlags.NonPublic);
if (!(banner.GetValue(sequence) is Texture2D)) throw new System.Exception("Missing Fayo festival art.");
await Wait.Until(() => ui.Current == Menu.Title, timeoutMs: 6500);
if (Time.unscaledTime - cardStarted < 4f || banner.GetValue(sequence) != null)
    throw new System.Exception("Opening ended early or held the festival texture on the title.");
ui.Confirm();
ui.Confirm();
await Wait.Until(() => !GameManager.instance.BlocksInput, timeoutMs: 2000);
var opener = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var rumble = typeof(PlayerScript).GetField("rumbleUntil",
    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
opener.Rumble(2f);
ui.TogglePause();
// Simulate the real-time enemy hit-stop coroutine finishing while paused.
Time.timeScale = 1f;
int pauseFrame = Time.frameCount;
await Wait.Until(() => Time.frameCount > pauseFrame + 1, timeoutMs: 2000);
float paused = Time.time;
if ((float)rumble.GetValue(opener) != 0f)
    throw new System.Exception("Pause left the rumble active.");
await System.Threading.Tasks.Task.Delay(150);
if (ui.Current != Menu.Paused || !GameManager.instance.BlocksInput || Time.timeScale != 0f || Time.time != paused)
    throw new System.Exception("Pause did not freeze the level.");
ui.Confirm();
if (ui.Current != Menu.Playing || !GameManager.instance.BlocksInput || Time.timeScale != 1f)
    throw new System.Exception("Resume must consume its input frame.");
await Wait.Until(() => Time.time > paused && !GameManager.instance.BlocksInput, timeoutMs: 2000);

ui.TogglePause();
ui.ReturnToTitle();
await Wait.Until(() => !ui && GameManager.instance, timeoutMs: 5000);
ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
if (ui.Current != Menu.Title || Time.timeScale != 0f || !GameManager.instance.BlocksInput)
    throw new System.Exception("Expected a fresh level frozen at the title.");
ui.Confirm();
if (ui.Current != Menu.Intro || Time.timeScale != 0f || !GameManager.instance.BlocksInput)
    throw new System.Exception("Play should begin the animated opening with the level frozen.");
float introStart = Time.unscaledTime;
await Wait.Until(() => ui.Current == Menu.Playing, timeoutMs: 4500);
if (Time.unscaledTime - introStart < 2.5f || Time.timeScale != 1f)
    throw new System.Exception("The opening ended early or left gameplay frozen.");

// Return to the title, reload the sheets, and skip on a second press.
ui.TogglePause();
ui.ReturnToTitle();
await Wait.Until(() => !ui && GameManager.instance, timeoutMs: 5000);
ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
ui.Confirm();
await System.Threading.Tasks.Task.Delay(500);
if (ui.Current != Menu.Intro) throw new System.Exception("Cannot replay the opening.");
ui.Confirm();
if (ui.Current != Menu.Playing || !GameManager.instance.BlocksInput || Time.timeScale != 1f)
    throw new System.Exception("Skip should consume its input and start the level.");
await Wait.Until(() => Time.timeSinceLevelLoad > 3f, timeoutMs: 6000);

// The key needs a deliberate grab, even if Fayo walks straight through it.
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var key = GameObject.Find("Key");
Camera.main.GetComponent<CameraScript>().SetupRealLimits(Camera.main,
    new Vector2(207f, -24.8f), new Vector2(89.84f, -34.82f));
var body = player.GetComponent<Rigidbody2D>();
body.position = (Vector2)key.GetComponent<Collider2D>().bounds.center - Vector2.up * 0.5f;
body.WakeUp();
await Wait.Until(() => player.transform.position.x > 202f, timeoutMs: 1000);
await System.Threading.Tasks.Task.Delay(300);
if (ui.Current != Menu.Playing || !key.activeSelf) throw new System.Exception("Contact claimed the key.");
player.SendMessage("TryGrabKey");
if (ui.Current != Menu.Collect || !GameManager.instance.BlocksInput || Time.timeScale != 0f)
    throw new System.Exception("Grab did not lock in the pickup.");
await Wait.Until(() => ui.Current == Menu.Strike, timeoutMs: 2000);
if (Time.timeScale != 0f || key.activeSelf) throw new System.Exception("Key did not start the ending.");
await Wait.Until(() => ui.Current == Menu.Victory, timeoutMs: 3000);
GameManager.instance.GameOver();
ui.TogglePause();
if (key.activeSelf || ui.Current != Menu.Victory || Time.timeScale != 0f || !GameManager.instance.BlocksInput)
    throw new System.Exception("Key did not lock in a single victory.");
ui.Confirm();
await Wait.Until(() => !ui && GameManager.instance, timeoutMs: 5000);
if (UnityEngine.Object.FindFirstObjectByType<UIManagerScript>().Current != Menu.Playing ||
    Time.timeScale != 1f || !GameObject.Find("Key"))
    throw new System.Exception("Replay did not restore gameplay and the Key.");
return "Pause, resume, animated title, Play, skip, Key victory and replay passed.";
