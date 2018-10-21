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

    [Space]
    [SerializeField]
    [Tooltip("Minimum value of run animation according to movement speed")]
    float minMoveAnimSpeed = 0.7f;
    [SerializeField]
    [Tooltip("Maximum value of run animation according to movement speed")]
    float maxMoveAnimSpeed = 1.8f;

    bool isFacingLeft, isMoving;
    float horizontal, currentMoveSpeed;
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
    }

    void FixedUpdate()
    {
        #region Movement
        currentMoveSpeed = isMoving ? Mathf.Clamp(currentMoveSpeed + accelerationTime * Time.deltaTime, minMoveSpeed, maxMoveSpeed) : 0;
        myRigidBody2D.velocity = new Vector2(horizontal * currentMoveSpeed, myRigidBody2D.velocity.y);

        myAnimator.SetFloat("Horizontal", isMoving? Mathf.Lerp(minMoveAnimSpeed, maxMoveAnimSpeed, currentMoveSpeed / maxMoveSpeed) : 0);

        isMoving = Mathf.Abs(horizontal) > 0;

        if (horizontal > 0 && isFacingLeft || horizontal < 0 && !isFacingLeft) Flip();
        #endregion
    }

    void Flip()
    {
        Vector3 myLocalRotation = transform.localEulerAngles;
        myLocalRotation.y += 180f;
        transform.localEulerAngles = myLocalRotation;

        isMoving = false;
        isFacingLeft = !isFacingLeft;
    }
}