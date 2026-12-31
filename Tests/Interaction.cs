// Start Main in Play Mode with idle controls. Reload Main afterwards to reset the puzzles.
// unity command script eval --file Tests/Interaction.cs
using UnityEngine;
using System.Linq;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var room = UnityEngine.Object.FindFirstObjectByType<LeverRoomScript>();
var lever = UnityEngine.Object.FindFirstObjectByType<LeverScript>();
var door = GameObject.Find("Door");
var push = GameObject.FindGameObjectWithTag("Lever Trigger").GetComponent<Collider2D>();
var bodies = player.GetComponents<Collider2D>();
room.SendMessage("OnTriggerEnter2D", bodies[0]);
room.SendMessage("OnTriggerEnter2D", bodies[1]);
room.SendMessage("OnTriggerExit2D", bodies[0]);
if (!player.IsOnLeverRoom)
    throw new System.Exception("Leaving with one collider cancelled Push too early.");
room.SendMessage("OnTriggerExit2D", bodies[1]);
if (player.IsOnLeverRoom)
    throw new System.Exception("Push remained active outside the room.");

var bridge = UnityEngine.Object.FindFirstObjectByType<BridgeScript>();
if (UnityEngine.Object.FindObjectsByType<BridgeScript>(FindObjectsSortMode.None).Length != 1 ||
    !bridge.transform.IsChildOf(GameObject.Find("Bridge").transform))
    throw new System.Exception("Only the actual trunk should accept attacks or show a tree hint.");
var animator = bridge.GetComponentInParent<Animator>();
bridge.SendMessage("OnTriggerEnter2D", bodies[0]);
if (animator.enabled) throw new System.Exception("Walking lowered the bridge.");
// Tests/TreeFall.cs covers light and heavy contacts with the actual animated scarf.

lever.SendMessage("OnTriggerEnter2D", bodies[0]);
if (!door.activeSelf) throw new System.Exception("Walking opened the door.");
lever.SendMessage("OnTriggerEnter2D", push);
if (door.activeSelf || lever.GetComponent<Collider2D>().enabled || !lever.GetComponent<Animator>().enabled)
    throw new System.Exception("Push did not open the door and retire the lever.");
await Wait.Until(() => lever.GetComponentsInChildren<UnityEngine.UI.Text>()
    .Any(label => label.text == "Door open below"), timeoutMs: 2000);
var feedback = lever.GetComponentInChildren<UnityEngine.UI.Text>();
float scale = Time.timeScale;
try
{
    Time.timeScale = 0f;
    lever.SendMessage("LateUpdate");
    if (feedback.isActiveAndEnabled) throw new System.Exception("Feedback remained visible during pause.");
}
finally
{
    Time.timeScale = scale;
}
lever.SendMessage("LateUpdate");
if (!feedback.isActiveAndEnabled) throw new System.Exception("Pause lost the door confirmation.");
return "Lever room, bridge walk, lever push, door feedback and pause passed.";
