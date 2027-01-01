// Fresh Main Play Mode. Leave the controls idle.
using UnityEngine;
using System.Linq;

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var body = player.GetComponent<Rigidbody2D>();
var animator = player.GetComponent<Animator>();
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"),
    timeoutMs: 6000);
var sprites = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
var lights = sprites.Where(r => r.name == "caveluz").ToArray();
var embers = sprites.Where(r => r.name == "Lever ember").ToArray();
if (lights.Length != 2 || lights.Any(r => !r.sprite || r.color.a != 0) ||
    embers.Length != 2 || embers.Any(r => !r.sprite || r.color.a <= 0) ||
    !sprites.Any(r => r.name == "light_2layer_crystal" && r.sprite))
    throw new System.Exception("Missing cave lighting or blue wash visible in the forest.");

float floor = body.position.y;
animator.SetTrigger("Jump");
await Wait.Until(() => body.position.y > floor + .3f && !animator.GetBool("Is Grounded"), timeoutMs: 900);
var strokes = player.GetComponentsInChildren<LineRenderer>().Where(w => w.name == "Jump wisp").ToArray();
if (strokes.Length != 4 || strokes.Any(w => w.enabled || w.GetComponent<Collider2D>()))
    throw new System.Exception("Unexpected first jump effect.");
animator.SetTrigger("Jump");
await Wait.Until(() => strokes.All(w => w.enabled), timeoutMs: 900, pollMs: 1);
var ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
ui.TogglePause();
try
{
    await System.Threading.Tasks.Task.Delay(100);
    float width = strokes[0].widthMultiplier;
    await System.Threading.Tasks.Task.Delay(350);
    if (!strokes[0].enabled || strokes[0].widthMultiplier != width)
        throw new System.Exception("Jump effect advanced during pause.");
}
finally { ui.TogglePause(); }
await Wait.Until(() => strokes.All(w => !w.enabled), timeoutMs: 650);
await Wait.Until(() => animator.GetBool("Is Grounded"), timeoutMs: 3000);
body.position = new Vector2(116.9f, -3.3f);
await System.Threading.Tasks.Task.Delay(1400);
body.position = new Vector2(123.4f, -4f);
body.WakeUp();
await Wait.Until(() => body.position.y <= -17f, timeoutMs: 5000, pollMs: 1);
var chamber = lights.OrderBy(r => r.transform.position.x).Last();
if (chamber.color.a < .22f)
    throw new System.Exception("Lever room dims at jump height.");
await Wait.Until(() => body.position.y <= -28f, timeoutMs: 5000);
if (lights.Any(r => r.color.a < .2f || r.color.a > .45f))
    throw new System.Exception("Unexpected cave brightness at depth.");
var glow = embers[0].color.a;
await Wait.Until(() => Mathf.Abs(embers[0].color.a - glow) > .02f, timeoutMs: 1000);
return "Second-jump burst, pause, recovery, cave depth and lever pulse passed.";
