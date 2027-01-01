using UnityEngine;

public class EndTriggerScript : MonoBehaviour
{
    private PlayerScript player;
    private InteractionHint hint;
    private Vector2 anchor;
    private int ground;
    private SpriteRenderer halo;
    private static Sprite glow;
    private float lightLevel;
    private bool claimed;

    private void Awake()
    {
        // Key.anim uses absolute positions below this scene anchor. Keep both in sync when moving the key.
        anchor = transform.position;
        ground = LayerMask.GetMask("Ground");
        player = FindFirstObjectByType<PlayerScript>();
        hint = new InteractionHint(transform);
    }

    // Keep the reach stable through the key's bob and exclude the platform above it.
    internal bool InReach(Vector2 position)
    {
        Vector2 offset = position - anchor;
        return isActiveAndEnabled && !claimed && Mathf.Abs(offset.x) <= 3.6f &&
            offset.y >= -3.8f && offset.y <= 1.25f &&
            !Physics2D.Linecast(position + Vector2.up * .32f, transform.position, ground);
    }

    private void LateUpdate()
    {
        if (claimed || !player) return;
        bool ready = player.CanGrabKey && InReach(player.transform.position);
        if (ready && !halo) CreateHalo();
        lightLevel = Mathf.MoveTowards(lightLevel, ready ? 1f : 0f, Time.deltaTime * 4f);
        if (halo)
            halo.color = new Color(1f, .72f, .26f, lightLevel * (.39f + .09f * Mathf.Sin(Time.time * 4f)));
        hint.Update(ready ? "Take key" : null, transform.position + Vector3.up * 1.83f,
            3f, FayoInput.Action.Grab);
    }

    private void CreateHalo()
    {
        if (!glow)
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x - 31.5f) / 32f, v = (y - 31.5f) / 32f;
                float a = Mathf.Max(0, 1 - u * u - v * v);
                texture.SetPixel(x, y, new Color(1, 1, 1, a * a));
            }
            texture.Apply(false, true);
            glow = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * .5f,
                size, 0, SpriteMeshType.FullRect);
        }
        halo = new GameObject("Key glow").AddComponent<SpriteRenderer>();
        halo.transform.SetParent(transform, false);
        halo.transform.localScale = new Vector3(3.2f, 4.8f, 1f);
        halo.sprite = glow;
        var art = GetComponent<SpriteRenderer>();
        halo.sortingLayerID = art.sortingLayerID;
        halo.sortingOrder = art.sortingOrder - 1;
    }

    internal System.Collections.IEnumerator PullIn(ScarfScript scarf)
    {
        claimed = true;
        hint.Update(null, default);
        GetComponent<Animator>().enabled = false;
        GetComponent<Collider2D>().enabled = false;
        var start = transform.position;
        var end = player.transform.position + Vector3.up * .38f;
        scarf.ReachForKey(transform);
        yield return new WaitForSecondsRealtime(.24f);
        float caught = Time.unscaledTime;
        while (Time.unscaledTime - caught < .42f)
        {
            float t = (Time.unscaledTime - caught) / .42f;
            float pull = t * t;
            transform.position = Vector3.Lerp(start, end, pull) + Vector3.up * (.35f * Mathf.Sin(Mathf.PI * t));
            transform.localScale = Vector3.one * (1f - .92f * pull);
            transform.localRotation = Quaternion.Euler(0, 0, (end.x - start.x) * -16f * pull);
            if (halo) halo.color = new Color(1f, .86f, .45f, .55f);
            yield return null;
        }
        scarf.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
}
