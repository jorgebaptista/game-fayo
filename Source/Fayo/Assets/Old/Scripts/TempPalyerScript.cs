//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//#if UNITY_EDITOR
//using UnityEditor;
//#endif

//public class PlayerScript : MonoBehaviour {

//    private Rigidbody2D myRigidBody2D;
//    private CapsuleCollider2D myCollider2D;
//    private Animator myAnimator;

//    [Header("Player Porperties")]
//    [SerializeField] private float speed = 3f;
//    [SerializeField] private float dragCoeficient;

//    [Space]
//    [Header("Jump Properties")]
//    [SerializeField] private float jumpForce = 350f;
//    [SerializeField] private float maxJumpForce = 350f;
//    [SerializeField] private float minJumpForce = 200f;
//    [SerializeField] private float fallGravity = 3;
//    [SerializeField] private float initialGravity = 1;
//    [SerializeField] private float jumpTime = 0.40f;
//    private float jumpTimeCounter;

//    [Header("Dash Properties")]
//    [SerializeField] private float dashSpeed = 200f;
//    [SerializeField] private float startDashTime = 0.4f;
//    private float dashTime;
//    [SerializeField] private float dashTimer = 4f;

//    [Header("Attack Properties")]
//    [SerializeField] private Collider2D meleeAttackTrigger;
//    [SerializeField] private Collider2D rangedAttackTrigger;

//    [Header("Ground Check")]
//    [Space]
//    [SerializeField]
//    private Transform groundCheck;
//    [SerializeField]
//    private LayerMask groundLayerMask;
//    [SerializeField]
//    private float groundCheckRadius = 0.3f;
//    private Collider2D[] groundCheckColliders = new Collider2D[1];


//    private bool isAlive = true;
//    private bool facingRight = true;
//    private float horizontalMove;
//    private float verticalSpeed;
//    private Vector3 myLocalRotation;

//    private bool jump = false;
//    private bool melee = false;
//    private bool shoot = false;
//    private bool dash = false;
//    private bool rangedAtk = false;
//    private bool isGrounded = false;
//    private bool isAttacking = false;
//    private bool isJumping = false;
//    private bool isDashing = false;

//    private bool interact = false;
//    private bool canTakeDamage = true;
//    private bool canDoubleJump = true;
//    private bool canDash = true;

//    private void Awake() {
//        myRigidBody2D = GetComponent<Rigidbody2D>();
//        myCollider2D = GetComponent<CapsuleCollider2D>();
//        myAnimator = GetComponent<Animator>();
//    }
//    // Use this for initialization
//    void Start () {
//        myRigidBody2D.gravityScale = initialGravity;
//        meleeAttackTrigger.enabled = false;
//        rangedAttackTrigger.enabled = false;
//        dashTime = startDashTime;

//	}
	
//	// Update is called once per frame
//	void Update () {
//        if (isAlive) {
//            horizontalMove = Input.GetAxis("Horizontal");
//            if (!jump) {
//                jump = Input.GetButtonDown("Jump");
//            }
//            if (!melee) {
//                melee = Input.GetButtonDown("Fire1");
//            }
//            if (!dash) {
//                dash = Input.GetButtonDown("Dash");
//            }
//            if (!rangedAtk) {
//                rangedAtk = Input.GetButtonDown("Ranged Atk");
//            }
//            isJumping = Input.GetButton("Jump");

//            //Tirardepois
//            if (Input.GetKeyDown(KeyCode.K)){
//                myRigidBody2D.AddForce(Vector2.up* 4, ForceMode2D.Impulse);
//            }
//        }

//	}

//    private void FixedUpdate() {
//        if (isAlive) {
//            if ((horizontalMove > 0 && !facingRight) || (horizontalMove < 0 && facingRight)) {
//                Flip();
//            }

//            verticalSpeed = myRigidBody2D.velocity.y;

//            myRigidBody2D.velocity = new Vector2(horizontalMove * speed, verticalSpeed);

//            myAnimator.SetFloat("Horizontal Speed", Mathf.Abs(horizontalMove));

//            isGrounded = false;

//            if (Physics2D.OverlapCircleNonAlloc(
//                    groundCheck.position,
//                    groundCheckRadius,
//                    groundCheckColliders,
//                    groundLayerMask) > 0) {
//                isGrounded = true;
//                myAnimator.SetBool("Is Grounded", true);
//            }
//            else {
//                myAnimator.SetBool("Is Grounded", false);
//            }

