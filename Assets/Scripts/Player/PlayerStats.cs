using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Stats/Player")]
public class PlayerStats : ScriptableObject
{
    [Header("Walking")]
    [SerializeField] public float GeneralMaxMovementSpeed = 40;
    [SerializeField] public float Speed = 10;
    [SerializeField] public float Acceleration = 12;
    [SerializeField] public float Deceleration = 10;
    [SerializeField] public float StepHeight = 0.6f;
    [SerializeField] public float SideSpeedMultiplier = 0.75f;
    [SerializeField] public float BackSpeedMultiplier = 0.5f;

    [Header("Running")]
    [SerializeField] public float RunningSpeed = 20;
    [SerializeField] public float RunningAcceleration = 20;
    [SerializeField] public float RunningDeceleration = 14;

    [Header("Tired")]
    [SerializeField] public float TiredSpeed = 5;
    [SerializeField] public float TiredAcceleration = 5;
    [SerializeField] public float TiredDeceleration = 7;

    [Header("Jumping")]
    [SerializeField] public float JumpForce = 6;
    [SerializeField] public float TiredJumpForce = 2;
    [SerializeField] public float SlideJumpForce = 3;
    [SerializeField] public float CoyoteTime = 0.15f;
    [SerializeField] public float JumpBufferingTime = 0.15f;
    
    [Header("Airborne")]
    [SerializeField] public float Gravity = -19.614f;
    [SerializeField] public float AirAcceleration = 3f;
    [SerializeField] public float AirDecceleration = 2f;
    [SerializeField] public float AirMaxSpeedMultiplier = 1f;
    [SerializeField] public float MaxFallingSpeed = -50f;
    [Tooltip("When collided with a roof while jumping, how much of the upwards velocity will be instantly applied downwards?")]
    [SerializeField] public float HeadBonkDownwardsVelocityMultiplier = 0.3f;

    [Header("Crouch")]
    [SerializeField] public float CrouchingSpeed = 5;
    [SerializeField] public float CrouchingAcceleration = 5;
    [SerializeField] public float CrouchingDeceleration = 5;

    [Header("Sliding")]
    [SerializeField] public float SlopeAngleLimit = 45f;
    [SerializeField] public float SlideStartSpeedBoost = 1.5f;
    [SerializeField] public float SlideMaxSpeed = 30f;
    [SerializeField] public float HeavySlideMaxSpeed = 15f;
    [SerializeField] public float SlideMovementAcceleration = 10f;
    [SerializeField] public float SlideZeroAccelerationAngle = -15f;
    [SerializeField] public float SlideDecelerationAtSlopeLimit = 15f;
    [SerializeField] public float SlideAccelerationDownwards = 19.614f;
    [SerializeField] public float SlideStartSpeedThreshold = 5f;
    [SerializeField] public float SlideStopSpeedThreshold = 2.5f;
    [SerializeField] public float SteepSlopeUphillDragMultiplier = 2f;
    [SerializeField][Range(0f, 1f)] public float SteepSlopeLandingUphillKeep = 0.5f;

    [Header("Technical")]
    [SerializeField] public float GroundedDynamicDeceleration = 6;
    [SerializeField] public float AirborneDynamicDeceleration = 2;
    [SerializeField] public LayerMask GroundExclusionLayer;
    [SerializeField] public float GrounderDistance = 0.1f;
    [SerializeField] public float GroundSnapForce = 4;
    [SerializeField] public float SlopeAngleConsideredWall = 75f;
}
