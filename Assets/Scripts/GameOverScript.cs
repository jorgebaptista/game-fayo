using UnityEngine;
using Choice = UIManagerScript.Choice;
using Menu = UIManagerScript.Menu;

// UIManager draws through the existing scene reference. Keep the old Canvas and text inactive.
public class GameOverScript : MonoBehaviour
{
    private static readonly Color Honey = new Color(1f, .8f, .44f);
    private static readonly Color Ivory = new Color(1f, .96f, .88f);
    private Texture2D logo, resume, restart, quit;
    private Texture2D endingArt;
    private static Texture2D vignette;
    [SerializeField] private Texture2D foregroundTree;
    private GUIStyle lettering;

    private static float Scale => Mathf.Min(Screen.width / 600f, Screen.height / 720f);
    private static float EndScale => Mathf.Min(Scale, Screen.width / 1080f);
    private static float EndCenter => Screen.width * .73f;

    private static Rect EndRect(float y, float width, float height)
    {
        return new Rect(EndCenter - width * EndScale / 2, Screen.height / 2f + (y - height / 2) * EndScale,
            width * EndScale, height * EndScale);
    }

    private static Rect Centered(float y, float width, float height, bool title = false)
    {
        float s = title ? Mathf.Min(Scale, Screen.width / 980f) : Scale;
        float center = Screen.width * (title ? .30f : .50f);
        return new Rect(center - width * s / 2, Screen.height / 2f + (y - height / 2) * s,
            width * s, height * s);
    }

    internal static Rect Row(Menu menu, int index)
    {
        if (menu == Menu.Controls) return Centered(248, 260, 62);
        if (menu == Menu.Victory) return EndRect(30 + index * 64, 324, 62);
        float start = menu == Menu.Title ? 54 : menu == Menu.Paused ? -76 : -24;
        return Centered(start + index * 68, 324, 64, menu == Menu.Title);
    }

    internal void Draw(Menu menu, Choice[] options, int selected, TitleSequence title)
    {
        if (lettering == null)
        {
            lettering = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                padding = new RectOffset()
            };
            lettering.normal.textColor = Color.white;
            logo = Resources.Load<Texture2D>("FayoMenu/Logo");
            resume = Resources.Load<Texture2D>("FayoMenu/Resume");
            restart = Resources.Load<Texture2D>("FayoMenu/Restart");
            quit = Resources.Load<Texture2D>("FayoMenu/Quit");
        }

        Color original = GUI.color;
        var screen = new Rect(0, 0, Screen.width, Screen.height);
        Color fade = Color.white;
        if (title != null)
        {
            fade.a = title.Draw(screen, menu, foregroundTree);
            if (fade.a <= 0f)
            {
                if (menu == Menu.Studio) DrawStudioAwards(title);
                if (menu == Menu.Intro && title.ShowSkip)
                {
                    GUI.color = Ivory;
                    Label(new Rect(screen.width - 150 * Scale, screen.height - 56 * Scale,
                        60 * Scale, 40 * Scale), "Skip", 17);
                    ControlArt.Button(new Vector2(screen.width-52*Scale, screen.height-36*Scale),
                        30*Scale, FayoInput.Current, FayoInput.Action.Select);
                }
                GUI.color = original;
                return;
            }
        }
        else if (menu == Menu.Victory)
            DrawEnding(screen);
        else
        {
            GUI.color = new Color(.105f, .045f, .15f, .78f);
            GUI.DrawTexture(screen, Texture2D.whiteTexture);
        }

        GUI.color = Ivory * fade;
        if (menu == Menu.Controls)
        {
            if (title != null)
            {
                GUI.color = new Color(.105f, .045f, .15f, .82f);
                GUI.DrawTexture(screen, Texture2D.whiteTexture);
            }
            DrawControls();
        }
        else if (title != null && logo)
            GUI.DrawTexture(Centered(-108 + 4 * Mathf.Sin(Time.unscaledTime * 1.8f) - 25 * (1 - fade.a),
                414, 204, true), logo, ScaleMode.ScaleToFit);
        else if (menu != Menu.Victory)
        {
            string heading = menu switch
            {
                Menu.Paused => "Paused",
                Menu.Defeat => "Game Over",
                _ => "Fayo"
            };
            GUI.DrawTexture(Centered(-166, 560, 76), heading == "Fayo" && logo
                ? logo : MenuLettering.Get(heading), ScaleMode.ScaleToFit);
        }

        float scale = menu == Menu.Victory ? EndScale : Scale;
        for (int i = 0; i < options.Length; i++)
        {
            Rect row = Row(menu == Menu.Intro ? Menu.Title : menu, i);
            Texture2D art = options[i] switch
            {
                Choice.Resume => resume,
                Choice.Restart => menu == Menu.Victory ? MenuLettering.Get("Play Again") : restart,
                Choice.Quit => quit,
                Choice.Title => MenuLettering.Get("Main Menu"),
                Choice.Controls => MenuLettering.Get("How to Play"),
                Choice.Back => MenuLettering.Get("Back"),
                _ => MenuLettering.Get("Play")
            };
            GUI.color = (i == selected ? Honey : Ivory) * fade;
            if (i == selected)
            {
                var previous = GUI.matrix;
                float size = 10 * scale;
                var marker = new Rect(row.x + 14 * scale, row.center.y - size / 2, size, size);
                GUIUtility.RotateAroundPivot(45f, marker.center);
                GUI.DrawTexture(marker, Texture2D.whiteTexture);
                GUI.matrix = previous;
            }
            float height = (i == selected ? 46 : 41) * scale;
            GUI.DrawTexture(new Rect(row.x, row.center.y - height / 2, row.width, height),
                art, ScaleMode.ScaleToFit);
        }

