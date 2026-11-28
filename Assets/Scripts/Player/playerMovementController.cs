using UnityEngine;
using System;

public class PlayerMovementController : MonoBehaviour, IPlayer
{
    #region External References

    [Header("Stats")]
    [SerializeField] private PlayerStats stats;

    [Header("Controller")]
    [SerializeField] private CharacterController controller;

    #endregion

    #region States

    /// <summary> Saves all info regarding nearby surfaces,
    /// such as ground inclination, if there's a roof avobe... </summary>
    private GroundState groundState;

    /// <summary> Saves all info regarding current movement,
    /// such as velocity, whether it's jumping, running... </summary>
    private MovementState movementState;

    /// <summary> Saves the current "general" player's state. Usually things
    /// outside player control, like whether the player can move or not. </summary>
    private PlayerState playerState;

    struct GroundState
    {
        public bool grounded;
        public Vector3 groundNormal;
        public Vector3 downhillDir;
        public float groundAngle;
        public bool walkableSlope;
        public bool touchingRoof;
    }

    struct MovementState
    {
        public Vector3 movement;
        public Vector3 flatMovement;
        public Vector3 dynamicVelocity;
        public bool jumping;
        public MovementType movementType;
        public bool sliding;
        public bool crouched;
    }

    struct PlayerState
    {
        public bool canMove;
    }

    #endregion

    #region Interface

    // Base Actions Check
    public bool IsMoving()
    {
        return movementState.movement != Vector3.zero &&
            playerState.canMove && groundState.grounded &&
            !movementState.sliding;
    }
    public bool AddingMovementInput()
    {
        return inputFrame.movement != Vector2.zero;
    }
    public bool IsGrounded()
    {
        return groundState.grounded;
    }

    // Basic Restrictions
    public void SetCanMove(bool canMove)
    {
        playerState.canMove = canMove;
    }

    public bool GetCanMove()
    {
        return playerState.canMove;
    }

    public Vector3 GetDynamicVelocity()
    {
        return movementState.dynamicVelocity;
    }

    // Movement Type
    public MovementType GetMovementType()
    {
        return movementState.movementType;
    }
    public void SetMovementType(MovementType newMovementType)
    {
        movementState.movementType = newMovementType;
    }

    // Velocity
    public void AddVelocity(Vector3 newVelocity)
    {
        movementState.dynamicVelocity += newVelocity;
    }
    public void SetVelocity(Vector3 newVelocity)
    {
        movementState.dynamicVelocity = newVelocity;
    }
    public Vector3 GetTotalVelocity()
    {
        return movementState.movement + movementState.dynamicVelocity;
    }

    public float GetTotalSpeed()
    {
        return (movementState.movement + movementState.dynamicVelocity).magnitude;
    }

    public void SnapRotationChange(float rotationChange)
    {
        Quaternion multiplier = Quaternion.Euler(0, rotationChange, 0);
        movementState.flatMovement =
            multiplier * movementState.flatMovement;
    }

    public bool CanSlide()
    {
        return movementState.flatMovement.magnitude > stats.SlideStartSpeedThreshold
            && movementState.movementType != MovementType.Tired;
    }
    public void SetCrouched(bool sliding)
    {
        movementState.crouched = sliding;
        if (sliding && CanSlide())
        {
            movementState.flatMovement *= stats.SlideStartSpeedBoost;
            movementState.sliding = true;
        }
        if (!sliding) movementState.sliding = false;
    }
    public bool GetCrouched()
    {
        return movementState.crouched;
    }
    public bool GetSliding()
    {
        return movementState.sliding;
    }


    // EVENTS

    public event Action Jumped;

    public event Action JustGrounded;

    public event Action JustUngrounded;

    #endregion

    #region Init

    private void Awake()
    {
        input = new();
    }

    private void Start()
    {
        bool canInit = true;

        if (stats == null)
        {
            Debug.LogWarning("PLAYER STATS NOT ASSIGNED. Movement script will be useless until assigned");
            canInit = false;
        }

        if (controller == null)
        {
            Debug.LogWarning("PLAYER CONTROLLER NOT ASSIGNED. Movement script will be useless until assigned");
            canInit = false;
        }

        if (!canInit) return;

        Init();
    }

