using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#region Debug
#if UNITY_EDITOR
using UnityEditor;
#endif 
#endregion

public class EnemyScript : MonoBehaviour
{
    [Header("Life Properties")]
    [Space]
    ////[SerializeField]
    ////private float life = 50f;

    //[SerializeField]
    //private float damage = 20f;

    [SerializeField]
    private float fadeSpeed = 2f;

    private bool isAttacking;

    private bool facingRight;

    private bool isAlive;

    [SerializeField]
    private float attackDashForce = 200f;

    [SerializeField]
    private Transform eyes;

    [SerializeField]
    private Transform playerCheck;
    [SerializeField]
    private LayerMask playerLayerMask;

    [SerializeField]
    private Transform groundCheck;
    [SerializeField]
    private LayerMask groundLayerMask;

    private SpriteRenderer mySpriteRenderer;
    private Animator myAnimator;
    private Rigidbody2D myRigidBody2D;

    private void Awake()
    {
        mySpriteRenderer = GetComponent<SpriteRenderer>();
        myAnimator = GetComponent<Animator>();
        myRigidBody2D = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        isAlive = true;
    }

    public void TakeDamage(float damage)
    {
        if (isAlive) Die();
    }

    private void Die()
    {
        myAnimator.SetTrigger("Die");

        isAlive = false;
        myRigidBody2D.isKinematic = false;  
    }

    public void StartFade()
    {
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        while (mySpriteRenderer.color.a != 0)
        {
            mySpriteRenderer.color = new Color(1f, 1f, 1f, Mathf.MoveTowards(mySpriteRenderer.color.a, 0f, fadeSpeed * Time.deltaTime));
            yield return null;
        }

        Dismiss();
    }

    private void Dismiss()
    {
        gameObject.SetActive(false);
    }

    private void Attack()
    {
        myRigidBody2D.velocity = new Vector2(-attackDashForce, 0);
    }

    private void EndAttack()
    {
        myRigidBody2D.velocity = Vector2.zero;
        isAttacking = false;
    }

    private void FixedUpdate()
    {
        if (!isAttacking && Physics2D.Linecast(eyes.position, playerCheck.position, playerLayerMask))
        {
            isAttacking = true;
            myAnimator.SetTrigger("Attack");
        }
    }

    #region Debug
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector3[] guideLines =
        {
            eyes.position,
            groundCheck.position,

            eyes.position,
            playerCheck.position
        };

        Handles.color = Color.red;
        Handles.DrawLines(guideLines);
    }
#endif 
    #endregion
}
