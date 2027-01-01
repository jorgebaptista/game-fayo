using UnityEngine;
using Menu = UIManagerScript.Menu;

// The level stays stopped while the opening or ending plays on the real-time clock.
internal sealed class TitleSequence
{
    private const float NodTime = .18f;
    private const float WalkStart = NodTime + .22f;
    private const float PanStart = NodTime + 1.94f;
    private const float End = NodTime + 2.8f;
    private const float StudioTime = 4.5f;
    private const float StrikeTime = 18f / 15;
    private readonly Texture2D forest, entrance, face, studio, scarf, sweep;
    private readonly float opened;
    private float started;
    private float Elapsed => Time.unscaledTime - started;
    internal float AwardsOpacity => Mathf.SmoothStep(0, 1, (Elapsed - 1.4f) / .25f) *
        Mathf.SmoothStep(0, 1, (StudioTime - Elapsed) / .28f);
    internal Texture2D FestivalBanner { get; private set; }

    public TitleSequence(Menu menu)
    {
        if (menu == Menu.Strike)
        {
            scarf = Resources.Load<Texture2D>("FayoMenu/Scarf");
            sweep = Resources.Load<Texture2D>("FayoMenu/Sweep");
        }
        else
        {
            if (menu == Menu.Studio)
            {
                studio = Resources.Load<Texture2D>("FayoMenu/BlueDeer");
                FestivalBanner = Resources.Load<Texture2D>("FayoMenu/FestivalBanner");
            }
            forest = Resources.Load<Texture2D>("FayoMenu/Forest");
            entrance = Resources.Load<Texture2D>("FayoMenu/Entrance");
            face = Resources.Load<Texture2D>("FayoMenu/Face");
        }
        opened = started = Time.unscaledTime;
    }

    public void StartWalk() => started = Time.unscaledTime;
    public bool Finished(Menu menu) => Elapsed >= (menu == Menu.Studio ? StudioTime :
        menu == Menu.Strike ? StrikeTime : End);
    public bool ShowSkip => Elapsed > WalkStart && Elapsed < PanStart;

    private static int PortraitPose(float seconds, bool confirming)
    {
        // The last three drawings lower Fayo's head. Play them once on confirmation.
        if (confirming) return 6 + Mathf.Min(2, (int)(seconds / (NodTime / 2f)));

        // Keep the scarf moving on the level poses. Only 3 and 4 have closed eyes.
        float cycle = seconds % 4f;
        if (cycle >= 3.84f) return 5;
        if (cycle >= 3.76f) return 4;
        if (cycle >= 3.68f) return 3;
        return (int)Mathf.PingPong((int)(cycle / .16f), 2f);
    }

    public void Release()
    {
        ReleaseBanner();
        // Only these sequences use the sheets. Release them before resuming the game.
        if (forest) Resources.UnloadAsset(forest);
        if (entrance) Resources.UnloadAsset(entrance);
        if (face) Resources.UnloadAsset(face);
        if (studio) Resources.UnloadAsset(studio);
        if (scarf) Resources.UnloadAsset(scarf);
        if (sweep) Resources.UnloadAsset(sweep);
    }

    internal void ReleaseBanner()
    {
        if (FestivalBanner) Resources.UnloadAsset(FestivalBanner);
        FestivalBanner = null;
    }

    // The returned opacity controls the title lettering and options.
    public float Draw(Rect screen, Menu menu, Texture2D tree)
    {
        GUI.color = Color.white;
        if (menu == Menu.Studio)
        {
            Shade(screen, 1, new Color(.035f, .045f, .09f));
            float opacity = Mathf.SmoothStep(0, 1, Elapsed / .2f) * Mathf.SmoothStep(0, 1, (1.4f - Elapsed) / .24f);
            GUI.color = new Color(1, 1, 1, opacity);
            float h = Mathf.Min(.47f * screen.height, screen.width * .52f);
            GUI.DrawTexture(new Rect(0, (screen.height - h) / 2, screen.width, h), studio, ScaleMode.ScaleToFit);
            return 0;
        }
        if (menu == Menu.Strike)
        {
            Shade(screen, .68f, new Color(.105f, .045f, .15f));
            GUI.color = Color.white;
            int frame = Mathf.Min(17, (int)(Elapsed * 15));
            float h = screen.height;
            float w = h * 16f / 9;
            DrawCell(new Rect((screen.width - w) / 2, 0, w, h), frame < 9 ? scarf : sweep, frame % 9, 3);
            return 0;
        }
        float t = menu == Menu.Intro ? Elapsed : 0f;
        float width = Mathf.Max(screen.width, screen.height * 16f / 9f);
        if (t < WalkStart)
        {
            // Frame Fayo on the right, with the original title and buttons on the left.
            float backdrop = 1.8f * width;
            GUI.DrawTexture(new Rect((screen.width - backdrop) / 2, -.06f * backdrop,
                backdrop, backdrop * 9 / 16), forest);
            Shade(screen, .52f, new Color(.07f, .04f, .15f));
            GUI.color = Color.white;
            float h = Mathf.Min(screen.height * .91f, screen.width * .525f);
            float w = h * 16 / 9;
            var portrait = new Rect(screen.width * .76f - w * .44f, screen.height - h, w, h);
            int pose = menu == Menu.Intro ? PortraitPose(t, true) :
                PortraitPose(Time.unscaledTime - opened, false);
            DrawCell(portrait, face, pose, 3);
            float fade = Mathf.SmoothStep(1, 0, (t - NodTime) / (WalkStart - NodTime));
            Shade(screen, 1 - fade, Color.black);
            return fade;
        }

        // Export 17 is Layer 1. In the trailer Fayo walks up into the clearing, then
        // the camera tracks right past a foreground trunk into the playable forest.
        float pan = Mathf.SmoothStep(0, 1, (t - PanStart) / (End - PanStart));
        float treeWidth = screen.height * .85f;
        float edge = Mathf.Lerp(screen.width + treeWidth / 2, -treeWidth / 2, pan);
        if (edge > 0)
        {
            GUI.BeginGroup(new Rect(0, 0, Mathf.Min(edge, screen.width), screen.height));
            float scale = width / 1920f;
            // Pan only as far as the tree has covered, including on 16:9 displays.
            float x = -.4f * Mathf.Max(0, screen.width - edge);
            GUI.DrawTexture(new Rect(x, screen.height - 1080 * scale, width, 1080 * scale), forest);
            int step = (int)((t - WalkStart) * 13);
            int frame = step < 17 ? 17 - step : (int)Mathf.PingPong(step - 17, 4);
            var corner = new Rect(x + 32 * scale, screen.height - 360 * scale, 672 * scale, 360 * scale);
            DrawCell(corner, entrance, frame, 6);
            Shade(screen, Mathf.SmoothStep(1, 0, (t - WalkStart) / .18f), Color.black);
            GUI.EndGroup();
        }
        if (pan > 0 && tree)
        {
            GUI.color = new Color(.045f, .025f, .09f);
            GUI.DrawTexture(new Rect(edge - treeWidth / 2, -.15f * screen.height,
                treeWidth, 1.4f * screen.height), tree);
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
