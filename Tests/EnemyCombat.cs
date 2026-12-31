// Start Main in Play Mode and leave the controls idle.
// unity command script eval --file Tests/EnemyCombat.cs
using UnityEngine;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var source = UnityEngine.Object.FindFirstObjectByType<EnemyScript>();
var enemy = UnityEngine.Object.Instantiate(source, new Vector3(0, 1000, 0), Quaternion.identity);
try
{
    var body = enemy.GetComponent<Rigidbody2D>();
    var trigger = enemy.transform.Find("Attack Trigger").GetComponent<Collider2D>();
    int created = Time.frameCount;
    await Wait.Until(() => Time.frameCount > created + 1, timeoutMs: 3000);
    if (trigger.enabled)
        throw new System.Exception("An idle critter can deal damage.");

    // Deliver the attack clip's event directly so both hits land mid-dash.
    for (int hit = 1; hit <= 2; hit++)
    {
        enemy.SendMessage("Attack");
        if (!trigger.enabled || body.linearVelocity.x == 0f)
            throw new System.Exception($"Dash {hit} did not start.");
        enemy.TakeDamage(25f);
        if (trigger.enabled || body.linearVelocity.x != 0f)
            throw new System.Exception($"Hit {hit} left the dash or hitbox active.");
    }

    enemy.SendMessage("Attack");
    if (trigger.enabled || body.linearVelocity.x != 0f)
        throw new System.Exception("A late animation event restarted a dead critter's attack.");
}
finally
{
    UnityEngine.Object.Destroy(enemy.gameObject);
}
return "Crystal Critter hurt, death and late attack event passed.";