    private void Init()
    {
        controller.slopeLimit = stats.SlopeAngleLimit;
        controller.stepOffset = stats.StepHeight;
        playerState.canMove = true;
        movementState.movementType = MovementType.Walking;
    }

    #endregion

    #region Main Loop

    void Update()
    {
        if (stats == null || controller == null) return;

        // Input
        GatherInput();

        // Surroundings Check
        CheckGround();
        CheckRoof();

        // Dynamic
        HandleDynamicMovement();
        ApplyGravity();

        // Player Actions
        Movement();
        JumpingLogic();

        // Post Movement Processing
        CollideWithRoof();

        // Apply Final Velocity
        ApplyVelocity();
    }

    #endregion

    #region Input

    /// <summary> The class containing all
    /// New Input System reading functionality. </summary>
    private InputSystem_Actions input;

    /// <summary> A snapshot containing all relevant
    /// input info during this frame. </summary>
    private InputFrame inputFrame;
    struct InputFrame
    {
        public Vector2 movement;
        public bool jumpPressed;
        public bool jumpHeld;
        public bool crouchHeld;

        public InputFrame(Vector2 _movement, bool _jumpPressed, bool _jumpHeld, bool _crouchHeld)
        {
            movement = _movement;
            jumpPressed = _jumpPressed;
            jumpHeld = _jumpHeld;
            crouchHeld = _crouchHeld;
        }
    }

    /// <summary> Gather current relevant input info
    /// and store it in InputFrame. </summary>
    void GatherInput()
    {
        inputFrame = new InputFrame(
            input.Player.Move.ReadValue<Vector2>(),
            input.Player.Jump.WasPerformedThisFrame(),
            input.Player.Jump.IsPressed(),
            input.Player.Crouch.IsPressed()
            );
    }

    private void OnEnable()
    {
        // Enable input detection
        if (input != null) input.Player.Enable();
    }

    private void OnDisable()
    {
        // Disable input detection
        if (input != null) input.Player.Disable();
    }

    #endregion

    #region SurroundingsCheck

    /// <summary> Cast the grounder that collects raw ground data. </summary>
    /// <returns> The RaycastHit containing the ground's data. </returns>
    private RaycastHit CastGrounder(Vector3 grounderWorldDirection)
    {
        Vector3 normalizedGrounderDir = grounderWorldDirection.normalized;

        // Calculate the grounder sphere origin.
        Vector3 origin =
            controller.bounds.center +
            normalizedGrounderDir *
            (controller.bounds.extents.y - controller.radius);

        // Cast the capsule that will detect the ground.
        Physics.SphereCast(
            origin,
            controller.radius,
            normalizedGrounderDir,
            out RaycastHit hit, // Save the raw ground info in a RaycastHit variable.
            stats.GrounderDistance,
            ~stats.GroundExclusionLayer,
            QueryTriggerInteraction.Ignore
            );

        return hit;
    }

    /// <summary> Main function for checking and saving GroundState info. </summary>
    private void CheckGround()
    {
        bool previouslyGrounded = groundState.grounded;

        // We'll collect all important ground state info...
        CollectGroundState();

        if (groundState.grounded) GroundedConsequences(previouslyGrounded);
        else UngroundedConsequences(previouslyGrounded);
    }

    /// <summary> Process and save the ground info into GroundState. </summary>
    private void CollectGroundState()
    {
        RaycastHit hit = CastGrounder(-transform.up);
        // Detecting whether the player is grounded or not.
        if (hit.collider != null && movementState.dynamicVelocity.y <= 0)
        {
            groundState.grounded = true;
        }
        else
        {
            // If he's not grounded, we'll reset all ground info,
            // as if it was a flat surface.
            groundState.grounded = false;
            groundState.groundNormal = transform.up;
            groundState.downhillDir = transform.right;
            groundState.groundAngle = 0;
            groundState.walkableSlope = false;
            return;
        }

        GroundState previousGroundState = groundState;

        // Normal
        groundState.groundNormal =
            hit.normal;

        // Downhill Direction (Tangent)
        groundState.downhillDir =
            Vector3.ProjectOnPlane(-transform.up, hit.normal).normalized;

        // Ground Angle
        groundState.groundAngle =
            Vector3.Angle(transform.up, hit.normal);

        // Is the slope Walkable?
        groundState.walkableSlope =
            groundState.groundAngle < stats.SlopeAngleLimit;
        /*
        // If the player is on an edge, we'll preserve the last ground info,
        // to avoid reading nonexistant hills.
        if (OnEdge())
        {
            groundState.groundAngle = previousGroundState.groundAngle;
            groundState.walkableSlope = previousGroundState.walkableSlope;
            groundState.grounded = true;
        }*/
    }

