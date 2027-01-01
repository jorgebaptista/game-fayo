using UnityEngine;

/// <summary>Drifts a fixed pool of pollen and leaves behind the actors in Main.</summary>
public sealed class ForestDrift : MonoBehaviour
{
    private struct Speck
    {
        public SpriteRenderer renderer;
        public Vector2 gust;
        public float phase, size, speed;
        public bool leaf;
    }

    private readonly Speck[] pool = new Speck[21];
    private Camera view;
    private Transform player;
    private Vector2 previous;
    private Texture2D atlas;
    private Sprite pollen, leaf;

    private void Start()
    {
        view = Camera.main;
        var hero = FindFirstObjectByType<PlayerScript>();
        if (!view || !hero) return;
        player = hero.transform;
        previous = player.position;
        CreateSprites();

        var random = new System.Random(173);
        float Sample() => (float)random.NextDouble();
        Vector2 span = Span();
        for (int i = 0; i < pool.Length; i++)
        {
            bool isLeaf = i < 3;
            var item = new GameObject(isLeaf ? "Drift leaf" : "Drift pollen");
            item.transform.SetParent(transform, true);
            // Stagger the initial heights so leaves don't fall in a cluster.
            float height = isLeaf ? (i + Sample()) / 3f : Sample();
            item.transform.position = (Vector2)view.transform.position +
                new Vector2((Sample() - 0.5f) * span.x, (height - 0.5f) * span.y);
            var sprite = item.AddComponent<SpriteRenderer>();
            sprite.sprite = isLeaf ? leaf : pollen;
            sprite.sortingLayerName = "Player";
            sprite.sortingOrder = -100;
            pool[i] = new Speck
            {
                renderer = sprite, leaf = isLeaf, phase = Sample() * 6.28f,
                size = isLeaf ? 0.16f + Sample() * 0.09f : 0.09f + Sample() * 0.08f,
                speed = 0.75f + Sample() * 0.5f
            };
        }
        Drift(view.transform.position, span, previous, Vector2.zero, 0f);
    }

    private Vector2 Span()
    {
        return 2f * view.orthographicSize * new Vector2(view.aspect, 1f) + Vector2.one * 2f;
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (!player || !view || dt <= 0f) return;
        Vector2 position = player.position;
        Drift(view.transform.position, Span(), position, position - previous, dt);
        previous = position;
    }

    private void Drift(Vector2 center, Vector2 span, Vector2 hero, Vector2 travel, float dt)
    {
        Vector2 min = center - span * 0.5f;
        for (int i = 0; i < pool.Length; i++)
        {
            ref Speck s = ref pool[i];
            Transform item = s.renderer.transform;
            Vector2 pos = item.position;
            float proximity = Mathf.Clamp01(1f - (pos - hero).sqrMagnitude / 5f);
            s.gust += proximity * (travel * 0.65f + Vector2.up * travel.magnitude * 0.4f);
            s.gust = Vector2.ClampMagnitude(s.gust, 1.8f) * Mathf.Exp(-2.2f * dt);
            s.phase += dt * s.speed * (s.leaf ? 2.3f : 1f);
            float sway = Mathf.Sin(s.phase);
            Vector2 breeze = s.leaf
                ? new Vector2(0.18f + 0.56f * sway, -0.55f + 0.15f * Mathf.Cos(s.phase))
                : new Vector2(0.12f + 0.09f * sway, 0.04f + 0.1f * Mathf.Cos(s.phase));
            pos += dt * (breeze * s.speed + s.gust);

            // Only recycle outside the padded view, including after a checkpoint jump.
            if (pos.x < min.x || pos.x >= min.x + span.x ||
                pos.y < min.y || pos.y >= min.y + span.y)
            {
                pos.x = min.x + Mathf.Repeat(pos.x - min.x, span.x);
                pos.y = min.y + Mathf.Repeat(pos.y - min.y, span.y);
                s.gust = Vector2.zero;
            }
            item.position = pos;
            // Match LevelAmbience's forest and cave boundaries at each sprite's depth.
            float depth = Mathf.InverseLerp(-6f, -24f, pos.y);
            if (s.leaf)
            {
                item.rotation = Quaternion.Euler(0f, 0f, 55f * sway + s.phase * 28f);
                item.localScale = new Vector3(1f, 0.2f + 0.8f * Mathf.Abs(sway), 1f) * s.size;
                s.renderer.color = new Color(0.92f, 0.72f, 0.32f, 0.55f * Mathf.Max(0f, 1f - 2f * depth));
            }
            else
            {
                item.localScale = Vector3.one * s.size * (1f - 0.25f * depth);
                Color tint = Color.Lerp(new Color(1f, 0.94f, 0.56f, 0.65f),
                    new Color(0.55f, 0.87f, 1f, 0.36f), depth);
                tint.a *= 0.74f + 0.26f * sway;
                s.renderer.color = tint;
            }
        }
    }

    private void CreateSprites()
    {
        // A soft halo with a bright core and a tapered, two-tone blade share one texture.
        atlas = new Texture2D(64, 32, TextureFormat.RGBA32, false);
        for (int y = 0; y < 32; y++)
        for (int x = 0; x < 32; x++)
        {
            float u = (x - 15.5f) / 16f, v = (y - 15.5f) / 16f;
            float r = u * u + v * v;
            float alpha = 0.42f * Mathf.Exp(-5f * r) + 0.58f * Mathf.Exp(-36f * r);
            atlas.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            float blade = 0.42f * (0.9f - u * u) - Mathf.Abs(v);
            float shade = v > 0f ? 1f : 0.74f;
            atlas.SetPixel(x + 32, y, new Color(shade, shade, shade, Mathf.Clamp01(blade * 16f)));
        }
        atlas.Apply(false, true);
        Sprite Slice(int x) => Sprite.Create(atlas, new Rect(x, 0, 32, 32),
            Vector2.one * 0.5f, 32f, 0, SpriteMeshType.FullRect);
        pollen = Slice(0);
        leaf = Slice(32);
    }

    private void OnDestroy()
    {
        foreach (var s in pool)
            if (s.renderer) Destroy(s.renderer.gameObject);
        Destroy(pollen);
        Destroy(leaf);
        Destroy(atlas);
    }
}
