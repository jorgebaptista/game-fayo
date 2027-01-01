using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool gameOver;

    private UIManagerScript uIManager;

    /// <summary>Blocks gameplay while menus own input and during the frame they close.</summary>
    public bool BlocksInput => gameOver || uIManager.BlocksInput;

    static public GameManager instance;

#if UNITY_EDITOR || FAYO_SWING_PREVIEW
    // Keep retries at the crossing for this play session only.
    private static bool practiceSwing;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPractice() => practiceSwing = false;

    private void Start()
    {
        if (!practiceSwing) return;
        var body = FindFirstObjectByType<PlayerScript>().GetComponent<Rigidbody2D>();
        body.position = new Vector2(48f, -3.4f);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.F5) && !Input.GetKeyDown(KeyCode.F6)) return;
        practiceSwing = Input.GetKeyDown(KeyCode.F5);
        RestartScene();
    }
#endif

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        Transform levelManagers = GameObject.FindGameObjectWithTag("GameController").transform;

        uIManager = levelManagers.GetComponentInChildren<UIManagerScript>();
    }

    public void GameOver()
    {
        Finish(UIManagerScript.Menu.Defeat);
    }

    internal void WinGame(EndTriggerScript key, ScarfScript scarf)
    {
        if (BlocksInput) return;
        Finish(UIManagerScript.Menu.Collect);
        StartCoroutine(Ending(key, scarf));
    }

    private System.Collections.IEnumerator Ending(EndTriggerScript key, ScarfScript scarf)
    {
        yield return key.PullIn(scarf);
        uIManager.Show(UIManagerScript.Menu.Strike);
    }

    private void Finish(UIManagerScript.Menu result)
    {
        // The death animation and OnBecameInvisible can both report the same death.
        if (gameOver) return;
        gameOver = true;
        uIManager.Show(result);
    }

    public void RestartScene()
    {
        // Unloading can hide the dying player after the outgoing UI was destroyed.
        gameOver = true;
        // LoadScene completes next frame. Neither the key pull nor the menu may freeze it again.
        StopAllCoroutines();
        if (uIManager) uIManager.enabled = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