    /// <summary> Check if the player is grounded but there isn't ground directly
    /// under the player's center, so it is on the edge of a platform. </summary>
    private bool OnEdge()
    {
        if (!groundState.grounded) return false;

        // The bottom of the player's capsule.
        Vector3 origin =
            controller.bounds.center +
            -transform.up * controller.bounds.extents.y;

        /*
            Depending on the ground inclination, the grounder raycast
            will have to be longer, as the ground in the center of the
            player's capsule will be there, but much further down.
            We use the Tangent function because it directly gives us the
            distance at which the raycast will touch the ground with a
            constant slope angle.
            We then multiply it with the controller radius because that's
            the size of the circle we're using to compare the angles.
         */
        float grounderDistance =
            Mathf.Min(
                stats.GrounderDistance +
                Mathf.Tan(groundState.groundAngle * Mathf.Deg2Rad)
                * controller.radius,
                10);

        Debug.DrawRay(
            origin,
            -transform.up * grounderDistance,
            Color.magenta,
            0.03f);

        // A simple raycast downwards.
        return !Physics.Raycast(
            origin,
            -transform.up * grounderDistance,
            grounderDistance,
            ~stats.GroundExclusionLayer,
            QueryTriggerInteraction.Ignore
            );
    }

    /// <summary> Things to do when the player IS GROUNDED </summary>
    private void GroundedConsequences(bool previouslyGrounded)
    {
        // The player will surely not be jumping.
        movementState.jumping = false;

        // While grounded, there will not be vertical dynamic velocity applied.
        movementState.dynamicVelocity.y = 0;

        // If the player just STARTED being grounded.
        if (!previouslyGrounded)
        {
            // Call the interface's action.
            JustGrounded?.Invoke();
        }
    }

    /// <summary> Things to do when the player IS NOT GROUNDED </summary>
    private void UngroundedConsequences(bool previouslyGrounded)
    {
        // If the player just STOPPED being grounded.
        if (previouslyGrounded)
        {
            // Call the interface's action.
            JustUngrounded?.Invoke();

            // Save the time when we stop being grounded for coyote time.
            timeWhenGroundLeft = Time.time;
        }
    }

    /// <summary> Check if there's a roof over the player's head
    /// and store this info. </summary>
    private void CheckRoof()
    {
        // If the collider returned from the cast isn't null it means there's a roof.
        bool roofTouched = CastGrounder(transform.up).collider != null;

        groundState.touchingRoof = roofTouched;
    }

    #endregion

    #region Dynamic

    private void HandleDynamicMovement()
    {
        float dynamicVerticalVelocity = movementState.dynamicVelocity.y;

        movementState.dynamicVelocity = Vector3.MoveTowards(
            movementState.dynamicVelocity,
            Vector3.zero, (groundState.grounded ?
            stats.GroundedDynamicDeceleration :
            stats.AirborneDynamicDeceleration) * Time.deltaTime
        );

        movementState.dynamicVelocity.y = dynamicVerticalVelocity;
    }

    /// <summary> Slightly lower the y value of the velocity
    /// vector to account for gravity. </summary>
    private void ApplyGravity()
    {
        if (groundState.grounded) return;

        movementState.dynamicVelocity += stats.Gravity * Time.deltaTime * Vector3.up;
        if (movementState.dynamicVelocity.y < stats.MaxFallingSpeed)
        {
            movementState.dynamicVelocity = new Vector3(
                movementState.dynamicVelocity.x,
                stats.MaxFallingSpeed,
                movementState.dynamicVelocity.z);
        }
    }

    #endregion

    #region Movement

