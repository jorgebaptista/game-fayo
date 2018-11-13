using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class GameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField]
    [Tooltip("Time until game restarts and plays trailer if no one is playing")]
    private float noPlayTimer = 60f;

    private float baseTimer;

    private VideoPlayer videoPlayer;
    private UIManagerScript uIManager;

    static public GameManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        GameObject levelManagers = GameObject.FindGameObjectWithTag("LevelManagers");

        uIManager = levelManagers.GetComponentInChildren<UIManagerScript>();
        videoPlayer = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<VideoPlayer>();
    }

    public void RestartScene()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GameOver()
    {
        uIManager.ShowGameOverScreen();
    }

    void Start()
    {
        baseTimer = noPlayTimer;

        videoPlayer.isLooping = true;
        videoPlayer.Play();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Input.GetKeyDown(KeyCode.R)) RestartScene();
            else if (Input.GetKeyDown(KeyCode.T)) videoPlayer.Play();
        }
        else if (Input.anyKey)
        {
            if (videoPlayer.isPlaying) videoPlayer.Stop();
            else baseTimer = Time.time + noPlayTimer;
        }
    }

    private void FixedUpdate()
    {
        if (Time.time > baseTimer && !videoPlayer.isPlaying) RestartScene();
    }
}
