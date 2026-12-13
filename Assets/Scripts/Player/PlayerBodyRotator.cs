using UnityEngine;

public class PlayerBodyRotator : MonoBehaviour
{
    [SerializeField] private PlayerMovementController playerScript;
    private IPlayer playerInterface;

    [SerializeField] private float tiltSmoothing = 15f;

    [Header("Movement")]
    [SerializeField] private float maxPlayerVelocity = 10;
    [SerializeField] private float tiltAcceleration = 10f;
    [SerializeField] private float maxTiltAngle = 15f;

    [Header("Heavy Slope")]
    [SerializeField] private float heavySlopeTiltAngle = 7f;
    [SerializeField] private float heavySlopeTiltSmoothing = 8f;

    [Header("Sliding")]
    [SerializeField] private float slidingTiltAngle = 16f;
    [SerializeField] private float slidingTiltSmoothing = 8f;
    [SerializeField] private float maxSlidingVelocity = 20;

    private Vector2 currentForce;
    private Vector3 currentHeavySlopeTilt;
    private Vector2 currentSlidingTilt;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerInterface = PlayerInterfaceConverter.ConvertToInterface(playerScript);
        if (playerInterface == null)
        {
            Debug.LogWarning("Incorrect player script!");
            Destroy(this);
        }
    }

    private void LateUpdate()
    {
        Vector3 movementTilt = CalculateMovementTilt();
        Vector3 heavySlopeTilt = CalculateHeavySlopeTilt();
        Vector3 slidingTilt = CalculateSlidingTilt();

        // Combine all tilts into a single one
        Vector3 totalTilt = movementTilt + heavySlopeTilt + slidingTilt;
        float tiltAngle = totalTilt.magnitude;

        // Calculate the final tilt
        Quaternion tilt = Quaternion.identity;
        if (tiltAngle > 0.01f)
        {
            Vector3 axis = Vector3.Cross(Vector3.up, totalTilt / tiltAngle);
            tilt = Quaternion.AngleAxis(tiltAngle, axis);
        }

        // If the player is rotated, this rotation will be taken into account:
        Quaternion target = tilt * playerScript.transform.rotation;

        // Smoothly apply the rotation
        transform.rotation = Quaternion.Slerp(
            transform.rotation, target, 1f - Mathf.Exp(-tiltSmoothing * Time.deltaTime));
    }

    private Vector3 CalculateMovementTilt()
    {
        Vector3 totalVelocity = playerInterface.GetTotalVelocity();
        Vector2 playerVelocity = new Vector2(totalVelocity.x, totalVelocity.z);

        // Slowly move the desired tilt amount towards the player's movement direction
        currentForce = Vector2.MoveTowards(
            currentForce, playerVelocity, tiltAcceleration * Time.deltaTime);

        // Slowly adapt the current force applied to the player movement
        Vector2 forceDifference = Vector2.ClampMagnitude(
            (playerVelocity - currentForce) / maxPlayerVelocity, 1f);

        return new Vector3(forceDifference.x, 0f, forceDifference.y) * maxTiltAngle;
    }

    private Vector3 CalculateHeavySlopeTilt()
    {
        Vector3 slopeNormal = playerInterface.GetGroundState().groundNormal;
        slopeNormal.y = 0f;

        // Calculating the desired tilt for heavy slopes
        Vector3 targetSlopeTilt = Vector3.zero;
        if (slopeNormal.sqrMagnitude > 0.0001f && !playerInterface.GetGroundState().walkableSlope)
            targetSlopeTilt = slopeNormal.normalized * heavySlopeTiltAngle;

        // Smoothly tilt transition with framerate independant acceleration
        currentHeavySlopeTilt = Vector3.Lerp(
            currentHeavySlopeTilt, targetSlopeTilt,
            1f - Mathf.Exp(-heavySlopeTiltSmoothing * Time.deltaTime));

        return currentHeavySlopeTilt;
    }

    private Vector3 CalculateSlidingTilt()
    {
        Vector3 totalVelocity = playerInterface.GetSliding() ?
            playerInterface.GetTotalVelocity() : Vector3.zero;
        Vector2 playerVelocity = new Vector2(totalVelocity.x, totalVelocity.z);

        // Slowly adapt the current force applied to the player movement
        Vector2 slidingForce = Vector2.ClampMagnitude(
            -playerVelocity / maxSlidingVelocity, 1f);

        // Smoothly tilt transition with framerate independant acceleration
        currentSlidingTilt = Vector2.Lerp(
            currentSlidingTilt, slidingForce,
            1f - Mathf.Exp(-slidingTiltSmoothing * Time.deltaTime));

        return new Vector3(currentSlidingTilt.x, 0f, currentSlidingTilt.y) * slidingTiltAngle;
    }
}