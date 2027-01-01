// Fresh Main Play Mode with idle controls. Wait at each obstacle and act on the hint.
using UnityEngine;
using System.Linq;
var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
var tree = GameObject.Find("Bridge");
bool Shows(GameObject owner) => owner.GetComponentsInChildren<UnityEngine.UI.Text>()
    .Any(label => label.name == "Prompt" && label.isActiveAndEnabled);
await Wait.Until(() => Time.timeSinceLevelLoad > 3, timeoutMs: 6000);
body.position = new Vector2(51.2f, -3.4f);
float arrival = Time.time;
await Wait.Until(() => Time.time >= arrival + 2f, timeoutMs: 5500);
if (Shows(player.gameObject)) throw new System.Exception("Swing hint too early.");
await Wait.Until(() => Shows(player.gameObject), timeoutMs: 5500);
ui.TogglePause();
await System.Threading.Tasks.Task.Delay(100);
if (Shows(player.gameObject)) throw new System.Exception("Hint in pause.");
ui.TogglePause();
player.SendMessage("TryGrabBranch");
await Wait.Until(() => player.GetComponent<DistanceJoint2D>().enabled, timeoutMs: 700);
if (Shows(player.gameObject)) throw new System.Exception("Swing hint after catch.");
await Wait.Until(() => body.position.x > player.BranchCollider.transform.position.x, timeoutMs: 2400);
player.AttachToBranch(false);
// Drop onto the approach from above, with enough time for a normal landing.
body.linearVelocity = Vector2.zero;
body.position = new Vector2(83.05f, -1.5f);
arrival = Time.time;
await Wait.Until(() => Time.time >= arrival + 2f, timeoutMs: 5500);
if (Shows(tree)) throw new System.Exception("Tree hint too early.");
await Wait.Until(() => Shows(tree), timeoutMs: 5500);
player.SendMessage("QueueStrike", false);
await Wait.Until(() => !Shows(tree), timeoutMs: 900);
if (tree.GetComponent<Animator>().enabled) throw new System.Exception("Tree fell too soon.");
return "Swing and tree hints waited, hid on action and respected pause.";
