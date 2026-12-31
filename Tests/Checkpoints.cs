// Run in a fresh Main Play Mode session, with swing practice off and controls idle.
// unity command script eval --file Tests/Checkpoints.cs
using UnityEngine;

if (!Application.isPlaying || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Main")
    throw new System.InvalidOperationException("Run in Play Mode in Main.");

for (int stage = 0; stage < 3; stage++)
{
    var ui = UnityEngine.Object.FindFirstObjectByType<UIManagerScript>();
    var player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
    var body = player.GetComponent<Rigidbody2D>();
    var animator = player.GetComponent<Animator>();
    if (stage == 0)
    {
        body.position = new Vector2(68f, -2f);
    }
    else if (stage == 1)
    {
        // Recreate the cave entrance before the player's first below-ground physics check.
        var entrance = UnityEngine.Object.FindFirstObjectByType<TriggerCaveFirstCamScript>();
        entrance.SendMessage("OnTriggerEnter2D", player.GetComponent<Collider2D>());
        body.position = new Vector2(124f, -28f);
    }
    // Teleporting can leave the old ground flag set until the next physics step.
    await Wait.Until(() => body.position.y < (stage == 0 ? -3f : -30f) &&
        animator.GetBool("Is Grounded") && Mathf.Abs(body.linearVelocity.y) < .1f &&
        Mathf.Abs(body.position.x - (stage == 0 ? 68f : 124f)) < .2f, timeoutMs: 5000);
    int landed = Time.frameCount;
    await Wait.Until(() => Time.frameCount > landed + 2, timeoutMs: 2000);
    if (stage < 2)
    {
        GameManager.instance.GameOver();
        if (ui.Current != UIManagerScript.Menu.Defeat) throw new System.Exception("Expected defeat.");
        ui.Confirm();
    }
    else GameManager.instance.RestartScene();

    await Wait.Until(() => !ui && GameManager.instance, timeoutMs: 6000);
    var next = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
    var spawn = next.GetComponent<Rigidbody2D>();
    float expected = stage == 0 ? 67f : stage == 1 ? 124f : -.55f;
    await Wait.Until(() => next.GetComponent<Animator>().GetBool("Is Grounded"), timeoutMs: 5000);
    if (Mathf.Abs(spawn.position.x - expected) > .2f || GameManager.instance.BlocksInput)
        throw new System.Exception($"Stage {stage} spawned at {spawn.position}.");
    bool cave = stage == 1;
    if ((spawn.position.y < -30f) != cave || Camera.main.GetComponent<CameraScript>().IsOutsideCameraY(-32f) == cave ||
        !GameObject.Find(cave ? "Parallax Manager/Cave" : "Parallax Manager/Forest") || !GameObject.Find("Door"))
        throw new System.Exception($"Stage {stage} has incorrect camera, scenery or door state.");
}
return "Post-swing and cave defeat retries plus full restart passed.";
