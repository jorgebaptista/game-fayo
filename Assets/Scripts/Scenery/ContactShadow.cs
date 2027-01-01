using UnityEngine;

/// <summary>Fits a soft wash to the solid ground beneath a character.</summary>
public sealed class ContactShadow : MonoBehaviour
{
    private static Sprite wash;
    private readonly RaycastHit2D[] hit = new RaycastHit2D[1];
    private ContactFilter2D ground;
    private Collider2D feet;
    private SpriteRenderer actor;
    private SpriteRenderer ink;
    private System.Func<bool> alive;

    /// <summary>Bind the visual to the character's foot collider, including on runtime clones.</summary>
    public static void Attach(Collider2D feet, System.Func<bool> alive)
    {
        if (!feet) return;
        var shadow = feet.GetComponentInChildren<ContactShadow>(true);
        if (!shadow)
        {
            var child = new GameObject("Contact shadow");
            child.transform.SetParent(feet.transform, false);
            shadow = child.AddComponent<ContactShadow>();
            child.AddComponent<SpriteRenderer>();
        }

        shadow.feet = feet;
        shadow.alive = alive;
        shadow.actor = feet.GetComponent<SpriteRenderer>();
        shadow.ground.SetLayerMask(LayerMask.GetMask("Ground"));
        shadow.ground.useTriggers = false;
        shadow.ink = shadow.GetComponent<SpriteRenderer>();
        shadow.ink.enabled = false;
        if (!wash) wash = Paint();
        shadow.ink.sprite = wash;
        shadow.ink.sortingLayerID = shadow.actor.sortingLayerID;
        shadow.ink.sortingOrder = -1;
    }

    private void LateUpdate()
    {
        ink.enabled = actor.enabled && actor.sprite && actor.color.a > 0f &&
                      feet.enabled && alive() && Fit();
    }

    private bool Fit()
    {
        // The kinematic critters hover about 0.45–0.75 units above the cave floor.
        bool hovering = feet is BoxCollider2D;
        float reach = hovering ? 1.15f : .65f;
        float radius = hovering ? .51f : .45f;
        // Physics can be a tick ahead of the visible sprite during a dash.
        Vector2 bottom = feet.transform.TransformPoint(feet.offset);
        bottom.y -= feet.bounds.extents.y;
        var origin = bottom + Vector2.up * .22f;
        if (!Sample(origin, reach, out float center)) return false;

        // Follow shallow slopes across tile seams but reject unsupported ends and steps.
        var side = Vector2.right * radius;
        if (!Sample(origin - side, reach, out float left) ||
            !Sample(origin + side, reach, out float right) ||
            Mathf.Abs(right - left) > radius ||
            Mathf.Abs((left + right) * .5f - center) > .09f ||
            !Sample(origin - side * .5f, reach, out float midLeft) ||
            !Sample(origin + side * .5f, reach, out float midRight) ||
            Mathf.Abs(midLeft - (left + center) * .5f) > .08f ||
            Mathf.Abs(midRight - (right + center) * .5f) > .08f) return false;

        float fade = Mathf.InverseLerp(reach, hovering ? .5f : 0f, bottom.y - center);
        float width = radius * 2f * Mathf.Lerp(.68f, 1f, fade);
        var scale = actor.transform.lossyScale;
        transform.localScale = new Vector3(width / Mathf.Abs(scale.x), .84f / Mathf.Abs(scale.y), 1f);
        float angle = Mathf.Atan2(right - left, radius * 2f) * Mathf.Rad2Deg;
        transform.SetPositionAndRotation(new Vector3(origin.x, center - .025f, actor.transform.position.z),
            Quaternion.Euler(0f, 0f, angle));
        ink.color = new Color(.13f, .09f, .19f, .32f * fade * actor.color.a);
        return true;
    }

    private bool Sample(Vector2 origin, float reach, out float height)
    {
        int count = Physics2D.Raycast(origin, Vector2.down, ground, hit, reach + .22f);
        height = hit[0].point.y;
        return count > 0 && hit[0].fraction > 0f && hit[0].normal.y > .6f;
    }

    private static Sprite Paint()
    {
        const int width = 96, height = 24;
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            float u = (x + .5f) * 2f / width - 1f;
            float v = (y + .5f) * 2f / height - 1f;
            // Slightly uneven brush edge and fine horizontal streaks in the wash.
            v += .045f * Mathf.Sin(9f * u);
            float alpha = Mathf.SmoothStep(0f, 1f, 1f - u * u - 1.25f * v * v);
            alpha *= .83f + .27f * Mathf.PerlinNoise(x * .07f, y * .53f);
            texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
        }
        texture.Apply(false, true);
        return Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.one * .5f,
            width, 0, SpriteMeshType.FullRect);
    }
}
