using UnityEngine;

// Draw the recovered cels on an unscaled clock while Main is frozen.
internal sealed class TitleSequence
{
    private const float Cut = .36f;
    private const float Turn = Cut + 9f / 12;
    private const float Black = Turn + 18f / 14;
    private const float Duration = Black + .36f;

    private readonly Texture2D forest = Resources.Load<Texture2D>("FayoMenu/Forest");
    private readonly Texture2D entrance = Resources.Load<Texture2D>("FayoMenu/Entrance");
    private readonly Texture2D face = Resources.Load<Texture2D>("FayoMenu/Face");
    private readonly Texture2D scarf = Resources.Load<Texture2D>("FayoMenu/Scarf");
    private readonly Texture2D sweep = Resources.Load<Texture2D>("FayoMenu/Sweep");
    private readonly float opened = Time.unscaledTime;
    private float started;
    private float Elapsed => Time.unscaledTime - started;

    public bool Finished => Elapsed >= Duration;
    public bool ShowSkip => Elapsed > Cut && Elapsed < Black - .32f;
    public void Start() => started = Time.unscaledTime;

    public void Release()
    {
        // These sheets belong only to the opening. Retries never load them.
        Resources.UnloadAsset(forest);
        Resources.UnloadAsset(entrance);
        Resources.UnloadAsset(face);
        Resources.UnloadAsset(scarf);
        Resources.UnloadAsset(sweep);
    }

    // Return the opacity of the logo and menu over the animation.
    public float Draw(Rect screen, bool playingIntro)
    {
        float age = Time.unscaledTime - opened;
        float t = playingIntro ? Elapsed : 0f;
        float width = Mathf.Max(screen.width, screen.height * 16f / 9f);
        float height = width * 9f / 16f;
        GUI.color = Color.white;

        if (t >= Black)
        {
            Shade(screen, Mathf.SmoothStep(1, 0, (t - Black) / (Duration - Black)), Color.black);
            return 0;
        }

        if (t < Cut)
        {
            float zoom = Mathf.SmoothStep(1, 1.24f, t / Cut);
            float scale = width * zoom / 1920f;
            // Anchor the crop to the lower left so narrow displays keep Fayo in frame.
            GUI.DrawTexture(new Rect(0, screen.height - 1080 * scale, 1920 * scale, 1080 * scale), forest);
            int step = Mathf.FloorToInt(age * 12);
            int frame = step < 17 ? 17 - step : (int)Mathf.PingPong(step - 17, 4);
            var corner = new Rect(32 * scale, screen.height - 360 * scale, 672 * scale, 360 * scale);
            DrawCell(corner, entrance, frame, 6);
            float opacity = Mathf.SmoothStep(1, 0, t / .25f);
            Shade(screen, .52f * opacity, new Color(.105f, .045f, .15f));
            return opacity;
        }

        // The reverse angle uses the upper canopy, clear of the distant Fayo.
        GUI.DrawTexture(new Rect((screen.width - 1.8f * width) / 2, -.12f * height,
            1.8f * width, 1.8f * height), forest);
        Shade(screen, .46f, new Color(.07f, .04f, .15f));
        GUI.color = Color.white;
        var closeup = new Rect((screen.width - width) / 2, screen.height - height, width, height);
        if (t < Turn) DrawCell(closeup, face, (int)((t - Cut) * 12), 3);
        else
        {
            int frame = Mathf.Min(17, (int)((t - Turn) * 14));
            DrawCell(closeup, frame < 9 ? scarf : sweep, frame % 9, 3);
        }
        return 0;
    }

    private static void DrawCell(Rect target, Texture2D sheet, int frame, int rows)
    {
        // Sample inside each cell so bilinear filtering cannot pull in a neighboring pose.
        float dx = .5f / sheet.width, dy = .5f / sheet.height;
        var uv = new Rect(frame % 3 / 3f + dx, 1f - (frame / 3 + 1f) / rows + dy,
            1f / 3 - 2 * dx, 1f / rows - 2 * dy);
        GUI.DrawTextureWithTexCoords(target, sheet, uv);
    }

    private static void Shade(Rect screen, float opacity, Color color)
    {
        color.a = opacity;
        GUI.color = color;
        GUI.DrawTexture(screen, Texture2D.whiteTexture);
    }
}
