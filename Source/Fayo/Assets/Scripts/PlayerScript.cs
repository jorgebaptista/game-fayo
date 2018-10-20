using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField]
    float moveSpeed = 5f;

    bool isFacingLeft;

    float horizontal;

    Animator myAnimator;
    Rigidbody2D myRigidBody2D;

    void Awake()
    {
        myAnimator = GetComponent<Animator>();
        myRigidBody2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        horizontal = Input.GetAxis("Horizontal");
    }

    void FixedUpdate()
    {
        myAnimator.SetFloat("Horizontal", Mathf.Abs(horizontal));
        myRigidBody2D.velocity = new Vector2(horizontal * moveSpeed, myRigidBody2D.velocity.y);

        if (horizontal > 0 && isFacingLeft || horizontal < 0 && !isFacingLeft) Flip();
    }

    void Flip()
    {
        Vector3 myLocalRotation = transform.localEulerAngles;
        myLocalRotation.y += 180f;
        transform.localEulerAngles = myLocalRotation;

        isFacingLeft = !isFacingLeft;
    }
}