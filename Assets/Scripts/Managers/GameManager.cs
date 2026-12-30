using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private bool gameOver;

    private UIManagerScript uIManager;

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
