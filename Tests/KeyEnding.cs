// Fresh Main Play Mode. Exercise the same Grab handler as E, B and Circle.
using UnityEngine;
using System.Linq;
using System.Threading.Tasks;
using Menu = UIManagerScript.Menu;

var hero = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var key = UnityEngine.Object.FindFirstObjectByType<EndTriggerScript>();
var body = hero.GetComponent<Rigidbody2D>();
var ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
var grab = typeof(PlayerScript).GetMethod("TryGrabKey", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
bool Take() => (bool)grab.Invoke(hero, null);
async Task Approach()
{
    await Wait.Until(() => Time.timeSinceLevelLoad > 3, timeoutMs: 6500);
    if (Take()) throw new System.Exception("Distant key pickup.");
    UnityEngine.Object.FindFirstObjectByType<TriggerCaveFirstCamScript>()
        .SendMessage("OnTriggerEnter2D", hero.GetComponent<Collider2D>());
    Camera.main.GetComponent<CameraScript>().SetupRealLimits(Camera.main,
        new Vector2(207f, -24.8f), new Vector2(89.84f, -34.82f));
    body.position = new Vector2(200.45f, -31.8f);
    body.WakeUp();
    Camera.main.transform.position = new Vector3(199f, -29.8f, Camera.main.transform.position.z);
    await Wait.Until(() => hero.GetComponent<Animator>().GetBool("Is Grounded") &&
        Mathf.Abs(body.linearVelocity.y) < .1f && hero.transform.position.x > 200, timeoutMs: 2800);
}
await Approach();
if (!Take()) throw new System.Exception("Could not start the first pickup.");
await Wait.Until(() => key.transform.localScale.x < .85f, timeoutMs: 1600);
GameManager.instance.RestartScene();
await Wait.Until(() => !ui && GameManager.instance, timeoutMs: 5500);
ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
if (Time.timeScale != 1f || ui.Current != Menu.Playing)
    throw new System.Exception("Restart during collection froze the next run.");
hero = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
key = UnityEngine.Object.FindFirstObjectByType<EndTriggerScript>();
body = hero.GetComponent<Rigidbody2D>();
await Approach();
bool Prompt() => key.GetComponentsInChildren<UnityEngine.UI.Text>()
    .Any(label => label.isActiveAndEnabled && label.text == "Take key");
var reach = typeof(EndTriggerScript).GetMethod("InReach",
    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
bool Reach(Vector2 p) => (bool)reach.Invoke(key, new object[] { p });
if (!Reach(body.position) || Reach(new Vector2(202.9f, -26f)) || Reach(new Vector2(196f, -32f)))
    throw new System.Exception("Unexpected reach across platforms.");

var wall = new GameObject("Test occluder");
try
{
    wall.layer = LayerMask.NameToLayer("Ground");
    wall.transform.position = (body.position + (Vector2)key.transform.position) * .5f;
    wall.AddComponent<BoxCollider2D>().size = new Vector2(.1f, 3f);
    Physics2D.SyncTransforms();
    if (Take()) throw new System.Exception("Grab crossed solid ground.");
}
finally { UnityEngine.Object.Destroy(wall); }
await Task.Delay(750);
if (!key.transform.Find("Key glow") || Prompt() || ui.Current != Menu.Playing)
    throw new System.Exception("Expected a glow before the hint.");
await Wait.Until(Prompt, timeoutMs: 4800);
ui.TogglePause();
await Task.Delay(120);
if (Prompt() || Take()) throw new System.Exception("Pickup during pause.");
ui.TogglePause();
if (Take()) throw new System.Exception("Resume also took the key.");
await Wait.Until(Prompt, timeoutMs: 900);
var start = key.transform.position;
if (!Take() || Take() || ui.Current != Menu.Collect || !GameManager.instance.BlocksInput ||
    ui.DisplayedHealth != null || Time.timeScale != 0f)
    throw new System.Exception("Pickup must be exclusive.");
ui.TogglePause();
ui.Confirm();
GameManager.instance.GameOver();
var scarf = hero.GetComponentInChildren<ScarfScript>(true);
await Wait.Until(() => key.transform.localScale.x < .85f, timeoutMs: 1600);
if (!scarf.gameObject.activeSelf || Prompt() || ui.Current != Menu.Collect ||
    hero.GetComponent<DistanceJoint2D>().enabled ||
    Vector2.Distance(hero.transform.position, key.transform.position) >= Vector2.Distance(hero.transform.position, start))
    throw new System.Exception("Key did not travel toward Fayo on the scarf.");
await Wait.Until(() => ui.Current == Menu.Strike, timeoutMs: 1400);
if (key.gameObject.activeSelf || scarf.gameObject.activeSelf)
    throw new System.Exception("Pickup visuals survived the transition.");
ui.Confirm();
if (ui.Current != Menu.Victory || Time.timeScale != 0f)
    throw new System.Exception("Could not skip the close-up.");
ui.ReturnToTitle();
await Wait.Until(() => !ui && UnityEngine.Object.FindFirstObjectByType<UIManagerScript>()?.Current == Menu.Title,
    timeoutMs: 5500);
return "Restart during pickup, reach, occlusion, hint, pause, one scarf pickup, skip and title passed.";