    /// <summary> Main method handling all horizontal movement. </summary>
    private void Movement()
    {
        // If the player cannot move, we'll act as if his input was null.
        Vector3 desiredMovementDirection = Vector3.zero;

        // Otherwise, we'll use his input for the movement.
        if (playerState.canMove)
        {
            // We use the transform's perspective to account for
            // the player's current rotation.
            desiredMovementDirection =
                (transform.right * inputFrame.movement.x +
                transform.forward * inputFrame.movement.y).normalized;
        }

        // Whether the player is accelerating or decelerating.
        bool accelerating = desiredMovementDirection != Vector3.zero;

        Vector3 currentMovementDirection = Vector3.zero;
        //If the slope is unwalkable, substract the uphill direction
        // from the movement direction, to prevent the player from going up.
        if (!groundState.walkableSlope && groundState.grounded)
        {
            currentMovementDirection = SteepSlopeMovement(desiredMovementDirection);
        }
        else
        {
            currentMovementDirection = movementState.sliding ?
            SlidingMovementCalculation(desiredMovementDirection, accelerating) :
            DefaultMovementCalculation(desiredMovementDirection, accelerating);
        }

        // Store last movement direction to allow future interpolation.
        movementState.flatMovement = currentMovementDirection;

        // The processed movement will be applied.
        movementState.movement = currentMovementDirection;

        // If the ground isn't flat, we'll rotate the vector.
        if (groundState.groundAngle == 0) return;

        // We'll make the vector's UP direction be the ground's normal.
        Quaternion groundRotation =
            Quaternion.FromToRotation(Vector3.up, groundState.groundNormal);

        // And with this quaternion the vector is rotated
        // while preserving the magnitude.
        movementState.movement =
            groundRotation * currentMovementDirection;
    }

    private Vector3 DefaultMovementCalculation(
        Vector3 desiredMovementDirection, bool accelerating)
    {
        // The current acceleration that will be applied to the movement.
        float acceleration = GetCurrentAcceleration(accelerating);

        // The current speed that will be applied to the movement.
        float speed = GetCurrentSpeed();

        // Sliding the current velocity towards the desired one.
        return Vector3.MoveTowards(
                movementState.flatMovement,
                desiredMovementDirection * speed,
                acceleration * Time.deltaTime);
    }

    private Vector3 SlidingMovementCalculation(
        Vector3 desiredMovementDirection, bool playerAccelerating)
    {
        Vector3 currentMovement = movementState.flatMovement;

        // Player's input slide's acceleration.
        if (playerAccelerating)
        {
            currentMovement = Vector3.MoveTowards(
                movementState.flatMovement,
                desiredMovementDirection * stats.SlideMaxSpeed,
                stats.SlideMovementAcceleration * Time.deltaTime);

            currentMovement = Vector3.ClampMagnitude(
                currentMovement, movementState.flatMovement.magnitude);
        }

        // Calculating current slide acceleration depending on slope.
        float acceleration = 0;

        Vector3 flatSlopeDir =
            new Vector3(groundState.downhillDir.x, 0, groundState.downhillDir.z).normalized;
        // Calculating the movement's (not the ground's) angle
        // in comparison with the same movement in flat.
        float slideDirAngle = Vector3.Angle(movementState.movement, movementState.flatMovement);

        if (movementState.movement.y < 0)
            slideDirAngle *= -1;

        bool slideAccelerating =
            slideDirAngle < stats.SlideZeroAccelerationAngle;

        Vector3 acceleratedMovement = currentMovement;
        if (slideAccelerating)
        {
            float accelerationAmount = Mathf.Clamp01(
                (slideDirAngle - stats.SlideZeroAccelerationAngle) /
                (-90 - stats.SlideZeroAccelerationAngle));

            acceleration = stats.SlideAccelerationDownwards * accelerationAmount;

            // Increasing the current slide velocity.
            acceleratedMovement = Vector3.MoveTowards(
                currentMovement,
                currentMovement.normalized * stats.SlideMaxSpeed,
                acceleration * Time.deltaTime);
        }
        else
        {
            float accelerationAmount = Mathf.Clamp01(
                (slideDirAngle - stats.SlideZeroAccelerationAngle) /
                (stats.SlopeAngleLimit - stats.SlideZeroAccelerationAngle));

            acceleration = stats.SlideDecelerationAtSlopeLimit * accelerationAmount;

            // Sliding the current slide velocity towards zero.
            acceleratedMovement = Vector3.MoveTowards(
                currentMovement, Vector3.zero,
                acceleration * Time.deltaTime);
        }

        // Cancelling sliding state when velocity is too low.
        if (movementState.flatMovement.magnitude
            < stats.SlideStopSpeedThreshold)
        {
            movementState.sliding = false;
        }

        return acceleratedMovement;
    }