        if (menu == Menu.Paused || menu == Menu.Victory || menu == Menu.Defeat)
            ControlArt.DrawFooter(menu == Menu.Paused, scale, menu == Menu.Victory ? EndCenter : 0f);
        GUI.color = original;
    }

    private void DrawEnding(Rect screen)
    {
        // Frame the resting character on the left of the original festival painting.
        if (!endingArt) endingArt = Resources.Load<Texture2D>("FayoMenu/FestivalBanner");
        var dusk = new Color(.025f, .066f, .105f);
        GUI.color = dusk;
        GUI.DrawTexture(screen, Texture2D.whiteTexture);
        if (endingArt)
        {
            float width = Mathf.Min(.54f * screen.width, .9f * screen.height);
            float height = width * endingArt.height / (.48f * endingArt.width);
            var picture = new Rect(0, (screen.height - height) * .46f, width, height);
            GUI.color = Color.white;
            GUI.DrawTextureWithTexCoords(picture, endingArt, new Rect(0, 0, .48f, 1));
            if (!vignette)
            {
                vignette = new Texture2D(128, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int i = 0; i < 128; i++)
                    vignette.SetPixel(i, 0, new Color(1, 1, 1, Mathf.SmoothStep(0, 1, i / 127f)));
                vignette.Apply(false, true);
            }
            GUI.color = dusk;
            GUI.DrawTexture(new Rect(width * .68f, 0, width * .32f, screen.height), vignette);

            // Let the pinpoints of light in the painting drift while the level is frozen.
            for (int i = 0; i < 9; i++)
            {
                float t = Time.unscaledTime * (.038f + .003f * i) + .38f * i;
                float y = Mathf.Repeat(t, 1f);
                float x = .12f + .64f * Mathf.Repeat(.61f * i, 1f) + .03f * Mathf.Sin(t * 8);
                float diameter = (2f + i % 3) * EndScale;
                var tint = new Color(.56f, 1f, .87f, .65f * Mathf.Sin(y * Mathf.PI));
                GUI.DrawTexture(new Rect(x * width, screen.height * (.93f - .8f * y), diameter, diameter),
                    Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, tint, 0, diameter * .5f);
            }
        }
        GUI.color = Ivory;
        if (logo) GUI.DrawTexture(EndRect(-239, 230, 105), logo, ScaleMode.ScaleToFit);
        GUI.color = Honey;
        GUI.DrawTexture(EndRect(-125, 458, 73), MenuLettering.Get("Demo Complete"), ScaleMode.ScaleToFit);
        GUI.color = Ivory;
        Label(EndRect(-64, 460, 38), "Thank you for playing!", 22, EndScale);
        GUI.color = new Color(.62f, .85f, .79f);
        Label(EndRect(219, 460, 35), "A GAME BY TEAM FAYO", 16, EndScale);
    }

    private void DrawStudioAwards(TitleSequence title)
    {
        float alpha = title.AwardsOpacity;
        if (alpha <= 0f) return;
        var fade = new Color(1, 1, 1, alpha);
        GUI.color = Honey * fade;
        Label(Centered(-227, 590, 40), "WINNER   /   PLAYSTATION TALENTS PORTUGAL 2018", 17);
        GUI.color = Ivory * fade;
        Label(Centered(-169, 590, 78), "Best Children’s Game", 45);

        // Original laurels on Fayo's 11260 × 8110 exhibition banner.
        if (!title.FestivalBanner) return;
        bool wide = Screen.width >= Screen.height * 1.55f;
        float s = Mathf.Min(Scale, Screen.width / (wide ? 1130f : 610f));
        GUI.color = fade;
        void Laurel(int index, float x, float y)
        {
            var uv = new Rect((x - 30) / 11260f, 1f - (y + 690) / 8110f, 1274 / 11260f, 720 / 8110f);
            float dx = wide ? (index - 1.5f) * 272 : (index % 2 - .5f) * 284;
            float dy = wide ? 52 : -4 + index / 2 * 166;
            GUI.DrawTextureWithTexCoords(new Rect(Screen.width / 2f + (dx - 125) * s,
                Screen.height / 2f + (dy - 71) * s, 250 * s, 142 * s), title.FestivalBanner, uv);
        }
        Laurel(0, 6859, 179);
        Laurel(1, 8329, 179);
        Laurel(2, 9819, 179);
        Laurel(3, 9819, 1101);
    }

    [SerializeField] private Texture2D playStationController;
    internal FayoInput.Device ControlsPage { get; set; }
    private void DrawControls() => ControlArt.Draw(ControlsPage, playStationController);

    private void Label(Rect rect, string text, int size, float scale = 0f)
    {
        lettering.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * (scale > 0 ? scale : Scale)));
        GUI.Label(rect, text, lettering);
    }
}
