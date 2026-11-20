using UnityEngine;

public class FollowPlayerHand : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform playerHandPos;

    [Header("Position Follow")]
    [SerializeField, Min(0f)] private float followSpeed = 25f;

    [Header("Position Momentum")]
    [Tooltip("How quickly the momentum offset reacts to movement.")]
    [SerializeField, Min(0f)] private float momentumResponseSpeed = 12f;

    [Tooltip("How much movement velocity affects the object.")]
    [SerializeField, Min(0f)] private float momentumMagnitude = 0.015f;

    [Tooltip("Maximum positional offset caused by momentum.")]
    [SerializeField, Min(0f)] private float momentumClamp = 0.15f;

    [Header("Rotation Follow")]
    [SerializeField, Min(0f)] private float rotationFollowSpeed = 25f;

    private Vector3 previousTargetPosition;
    private Vector3 momentumOffset;

    private void OnEnable()
    {
        if (playerHandPos == null)
            return;

        previousTargetPosition = playerHandPos.position;

        transform.SetPositionAndRotation(
            playerHandPos.position,
            playerHandPos.rotation
        );
    }

    private void LateUpdate()
    {
        if (playerHandPos == null)
            return;

        float deltaTime = Time.deltaTime;

        if (deltaTime <= Mathf.Epsilon)
            return;

        FollowPosition(deltaTime);
        FollowRotation(deltaTime);

        previousTargetPosition = playerHandPos.position;
    }

    private void FollowPosition(float deltaTime)
    {
        // Actual target movement measured in units per second.
        Vector3 targetVelocity =
            (playerHandPos.position - previousTargetPosition) / deltaTime;

        // Move slightly opposite to the hand's movement, creating inertia.
        Vector3 targetMomentumOffset = -targetVelocity * momentumMagnitude;

        targetMomentumOffset = Vector3.ClampMagnitude(
            targetMomentumOffset,
            momentumClamp
        );

        float momentumT =
            1f - Mathf.Exp(-momentumResponseSpeed * deltaTime);

        momentumOffset = Vector3.Lerp(
            momentumOffset,
            targetMomentumOffset,
            momentumT
        );

        Vector3 targetPosition =
            playerHandPos.position + momentumOffset;

        float positionT =
            1f - Mathf.Exp(-followSpeed * deltaTime);

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            positionT
        );
    }

    private void FollowRotation(float deltaTime)
    {
        float rotationT =
            1f - Mathf.Exp(-rotationFollowSpeed * deltaTime);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            playerHandPos.rotation,
            rotationT
        );
    }
}