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

var heavyTarget = UnityEngine.Object.Instantiate(original, Vector3.up * 1000f, Quaternion.identity);
try
{
    int created = Time.frameCount;
    await Wait.Until(() => Time.frameCount > created + 1, timeoutMs: 2000);
    heavyTarget.TakeDamage(50f);
    if (heavyTarget.GetComponent<Rigidbody2D>().bodyType != RigidbodyType2D.Dynamic)
        throw new System.Exception("A 50-damage heavy hit did not defeat a fresh critter.");
    await Wait.Until(() => !heavyTarget.gameObject.activeSelf, timeoutMs: 3200);
}
finally { UnityEngine.Object.Destroy(heavyTarget.gameObject); }
return "Local feedback, two light hits, one heavy hit and both fades passed.";
