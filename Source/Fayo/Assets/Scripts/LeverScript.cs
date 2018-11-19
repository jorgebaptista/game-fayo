using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverScript : MonoBehaviour
{
    private Animator myAnimator;

    [SerializeField]
    private GameObject crystalBlock;

    private void Awake()
    {
        myAnimator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Lever Trigger"))
        {
            myAnimator.enabled = true;

            crystalBlock.SetActive(false);

            Camera.main.GetComponent<CameraScript>().ShakeCamera(2f, .1f);

            GetComponent<Collider2D>().enabled = false;
        }
    }
}
