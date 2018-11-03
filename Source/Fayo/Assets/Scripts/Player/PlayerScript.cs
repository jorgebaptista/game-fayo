using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#region Debug
#if UNITY_EDITOR
using UnityEditor;
#endif 
#endregion

public class PlayerScript : MonoBehaviour
{
    #region Life
    [Header("Life Properties")]
    [Space]
    [SerializeField]
    private float life = 100f;

    [Space]
    [SerializeField]
    [Tooltip("Force to apply on player after being hurt if not specified on damager.")]
    private float hurtForce = 200f;
    [SerializeField]
    private float deathForce = 200f;

    private bool isAlive;

    private float currentLife;

    public void TakeDamage(float damage, Transform damagerTransform = null)
    {
        if (isAlive)
        {
            currentLife -= damage;

            if (damagerTransform != null) FaceEnemy(damagerTransform);

            if (currentLife <= 0)
            {
                currentLife = 0;
                Die();
            }
            else
            {
                myAnimator.SetTrigger("Hurt");
                StopMovement(true);
                canHaveVelocity = false;

                //UIManager.life blabla
            }
        }
    }

    private void FaceEnemy(Transform damager)
    {
        if ((damager.position.x > transform.position.x && isFacingLeft) || (damager.position.x < transform.position.x && !isFacingLeft))
        {
            Flip();
        }
    }

    public void Hurt(bool toggle = true)
    {
        canHaveVelocity = !toggle;

        if (toggle)
        {
            StopMovement(true);
            myRigidBody2D.AddForce(new Vector2(-hurtForce * transform.right.x, 0));
        }
    }

    private void Die()
    {
        isAlive = false;

        myAnimator.SetTrigger("Die");

        //*********************************
        myCollider2D.sharedMaterial = null;

        StopMovement(stopAllVelocity: true);
        myRigidBody2D.AddForce(new Vector2(-deathForce * transform.right.x, deathForce));
    } 
    #endregion

    #region Movement
    [Header("Movement Settings")]
    [Space]
    [SerializeField]
    private float minMoveSpeed = 1f;
    [SerializeField]
    private float maxMoveSpeed = 5f;
    [SerializeField]
    [Tooltip("Time until movement reaches Max Movement Speed value.")]
    private float accelerationTime = 2f;
    [SerializeField]
    [Tooltip("Time until movement reaches 0 Speed value.")]
    private float deceleration = 9f;

    [Space]
    [SerializeField]
    [Tooltip("Minimum value of run animation according to movement speed")]
    private float minMoveAnimSpeed = 0.7f;
    [SerializeField]
    [Tooltip("Maximum value of run animation according to movement speed")]
    private float maxMoveAnimSpeed = 1.8f;

    private bool isFacingLeft, isMoving, canMove, canHaveVelocity = true;
    private float horizontal, currentHorizontal = 1, currentMoveSpeed;

    private void Flip()
    {
        Vector3 myLocalRotation = transform.localEulerAngles;
        myLocalRotation.y += 180f;
        transform.localEulerAngles = myLocalRotation;

        isFacingLeft = !isFacingLeft;
        currentHorizontal *= -1;
    }

    public void ToggleMove(bool toggle)
    {
        if (!isAttacking)
        {
            canMove = toggle;
            isMoving = toggle;
        }
    }

    public void StopMovement(bool stopXVelocity = false, bool stopAllVelocity = false)
    {
        currentMoveSpeed = 0;
        if (stopXVelocity) myRigidBody2D.velocity = new Vector2(0, myRigidBody2D.velocity.y);
        else if (stopAllVelocity) myRigidBody2D.velocity = Vector2.zero;
    }
    #endregion

    #region Jump
    [Header("Jump Settings")]
    [Space]
    [SerializeField]
    [Tooltip("How strong should jump be in newtons?")]
    private float jumpForce = 300f;
    [SerializeField]
    [Tooltip("How strong should double jump be in newtons?")]
    private float doubleJumpForce = 250f;

    [Space]
    [SerializeField]
    Transform groundCheck;
    [SerializeField]
    private float groundCheckRadius = 0.2f;
    [SerializeField]
    LayerMask groundLayerMask;

    private bool jump, isGrounded, isAirborne, canDoubleJump = true;

    private void Jump()
    {
        //** Double jump limit when near ground??

        myRigidBody2D.velocity = new Vector2(myRigidBody2D.velocity.x, 0);
        myRigidBody2D.AddForce(new Vector2(0, canDoubleJump? doubleJumpForce : jumpForce));
    }

    public void ToggleAirborne(bool toggle)
    {
        isAirborne = toggle;
    }

    public void ToggleCanDoubleJump(bool toggle)
    {
        canDoubleJump = toggle;
    }
    #endregion

