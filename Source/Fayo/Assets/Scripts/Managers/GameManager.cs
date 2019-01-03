using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class GameManager : MonoBehaviour
{
    private float baseTimer;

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
        uIManager.ShowGameOverScreen();
    }
}
