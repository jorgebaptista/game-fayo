using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    [Header("Life Properties")]
    [Space]
    [SerializeField]
    private float life = 50f;

    [SerializeField]
    private float damage = 20f;

    private Animator myAnimator;

    private void Awake()
    {
        myAnimator = GetComponent<Animator>();
    }

    public void TakeDamage(float damage)
    {
        myAnimator.SetTrigger("Die");
    }

    private void Die()
    {

    }

}
