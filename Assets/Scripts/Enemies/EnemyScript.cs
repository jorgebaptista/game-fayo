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
    [SerializeField]
    private float life = 50f;

    [SerializeField]
    private float damage = 50f;

    [SerializeField]
    private float fadeSpeed = 2f;

    [SerializeField]
    private float attackDelay = 2f;

    private bool isAttacking;

    private bool facingRight;

    private bool isAlive;

    private bool firstTime = true;

    [SerializeField]
    private float attackDashForce = 200f;

    [SerializeField]
    private Transform eyes;

    [SerializeField]
    private Transform playerCheck;
    [SerializeField]
    private LayerMask playerLayerMask;

    [SerializeField]
    private Collider2D attackTrigger;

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

        attackTrigger.enabled = false;
    }

    public void TakeDamage(float damage)
    {
        if (isAlive)
        {
            life -= 25;
            EndAttack();

            if (life > 0)
            {
                myAnimator.SetTrigger("Hurt");
            }
            else Die();
        }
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
        // The animation event can arrive before the transition to Death.
        if (!isAlive) return;

        myRigidBody2D.linearVelocity = new Vector2(-attackDashForce * transform.right.x, 0);

        attackTrigger.enabled = true;
    }

    private void EndAttack()
    {
        myRigidBody2D.linearVelocity = Vector2.zero;
        isAttacking = false;

        attackTrigger.enabled = false;
    }

    private void FixedUpdate()
    {
        if (isAlive)
        {
            if (!isAttacking && Physics2D.Linecast(eyes.position, playerCheck.position, playerLayerMask))
            {
                if (firstTime)
                {
                    firstTime = false;

                    isAttacking = true;
                    myAnimator.SetTrigger("Attack");
                }

                else
                {
                    StopAllCoroutines();
                    StartCoroutine(DoAttack());
                }
            } 
        }
    }

    private IEnumerator DoAttack()
    {
        isAttacking = true;

        yield return new WaitForSeconds(attackDelay);

        myAnimator.SetTrigger("Attack");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isAlive && attackTrigger.enabled && collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerScript>().TakeDamage(damage, transform);

            EndAttack();
        }
    }

    private void GetHurt()
    {
        StartCoroutine(Hurt());
    }

    private IEnumerator Hurt()
    {
        Camera.main.GetComponent<CameraScript>().ShakeCamera(0.05f, .2f);
        Time.timeScale = 0;

        GetComponent<SpriteRenderer>().color = Color.red;

        yield return new WaitForSecondsRealtime(0.1f);

        GetComponent<SpriteRenderer>().color = Color.white;

        Time.timeScale = 1;
    }

    #region Debug
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Vector3[] guideLines =
        {
            eyes.position,
            playerCheck.position
        };

        Handles.color = Color.red;
        Handles.DrawLines(guideLines);
    }
#endif 
    #endregion
}
