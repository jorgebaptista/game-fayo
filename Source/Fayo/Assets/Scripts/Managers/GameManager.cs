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

    [Space]
    [SerializeField]
    private GameObject pickUpController;

    [Space]
    [SerializeField]
    private GameObject winGameScreen;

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

    public void WinGame()
    {
        winGameScreen.SetActive(true);
    }

    void Start()
    {
        baseTimer = Time.time + noPlayTimer;

        videoPlayer.isLooping = true;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.JoystickButton5))
        {
            if (Input.GetKeyDown(KeyCode.JoystickButton8)) RestartScene();
        }
        else if (Input.GetKey(KeyCode.JoystickButton8))
        {
            videoPlayer.Play();
            pickUpController.SetActive(true);
        }
        else if (Input.anyKey || Input.GetAxisRaw("Horizontal") != 0)
        {
            if (videoPlayer.isPlaying)
            {
                videoPlayer.Stop();
                pickUpController.SetActive(false);
            }
            baseTimer = Time.time + noPlayTimer;
        }
    }

    private void FixedUpdate()
    {
        //if (Time.time > baseTimer && !videoPlayer.isPlaying) RestartScene();
    }
}
