using UnityEngine;

/// <summary>Remembers safe landings in Main for one defeat retry across a scene reload.</summary>
// Place the camera before ParallaxScript.Start samples its initial position.
[DefaultExecutionOrder(-50)]
public sealed class RunCheckpoints : MonoBehaviour
{
    private enum Stage { Start, Crossing, Cave }
    private static Stage retry;
    private Stage reached;
    private Rigidbody2D body;
    private Animator animator;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRetry() => retry = Stage.Start;

    internal void PrepareRetry() => retry = reached;

    private void Start()
    {
        var player = FindFirstObjectByType<PlayerScript>();
        body = player.GetComponent<Rigidbody2D>();
        animator = player.GetComponent<Animator>();
        var destination = retry;
        ResetRetry();

        if (destination == Stage.Start) return;

        reached = destination;
        bool cave = reached == Stage.Cave;
        if (cave)
        {
            // Both the camera limits and parallax live on this trigger. The player
            // checks for a fatal fall before physics would deliver a trigger event.
            var entrance = FindFirstObjectByType<TriggerCaveFirstCamScript>();
            entrance.SendMessage("OnTriggerEnter2D", player.GetComponent<Collider2D>());
        }

        // Start just above solid ground so the usual landing and movement cues run.
        Vector2 spawn = cave ? new Vector2(124f, -30f) : new Vector2(67f, -2.5f);
        player.transform.position = spawn;
        body.position = spawn;
        var cameraTransform = Camera.main.transform;
        cameraTransform.position = new Vector3(spawn.x, cave ? -29.8f : -1f, cameraTransform.position.z);
    }

#if UNITY_EDITOR || FAYO_SWING_PREVIEW
    private bool checkedPractice;

    private void FixedUpdate()
    {
        // GameManager.Start places Fayo on the practice bank before the first physics tick.
        if (checkedPractice) return;
        checkedPractice = true;
        if (Mathf.Approximately(body.position.x, 48f)) enabled = false;
    }
#endif

    private void LateUpdate()
    {
        if (reached == Stage.Cave || GameManager.instance.BlocksInput ||
            !animator.GetBool("Is Grounded") || Mathf.Abs(body.linearVelocity.y) > .1f) return;

        Vector2 p = body.position;
        // Only a landing on the far bank counts. Falling through the river does not.
        if (p.y > -4f && p.y < -2f && p.x >= 67f && p.x < 86f)
            reached = Stage.Crossing;
        else if (p.y < -30f && p.y > -33f && p.x >= 117f && p.x < 131f)
            reached = Stage.Cave;
    }
}
