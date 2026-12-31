using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool gameOver;

    private UIManagerScript uIManager;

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
        // The death animation and OnBecameInvisible can both report the same death.
        if (gameOver) return;
        gameOver = true;
        uIManager.ShowGameOverScreen();
    }

    public void RestartScene()
    {
        // Unloading can hide the dying player after the outgoing UI was destroyed.
        gameOver = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
