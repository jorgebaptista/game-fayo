using UnityEngine;

/// <summary>Flutters away from an approaching player and settles back over its flower.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class Butterfly : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float approachRadius = 2.5f;
    [SerializeField] private float flightDistance = 1.8f;
    [SerializeField] private float lift = 0.8f;
    [SerializeField] private float flightDuration = 0.7f;
    [SerializeField] private float returnDuration = 1.1f;
    [SerializeField] private float restWingTime = 0.18f;
    [SerializeField] private float flightWingTime = 0.07f;
    [SerializeField] private float bob = 0.06f;

    private SpriteRenderer spriteRenderer;
    private Transform player;
    private Vector3 home;
    private float progress;
    private float direction = 1f;
    private float wingTime;
    private int frameIndex;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        home = transform.position;
        player = FindFirstObjectByType<PlayerScript>()?.transform;
        if (frames != null && frames.Length > 0)
            spriteRenderer.sprite = frames[0];
    }

    private void Update()
    {
        if (!player) return;

        bool nearHome = Vector2.Distance(player.position, home) <= approachRadius;
        if (nearHome)
        {
            if (progress == 0f)
            {
                float away = transform.position.x - player.position.x;
                direction = Mathf.Abs(away) < 0.05f ? 1f : Mathf.Sign(away);
            }
            progress = Mathf.MoveTowards(progress, 1f,
                Time.deltaTime / Mathf.Max(0.01f, flightDuration));
        }
        else
        {
            progress = Mathf.MoveTowards(progress, 0f,
                Time.deltaTime / Mathf.Max(0.01f, returnDuration));
        }

        float eased = Mathf.SmoothStep(0f, 1f, progress);
        float x = home.x + direction * flightDistance * eased;
        float y = home.y + lift * Mathf.Sin(eased * Mathf.PI * 0.5f);
        y += Mathf.Sin(Time.time * 2.2f + home.x) * bob;

        transform.position = new Vector3(x, y, home.z);
        // The original artwork faces left.
        if (progress > 0f) spriteRenderer.flipX = nearHome ? direction > 0f : direction < 0f;

        wingTime += Time.deltaTime;
        float interval = progress > 0.01f && progress < 1f
            ? flightWingTime : restWingTime;
        if (wingTime >= Mathf.Max(0.05f, interval) && frames != null &&
            frames.Length > 0)
        {
            wingTime = 0f;
            frameIndex = (frameIndex + 1) % frames.Length;
            spriteRenderer.sprite = frames[frameIndex];
        }
    }
}