//            if(verticalSpeed < 0) {
//                myRigidBody2D.gravityScale = fallGravity;
//            }
//            if (isGrounded) {
//                canDoubleJump = true;
//                isJumping = false;
//                myRigidBody2D.gravityScale = 1;
//            }
//            if(!isAttacking) {
//                if (melee) {
//                    isAttacking = true;
//                    myAnimator.SetTrigger("Melee");
//                }
//                if (rangedAtk) {
//                    isAttacking = true;
//                    myAnimator.SetTrigger("Ranged");
//                }
//            }

//            if (dash && !isDashing) {

//                StartCoroutine(Dash());
//                myAnimator.SetTrigger("Dash");
//            }
//            if (rangedAtk) {
//                //FAzer Ranged Attack
//                print("Atauquei longe!");
//            }

//            if (jump) {
//                if (isGrounded) {
//                    isJumping = true;
//                    jumpTimeCounter = jumpTime;
//                    myAnimator.SetTrigger("Jump");
//                } else {
//                    if (canDoubleJump) {
//                        canDoubleJump = false;
//                        myAnimator.SetTrigger("Double Jump");
//                    }
//                }
//            }
//            myAnimator.SetFloat("Vertical Speed", verticalSpeed);

           

//            jump = false;
//            melee = false;
//            rangedAtk = false;
//            shoot = false;
//            interact = false;
//            dash = false;
//        }
//    }

//    private void Jump() {
//        jumpForce = maxJumpForce;
//        myRigidBody2D.velocity = Vector2.zero;
//        myRigidBody2D.AddForce(new Vector2(0f, jumpForce));
//       // myAnimator.SetTrigger("Jump");
//    }

//    private IEnumerator Dash() {
//        isDashing = true;
//        while(dashTime > 0) {
//            gameObject.layer = 12;
//            dashTime -= Time.deltaTime;

//            if (facingRight) {
//                myRigidBody2D.velocity = Vector2.right * dashSpeed;
//            }
//            else {
//                myRigidBody2D.velocity = Vector2.left * dashSpeed;
//            }
//            yield return null;
//        }
//        //myRigidBody2D.AddForce(new Vector2(5, 0), ForceMode2D.Impulse);
//        isDashing = false;
//        gameObject.layer = 9;
//        dashTime = startDashTime;
//    }

//    private void DynamicJump() {
//        jumpForce = minJumpForce;
//        myRigidBody2D.velocity = Vector2.zero;
//        while (jumpTimeCounter > 0 && isJumping == true) {
//            jumpTimeCounter -= Time.deltaTime;
//            jumpForce += 20 * Time.deltaTime;
//            myRigidBody2D.AddForce(new Vector2(0f, jumpForce));
//            Mathf.Clamp(jumpForce, minJumpForce, maxJumpForce);
//        }
//        Mathf.Clamp(jumpForce,minJumpForce, maxJumpForce);
//        //myRigidBody2D.AddForce(new Vector2(0f, jumpForce));
//        print(jumpForce);
//    }

//    private void SetJumpFallGravity() {
//        //myRigidBody2D.gravityScale = fallGravity;
//    }

//    private void SetDoubleJumpInitialGravity() {
//        //if (isDoubleJumpSameGravity) {
//        //    myRigidBody2D.gravityScale = initialGravity;
//        //}
//    }

//    public void SetStopDrag(bool state) {
//        if (state) {
//            myRigidBody2D.drag = dragCoeficient;
//        } else {
//            if (!state) {
//                myRigidBody2D.drag = 1;
//            }
//        }
//    }

//    public void EndAttack() {
//        isAttacking = false;
//    }

//    public void SetMeleeAttackTriggerEnabled(bool enabled) {
//        meleeAttackTrigger.enabled = enabled;
//    }

//    public void SetRangedAttackTriggerEnabled(bool enabled) {
//        rangedAttackTrigger.enabled = enabled;
//    }

//    private void Flip() {
//        myLocalRotation = transform.localEulerAngles;
//        myLocalRotation.y += 180f;
//        transform.localEulerAngles = myLocalRotation;
//        facingRight = !facingRight;
//    }

//#if UNITY_EDITOR
//    private void OnDrawGizmosSelected() {
//        Handles.color = new Color(0, 1.0f, 0, 0.2f);
//        Handles.DrawSolidDisc(groundCheck.position, Vector3.forward, groundCheckRadius);
//    }
//#endif
//}
