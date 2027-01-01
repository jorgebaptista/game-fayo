using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
using XInputDotNetPure;
#endif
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

    internal float HealthFraction => life > 0f ? Mathf.Clamp01(currentLife / life) : 0f;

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
            if (damageReceived > 0f) PlayEffect("PlayerHurt");

            if (damagerTransform != null) FaceEnemy(damagerTransform);

            if (currentLife <= 0)
            {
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
        currentLife = 0;
        isAlive = false;
        if (isSwinging || isThrowingSwing) ClearSwing();

        Rumble(.5f);

        myAnimator.SetTrigger("Die");

        StopMovement(stopAllVelocity: true);
        myRigidBody2D.AddForce(new Vector2(-deathForce * transform.right.x, deathForce));
    } 

    private float rumbleUntil;

    public void Rumble(float seconds)
    {
        rumbleUntil = Time.unscaledTime + seconds;
#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
        GamePad.SetVibration(PlayerIndex.One, 0, 1f);
#endif
    }

    private void OnDisable() => StopRumble();

    private void StopRumble()
    {
        if (rumbleUntil == 0f) return;
        rumbleUntil = 0f;
#if UNITY_EDITOR_WIN || (UNITY_STANDALONE_WIN && !UNITY_EDITOR)
        GamePad.SetVibration(PlayerIndex.One, 0, 0);
#endif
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
    private JumpFlourish jumpFlourish;

    private void Jump(int jumpIndex)
    {
        PlayMovement("Jump", "MelodicJump");
        if (jumpIndex == 1) jumpFlourish.Play(groundCheck.position);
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
        PlayEffect("Dash");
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
        jumpFlourish.Tick();
        UpdateSwingHint();
    }
    #endregion

    #region Attack
    // Scenery can receive several contacts from a single animated hitbox.
    internal int ScarfContactId { get; private set; }
    internal bool IsHeavyContact => myAnimator.GetCurrentAnimatorStateInfo(0).IsName("Fayo_Ranged_Mid");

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
            FayoInput.Pressed(FayoInput.Action.Grab) || FayoInput.Pressed(FayoInput.Action.Dash))
        {
            queuedStrike = false;
            return;
        }

        if (FayoInput.Pressed(FayoInput.Action.Light)) QueueStrike(false);
        else if (FayoInput.Pressed(FayoInput.Action.Heavy)) QueueStrike(true);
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
        if (toggle) ScarfContactId++;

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
    [Tooltip("Acceleration along the swing when steering.")]
    private float baseSwingForce = 10f;
    [SerializeField]
    [Tooltip("Minimum upward speed on release, in units per second.")]
    private float swingJumpForce = 5.7f;
    [SerializeField]
    private float swingDrag = 0.08f;

    [Space]
    [SerializeField]
    private GameObject scarf;
    private EndTriggerScript key;
    [SerializeField]
    private Transform swingTarget;
    [SerializeField]
    private LayerMask branchLayerMask;

    private bool isSwinging;
    private bool swingPassArmed;
    internal bool IsOnScarf => isThrowingSwing || isSwinging;

    private bool isPushing;

    public bool IsOnLeverRoom { get; set; }

    private bool carryingSwing;
    private bool isThrowingSwing;

    // Keep the player below the branch, clear of the water at the bottom of the arc.
    private const float MaxRopeLength = 5.15f;
    private const float SwingDriveLimit = 9f;

    /// <summary>The branch selected on grab, until release or cancellation.</summary>
    public Collider2D BranchCollider { get; private set; }

    private DistanceJoint2D myDistanceJoint2D;

    [Space]
    [SerializeField]
    private Collider2D pushTrigger;

    private InteractionHint swingHint;
    private Vector2? hintPosition;
    private bool learnedSwing, branchNearby;

    private void UpdateSwingHint()
    {
        if (learnedSwing) return;
        if (!isAlive || !isGrounded || IsOnScarf || isAttacking || isDashing || IsOnLeverRoom ||
            horizontal != 0f || Mathf.Abs(myRigidBody2D.linearVelocity.x) > .05f)
        {
            hintPosition = null;
            swingHint?.Update(null, default);
            return;
        }

        // Check reach once per stop, using the same cast as an actual grab.
        var position = myRigidBody2D.position;
        if (!hintPosition.HasValue || (position - hintPosition.Value).sqrMagnitude > .01f)
        {
            hintPosition = position;
            swingHint?.Update(null, default);
            branchNearby = BranchInReach() != null;
        }
        if (!branchNearby) return;
        swingHint ??= new InteractionHint(transform);
        swingHint.Update("Swing", transform.position + Vector3.up * 1.65f, 4f, FayoInput.Action.Grab);
    }

    private Collider2D BranchInReach()
    {
        Vector2 reach = swingTarget.localPosition;
        Vector2 center = myRigidBody2D.position + Vector2.up * reach.y;
        var target = Physics2D.OverlapBox(center, new Vector2(2f * reach.x + 2f, 4.5f), 0f, branchLayerMask);
        return target && target.attachedRigidbody && target.attachedRigidbody.simulated ? target : null;
    }

    // The scarf can claim the key on the ground or in the air, without attaching a joint.
    internal bool CanGrabKey => isAlive && !takingHit && !isAttacking && !isDashing &&
        !IsOnScarf && !carryingSwing && !isPushing && !IsOnLeverRoom && !scarf.activeSelf;

    private bool TryGrabKey()
    {
        if (!key || !CanGrabKey || GameManager.instance.BlocksInput || !key.InReach(transform.position))
            return false;
        if ((key.transform.position.x < transform.position.x) != isFacingLeft) Flip();
        GameManager.instance.WinGame(key, scarf.GetComponent<ScarfScript>());
        return true;
    }

    private void TryGrabBranch()
    {
        if (scarf.activeSelf) return;
        var target = BranchInReach();
        if (!target) return;

        BranchCollider = target;
        if ((target.transform.position.x < transform.position.x) != isFacingLeft) Flip();
        isThrowingSwing = true;
        myAnimator.ResetTrigger("Jump");
        myAnimator.SetTrigger("ThrowSwing");
        if (isGrounded && !isAirborne) Jump(0);
        scarf.SetActive(true);
    }

    /// <summary>Connect the scarf on its catch frame or launch along the current swing.</summary>
    public void AttachToBranch(bool toggle = true)
    {
        if (toggle)
        {
            if (!isThrowingSwing || !isAlive) return;
            if (!BranchCollider || !BranchCollider.attachedRigidbody)
            {
                ClearSwing();
                return;
            }
            isThrowingSwing = false;
            isSwinging = true;
            learnedSwing = true;
            swingHint?.Update(null, default);
            Vector2 offset = myRigidBody2D.position - BranchCollider.attachedRigidbody.position;
            myDistanceJoint2D.autoConfigureDistance = false;
            myDistanceJoint2D.connectedBody = BranchCollider.attachedRigidbody;
            myDistanceJoint2D.distance = offset.magnitude;
            myDistanceJoint2D.enabled = true;
            swingPassArmed = false;
            PlayEffect("ScarfCatch");
            myRigidBody2D.linearDamping = swingDrag;
            // Start the arc even from a standstill, without killing a running approach.
            Vector2 tangent = new Vector2(-offset.y, offset.x).normalized;
            float approach = myRigidBody2D.linearVelocity.x;
            float speed = Mathf.Abs(approach) > 3.8f ? approach : (offset.x > 0f ? -3.8f : 3.8f);
            myRigidBody2D.linearVelocity = tangent * speed;
        }
        else
        {
            if (!isSwinging) return;
            Vector2 velocity = myRigidBody2D.linearVelocity;
            ClearSwing();
            carryingSwing = true;
            isAirborne = true;
            canDoubleJump = true;
            velocity.y = Mathf.Max(velocity.y, swingJumpForce);
            myRigidBody2D.linearVelocity = velocity;
            PlayMovement("Jump", "MelodicJump");
        }
        myAnimator.SetTrigger("Swing");
    }

    private void ClearSwing()
    {
        myDistanceJoint2D.enabled = false;
        myDistanceJoint2D.connectedBody = null;
        myRigidBody2D.linearDamping = 0f;
        isSwinging = isThrowingSwing = false;
        BranchCollider = null;
        scarf.GetComponent<ScarfScript>().Retract();
    }

    private void SwingStep()
    {
        // Reel in a long cast smoothly so the bottom of the arc clears the water.
        if (myDistanceJoint2D.distance > MaxRopeLength)
            myDistanceJoint2D.distance = Mathf.MoveTowards(myDistanceJoint2D.distance, MaxRopeLength, 5f * Time.fixedDeltaTime);
        Vector2 radius = (myRigidBody2D.position - myDistanceJoint2D.connectedBody.position).normalized;
        Vector2 tangent = new Vector2(-radius.y, radius.x);
        float speed = Vector2.Dot(myRigidBody2D.linearVelocity, tangent);
        // Arm away from the bottom so a nearly stationary scarf cannot chatter.
        if (Mathf.Abs(radius.x) > .25f) swingPassArmed = true;
        else if (swingPassArmed && radius.y < 0f && Mathf.Abs(radius.x) < .08f)
        {
            swingPassArmed = false;
            if (Mathf.Abs(speed) > 3f) PlayEffect("SwingPass");
        }
        if (speed * horizontal < SwingDriveLimit)
            myRigidBody2D.AddForce(tangent * (horizontal * baseSwingForce * Mathf.Max(0f, -radius.y)));
        myAnimator.SetFloat("Horizontal", myRigidBody2D.linearVelocity.x);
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
        key = FindFirstObjectByType<EndTriggerScript>();
        dashTrail = new DashTrail(GetComponent<SpriteRenderer>());
        jumpFlourish = new JumpFlourish(GetComponent<SpriteRenderer>());
        ContactShadow.Attach(GetComponent<CircleCollider2D>(), () => isAlive);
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
        bool blocked = GameManager.instance && GameManager.instance.BlocksInput;
        if (rumbleUntil != 0f && (blocked || Time.unscaledTime >= rumbleUntil)) StopRumble();
        if (blocked) return;

        if (isAlive)
        {
            horizontal = Input.GetAxisRaw("Horizontal");

            jump = FayoInput.Pressed(FayoInput.Action.Jump);
            UpdateStrikes();

            if (!isSwinging)
            {
                // The ground probe still overlaps the floor during the first takeoff ticks.
                bool rising = isAirborne && myRigidBody2D.linearVelocity.y > 0f;
                if (FayoInput.Pressed(FayoInput.Action.Grab) && !IsOnLeverRoom && !isDashing && !isAttacking &&
                    !isThrowingSwing && !carryingSwing && !isPushing)
                {
                    if (TryGrabKey()) return;
                    TryGrabBranch();
                }
                if (jump && !isAttacking && !isThrowingSwing && !isPushing &&
                    ((isGrounded && !isAirborne) || (canDoubleJump && (!isGrounded || rising))))
                {
                    if (isDashing) CancelDash();
                    myAnimator.SetTrigger("Jump");
                }

                if (isGrounded && !isDashing && !isAttacking && !jump && !isThrowingSwing && !isPushing && !isAirborne)
                {
                    if (FayoInput.Pressed(FayoInput.Action.Dash))
                    {
                        Dash();
                    }
                    else if (queuedStrike)
                    {
                        StartQueuedStrike();
                    }
                    else if (IsOnLeverRoom && FayoInput.Pressed(FayoInput.Action.Grab))
                    {
                        myAnimator.SetTrigger("Push");
                        isPushing = true;
                        isMoving = false;
                        canMove = false;
                        myRigidBody2D.linearVelocity = Vector2.zero;
                    }
                }
            }
            else if (!isDashing && !isAttacking)
            {
                if (FayoInput.Pressed(FayoInput.Action.Grab) || jump) AttachToBranch(false);
            }
        }
    }

    private void FixedUpdate()
    {
        if (isAlive)
        {
            #region Movement
            // After release, the last pendulum speed must not trigger Run on an idle landing.
            if (isGrounded || carryingSwing)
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

            if (!isSwinging && !carryingSwing)
            {
                myRigidBody2D.linearVelocity = new Vector2(currentMoveSpeed, myRigidBody2D.linearVelocity.y);
                if (isDashing) dashTicks--;
                else if (horizontal != 0f && (horizontal < 0f) != isFacingLeft && !isAttacking) Flip();
            }
            #endregion

            if (cameraScript.IsOutsideCameraY(transform.position.y - .6f)) Die();

            #region Jump
            UpdateGrounded();
            if (isAlive && !isGrounded && !isSwinging && !isThrowingSwing &&
                myRigidBody2D.linearVelocity.y < 0f)
            {
                float extraGravity = myRigidBody2D.gravityScale * (fallMultiplier - 1f);
                myRigidBody2D.AddForce(Physics2D.gravity * (myRigidBody2D.mass * extraGravity));
            }
            myAnimator.SetFloat("Vertical", myRigidBody2D.linearVelocity.y);
            #endregion

            myAnimator.SetBool("Dashing", isDashing);

            #region Swinging
            if (isSwinging && !myDistanceJoint2D.connectedBody) AttachToBranch(false);
            else if (isSwinging) SwingStep();
            else if (carryingSwing)
            {
                Vector2 velocity = myRigidBody2D.linearVelocity;
                if (horizontal != 0f && velocity.x * horizontal < maxMoveSpeed)
                {
                    velocity.x = Mathf.MoveTowards(velocity.x, currentMoveSpeed, 18f * Time.fixedDeltaTime);
                    myRigidBody2D.linearVelocity = velocity;
                }
                if (isGrounded && velocity.y <= 0.1f)
                {
                    // A very short release can reach the ground before the landing clip runs.
                    carryingSwing = false;
                    isAirborne = false;
                }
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

        Rumble(.1f);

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
