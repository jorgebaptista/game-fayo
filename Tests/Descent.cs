// Fresh Main Play Mode. Let gravity carry Fayo from the forest into the cave.
using UnityEngine;
var camera = Camera.main;
var body = UnityEngine.Object.FindFirstObjectByType<PlayerScript>().GetComponent<Rigidbody2D>();
await Wait.Until(() => Time.timeSinceLevelLoad > 3, timeoutMs: 6500);
body.position = new Vector2(116.9f, -3.3f);
await System.Threading.Tasks.Task.Delay(1400);
body.position = new Vector2(123.4f, -4f);
body.WakeUp();
float clearance = float.MaxValue;
int samples = 0;
await Wait.Until(() =>
{
    float bottom = camera.transform.position.y - camera.orthographicSize;
    clearance = Mathf.Min(clearance, body.transform.position.y - bottom);
    samples++;
    return body.position.y <= -31f;
}, timeoutMs: 5000, pollMs: 5);
if (samples < 10 || clearance < .55f)
    throw new System.Exception($"Fayo crossed the bottom of the view or too few samples ({clearance}, {samples}).");
return new { clearance, samples };