    private Vector3 SteepSlopeMovement(Vector3 desiredMovementDirection)
    {
        Vector3 downhill = new Vector3(
            groundState.downhillDir.x, 0f, groundState.downhillDir.z).normalized;

        // The axis perpendicular to the downhill direction.
        Vector3 side = Vector3.Cross(Vector3.up, downhill);

        Vector3 velocity = movementState.flatMovement;
        float downSpeed = Vector3.Dot(velocity, downhill);
        float sideSpeed = Vector3.Dot(velocity, side);

        // Always accelerating downhill.
        downSpeed = Mathf.MoveTowards(
            downSpeed, stats.HeavySlideMaxSpeed,
            stats.SlideAccelerationDownwards * Time.deltaTime);

        float sideInput = Vector3.Dot(desiredMovementDirection, side);
        float targetSideSpeed = sideInput * stats.SlideMaxSpeed;
        sideSpeed = Mathf.MoveTowards(
            sideSpeed, targetSideSpeed,
            stats.SlideMovementAcceleration * Time.deltaTime);

        return downhill * downSpeed + side * sideSpeed;
    }

    /// <summary> Get the player's speed depending on movement type. </summary>
    private float GetCurrentSpeed()
    {
        if (movementState.crouched) return stats.CrouchingSpeed;

        switch (movementState.movementType)
        {
            case MovementType.Walking:
                return stats.Speed;

            case MovementType.Running:
                return stats.RunningSpeed;

            case MovementType.Tired:
                return stats.TiredSpeed;

            default:
                Debug.LogWarning("Invalid Player Movement Type!");
                break;
        }

        return 0;
    }

    /// <summary> Get the player's acceleration depending on movement
    /// type and whether he's accelerating or decelerating. </summary>
    private float GetCurrentAcceleration(bool accelerating)
    {
        if (!groundState.grounded)
        {
            if (accelerating)
                return stats.AirAcceleration;
            else
                return stats.AirDecceleration;
        }

        if (movementState.crouched &&
            movementState.movementType != MovementType.Tired)
        {
            if (accelerating) return stats.CrouchingAcceleration;
            else return stats.CrouchingDeceleration;
        }

        switch (movementState.movementType)
        {
            case MovementType.Walking:
                if (accelerating) return stats.Acceleration;
                else return stats.Deceleration;

            case MovementType.Running:
                if (accelerating) return stats.RunningAcceleration;
                else return stats.RunningDeceleration;

            case MovementType.Tired:
                if (accelerating) return stats.TiredAcceleration;
                else return stats.TiredDeceleration;

            default:
                Debug.LogWarning("Invalid Player Movement Type!");
                break;
        }

        // If it somehow failed, return 0.
        return 0;
    }

    #endregion

    #region Jump

    private float bufferedJumpMoment = float.MinValue;
    private float timeWhenGroundLeft = float.MinValue;

    private bool JumpBuffered => Time.time - stats.JumpBufferingTime < bufferedJumpMoment;
    private bool CanUseCoyoteTime => Time.time - stats.CoyoteTime < timeWhenGroundLeft;

    /// <summary> Checking whether the player will jump this frame. </summary>
    void JumpingLogic()
    {
        if (!playerState.canMove) return;

        // If there is a jump buffered currently,
        // we'll act as if the jump input was just given.
        bool jumpPressed = JumpBuffered;

        // If the jump input just given this frame,
        // we'll save the time for later buffering.
        if (inputFrame.jumpPressed)
        {
            jumpPressed = true;
            bufferedJumpMoment = Time.time;
        }

        if (!jumpPressed) return;

        // If the jump input was just given, it was buffered, or was
        // given while coyote time still applies, we perform the jump.
        if (groundState.grounded || CanUseCoyoteTime)
        {
            Jump();
            // Consume the buffered jump
            bufferedJumpMoment = float.MinValue;
        }
    }

