using UnityEngine;
using Choice = UIManagerScript.Choice;
using Menu = UIManagerScript.Menu;

// UIManager draws through the existing scene reference. Keep the old Canvas and text inactive.
public class GameOverScript : MonoBehaviour
{
    private static readonly Color Honey = new Color(1f, .8f, .44f);
    private static readonly Color Ivory = new Color(1f, .96f, .88f);
    private Texture2D logo, resume, restart, quit;
    [SerializeField] private Texture2D foregroundTree;
    private GUIStyle lettering;

    private static float Scale => Mathf.Min(Screen.width / 600f, Screen.height / 720f);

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
        else
        {
            string heading = menu switch
            {
                Menu.Paused => "Paused",
                Menu.Defeat => "Game Over",
                Menu.Victory => "Key Found!",
                _ => "Fayo"
            };
            Label(Centered(-166, 560, 110), heading, 68);
        }

        for (int i = 0; i < options.Length; i++)
        {
            Rect row = Row(menu == Menu.Intro ? Menu.Title : menu, i);
            Texture2D art = options[i] switch
            {
                Choice.Resume => resume,
                Choice.Restart => restart,
                Choice.Quit => quit,
                _ => null
            };
            GUI.color = (i == selected ? Honey : Ivory) * fade;
            if (i == selected)
            {
                var previous = GUI.matrix;
                float size = 10 * Scale;
                var marker = new Rect(row.x + 14 * Scale, row.center.y - size / 2, size, size);
                GUIUtility.RotateAroundPivot(45f, marker.center);
                GUI.DrawTexture(marker, Texture2D.whiteTexture);
                GUI.matrix = previous;
            }
            if (art)
            {
                float height = (i == selected ? 46 : 41) * Scale;
                GUI.DrawTexture(new Rect(row.x, row.center.y - height / 2, row.width, height),
                    art, ScaleMode.ScaleToFit);
            }
            else
            {
                string text = options[i] switch
                {
                    Choice.Title => "MAIN MENU",
                    Choice.Controls => "HOW TO PLAY",
                    Choice.Back => "BACK",
                    _ => "PLAY"
                };
                int size = options[i] == Choice.Controls ? 28 : 32;
                Label(row, text, i == selected ? size + 3 : size);
            }
        }

        if (menu == Menu.Paused || menu == Menu.Victory || menu == Menu.Defeat)
            ControlArt.DrawFooter(menu == Menu.Paused, Scale);
        GUI.color = original;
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

    private void Label(Rect rect, string text, int size)
    {
        lettering.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * Scale));
        GUI.Label(rect, text, lettering);
    }
}
