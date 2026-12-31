using UnityEngine;

public class FallTriggerScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponentInParent<PlayerScript>().Rumble(.2f);
            Camera.main.GetComponent<CameraScript>().ShakeCamera(0.3f, 1.5f);
            gameObject.SetActive(false);
        }
    }
}
