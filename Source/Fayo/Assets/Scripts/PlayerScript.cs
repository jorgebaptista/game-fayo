using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    float deaccelerationTime = 5f;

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

        //canMove = true;
    }

    public void ToggleMove(bool toggle)
    {
        canMove = toggle;
        isMoving = toggle;
    }
    #endregion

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

        print(currentMoveSpeed);
    }

    void FixedUpdate()
    {
        #region Movement
        myAnimator.SetFloat("Horizontal", Mathf.Abs(horizontal) > 0 || currentMoveSpeed > 0 ? Mathf.Lerp(minMoveAnimSpeed, maxMoveAnimSpeed, currentMoveSpeed / maxMoveSpeed) : 0);

        currentMoveSpeed = isMoving && Mathf.Abs(horizontal) > 0? Mathf.Clamp(currentMoveSpeed + accelerationTime * Time.deltaTime, minMoveSpeed, maxMoveSpeed) : 
            Mathf.Clamp(currentMoveSpeed - deaccelerationTime * Time.deltaTime, 0, maxMoveSpeed);

        myRigidBody2D.velocity = new Vector2(currentHorizontal * currentMoveSpeed, myRigidBody2D.velocity.y);

        if (!(Mathf.Abs(horizontal) > 0)) isMoving = false;
        else if (currentMoveSpeed > 0 && canMove) isMoving = true;

        if (horizontal > 0 && isFacingLeft || horizontal < 0 && !isFacingLeft) Flip();
        #endregion
    }
}