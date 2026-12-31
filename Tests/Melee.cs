// Start Main in Play Mode and leave the controls idle.
// unity command script eval --file Tests/Melee.cs
using UnityEngine;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
var animator = player.GetComponent<Animator>();
var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
var horizontal = typeof(PlayerScript).GetField("horizontal", flags);
var hitbox = (BoxCollider2D)typeof(PlayerScript).GetField("attackTrigger", flags).GetValue(player);
await Wait.Until(() => Time.timeSinceLevelLoad > 3 && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"),
    timeoutMs: 6000);
if (hitbox.enabled) throw new System.Exception("Melee hitbox active before the first swing.");

// Turn and strike together, repeat without steering, then turn back.
float initial = Mathf.Sign(hitbox.transform.position.x - player.transform.position.x);
foreach (float input in new[] { -initial, 0f, initial })
{
    float expected = input == 0f ? -initial : input;
    horizontal.SetValue(player, input);
    animator.SetTrigger("Melee");
    player.SendMessage("Attack", false);
    horizontal.SetValue(player, 0f);
    if ((hitbox.transform.position.x - player.transform.position.x) * expected <= 0f)
        throw new System.Exception($"Melee faced the wrong way at the press with input {input}.");
    await Wait.Until(() => hitbox.enabled, timeoutMs: 1500, pollMs: 1);
    if ((hitbox.transform.position.x - player.transform.position.x) * expected <= 0f)
        throw new System.Exception($"Active hitbox on the wrong side with input {input}.");
    await Wait.Until(() => !hitbox.enabled && animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"),
        timeoutMs: 3000);
}
return "Melee turned on the press, kept facing at neutral and recovered after each swing.";
