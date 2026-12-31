using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XInputDotNetPure;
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
    private float life = 150f;

    [Space]
    [SerializeField]
    [Tooltip("Force to apply on player after being hurt if not specified on damager.")]
    private float hurtForce = 200f;
    [SerializeField]
    private float deathForce = 200f;

    private bool isAlive;

    private float currentLife;

    private Transform damagerTransf;
    private bool pendingHurt;

    public void TakeDamage(float damageReceived, Transform damagerTransform = null)
    {
        if (isAlive)
        {
            damagerTransf = damagerTransform;
            queuedStrike = false;
            if (isAttacking) ToggleAttack(false);
            takingHit = true;

            currentLife -= damageReceived;

            if (damagerTransform != null) FaceEnemy(damagerTransform);

            if (currentLife <= 0)
            {
                currentLife = 0;
                Die();
            }
            else
            {
                pendingHurt = true;
                myAnimator.SetTrigger("Hurt");
                StopMovement(true);
                canHaveVelocity = false;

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
        // The previous reaction can exit after the next hit has already arrived.
        if (!toggle && pendingHurt) return;
        pendingHurt = false;
        takingHit = toggle;
        canHaveVelocity = !toggle;

        if (toggle)
        {
            StopMovement(stopAllVelocity: true);

            if (!damagerTransf) return;
            if (damagerTransf.position.x > transform.position.x)
            {
                myRigidBody2D.AddForce(new Vector2(-hurtForce, 0));

                if (isFacingLeft) Flip();
            }
            else
            {
                myRigidBody2D.AddForce(new Vector2(hurtForce, 0));

                if (!isFacingLeft) Flip();
            }
        }
    }

    private void Die()
    {
        isAlive = false;

        StartCoroutine(RumbleJoystick());

        myAnimator.SetTrigger("Die");

        StopMovement(stopAllVelocity: true);
        myRigidBody2D.AddForce(new Vector2(-deathForce * transform.right.x, deathForce));
    } 

    private IEnumerator RumbleJoystick(float rumbleTime = .5f)
    {
        GamePad.SetVibration(PlayerIndex.One, 0, 1f);

        yield return new WaitForSecondsRealtime(rumbleTime);

        GamePad.SetVibration(PlayerIndex.One, 0, 0);
    }
    #endregion

    #region Movement
    [Header("Movement Properties")]
    [Space]
    [SerializeField]
    private float minMoveSpeed = 2f;
    [SerializeField]
    private float maxMoveSpeed = 5f;
    [SerializeField]
    [Tooltip("Time until movement reaches Max Movement Speed value.")]
    private float accelerationTime = 0.5f;
    [SerializeField]
    [Tooltip("Time until movement reaches 0 Speed value.")]
    private float deceleration = 3f;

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
        if (stopXVelocity) myRigidBody2D.linearVelocity = new Vector2(0, myRigidBody2D.linearVelocity.y);
        else if (stopAllVelocity) myRigidBody2D.linearVelocity = Vector2.zero;
    }
    #endregion

    #region Jump
    [Header("Jump Properties")]
    [Space]
    [SerializeField]
    [Tooltip("How strong should jump be in newtons?")]
    private float jumpForce = 250f;
    [SerializeField]
    [Tooltip("How strong should double jump be in newtons?")]
    private float doubleJumpForce = 300f;
    [SerializeField, Min(1f)]
    [Tooltip("Gravity multiplier on descent only. Leaves the jump apex and swing unchanged.")]
    private float fallMultiplier = 1.28f;

    [Space]
    [SerializeField]
    Transform groundCheck;
    [SerializeField]
    private float groundCheckRadius = 0.2f;
    [SerializeField]
    LayerMask groundLayerMask;

    private bool jump, isGrounded, isAirborne, canDoubleJump = true;

    private void Jump(int jumpIndex)
    {
        PlayMovement("Jump", "MelodicJump");
        // Frame-zero events can fire before the animator changes double-jump eligibility.
        float force = jumpIndex == 1 ? doubleJumpForce : jumpForce;
        myRigidBody2D.linearVelocity = new Vector2(myRigidBody2D.linearVelocity.x, 0);
        myRigidBody2D.AddForce(Vector2.up * force);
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
    [Header("Dash Properties")]
    [Space]
    [SerializeField]
    [Min(0f)] private float dashDistance = 2.66f;
    [SerializeField, Min(0.01f)] private float dashTime = 0.14f;
    [SerializeField, Min(0f)] private float dashCooldown = 0.3f;

    private int dashTicks, totalDashTicks;
    private float dashVelocity, nextDashTime;
    private DashTrail dashTrail;
    private bool isDashing => dashTicks > 0;

    private void Dash()
    {
        if (Time.time < nextDashTime) return;
        // Lock the direction at the press, before the next physics step turns the sprite.
        if (horizontal != 0f && (horizontal < 0f) != isFacingLeft) Flip();
        totalDashTicks = Mathf.Max(1, Mathf.RoundToInt(dashTime / Time.fixedDeltaTime));
        dashTicks = totalDashTicks;
        dashVelocity = (isFacingLeft ? -dashDistance : dashDistance) / (totalDashTicks * Time.fixedDeltaTime);
        dashTrail.Begin();
        nextDashTime = Time.time + dashCooldown;
        myAnimator.SetBool("Dashing", true);
    }

    /// <summary>End the burst when a jump or another state interrupts it.</summary>
    public void CancelDash()
    {
        dashTicks = 0;
        myAnimator.SetBool("Dashing", false);
    }

    private float DashSpeed()
    {
        // The symmetric ramp averages to one, so tuning the burst preserves range.
        if (totalDashTicks == 1) return dashVelocity;
        float remaining = (dashTicks - 1f) / (totalDashTicks - 1f);
        return dashVelocity * Mathf.Lerp(0.45f, 1.55f, remaining);
    }

    private void LateUpdate()
    {
        dashTrail.Tick(isAlive && isDashing);
    }
    #endregion

    #region Attack
    [Header("Attack Properties")]
    [Space]
    [Tooltip("Heavy scarf damage. Ground and aerial light strikes deal half this amount.")]
    [SerializeField]
    private float damage = 50f;

    [SerializeField]
    BoxCollider2D attackTrigger;

    private bool isAttacking;
    private bool takingHit, airStrikeUsed, queuedStrike, queuedLong, runningStrike;
    private float queueExpires, queuedDirection, chainUntil;
    private int lightChain;
    private float attackMoveScale = 1f;
    private float strikeDamage;
    private readonly HashSet<EnemyScript> struck = new HashSet<EnemyScript>();

    // Keep one intent, never a backlog of attacks after the button is released.
    private void QueueStrike(bool longStrike)
    {
        queuedStrike = true;
        queuedLong = longStrike;
        queuedDirection = horizontal;
        queueExpires = Time.time + .19f;
    }

    private void UpdateStrikes()
    {
#if UNITY_EDITOR || FAYO_COMBAT_PREVIEW
        if (Input.GetKeyDown(KeyCode.F7)) SpawnPracticeCritter();
#endif
        if (isGrounded && myRigidBody2D.linearVelocity.y <= .1f)
        {
            if (airStrikeUsed && !isAttacking && isAirborne && !takingHit)
                myAnimator.Play("Base Layer.Jump.Land", 0, 0f);
            if (!isAttacking) airStrikeUsed = false;
        }
        if (takingHit || isSwinging || isPushing || scarf.activeSelf || jump ||
            Input.GetButtonDown("Grab") || Input.GetButtonDown("Dash"))
        {
            queuedStrike = false;
            return;
        }

        if (Input.GetButtonDown("Melee")) QueueStrike(false);
        else if (Input.GetButtonDown("Ranged")) QueueStrike(true);
        if (!queuedStrike) return;
        if (Time.time > queueExpires) { queuedStrike = false; return; }
        if (!isAttacking && !isDashing && !isGrounded && !queuedLong && !airStrikeUsed)
            StartQueuedStrike();
    }

    private void StartQueuedStrike()
    {
        queuedStrike = false;
        if (horizontal == 0f && queuedDirection != 0f && (queuedDirection < 0f) != isFacingLeft) Flip();
        Attack(queuedLong);
    }

#if UNITY_EDITOR || FAYO_COMBAT_PREVIEW
    private EnemyScript practiceCritter;

    private void SpawnPracticeCritter()
    {
        var spot = myRigidBody2D.position + new Vector2(isFacingLeft ? -4.4f : 4.4f, 1f);
        var floor = Physics2D.Raycast(spot, Vector2.down, 10f, groundLayerMask);
        if (!floor || isSwinging) return;
        var source = System.Array.Find(FindObjectsByType<EnemyScript>(FindObjectsSortMode.None),
            enemy => enemy != practiceCritter);
        if (!source) return;
        if (practiceCritter) Destroy(practiceCritter.gameObject);
        practiceCritter = Instantiate(source, floor.point + .98f * Vector2.up,
            Quaternion.Euler(0, isFacingLeft ? 180 : 0, 0));
    }
#endif

    public void ToggleAttack(bool toggle)
    {
        if (toggle && (!isAlive || takingHit)) return;
        attackTrigger.enabled = toggle;
        isAttacking = toggle;

        if (!toggle) canHaveVelocity = true;
    }

    private void Attack(bool longStrike = false)
    {
        if (takingHit || !isAlive) return;
        // A turn and strike can arrive together before FixedUpdate locks facing during the attack.
        if (horizontal != 0f && (horizontal < 0f) != isFacingLeft) Flip();
        // Enter the authored attack directly, including from turn, landing and jump states.
        // The running clip already branches back to falling when there is no ground.
        bool airborne = !isGrounded || isAirborne;
        if (airborne) airStrikeUsed = true;
        bool chaining = Time.time < chainUntil;
        runningStrike = airborne || (chaining ? !runningStrike : horizontal != 0f);
        bool groundLight = !longStrike && !airborne;
        // A buffered follow-up must not change the damage of the current swing.
        strikeDamage = longStrike ? damage : damage * .5f;
        lightChain = groundLight ? (chaining ? Mathf.Min(3, lightChain + 1) : 1) : 0;
        chainUntil = groundLight ? Time.time + .48f : 0f;
        // Keep a single swipe mobile. Repeated swings trade ground speed for pressure.
        attackMoveScale = longStrike ? 0f : lightChain == 3 ? .65f : lightChain == 2 ? .8f : 1f;
        if (longStrike) StopMovement(stopXVelocity: true);
        myAnimator.ResetTrigger("Melee");
        myAnimator.ResetTrigger("Ranged");
        myAnimator.Play(longStrike ? "Base Layer.Attack.Ranged.Start" :
            runningStrike ? "Base Layer.Attack.Melee.Run Start" : "Base Layer.Attack.Melee.Idle Start", 0, 0f);
        struck.Clear();
        PlayEffect("Attack");
        isAttacking = true;
    }
    #endregion

    #region Swing
    [Header("Swing/Grab Properties")]
    [Space]
    [SerializeField]
    [Tooltip("Force applied when player is swinging presses button to move")]
    private float baseSwingForce = 10f;
    [SerializeField]
    [Tooltip("BASE Force applied when player leaves swing")]
    private float swingJumpForce = 10f;
    [SerializeField]
    private float swingDrag = 3f;

    [Space]
    [SerializeField]
    private GameObject scarf;
    [SerializeField]
    private Transform swingTarget;
    [SerializeField]
    private LayerMask branchLayerMask;

    private bool isSwinging;

    private bool isPushing;

    public bool IsOnLeverRoom { get; set; }

    private bool onBranch;
    public bool CanLeaveBranch { private get; set; }
    public bool IsTargettingBranch { get; private set; }
    public bool IsThrowingSwing { private get; set; }

    public Collider2D BranchCollider { get; private set; }

    private DistanceJoint2D myDistanceJoint2D;

    [Space]
    [SerializeField]
    private Collider2D pushTrigger;

    private void ThrowScarf()
    {
        scarf.SetActive(true);
    }

    public void AttachToBranch(bool toggle = true)
    {
        if (toggle)
        {
            foreach (Collider2D collider in myColliders2D) collider.enabled = false;

            myDistanceJoint2D.connectedBody = BranchCollider.attachedRigidbody;
            myDistanceJoint2D.enabled = true;

            myRigidBody2D.linearDamping = swingDrag;

            isSwinging = true;
            onBranch = true;

            myAnimator.SetTrigger("Swing");
        }
        else
        {
            foreach (Collider2D collider in myColliders2D) collider.enabled = true;

            myDistanceJoint2D.enabled = false;
            myDistanceJoint2D.connectedBody = null;

            myRigidBody2D.linearDamping = 0;

            scarf.GetComponent<ScarfScript>().AttachToBranch(false);

            isSwinging = false;

            if (myRigidBody2D.linearVelocity.x > 0 && myRigidBody2D.linearVelocity.y > 0)
            {
                float totalVelocity = myRigidBody2D.linearVelocity.x + myRigidBody2D.linearVelocity.y;
                myRigidBody2D.AddForce(new Vector2(swingJumpForce * totalVelocity, swingJumpForce * totalVelocity));
            }

            myAnimator.SetTrigger("Swing");
        }
    }

    private void Push()
    {
        pushTrigger.enabled = true;
    }

    private void StopPush()
    {
        pushTrigger.enabled = false;
        isPushing = false;
    }
    #endregion

    private Animator myAnimator;
    private Rigidbody2D myRigidBody2D;
    private Collider2D[] myColliders2D;

    private CameraScript cameraScript;
    private AudioManagerScript audioManager;

    // Animation events keep footfalls aligned when the run speed changes.
    private void PlayFirstFootstep(AnimationEvent step)
    {
        // The stopping states reuse the startup clip in reverse.
        if (step.animatorStateInfo.speed > 0f) PlayFootstep();
    }

    private void PlayFootstep()
    {
        if (isGrounded && !isDashing) PlayMovement("Footstep", "MelodicFootstep");
    }

    private void PlayLanding()
    {
        PlayMovement("Landing", "MelodicLanding");
    }

    private void PlayMovement(string natural, string melodic)
    {
        if (isAlive && audioManager) audioManager.PlayMovement(natural, melodic, gameObject);
    }

    private void PlayEffect(string soundName)
    {
        if (isAlive && audioManager) audioManager.PlaySound(soundName, gameObject);
    }

    private void Awake()
    {
        audioManager = FindFirstObjectByType<AudioManagerScript>();
        myAnimator = GetComponent<Animator>();
        dashTrail = new DashTrail(GetComponent<SpriteRenderer>());
        myColliders2D = GetComponents<Collider2D>();
        myDistanceJoint2D = GetComponent<DistanceJoint2D>();

        myRigidBody2D = GetComponent<Rigidbody2D>();
        myRigidBody2D.interpolation = RigidbodyInterpolation2D.Interpolate;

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
            UpdateStrikes();

            if (!isSwinging)
            {
                // The ground probe still overlaps the floor during the first takeoff ticks.
                bool rising = isAirborne && myRigidBody2D.linearVelocity.y > 0f;
                if (jump && !isAttacking && !IsThrowingSwing && !isPushing &&
                    ((isGrounded && !isAirborne) || (canDoubleJump && (!isGrounded || rising))))
                {
                    if (isDashing) CancelDash();
                    myAnimator.SetTrigger("Jump");
                }

                if (isGrounded && !isDashing && !isAttacking && !jump && !IsThrowingSwing && !isPushing && !isAirborne)
                {
                    if (Input.GetButtonDown("Dash"))
                    {
                        Dash();
                    }
                    else if (queuedStrike)
                    {
                        StartQueuedStrike();
                    }
                    else if (Input.GetButtonDown("Grab"))
                    {
                        if (!IsOnLeverRoom)
                        {
                            myAnimator.SetTrigger("ThrowSwing");

                            myRigidBody2D.linearVelocity = new Vector2(0, myRigidBody2D.linearVelocity.y);

                            isMoving = false;
                            canMove = false;

                            IsThrowingSwing = true;
                        }
                        else
                        {
                            myAnimator.SetTrigger("Push");
                            isPushing = true;

                            isMoving = false;
                            canMove = false;

                            myRigidBody2D.linearVelocity = Vector2.zero;
                        }
                    }
                }
            }
            else if (!isDashing && !isAttacking)
            {
                if (Input.GetButtonDown("Grab") || jump) AttachToBranch(false);
            }
        }
    }

    private void FixedUpdate()
    {
        if (isAlive)
        {
            #region Movement
            if (isGrounded)
            {
                myAnimator.SetFloat("Horizontal", Mathf.Abs(horizontal * 1.5f)); 
            }

            // Physics may run between the hitbox closing and Update consuming a follow-up.
            bool nextHeavy = queuedStrike && queuedLong && isGrounded && Time.time <= queueExpires;
            float moveScale = isAttacking ? attackMoveScale : nextHeavy ? 0f : 1f;
            currentMoveSpeed = isDashing ? DashSpeed() : maxMoveSpeed * horizontal * moveScale;
            if (currentMoveSpeed != 0f && cameraScript.IsOutsideCameraX(
                myRigidBody2D.position.x + .5f * Mathf.Sign(currentMoveSpeed) + currentMoveSpeed * Time.fixedDeltaTime))
            {
                currentMoveSpeed = 0;
                if (isDashing) CancelDash();
            }

            if (horizontal == 0) isMoving = false;
            else if (Mathf.Abs(horizontal) > 0 && canMove) isMoving = true;

            if (!isSwinging && !onBranch)
            {
                myRigidBody2D.linearVelocity = new Vector2(currentMoveSpeed, myRigidBody2D.linearVelocity.y);
                if (isDashing) dashTicks--;
                else if (horizontal != 0f && (horizontal < 0f) != isFacingLeft && !isAttacking) Flip();
            }
            #endregion

            if (cameraScript.IsOutsideCameraY(transform.position.y - .6f)) Die();

            #region Jump
            UpdateGrounded();
            if (isAlive && !isGrounded && !isSwinging && !onBranch && !IsThrowingSwing &&
                myRigidBody2D.linearVelocity.y < 0f)
            {
                float extraGravity = myRigidBody2D.gravityScale * (fallMultiplier - 1f);
                myRigidBody2D.AddForce(Physics2D.gravity * (myRigidBody2D.mass * extraGravity));
            }
            myAnimator.SetFloat("Vertical", myRigidBody2D.linearVelocity.y);
            #endregion

            myAnimator.SetBool("Dashing", isDashing);

            #region Swinging
            IsTargettingBranch = Physics2D.OverlapCircle(swingTarget.position, groundCheckRadius, branchLayerMask);

            if (IsTargettingBranch && BranchCollider == null) BranchCollider = Physics2D.OverlapCircle(swingTarget.position, groundCheckRadius, branchLayerMask); 

            if (isSwinging)
            {
                //if (myRigidBody2D.velocity.x > 0 && )

                myRigidBody2D.AddForce(new Vector2(horizontal * baseSwingForce, 0));

                if (myRigidBody2D.linearVelocity.y < 0) myRigidBody2D.linearDamping = 0;
                else myRigidBody2D.linearDamping = swingDrag;

                myAnimator.SetFloat("Horizontal", myRigidBody2D.linearVelocity.x);
            }
            else if (onBranch)
            {
                myRigidBody2D.AddForce(new Vector2(horizontal, 0));
                if ((horizontal > 0 && isFacingLeft || horizontal < 0 && !isFacingLeft) && !isAttacking) Flip();

                if (CanLeaveBranch && isGrounded) onBranch = false;
            }
            #endregion
        }
        else if (!isGrounded)
        {
            // An airborne death needs the landing transition to finish the death animation.
            UpdateGrounded();
        }
    }

    private void UpdateGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayerMask);
        myAnimator.SetBool("Is Grounded", isGrounded);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            if (attackTrigger.enabled && collision.TryGetComponent<EnemyScript>(out var enemy) &&
                attackTrigger.IsTouching(collision) && struck.Add(enemy))
                enemy.TakeDamage(strikeDamage);
        }
    }

    private void OnBecameInvisible()
    {
        if (!isAlive)
        {
            myRigidBody2D.isKinematic = true;
            myRigidBody2D.linearVelocity = Vector2.zero;
            GameManager.instance.GameOver();
        }
    }

    private IEnumerator BeHurt()
    {
        //GetComponent<SpriteRenderer>().color = hurtFlashColor;

        //yield return new WaitForSeconds(hurtFlashTime);

        //GetComponent<SpriteRenderer>().color = Color.white;

        StartCoroutine(RumbleJoystick(.1f));

        GetComponent<SpriteRenderer>().color = Color.clear;

        yield return new WaitForSeconds(.05f);

        GetComponent<SpriteRenderer>().color = Color.white;

        yield return new WaitForSeconds(.05f);

        GetComponent<SpriteRenderer>().color = Color.clear;

        yield return new WaitForSeconds(.05f);

        GetComponent<SpriteRenderer>().color = Color.white;

        yield return new WaitForSeconds(.05f);

        GetComponent<SpriteRenderer>().color = Color.clear;

        yield return new WaitForSeconds(.05f);

        GetComponent<SpriteRenderer>().color = Color.white;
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
