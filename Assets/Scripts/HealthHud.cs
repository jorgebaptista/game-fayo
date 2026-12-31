using UnityEngine;

internal sealed class HealthHud
{
    // Five standard hits in Main. Keep fractional damage visible within a segment.
    private const int Segments = 5;
    private static readonly Color Plum = new Color(.105f, .045f, .15f, .94f);
    private static readonly Color Empty = new Color(.32f, .21f, .34f);
    private static readonly Color Lost = new Color(.91f, .31f, .29f);
    private static readonly Color Peach = new Color(1f, .55f, .35f);
    private static readonly Color Honey = new Color(1f, .8f, .44f);
    private static readonly Color Ivory = new Color(1f, .96f, .88f);

    private float previous;
    private float beforeHit;
    private float hitTime;

    // Keep rapid hits connected without bringing back an already drained segment.
    internal float DamageTrail(float health, float now)
    {
        float trail = Mathf.SmoothStep(beforeHit, previous, (now - hitTime - .12f) / .38f);
        if (health < previous)
        {
            beforeHit = trail;
            hitTime = now;
        }
        else if (health > previous)
        {
            // First draw or healing.
            beforeHit = trail = health;
        }
        previous = health;
        return trail;
    }

    internal void Draw(float health)
    {
        // Scaled time holds the animation while menus are open.
        float now = Time.time;
        float trail = DamageTrail(health, now);
        Color life = health <= 1f / Segments
            ? Color.Lerp(Peach, Honey, .25f + .25f * Mathf.Sin(now * Mathf.PI))
            : Honey;
        float scale = Mathf.Min(Screen.width / 600f, Screen.height / 720f);
        Pill(new Rect(17, 17, 162, 24), scale, Plum);
        for (int i = 0; i < Segments; i++)
        {
            float x = 22 + i * 31;
            float width = 28 * Mathf.Clamp01(health * Segments - i);
            float trailingWidth = 28 * Mathf.Clamp01(trail * Segments - i);
            Pill(new Rect(x, 22, 28, 14), scale, Empty);
            if (trailingWidth > width)
                Pill(new Rect(x, 22, trailingWidth, 14), scale, Lost);
            if (width <= 0f) continue;

            Pill(new Rect(x, 22, width, 14), scale, life);
            if (width > 10)
                Pill(new Rect(x + 5, 24, width - 10, 3), scale, Ivory);
        }
    }

    private static void Pill(Rect rect, float scale, Color color)
    {
        rect.position *= scale;
        rect.size *= scale;
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f,
            color, 0f, Mathf.Min(rect.width, rect.height) / 2f);
    }
}
