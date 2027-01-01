using UnityEngine;

/// <summary>Layers the original cave washes behind the crystals and lights the two lever tips.</summary>
public sealed class CaveLighting : MonoBehaviour
{
    [SerializeField] private Sprite backdrop, blueWash, spark;
    [SerializeField] private Transform[] lamps;
    private SpriteRenderer[] cores;
    private SpriteRenderer entrance, chamber;
    private Transform hero;

    private void Start()
    {
        hero = FindFirstObjectByType<PlayerScript>().transform;
        // The tall gradient covers gaps behind the painted upper chamber on wide screens.
        Layer(backdrop, new Vector2(162f, -26f), new Vector2(125f, 34f), -60);
        entrance = Layer(blueWash, new Vector2(127f, -26f), new Vector2(35f, 36f), 14);
        chamber = Layer(blueWash, new Vector2(182f, -26f), new Vector2(27f, 36f), 14);
        cores = new SpriteRenderer[lamps.Length];
        for (int i = 0; i < lamps.Length; i++)
        {
            var light = new GameObject("Lever ember").AddComponent<SpriteRenderer>();
            light.transform.SetParent(lamps[i], false);
            light.sprite = spark;
            light.sortingLayerName = "Foreground";
            light.sortingOrder = 2;
            cores[i] = light;
        }
        Update();
    }

    private SpriteRenderer Layer(Sprite art, Vector2 center, Vector2 size, int order)
    {
        var layer = new GameObject(art.name).AddComponent<SpriteRenderer>();
        layer.sprite = art;
        layer.sortingLayerName = "Background";
        layer.sortingOrder = order;
        layer.transform.position = center;
        layer.transform.localScale = new Vector3(size.x / art.bounds.size.x, size.y / art.bounds.size.y, 1f);
        layer.transform.SetParent(transform, true);
        return layer;
    }

    private void Update()
    {
        if (!hero) return;
        // Wait until the upper edge of the wash has cleared the descending camera.
        float depth = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-17f, -24f, hero.position.y));
        // The lever room is higher. Keep its lighting steady even at the top of a jump.
        float roomDepth = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-10f, -16f, hero.position.y));
        float t = Time.timeSinceLevelLoad;
        entrance.color = new Color(1f, 1f, 1f, depth * (.38f + .045f * Mathf.Sin(t * .81f)));
        chamber.color = new Color(1f, 1f, 1f, roomDepth * (.26f + .035f * Mathf.Sin(t * .66f + 2f)));
        for (int i = 0; i < cores.Length; i++)
        {
            float pulse = .5f + .5f * Mathf.Sin(t * 2.3f + i * 1.7f);
            cores[i].color = new Color(1f, .94f, .67f, .30f + .38f * pulse);
            cores[i].transform.localScale = Vector3.one * (.72f + .34f * pulse);
        }
    }
}