    #region Dash
    [Header("Dash Settings")]
    [Space]
    [SerializeField]
    [Tooltip("Force of dash action in newtons.")]
    private float dashForce = 300f;
    [SerializeField]
    [Tooltip("Time in seconds the dash action takes.")]
    private float dashTime = 0.5f;

    private bool dashing;

    private void Dash()
    {
        myRigidBody2D.AddForce(new Vector2(dashForce * transform.right.x, 0));

        Invoke("StopDash", dashTime);
    }

    private void StopDash()
    {
        dashing = false;
    }
    #endregion

    #region Attack
    [Header("Attack Properties")]
    [Space]
    [SerializeField]
    private float damage = 50f;

    [SerializeField]
    BoxCollider2D attackTrigger;

    private bool isAttacking;

    public void ToggleAttack(bool toggle)
    {
        attackTrigger.enabled = toggle;
        isAttacking = toggle;

        if (!toggle) canHaveVelocity = true;
    }

    private void Attack(bool disableVelocity = false)
    {
        isAttacking = true;
        StopMovement();

        if (disableVelocity)
        {
            canHaveVelocity = false;
            StopMovement(true);
        }
    }
    #endregion

    private Animator myAnimator;
    private Rigidbody2D myRigidBody2D;
    private Collider2D myCollider2D;

    private CameraScript cameraScript;

    private void Awake()
    {
        myAnimator = GetComponent<Animator>();
        myRigidBody2D = GetComponent<Rigidbody2D>();
        myCollider2D = GetComponent<Collider2D>();

        cameraScript = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CameraScript>();
    }

    private void Start()
    {
        isAlive = true;
        currentLife = life;
        attackTrigger.enabled = false;
    }

    private void Update()
    {
        if (isAlive)
        {
            horizontal = Input.GetAxisRaw("Horizontal");

            jump = Input.GetButtonDown("Jump");
            if (jump && ((isGrounded && !isAirborne) || (!isGrounded && canDoubleJump)))
            {
                myAnimator.SetTrigger("Jump");
                StopMovement();
            }

            if (isGrounded && !dashing && !isAttacking)
            {
                if (Input.GetButtonDown("Dash"))
                {
                    dashing = true;
                    StopMovement(stopAllVelocity: true);
                }
                else if (Input.GetButtonDown("Melee"))
                {
                    myAnimator.SetTrigger("Melee");
                    Attack();
                }
                else if (Input.GetButtonDown("Ranged"))
                {
                    myAnimator.SetTrigger("Ranged");
                    Attack(true);
                }
            } 
        }
    }

    private void FixedUpdate()
    {
        if (isAlive)
        {
            #region Movement

            //print(isMoving + " && " + (Mathf.Abs(horizontal) > 0));
            //print(currentMoveSpeed);

            //*** Animation bug on movement moving right after movespeed is 0
            myAnimator.SetFloat("Horizontal", Mathf.Abs(horizontal) > 0 || (currentMoveSpeed > 0 && isMoving) ?
                Mathf.Lerp(minMoveAnimSpeed, maxMoveAnimSpeed, currentMoveSpeed / maxMoveSpeed) : 0);

            currentMoveSpeed = (canHaveVelocity && (isMoving || isAirborne) && Mathf.Abs(horizontal) > 0)
                && !(cameraScript.IsOutsideCamera(transform.position.x + transform.right.x)) ?
                Mathf.Clamp(currentMoveSpeed + accelerationTime * Time.deltaTime, minMoveSpeed, maxMoveSpeed) :
                Mathf.Clamp(currentMoveSpeed - deceleration * Time.deltaTime, 0, maxMoveSpeed);

            //if decelaration isn't fast enough, stop immediately
            if (cameraScript.IsOutsideCamera(transform.position.x + transform.right.x + 0.5f)) currentMoveSpeed = 0;

            if (horizontal == 0 && currentMoveSpeed == 0) isMoving = false;
            else if (currentMoveSpeed > 0 && canMove) isMoving = true;

            if (!dashing && canHaveVelocity)
            {
                myRigidBody2D.velocity = new Vector2(currentHorizontal * currentMoveSpeed, myRigidBody2D.velocity.y);
                if (horizontal > 0 && isFacingLeft || horizontal < 0 && !isFacingLeft) Flip();
            }
            #endregion

            if (cameraScript.IsOutsideCamera(positionY: transform.position.y - 0.25f)) Die();
        }

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
        myAnimator.SetBool("Is Grounded", isGrounded);
        myAnimator.SetFloat("Vertical", myRigidBody2D.velocity.y);

        myAnimator.SetBool("Dashing", dashing);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if (collision.GetComponent<EnemyScript>() != null) collision.GetComponent<EnemyScript>().TakeDamage(damage);
        }
    }

    #region Debug
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(groundCheck.position, groundCheckRadius);
    }
#endif 
    #endregion
}