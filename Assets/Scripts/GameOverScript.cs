using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    [SerializeField]
    private float totalDelay = 15f;

    [SerializeField]
    private float mandatoryDelay = 3f;

    [SerializeField]
    private GameObject text;

    private bool canRestart;

    private float baseTimer;

    private void Start()
    {
        Invoke("CanRestart", mandatoryDelay);
    }

    private void CanRestart()
    {
        text.SetActive(true);

        baseTimer = totalDelay - mandatoryDelay + Time.unscaledTime;

        canRestart = true;
    }

    private void Update()
    {
        //if (Input.anyKey && canRestart) GameManager.instance.RestartScene();
    }

    private void FixedUpdate()
    {
        //if (canRestart && baseTimer < Time.unscaledTime) GameManager.instance.RestartScene();
    }
}
