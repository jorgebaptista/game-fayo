using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    [SerializeField]
    private float totalDelay = 15f;

    [SerializeField]
    private float mandatoryDelay = 3f;

    [SerializeField]
    private GameObject text;

    private float shownAt;

    private void OnEnable()
    {
        shownAt = Time.unscaledTime;
        text.SetActive(false);
    }

    private void Update()
    {
        float elapsed = Time.unscaledTime - shownAt;
        if (elapsed < mandatoryDelay) return;

        if (!text.activeSelf) text.SetActive(true);
        if (!Input.anyKeyDown && elapsed < totalDelay) return;

        enabled = false;
        GameManager.instance.RestartScene();
    }
}
