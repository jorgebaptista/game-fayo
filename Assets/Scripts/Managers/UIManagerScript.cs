using UnityEngine;

// Read pause before the player polls gameplay controls.
[DefaultExecutionOrder(-100)]
public class UIManagerScript : MonoBehaviour
{
    public enum Menu { Playing, Title, Paused, Defeat, Victory, Intro }
    internal enum Choice { Play, Resume, Restart, Title, Quit }

    private static readonly Choice[] Launch = { Choice.Play, Choice.Quit };
    private static readonly Choice[] PauseOptions = { Choice.Resume, Choice.Restart, Choice.Title, Choice.Quit };
    private static readonly Choice[] Results = { Choice.Restart, Choice.Title, Choice.Quit };
    private static bool launchPending;

    [SerializeField] private GameObject gameOverScreen;
    private GameOverScript view;
    private PlayerScript player;
    private readonly HealthHud healthHud = new HealthHud();
    private TitleSequence title;
    private Choice[] options;
    private int selected;
    private int changedFrame = -1;
    private int stick;
    private Vector2 lastMouse;

    public Menu Current { get; private set; }
    /// <summary>Fraction of life shown in gameplay, or null while the HUD is hidden.</summary>
    public float? DisplayedHealth => Current == Menu.Playing && player ? player.HealthFraction : (float?)null;
    public bool BlocksInput => Current != Menu.Playing || changedFrame == Time.frameCount;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetLaunch() => launchPending = !Application.isEditor;

    private void Awake()
    {
        player = FindFirstObjectByType<PlayerScript>();
        view = gameOverScreen.GetComponent<GameOverScript>();
        if (launchPending) Show(Menu.Title);
        launchPending = false;
    }

    internal void Show(Menu menu)
    {
        if (menu == Menu.Title) title = new TitleSequence();
        else if (menu == Menu.Intro) title.Start();
        else if (title != null)
        {
            title.Release();
            title = null;
        }
        Current = menu;
        changedFrame = Time.frameCount;
        Time.timeScale = menu == Menu.Playing ? 1f : 0f;
        options = menu == Menu.Title || menu == Menu.Intro ? Launch :
            menu == Menu.Paused ? PauseOptions : Results;
        selected = 0;
        lastMouse = Input.mousePosition;
        stick = StickDirection();
    }

    private void LateUpdate()
    {
        // Enemy hit-stop can finish in real time while a menu is open.
        if (Current != Menu.Playing) Time.timeScale = 0f;
    }

    private void OnDisable()
    {
        if (Current != Menu.Playing) Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (Current == Menu.Playing) Show(Menu.Paused);
        else if (Current == Menu.Paused) Show(Menu.Playing);
    }

    public void ReturnToTitle()
    {
        if (Current == Menu.Playing || Current == Menu.Title || Current == Menu.Intro) return;
        launchPending = true;
        GameManager.instance.RestartScene();
    }

    public void Confirm()
    {
        if (Current == Menu.Playing) return;
        if (Current == Menu.Intro)
        {
            Show(Menu.Playing);
            return;
        }
        switch (options[selected])
        {
            case Choice.Play:
                Show(Menu.Intro);
                break;
            case Choice.Resume:
                Show(Menu.Playing);
                break;
            case Choice.Restart:
                GameManager.instance.RestartScene();
                break;
            case Choice.Title:
                ReturnToTitle();
                break;
            case Choice.Quit:
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
                break;
        }
    }

    private static int StickDirection()
    {
        float axis = Input.GetAxisRaw("Vertical");
        return axis > .6f ? 1 : axis < -.6f ? -1 : 0;
    }

    private static bool ConfirmPressed() =>
        Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
        Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.JoystickButton0);

    private void Update()
    {
        if (changedFrame == Time.frameCount) return;
        if (Current == Menu.Intro)
        {
            if (title.Finished || ConfirmPressed() || Input.GetMouseButtonDown(0) ||
                Input.GetButtonDown("Cancel") || Input.GetKeyDown(KeyCode.JoystickButton7))
                Show(Menu.Playing);
            return;
        }
        // Cancel also maps to Grab, so only use it when the menu owns input.
        if (Input.GetKeyDown(KeyCode.JoystickButton7) || Input.GetKeyDown(KeyCode.Escape) ||
            (Current == Menu.Paused && Input.GetButtonDown("Cancel")))
        {
            TogglePause();
            return;
        }
        if (Current == Menu.Playing) return;

        int direction = StickDirection();
        int step = direction != stick ? direction : 0;
        stick = direction;
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) step = -1;
        if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) step = 1;
        selected = (selected + step + options.Length) % options.Length;

        Vector2 mouse = Input.mousePosition;
        bool click = Input.GetMouseButtonDown(0);
        if (mouse != lastMouse || click)
        {
            lastMouse = mouse;
            mouse.y = Screen.height - mouse.y;
            for (int i = 0; i < options.Length; i++)
            {
                if (!GameOverScript.Row(Current, i).Contains(mouse)) continue;
                selected = i;
                if (click)
                {
                    Confirm();
                    return;
                }
                break;
            }
        }

        if (ConfirmPressed()) Confirm();
        else if ((Current == Menu.Defeat || Current == Menu.Victory) && Input.GetKeyDown(KeyCode.R))
            GameManager.instance.RestartScene();
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        if (DisplayedHealth is float health)
            healthHud.Draw(health);
        else if (Current != Menu.Playing)
            view.Draw(Current, options, selected, title);
    }
}
