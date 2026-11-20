using UnityEngine;
using System;

public class PlayerMovementController : MonoBehaviour, IPlayer
{
    // General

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
        public Vector3 flatMovement;
        public Vector3 movement;
        public Vector3 dynamicVelocity;
        public bool jumping;
        public MovementType movementType;
        public bool sliding;
    }

    struct PlayerState
    {
        public bool canMove;
    }

    #endregion

    #region Interface

    // Base Actions Check
    public bool IsWalking()
    {
        return movementState.movement != Vector3.zero && playerState.canMove && groundState.grounded;
    }
    public float WalkingSpeed()
    {
        if (!IsWalking()) return 0;
        return Mathf.Clamp01(movementState.flatMovement.magnitude / GetCurrentSpeed());
    }
    public bool IsGrounded()
    {
        return groundState.grounded;
    }

    // Basic Restrictions
    public void CanMove(bool canMove)
    {
        playerState.canMove = canMove;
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


    // EVENTS

    public event Action Jumped;

    public event Action<float> JustGrounded;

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
        playerState.canMove = true;
        movementState.movementType = MovementType.Walking;
    }

    #endregion

    #region Main Loops

    // Not external dependency dependant methods.
    void Update()
    {
        if (stats == null || controller == null) return;

        // Gather this frame's input and store it in InputFrame.
        GatherInput();

        // Process flat movement resulting from input.
        FlatMovement();
    }

    // Everything in LateUpdate requires external dependencies
    // to complete their processing before executing.
    private void LateUpdate()
    {
        // Check the state of the ground and other nearby surfaces.
        CheckGround();
        CheckRoof();

        // Adapt the input's movement to the ground surface.
        ProjectMovement();

        // Apply a constant downwards acceleration.
        ApplyGravity();

        // Decide if the player can / should jump and perform the jump.
        JumpingLogic();

        // Post Movement Processing
        CollideWithRoof();

        // Apply Final Velocity
        ApplyVelocity();

        // Debug Zone
        EndFrameDebug();
    }

    #endregion

    // Non External Dependency Dependant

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

        public InputFrame(Vector2 _movement, bool _jumpPressed, bool _jumpHeld)
        {
            movement = _movement;
            jumpPressed = _jumpPressed;
            jumpHeld = _jumpHeld;
        }
    }

    /// <summary> Gather current relevant input info
    /// and store it in InputFrame. </summary>
    void GatherInput()
    {
        inputFrame = new InputFrame(
            input.Player.Move.ReadValue<Vector2>(),
            input.Player.Jump.WasPerformedThisFrame(),
            input.Player.Jump.IsPressed()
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

    #region Flat Movement

    /// <summary> Main method processing the horizontal movement
    /// resulting from input. </summary>
    private void FlatMovement()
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

            // Get the amount of each direction
            float sideAmount = Mathf.Abs(Vector3.Dot(desiredMovementDirection, transform.right));
            float forwardAmount = Vector3.Dot(desiredMovementDirection, transform.forward);

            // If going backwards, the speed multiplier will be different
            float forwardBackMultiplier = forwardAmount >= 0 ? 1f : stats.BackSpeedMultiplier;

            // Mix the two speeds for smooth transitions
            float speedMultiplier = Mathf.Lerp(forwardBackMultiplier, stats.SideSpeedMultiplier, sideAmount);

            // Apply the calculated multiplier
            desiredMovementDirection *= speedMultiplier;
        }

        // Whether the player is accelerating or decelerating.
        bool accelerating = desiredMovementDirection != Vector3.zero;
        // The current acceleration that will be applied to the movement.
        float acceleration = GetCurrentAcceleration(accelerating);

        // The current speed that will be applied to the movement.
        float speed = GetCurrentSpeed();
        if (!groundState.grounded) speed *= stats.AirMaxSpeedMultiplier;

        // Sliding the current velocity towards the desired one.
        Vector3 currentMovementDirection =
            Vector3.MoveTowards(
                movementState.flatMovement,
                desiredMovementDirection * speed,
                acceleration * Time.deltaTime
            );

        // Store last movement direction to allow future interpolation.
        movementState.flatMovement = currentMovementDirection;
    }

    /// <summary> Get the player's speed depending on movement type. </summary>
    private float GetCurrentSpeed()
    {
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

    // External Dependency Dependant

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
            ~stats.NotWalkableLayer,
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
        RaycastHit hit = CastGrounder(Vector3.down);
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
            groundState.groundNormal = Vector3.up;
            groundState.downhillDir = Vector3.right;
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
            Vector3.ProjectOnPlane(Vector3.down, hit.normal).normalized;

        // Ground Angle
        groundState.groundAngle =
            Vector3.Angle(Vector3.up, hit.normal);

        // Is the slope Walkable?
        groundState.walkableSlope =
            groundState.groundAngle < stats.SlopeAngleLimit;

        // If the player is on an edge, we'll preserve some of the last ground info,
        // to avoid reading nonexistant hills.
        if (OnEdge())
        {
            groundState.groundAngle = previousGroundState.groundAngle;
            groundState.walkableSlope = previousGroundState.walkableSlope;
        }
    }

    /// <summary> Check if the player is grounded but there isn't ground directly
    /// under the player's center, so it is on the edge of a platform. </summary>
    private bool OnEdge()
    {
        if (!groundState.grounded) return false;

        // The bottom of the player's capsule.
        Vector3 origin =
            controller.bounds.center +
            Vector3.down * controller.bounds.extents.y;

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
                stats.GrounderDistance + stats.StepHeight +
                Mathf.Tan(groundState.groundAngle * Mathf.Deg2Rad)
                * controller.radius,
                10);

        Debug.DrawRay(
            origin,
            Vector3.down * grounderDistance,
            Color.magenta,
            0.03f);

        // A simple raycast downwards.
        return !Physics.Raycast(
            origin,
            Vector3.down * grounderDistance,
            grounderDistance,
            ~stats.NotWalkableLayer,
            QueryTriggerInteraction.Ignore
            );
    } 

    /// <summary> Things to do when the player IS GROUNDED </summary>
    private void GroundedConsequences(bool previouslyGrounded)
    {
        // The player will surely not be jumping.
        movementState.jumping = false;

        // If the player just STARTED being grounded.
        if (!previouslyGrounded)
        {
            // Call the interface's action.
            JustGrounded?.Invoke(movementState.dynamicVelocity.y);
        }

        // While grounded, there will not be vertical dynamic velocity applied.
        movementState.dynamicVelocity.y = 0;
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

            // Smooth transition from grounded to airborne,
            // conserving the vertical velocity the player had while walking.
            movementState.dynamicVelocity.y += movementState.movement.y;
        }
    }

    /// <summary> Check if there's a roof over the player's head
    /// and store this info. </summary>
    private void CheckRoof()
    {
        // If the collider returned from the cast isn't null it means there's a roof.
        bool roofTouched = CastGrounder(Vector3.up).collider != null;

        groundState.touchingRoof = roofTouched;
    }

    #endregion

    #region Project Movement

    /// <summary> Gets the processed input movement and
    /// adapts it to the ground surface so it runs along its tangent. </summary>
    private void ProjectMovement()
    {
        // The processed movement will be applied.
        movementState.movement = movementState.flatMovement;
        // If the ground isn't flat, we'll rotate the vector.
        if (groundState.groundAngle != 0)
        {
            // We'll make the vector's UP direction be the ground's normal.
            Quaternion groundRotation =
                Quaternion.FromToRotation(Vector3.up, groundState.groundNormal);

            // And with this quaternion the vector is rotated
            // while preserving the magnitude.
            movementState.movement =
                groundRotation * movementState.flatMovement;
        }
    }

    #endregion

    #region Gravity

    /// <summary> Slightly lower the y value of the velocity
    /// vector to account for gravity. </summary>
    private void ApplyGravity()
    {
        if (groundState.grounded) return;

        movementState.dynamicVelocity += stats.Gravity * Time.deltaTime * Vector3.up;
    }

    #endregion

    #region Jump

    private float bufferedJumpMoment = float.MinValue;
    private float timeWhenGroundLeft = float.MinValue;

    private bool JumpBuffered =>
        Time.time - stats.JumpBufferingTime < bufferedJumpMoment;
    private bool CanUseCoyoteTime =>
        Time.time - stats.CoyoteTime < timeWhenGroundLeft && !movementState.jumping;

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

        // If the jump input was just given, it was buffered, or was
        // given while coyote time still applies, we perform the jump.
        if (jumpPressed &&
            (groundState.grounded || CanUseCoyoteTime) &&
            !movementState.sliding)
        {
            Jump();
        }
    }

    /// <summary> Perform a jump, overriding the current Y velocity
    /// with a great positive amount. </summary>
    void Jump()
    {
        // Formula for the desired jump height: Vel.y = Sqrt(height * -2 * gravity)
        movementState.dynamicVelocity.y =
            Mathf.Sqrt((
            movementState.movementType == MovementType.Tired ?
            stats.TiredJumpForce :
            stats.JumpForce
            ) * -2f * stats.Gravity);
        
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

    // Final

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
        if (groundState.grounded)
            groundSnapForce = Vector3.down * stats.GroundSnapForce;

        finalVelocity += groundSnapForce;

        // Applying the final movement to the controller.
        controller.Move(finalVelocity * Time.deltaTime);
    }

    #endregion

    #region Debug

    private void EndFrameDebug()
    {
        Debug.DrawRay(
            transform.position,
            movementState.movement,
            Color.red,
            0.03f);
    }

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
    public bool IsWalking();
    /// <summary> A value from 0 to 1 that indicates how fast the player is walking
    /// compared to the max walking speed. </summary>
    public float WalkingSpeed();
    /// <summary> Check if the player is grounded. </summary>
    public bool IsGrounded();

    /// <summary>
    /// Whether player's input will affect the character controller or not.
    /// If CanMove disabled, player movement will work as if no inputs were given.
    /// </summary>
    public void CanMove(bool canMove);

    /// <summary> Set the player's movement state. </summary>
    public MovementType GetMovementType();
    /// <summary> Check the player's movement state. </summary>
    public void SetMovementType(MovementType newMovementType);

    /// <summary> Add an extra velocity to the current velocity. </summary>
    public void AddVelocity(Vector3 newVelocity);

    /// <summary> Set new absolute velocity and override previous velocity. </summary>
    public void SetVelocity(Vector3 newVelocity);


    // EVENTS

    /// <summary> Fires every time a valid jump is performed. </summary>
    public event Action Jumped;

    /// <summary> Fires every time the player STARTS being grounded. </summary>
    public event Action<float> JustGrounded;

    /// <summary> Fires every time the player STOPS being grounded. </summary>
    public event Action JustUngrounded;
}

#endregion