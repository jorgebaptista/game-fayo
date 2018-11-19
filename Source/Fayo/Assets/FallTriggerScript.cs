using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure;

public class FallTriggerScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GamePad.SetVibration(PlayerIndex.One, 0, 1);

            Camera.main.GetComponent<CameraScript>().ShakeCamera(0.3f, 1.5f);

            Invoke("Vibrate", 0.2f);
        }
    }

    private void Vibrate()
    {
        GamePad.SetVibration(PlayerIndex.One, 0, 0);

        gameObject.SetActive(false);
    }
}
