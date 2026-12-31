using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool gameOver;

    private UIManagerScript uIManager;

    /// <summary>Blocks gameplay while menus own input and during the frame they close.</summary>
    public bool BlocksInput => gameOver || uIManager.BlocksInput;

    static public GameManager instance;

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

    public void WinGame()
    {
        Finish(UIManagerScript.Menu.Victory);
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
        // LoadScene completes next frame. Stop the outgoing menu from freezing it again.
        if (uIManager) uIManager.enabled = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
