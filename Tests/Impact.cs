// Run in Main Play Mode with idle controls.
// unity command script eval --file Tests/Impact.cs
using UnityEngine;
var original = UnityEngine.Object.FindFirstObjectByType<EnemyScript>();
var enemy = UnityEngine.Object.Instantiate(original, Vector3.up * 1000f, Quaternion.identity);
try
{
    await System.Threading.Tasks.Task.Delay(120);
    var anim = enemy.GetComponent<Animator>();
    var sprite = enemy.GetComponent<SpriteRenderer>();
    var color = sprite.color;
    enemy.TakeDamage(25f);
    if (anim.speed != 0f || sprite.color == color || Time.timeScale != 1f)
        throw new System.Exception("Expected immediate local impact, with the level still running.");
    await Wait.Until(() => anim.speed == 1f && sprite.color == color, timeoutMs: 220);
    await System.Threading.Tasks.Task.Delay(250);
    if (Time.timeScale != 1f) throw new System.Exception("A delayed hit stopped the entire level.");
    enemy.TakeDamage(25f);
    if (anim.speed != 0f) throw new System.Exception("Missing final hit.");
    await Wait.Until(() => anim.speed == 1f, timeoutMs: 350);
    await Wait.Until(() => !enemy.gameObject.activeSelf, timeoutMs: 3200);
}
finally { UnityEngine.Object.Destroy(enemy.gameObject); }
return "Immediate local feedback, recovery, finishing strike and fade passed.";
