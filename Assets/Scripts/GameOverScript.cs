using UnityEngine;
using Choice = UIManagerScript.Choice;
using Menu = UIManagerScript.Menu;

// UIManager draws through the existing scene reference. Keep the old Canvas and text inactive.
public class GameOverScript : MonoBehaviour
{
    private static readonly Color Honey = new Color(1f, .8f, .44f);
    private static readonly Color Ivory = new Color(1f, .96f, .88f);
    private Texture2D forest, logo, resume, restart, quit;
    private GUIStyle lettering;

    private static float Scale => Mathf.Min(Screen.width / 600f, Screen.height / 720f);

    private static Rect Centered(float y, float width, float height)
    {
        float s = Scale;
        return new Rect((Screen.width - width * s) / 2, Screen.height / 2f + (y - height / 2) * s,
            width * s, height * s);
    }

    internal static Rect Row(Menu menu, int index)
    {
        float start = menu == Menu.Title ? 86 : menu == Menu.Paused ? -56 : -24;
        return Centered(start + index * 72, 300, 68);
    }

    internal void Draw(Menu menu, Choice[] options, int selected)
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
            if (menu == Menu.Title) forest = Resources.Load<Texture2D>("FayoMenu/Forest");
        }

        Color original = GUI.color;
        var screen = new Rect(0, 0, Screen.width, Screen.height);
        if (menu == Menu.Title && forest)
        {
            GUI.color = Color.white;
            GUI.DrawTexture(screen, forest, ScaleMode.ScaleAndCrop);
        }
        GUI.color = new Color(.105f, .045f, .15f, menu == Menu.Title ? .6f : .78f);
        GUI.DrawTexture(screen, Texture2D.whiteTexture);

        GUI.color = Ivory;
        if (menu == Menu.Title && logo)
            GUI.DrawTexture(Centered(-108, 500, 244), logo, ScaleMode.ScaleToFit);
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
            Rect row = Row(menu, i);
            Texture2D art = options[i] switch
            {
                Choice.Resume => resume,
                Choice.Restart => restart,
                Choice.Quit => quit,
                _ => null
            };
            GUI.color = i == selected ? Honey : Ivory;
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
            else Label(row, options[i] == Choice.Title ? "MAIN MENU" : "PLAY",
                i == selected ? 36 : 32);
        }

        GUI.color = Honey;
        string hint = menu switch
        {
            Menu.Title => "Enter to select     /     Esc to pause in game",
            Menu.Paused => "Esc to resume     /     Enter to select",
            _ => "R to retry     /     Enter to select"
        };
        Label(Centered(258, 540, 40), hint, 19);
        GUI.color = original;
    }

    private void Label(Rect rect, string text, int size)
    {
        lettering.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * Scale));
        GUI.Label(rect, text, lettering);
    }
}
