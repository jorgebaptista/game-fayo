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
    #region Movement
    [Header("Movement Settings")]
    [Space]
    [SerializeField]
    float minMoveSpeed = 1f;
    [SerializeField]
    float maxMoveSpeed = 5f;
    [SerializeField]
    [Tooltip("Time until movement reaches Max Movement Speed value.")]
    float accelerationTime = 2f;
    [SerializeField]
    [Tooltip("Time until movement reaches 0 Speed value.")]
    float deceleration = 9f;

    [Space]
    [SerializeField]
    [Tooltip("Minimum value of run animation according to movement speed")]
    float minMoveAnimSpeed = 0.7f;
    [SerializeField]
    [Tooltip("Maximum value of run animation according to movement speed")]
    float maxMoveAnimSpeed = 1.8f;

    bool isFacingLeft, isMoving, canMove;
    float horizontal, currentHorizontal = 1, currentMoveSpeed;

    void Flip()
    {
        Vector3 myLocalRotation = transform.localEulerAngles;
        myLocalRotation.y += 180f;
        transform.localEulerAngles = myLocalRotation;

        isFacingLeft = !isFacingLeft;
        currentHorizontal *= -1;
    }

    public void ToggleMove(bool toggle)
    {
        canMove = toggle;
        isMoving = toggle;
    }
    #endregion

    #region Jump
    [Header("Jump Settings")]
    [Space]
    [SerializeField]
    [Tooltip("How strong should jump be in newtons?")]
    float jumpForce = 300f;
    [SerializeField]
    [Tooltip("How strong should double jump be in newtons?")]
    float doubleJumpForce = 250f;

    [Space]
    [SerializeField]
    Transform groundCheck;
    [SerializeField]
    float groundCheckRadius = 0.2f;
    [SerializeField]
    LayerMask groundLayerMask;

    bool jump, isGrounded, isAirborne, canDoubleJump = true;

    void Jump()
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

    [SerializeField]
    [Tooltip("Force of dash action in newtons.")]
    float dashForce = 200f;

    bool dash;

    void Dash()
    {

    }

    Animator myAnimator;
    Rigidbody2D myRigidBody2D;

    void Awake()
    {
        myAnimator = GetComponent<Animator>();
        myRigidBody2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        jump = Input.GetButtonDown("Jump");
        if (jump && ((isGrounded && !isAirborne) || (!isGrounded && canDoubleJump)))
        {
            myAnimator.SetTrigger("Jump");
            currentMoveSpeed = 0;
        }

        dash = Input.GetButtonDown("Dash");
        if (dash) myAnimator.SetTrigger("Dash");

        //print(isMoving + " && " + (Mathf.Abs(horizontal) > 0));
        //print(currentMoveSpeed);
    }

    void FixedUpdate()
    {
        #region Movement

        //*** Animation bug on movement moving right after movespeed is 0
        myAnimator.SetFloat("Horizontal", Mathf.Abs(horizontal) > 0 || (currentMoveSpeed > 0 && isMoving)? 
            Mathf.Lerp(minMoveAnimSpeed, maxMoveAnimSpeed, currentMoveSpeed / maxMoveSpeed) : 0);

        currentMoveSpeed = (isMoving || isAirborne) && Mathf.Abs(horizontal) > 0 ? Mathf.Clamp(currentMoveSpeed + accelerationTime * Time.deltaTime, minMoveSpeed, maxMoveSpeed) : 
            Mathf.Clamp(currentMoveSpeed - deceleration * Time.deltaTime, 0, maxMoveSpeed);

        myRigidBody2D.velocity = new Vector2(currentHorizontal * currentMoveSpeed, myRigidBody2D.velocity.y);

        if (horizontal == 0 && currentMoveSpeed == 0) isMoving = false;
        else if (currentMoveSpeed > 0 && canMove) isMoving = true;

        if (horizontal > 0 && isFacingLeft || horizontal < 0 && !isFacingLeft) Flip();
        #endregion

        #region Jump
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);

        myAnimator.SetBool("Is Grounded", isGrounded);
        myAnimator.SetFloat("Vertical", myRigidBody2D.velocity.y); 
        #endregion
    }

    #region Debug
#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(groundCheck.position, groundCheckRadius);
    }
#endif 
    #endregion
}