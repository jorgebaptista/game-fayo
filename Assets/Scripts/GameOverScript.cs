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
                if (menu == Menu.Studio) DrawStudioAwards(title.StudioOpacity);
                if (menu == Menu.Intro && title.ShowSkip)
                {
                    GUI.color = Ivory;
                    Label(new Rect(screen.width - 176 * Scale, screen.height - 56 * Scale,
                        160 * Scale, 40 * Scale), "Skip  /  Enter", 17);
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

        if (menu == Menu.Title || menu == Menu.Intro)
        {
            var award = Centered(278, 430, 76, true);
            DrawAward(award.center, award.width / 430f, "WINNER", ChildrensGame, fade, true);
        }
        else if (menu != Menu.Controls)
        {
            GUI.color = Honey;
            string hint = menu == Menu.Paused ? "Esc to resume     /     Enter to select" : "R to retry     /     Enter to select";
            Label(Centered(268, 540, 40), hint, 19);
        }
        GUI.color = original;
    }

    private const string ChildrensGame = "Best Children’s Game";
    private const string Festival = "PlayStation Talents Portugal  ·  2018";

    private void DrawStudioAwards(float alpha)
    {
        var fade = new Color(1, 1, 1, alpha);
        float s = Mathf.Min(Screen.width / 850f, Screen.height / 720f);
        var center = new Vector2(Screen.width * .5f, Screen.height * .76f);
        GUI.color = Ivory * fade;
        lettering.fontSize = Mathf.RoundToInt(19 * s);
        GUI.Label(new Rect(0, center.y - 85 * s, Screen.width, 32 * s), Festival, lettering);
        DrawAward(center + Vector2.left * (188 * s), s, "WINNER", ChildrensGame, fade);
        DrawAward(center + Vector2.right * (188 * s), s, "NOMINEE", "Best Game", fade);
    }

    private void DrawAward(Vector2 center, float s, string result, string category, Color fade, bool showFestival = false)
    {
        void Line(float y, int size, string text, Color color)
        {
            lettering.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * s));
            var line = new Rect(center.x - 170 * s, center.y + (y - 14) * s, 340 * s, 28 * s);
            GUI.color = color * fade;
            GUI.Label(line, text, lettering);
        }
        Line(showFestival ? -24 : -15, 15, result, Honey);
        Line(showFestival ? 0 : 11, 21, category, Ivory);
        if (showFestival) Line(25, 14, Festival, Ivory);

        // Two small sprigs frame the credit without importing a platform logo.
        GUI.color = Color.white;
        var original = GUI.matrix;
        float inner = showFestival ? 168 : 130;
        for (int side = -1; side <= 1; side += 2)
        {
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f;
                var node = center + new Vector2(side * (inner + 24 * t * (2 - t)), 33 - 53 * t) * s;
                for (int leaf = -1; leaf <= 1; leaf++)
                {
                    if (i == 5 && leaf != 0) continue;
                    float angle = side * (43 * (1 - t) + 35 * leaf);
                    GUIUtility.RotateAroundPivot(angle, node);
                    float width = leaf == 0 && i < 5 ? 1.4f : 5f;
                    GUI.DrawTexture(new Rect(node.x - width * .5f * s, node.y - 15 * s, width * s, 15 * s),
                        Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, Honey * fade,
                        Vector4.zero, new Vector4(width, 0, width, 0) * s);
                    GUI.matrix = original;
                }
            }
        }
    }

    private void DrawControls()
    {
        GUI.color = Ivory;
        Label(Centered(-264, 540, 72), "How to play", 50);
        void Binding(float y, string action, string key)
        {
            var row = Centered(y, 510, 45);
            GUI.color = Ivory;
            lettering.alignment = TextAnchor.MiddleLeft;
            Label(row, action, 24);
            GUI.color = Honey;
            lettering.alignment = TextAnchor.MiddleRight;
            Label(row, key, 24);
        }
        Binding(-185, "Move", "A / D   or   arrows");
        Binding(-135, "Jump / double jump", "Space");
        Binding(-85, "Dash", "Left Shift");
        Binding(-35, "Light attack", "Left Ctrl");
        Binding(15, "Heavy attack", "Left Alt");
        Binding(65, "Grab / push", "E");
        Binding(115, "Release swing", "Space   or   E");
        Binding(165, "Pause", "Esc");
        lettering.alignment = TextAnchor.MiddleCenter;
    }

    private void Label(Rect rect, string text, int size)
    {
        lettering.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * Scale));
        GUI.Label(rect, text, lettering);
    }
}
