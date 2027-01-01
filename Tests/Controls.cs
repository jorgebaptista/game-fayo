// Fresh Main Play Mode with idle controls. Check the optional page from both menus.
using UnityEngine;
using Menu = UIManagerScript.Menu;
var ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
var selection = typeof(UIManagerScript).GetField("selected",
    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
async System.Threading.Tasks.Task OpenControls()
{
    selection.SetValue(ui, 1);
    ui.Confirm();
    await System.Threading.Tasks.Task.Delay(160);
    if (ui.Current != Menu.Controls || !ui.BlocksInput || Time.timeScale != 0f)
        throw new System.Exception("Opening controls must keep the game frozen.");
}
ui.TogglePause();
await OpenControls();
ui.TogglePause();
if (ui.Current != Menu.Paused || Time.timeScale != 0f)
    throw new System.Exception("Cancel should go back to Pause.");
ui.Confirm();
if (ui.Current != Menu.Playing || !ui.BlocksInput)
    throw new System.Exception("Resume leaked menu input.");
ui.TogglePause();
ui.ReturnToTitle();
await Wait.Until(() => !ui && GameManager.instance, timeoutMs: 5000);
ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
await OpenControls();
ui.Confirm();
if (ui.Current != Menu.Title || Time.timeScale != 0f)
    throw new System.Exception("Back should return to the title.");
ui.Confirm();
if (ui.Current != Menu.Intro) throw new System.Exception("Play should still begin the walk.");
ui.Confirm();
return "Controls, Back, cancel, resume and Play passed.";
