using UnityEngine;

internal static class HealthHud
{
    // Five standard hits in Main. Keep fractional damage visible within a segment.
    private const int Segments = 5;
    private static readonly Color Plum = new Color(.105f, .045f, .15f, .92f);
    private static readonly Color Honey = new Color(1f, .8f, .44f);
    private static readonly Color Ivory = new Color(1f, .96f, .88f);

    internal static void Draw(float health)
    {
        float scale = Mathf.Min(Screen.width / 600f, Screen.height / 720f);
        for (int i = 0; i < Segments; i++)
        {
            float x = 20 + i * 31;
            Pill(new Rect(x, 20, 28, 16), scale, Plum);
            float fill = Mathf.Clamp01(health * Segments - i);
            if (fill <= 0f) continue;

            float width = 22 * fill;
            Pill(new Rect(x + 3, 23, width, 10), scale, Honey);
            if (width > 6)
                Pill(new Rect(x + 6, 24, width - 6, 3), scale, Ivory);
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
