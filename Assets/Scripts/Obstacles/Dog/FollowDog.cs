using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FollowDog : MonoBehaviour
{
    private Transform target;
    private Rigidbody rb;
    private bool inArea = false;
    private Vector3 originPosition;
    [SerializeField] private AudioSource barkSound;
    [SerializeField] private Animator dogAnimator;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    [Tooltip("Dog stops when this close to the goal (prevents overshoot/oscillation).")]
    public float stopDistance = 0.3f;

    [Header("Ground Following")]
    [SerializeField] private LayerMask raycastIgnoredMasks;
    [Tooltip("Height above the dog's pivot the ground ray starts from.")]
    public float rayStartHeight = 1f;
    [Tooltip("How far below the pivot the dog still counts as grounded.")]
    public float groundSnapDistance = 0.6f;
    [Tooltip("Pivot height above the ground. 0 = pivot sits on the floor.")]
    public float groundOffset = 0f;
    [Tooltip("Smoothing time for vertical movement. Higher = smoother on slopes.")]
    public float heightSmoothTime = 0.1f;

    private float yVelocity;
    private float fallVelocity;

    [Header("Fly Away Settings")]
    public string carTag = "Car";
    public float flyUpForce = 8f;
    public float flyForwardForce = 6f;
    public float flyDuration = 1.5f;
    private bool isFlying = false;

    void Start()
    {
        if (GameManager.Instance)
        {
            target = GameManager.Instance.iceTransform;
            GameManager.Instance.Respawned += Respawn;
        }

        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.useGravity = false;
        rb.isKinematic = true;

        originPosition = rb.position;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance)
            GameManager.Instance.Respawned -= Respawn;
    }

    private void Respawn(Vector3 tmp1, Vector3 tmp2)
    {
        CancelInvoke(nameof(ResetFly));
        if (isFlying) ResetFly();

        rb.position = originPosition;
        transform.position = originPosition; // avoids an interpolation streak
        fallVelocity = 0f;
        yVelocity = 0f;
        SetInArea(false);
    }

    public void SetInArea(bool value)
    {
        inArea = value;
        if (!barkSound || !dogAnimator) return;

        if (value)
        {
            barkSound.Play();
            dogAnimator.SetBool("following", true);
        }
        else
        {
            barkSound.Stop();
            dogAnimator.SetBool("following", false);
        }
    }

    void FixedUpdate()
    {
        if (target == null || isFlying) return;

        float dt = Time.fixedDeltaTime;
        Vector3 pos = rb.position;
        Quaternion rot = rb.rotation;

        // Horizontal movement
        Vector3 goal = inArea ? target.position : originPosition;
        Vector3 toGoal = goal - pos;
        toGoal.y = 0f;
        float dist = toGoal.magnitude;

        if (dist > stopDistance)
        {
            Quaternion look = Quaternion.LookRotation(toGoal / dist);
            // Smoothing the rotation independently from the framerate
            rot = Quaternion.Slerp(rot, look, 1f - Mathf.Exp(-rotationSpeed * dt));

            Vector3 flatForward = rot * Vector3.forward;
            flatForward.y = 0f;
            flatForward.Normalize();

            // Never step past the stop distance
            float step = Mathf.Min(moveSpeed * dt, dist - stopDistance);
            pos += flatForward * step;
        }

        // Following the ground
        Vector3 rayOrigin = pos + Vector3.up * rayStartHeight;
        float rayLength = rayStartHeight + groundSnapDistance;

        if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, rayLength,
                ~raycastIgnoredMasks, QueryTriggerInteraction.Ignore))
        {
            float targetY = hit.point.y + groundOffset;
            pos.y = Mathf.SmoothDamp(pos.y, targetY, ref yVelocity, heightSmoothTime,
                Mathf.Infinity, dt);
            fallVelocity = 0f;
        }
        else
        {
            // If there's no ground below the dog will fall manually
            yVelocity = 0f;
            fallVelocity += Physics.gravity.y * dt;
            pos.y += fallVelocity * dt;
        }

        rb.Move(pos, rot);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isFlying || !other.CompareTag(carTag)) return;

        FlyAway(other);
    }

    private void FlyAway(Collider carCollider)
    {
        isFlying = true;

        rb.isKinematic = false;
        rb.useGravity = true;

        Vector3 pushDirection = (rb.position - carCollider.transform.position).normalized;
        pushDirection.y = 0;

        Vector3 flyForce = Vector3.up * flyUpForce + pushDirection * flyForwardForce;
        rb.AddForce(flyForce, ForceMode.Impulse);

        // A bit of random spin for comedy
        rb.AddTorque(new Vector3(0, Random.value > 0.5f ? 5 : -5, 0), ForceMode.Impulse);

        Invoke(nameof(ResetFly), flyDuration);
    }

    private void ResetFly()
    {
        isFlying = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.useGravity = false;
        rb.isKinematic = true;

        rb.rotation = Quaternion.Euler(0f, rb.rotation.eulerAngles.y, 0f);

        fallVelocity = 0f;
        yVelocity = 0f;
    }
}