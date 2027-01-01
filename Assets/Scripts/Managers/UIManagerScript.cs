using UnityEngine;

// Read pause before the player polls gameplay controls.
[DefaultExecutionOrder(-100)]
public class UIManagerScript : MonoBehaviour
{
    public enum Menu { Playing, Title, Paused, Defeat, Victory, Intro, Studio, Strike, Controls }
    internal enum Choice { Play, Resume, Restart, Title, Quit, Controls, Back }

    private static readonly Choice[] Launch = { Choice.Play, Choice.Controls, Choice.Quit };
    private static readonly Choice[] PauseOptions = { Choice.Resume, Choice.Controls, Choice.Restart, Choice.Title, Choice.Quit };
    private static readonly Choice[] ControlsOptions = { Choice.Back };
    private static readonly Choice[] Results = { Choice.Restart, Choice.Title, Choice.Quit };
    private static Menu launch;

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
    private RunCheckpoints checkpoints;

    public Menu Current { get; private set; }
    /// <summary>Fraction of life shown in gameplay, or null while the HUD is hidden.</summary>
    public float? DisplayedHealth => Current == Menu.Playing && player ? player.HealthFraction : (float?)null;
    public bool BlocksInput => Current != Menu.Playing || changedFrame == Time.frameCount;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetLaunch() => launch = Application.isEditor ? Menu.Playing : Menu.Studio;

    private void Awake()
    {
        player = FindFirstObjectByType<PlayerScript>();
        view = gameOverScreen.GetComponent<GameOverScript>();
        if (launch != Menu.Playing) Show(launch);
        launch = Menu.Playing;
        checkpoints = gameObject.AddComponent<RunCheckpoints>();
    }

    internal void Show(Menu menu)
    {
        if (Current == Menu.Studio && menu != Menu.Studio) title?.ReleaseBanner();
        if (menu == Menu.Victory && Current != Menu.Strike) menu = Menu.Strike;
        if (menu == Menu.Studio || menu == Menu.Strike || menu == Menu.Title)
            title ??= new TitleSequence(menu);
        else if (menu == Menu.Intro) title.StartWalk();
        else if (title != null && menu != Menu.Controls)
        {
            title.Release();
            title = null;
        }
        Current = menu;
        if (menu == Menu.Controls) view.ControlsPage = FayoInput.Current;
        changedFrame = Time.frameCount;
        Time.timeScale = menu == Menu.Playing ? 1f : 0f;
        options = menu == Menu.Title || menu == Menu.Intro ? Launch :
            menu == Menu.Paused ? PauseOptions : menu == Menu.Controls ? ControlsOptions : Results;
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

    private bool InSequence => Current == Menu.Studio || Current == Menu.Intro || Current == Menu.Strike;

    public void TogglePause()
    {
        if (Current == Menu.Controls) { Confirm(); return; }
        if (Current == Menu.Playing) Show(Menu.Paused);
        else if (Current == Menu.Paused) Show(Menu.Playing);
    }

    public void ReturnToTitle()
    {
        if (Current != Menu.Paused && Current != Menu.Victory && Current != Menu.Defeat) return;
        launch = Menu.Title;
        GameManager.instance.RestartScene();
    }

    public void Confirm()
    {
        if (Current == Menu.Playing) return;
        if (InSequence)
        {
            Show(Current == Menu.Studio ? Menu.Title : Current == Menu.Strike ? Menu.Victory : Menu.Playing);
            return;
        }
        switch (options[selected])
        {
            case Choice.Controls:
                Show(Menu.Controls);
                break;
            case Choice.Back:
                Show(title != null ? Menu.Title : Menu.Paused);
                break;
            case Choice.Play:
                Show(Menu.Intro);
                break;
            case Choice.Resume:
                Show(Menu.Playing);
                break;
            case Choice.Restart:
                RestartFromMenu();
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

    private void Update()
    {
        var previous = FayoInput.Current;
        FayoInput.Poll();
        if (Current == Menu.Controls && previous != FayoInput.Current)
            view.ControlsPage = FayoInput.Current;
        if (changedFrame == Time.frameCount) return;
        if (InSequence)
        {
            if (Current == Menu.Strike && Input.GetKeyDown(KeyCode.R))
                GameManager.instance.RestartScene();
            else if (title.Finished(Current) || FayoInput.Pressed(FayoInput.Action.Select) || Input.GetMouseButtonDown(0) ||
                FayoInput.PadPressed(FayoInput.Action.Grab) || FayoInput.Pressed(FayoInput.Action.Pause))
                Confirm();
            return;
        }
        if (FayoInput.Pressed(FayoInput.Action.Pause) ||
            ((Current == Menu.Paused || Current == Menu.Controls) && FayoInput.PadPressed(FayoInput.Action.Grab)))
        {
            TogglePause();
            return;
        }
        if (Current == Menu.Playing) return;
        if (Current == Menu.Controls)
        {
            int tab = Input.GetKeyDown(KeyCode.LeftArrow) ? -1 : Input.GetKeyDown(KeyCode.RightArrow) ? 1 : 0;
            if (tab != 0) view.ControlsPage = (FayoInput.Device)(((int)view.ControlsPage + tab +
                FayoInput.PageCount) % FayoInput.PageCount);
        }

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
            if (Current == Menu.Controls && click)
                for (int i = 0; i < FayoInput.PageCount; i++)
                    if (ControlArt.Tab(i).Contains(mouse))
                    {
                        view.ControlsPage = (FayoInput.Device)i;
                        return;
                    }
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

        if (FayoInput.Pressed(FayoInput.Action.Select)) Confirm();
        else if ((Current == Menu.Defeat || Current == Menu.Victory) && Input.GetKeyDown(KeyCode.R))
            RestartFromMenu();
    }

    private void RestartFromMenu()
    {
        if (Current == Menu.Defeat) checkpoints.PrepareRetry();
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
