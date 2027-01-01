// Fresh Main Play Mode with idle controls. Check the actual menu source and scene transitions.
using UnityEngine;
using System.Reflection;
using Menu = UIManagerScript.Menu;
var ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
var flags = BindingFlags.Instance | BindingFlags.NonPublic;
var select = typeof(UIManagerScript).GetMethod("SelectRow", flags);
var tab = typeof(UIManagerScript).GetMethod("SelectPage", flags);
void Expect(string clip, Menu menu)
{
    var source = ui.GetComponent<AudioSource>();
    if (!source || !source.clip || source.clip.name != clip || source.loop ||
        source.spatialBlend != 0f || source.volume <= 0f || ui.Current != menu)
        throw new System.Exception("Expected " + clip + " on " + menu);
}
const string move = "audio_char_stepsgrass02";
const string confirm = "audio_char_stepsmelodic02";
const string back = "audio_char_stepsmelodic06";
ui.TogglePause();
Expect(confirm, Menu.Paused);
var audio = ui.GetComponent<AudioSource>();
if (!audio.isPlaying) throw new System.Exception("Pause cue did not start while time was frozen.");
select.Invoke(ui, new object[]{0});
Expect(confirm, Menu.Paused);
select.Invoke(ui, new object[]{1});
Expect(move, Menu.Paused);
if (!audio.isPlaying) throw new System.Exception("Selection cue did not start.");
ui.Confirm();
Expect(confirm, Menu.Controls);
var page = tab.GetParameters()[0].ParameterType;
var view = typeof(UIManagerScript).GetField("view", flags).GetValue(ui);
var shown = typeof(GameOverScript).GetProperty("ControlsPage", flags);
var navigate = typeof(UIManagerScript).GetMethod("UpdateControlsPage", flags);
foreach (int direction in new[]{-1, 1})
{
    tab.Invoke(ui, new object[]{System.Enum.Parse(page, "Xbox")});
    navigate.Invoke(ui, new object[]{direction, true});
    if (shown.GetValue(view).ToString() != (direction < 0 ? "PlayStation" : "Keyboard"))
        throw new System.Exception("An arrow after pad input must move from the visible Xbox page.");
}
Expect(move, Menu.Controls);
ui.TogglePause();
Expect(back, Menu.Paused);
audio.Stop();
select.Invoke(ui, new object[]{0});
if (audio.isPlaying) throw new System.Exception("Repeated selection replayed the hover sound.");
ui.Confirm();
Expect(back, Menu.Playing);
ui.TogglePause();
ui.ReturnToTitle();
await Wait.Until(()=>!ui && GameManager.instance,timeoutMs:5000);
ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
Expect(back, Menu.Title);
ui.Confirm();
Expect(confirm, Menu.Intro);
ui.Confirm();
if (ui.Current != Menu.Playing || Time.timeScale != 1f) throw new System.Exception("Play failed.");
ui.TogglePause();
select.Invoke(ui,new object[]{2});
ui.Confirm();
await Wait.Until(()=>!ui && GameManager.instance,timeoutMs:5000);
ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
Expect(confirm, Menu.Playing);
if (ui.GetComponents<AudioSource>().Length != 1) throw new System.Exception("Extra menu sources.");
return "Pause, row change, controls, tabs, Back, Resume, title, Play and restart cues passed.";
