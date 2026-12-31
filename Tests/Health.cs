// Start Main in Editor Play Mode and leave controls idle.
// unity command script eval --file Tests/Health.cs
using UnityEngine;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

await Wait.Until(() => Time.timeSinceLevelLoad > 3f, timeoutMs: 6000);
var ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
if (ui.DisplayedHealth != 1f) throw new System.Exception("Expected a full health bar.");

// Half a standard hit in Main should leave the last segment half full.
player.TakeDamage(25f, player.transform);
if (ui.DisplayedHealth != .9f) throw new System.Exception("HUD lost fractional damage.");
ui.TogglePause();
if (ui.DisplayedHealth.HasValue) throw new System.Exception("HUD visible during pause.");
ui.TogglePause();
if (ui.DisplayedHealth != .9f) throw new System.Exception("Resume reset the HUD.");

float resume = Time.time;
await Wait.Until(() => Time.time > resume + 1.5f, timeoutMs: 4000);
player.TakeDamage(float.MaxValue);
if (ui.DisplayedHealth != 0f) throw new System.Exception("Overkill should empty the HUD.");
await Wait.Until(() => ui.Current == UIManagerScript.Menu.Defeat, timeoutMs: 5000);
if (ui.DisplayedHealth.HasValue) throw new System.Exception("HUD visible during defeat.");
ui.Confirm();
await Wait.Until(() => !ui && Time.timeSinceLevelLoad > .1f, timeoutMs: 5000);
if (UnityEngine.Object.FindFirstObjectByType<UIManagerScript>().DisplayedHealth != 1f)
    throw new System.Exception("Retry did not bind the HUD to a fresh player.");
// Falling out of the camera calls Die directly, without dealing damage.
player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
player.SendMessage("Die");
if (UnityEngine.Object.FindFirstObjectByType<UIManagerScript>().DisplayedHealth != 0f)
    throw new System.Exception("Fatal fall left health on the HUD.");
return "Full, partial, paused, resumed, depleted, defeat, retry and fall health states passed.";
