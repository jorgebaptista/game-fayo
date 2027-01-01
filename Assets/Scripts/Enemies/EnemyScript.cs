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

    private float nextAttack;
    private float resumePose;
    private Color normalTint;
    private Vector2 recoil;
    private HitBurst burst;
    private AudioManagerScript audioManager;
    private Transform player;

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
        normalTint = mySpriteRenderer.color;
        ContactShadow.Attach(GetComponent<BoxCollider2D>(), () => isAlive);
        audioManager = FindFirstObjectByType<AudioManagerScript>();
        var hero = FindFirstObjectByType<PlayerScript>();
        if (hero) player = hero.transform;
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
            life -= damage;
            EndAttack();
            ShowImpact(life <= 0f);
            if (damage > 0f && audioManager)
                audioManager.PlaySound(life <= 0f ? "EnemyBreak" : "EnemyHit", gameObject);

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
        nextAttack = Time.time + attackDelay;
        myRigidBody2D.linearVelocity = Vector2.zero;
        isAttacking = false;

        attackTrigger.enabled = false;
    }

    private void FixedUpdate()
    {
        if (isAlive)
        {
            if (resumePose > 0) return;
            if (recoil.sqrMagnitude > 0)
            {
                Vector2 step = Vector2.ClampMagnitude(recoil, 2.8f * Time.fixedDeltaTime);
                myRigidBody2D.MovePosition(myRigidBody2D.position + step);
                recoil -= step;
                return;
            }
            if (!isAttacking && Time.time >= nextAttack &&
                Physics2D.Linecast(eyes.position, playerCheck.position, playerLayerMask))
            {
                isAttacking = true;
                myAnimator.SetTrigger("Attack");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isAlive && attackTrigger.enabled && collision.CompareTag("Player"))
        {
            collision.GetComponent<PlayerScript>().TakeDamage(damage, transform);

            EndAttack();
        }
    }

    // Hold the struck pose locally. The player, other enemies and pause menu keep their clocks.
    private void ShowImpact(bool finishing)
    {
        myAnimator.ResetTrigger("Attack");
        myAnimator.speed = 0f;
        resumePose = Time.time + (finishing ? .072f : .045f);
        mySpriteRenderer.color = new Color(1f, .52f, .34f);
        float side = player && player.position.x > transform.position.x ? -1f : 1f;
        recoil = finishing ? Vector2.zero : new Vector2(.20f * side, 0f);
        burst ??= new HitBurst(mySpriteRenderer);
        burst.Play(side, finishing);
    }

    private void Update()
    {
        burst?.Tick();
        if (resumePose == 0f || Time.time < resumePose) return;
        resumePose = 0f;
        myAnimator.speed = 1f;
        mySpriteRenderer.color = normalTint;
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