    /// <summary> Perform a jump, overriding the current Y velocity
    /// with a great positive amount. </summary>
    void Jump()
    {
        // Formula for the desired jump height: Vel.y = Sqrt(height * -2 * gravity)
        float jumpForce = Mathf.Sqrt((
            movementState.movementType == MovementType.Tired ?
            stats.TiredJumpForce :
            stats.JumpForce
            ) * -2f * stats.Gravity);

        movementState.dynamicVelocity = groundState.walkableSlope ?
            transform.up * jumpForce :
            groundState.groundNormal * jumpForce;

        // Call the interface's action.
        Jumped?.Invoke();

        movementState.jumping = true;
    }

    #endregion

    #region Post Movement Processing

    /// <summary> In case we are moving upwards in the air and
    /// we collide with a roof over the player's head, the player
    /// will bonk and instantly start going downwards. </summary>
    public void CollideWithRoof()
    {
        if (!groundState.touchingRoof || groundState.grounded || movementState.dynamicVelocity.y <= 0) return;

        movementState.dynamicVelocity.y *= -stats.HeadBonkDownwardsVelocityMultiplier;
    }

    #endregion

    #region Apply Velocity

    /// <summary> Apply the velocity processed during the frame
    /// into the Character Controller's movement, together with
    /// the snap force velocity to keep the player grounded. </summary>
    private void ApplyVelocity()
    {
        Vector3 finalVelocity =
            movementState.movement + movementState.dynamicVelocity;

        // We apply the ground snap force (will be 0 if not grounded).
        Vector3 groundSnapForce = Vector3.zero;
        if (groundState.grounded) groundSnapForce = Vector3.down * stats.GroundSnapForce;

        finalVelocity += groundSnapForce;

        Debug.DrawRay(
            transform.position,
            finalVelocity,
            Color.red,
            0.03f);

        // Applying the final movement to the controller.
        controller.Move(finalVelocity * Time.deltaTime);
    }

    #endregion

    #region Debug

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(
            controller.bounds.center +
            Vector3.down *
            (controller.bounds.extents.y - controller.radius),
            controller.radius);

        Gizmos.DrawWireSphere(
            controller.bounds.center +
            Vector3.down *
            (controller.bounds.extents.y - controller.radius + stats.GrounderDistance),
            controller.radius);
    }

    #endregion
}

#region Inteface Declaration
public enum MovementType { Walking, Running, Tired }

/// <summary>
/// An interface all controllable player entities must implement
/// so they are easily accessed and used by other scripts which
/// may need to gather player info or modify it.
/// </summary>
public interface IPlayer
{
    /// <summary> Check whether the player is GROUNDED and MOVING WITH INPUT. </summary>
    public bool IsMoving();
    /// <summary> Check if the player is grounded. </summary>
    public bool IsGrounded();

    /// <summary>
    /// Whether player's input will affect the character controller or not.
    /// If CanMove disabled, player movement will work as if no inputs were given.
    /// </summary>
    public void SetCanMove(bool canMove);

    /// <summary> Set the player's movement state. </summary>
    public MovementType GetMovementType();
    /// <summary> Check the player's movement state. </summary>
    public void SetMovementType(MovementType newMovementType);

    /// <summary> Add an extra velocity to the current velocity. </summary>
    public void AddVelocity(Vector3 newVelocity);

    /// <summary> Set new absolute velocity and override previous velocity. </summary>
    public void SetVelocity(Vector3 newVelocity);
    /// <summary> Get the total velocity vector, including movement and dynamic. </summary>
    public Vector3 GetTotalVelocity();
    /// <summary> Get the total current speed value, including movement and dynamic. </summary>
    public float GetTotalSpeed();

    public void SnapRotationChange(float rotationChange);

    public bool CanSlide();
    public void SetCrouched(bool sliding);
    public bool GetCrouched();
    public bool GetSliding();
    public bool GetCanMove();
    public Vector3 GetDynamicVelocity();
    public bool AddingMovementInput();

    // EVENTS

    /// <summary> Fires every time a valid jump is performed. </summary>
    public event Action Jumped;

    /// <summary> Fires every time the player STARTS being grounded. </summary>
    public event Action JustGrounded;

    /// <summary> Fires every time the player STOPS being grounded. </summary>
    public event Action JustUngrounded;
}

#endregion