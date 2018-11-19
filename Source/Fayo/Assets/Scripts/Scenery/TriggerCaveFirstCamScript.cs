using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCaveFirstCamScript : MonoBehaviour
{
    [SerializeField]
    private GameObject parallaxCave;
    [SerializeField]
    private GameObject parallaxForest;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            parallaxCave.SetActive(true);
            parallaxForest.SetActive(false);
        }
    }
}
