// Integration check for the player and enemy damage changes together.
// Run in a fresh Main Play Mode session with controls idle.
// unity command script eval --file Tests/StrikeDamage.cs
using UnityEngine;

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var source = UnityEngine.Object.FindFirstObjectByType<EnemyScript>();
var animator = player.GetComponent<Animator>();
var hitbox = player.transform.Find("Attack Trigger").GetComponent<Collider2D>();
var life = typeof(EnemyScript).GetField("life",
    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 6500);

foreach (bool heavy in new[] { false, true })
{
    // Keep the critter facing away so that only real scarf contacts change the result.
    var position = player.transform.position + new Vector3(heavy ? 2.81f : 1.75f, .15f);
    var enemy = UnityEngine.Object.Instantiate(source, position, Quaternion.Euler(0, 180, 0));
    try
    {
        int created = Time.frameCount;
        await Wait.Until(() => Time.frameCount > created + 1, timeoutMs: 1500);
        if ((float)life.GetValue(enemy) != 50f) throw new System.Exception("Expected a fresh 50 HP critter.");
        player.SendMessage("QueueStrike", heavy);
        await Wait.Until(() => hitbox.enabled, timeoutMs: 700, pollMs: 1);
        if (!heavy)
        {
            player.SendMessage("QueueStrike", false);
            await Wait.Until(() => !hitbox.enabled, timeoutMs: 500, pollMs: 1);
            if ((float)life.GetValue(enemy) != 25f) throw new System.Exception("One light hit should leave 25 HP.");
        }
        await Wait.Until(() => enemy.GetComponent<Rigidbody2D>().bodyType == RigidbodyType2D.Dynamic, timeoutMs: 900);
        if ((float)life.GetValue(enemy) != 0f) throw new System.Exception("Unexpected damage on the final hit.");
        await Wait.Until(() => animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"), timeoutMs: 1500);
    }
    finally { UnityEngine.Object.Destroy(enemy.gameObject); }
}
return "Crystal Critters fell to two light contacts or one heavy contact.";
