using UnityEngine;
using UnityEngine.EventSystems;

public class FollowDog : MonoBehaviour
{
    private Transform target;
    public float moveSpeed = 5;
    public float rotationSpeed = 10;
    private Rigidbody rb;
    private bool inArea = false;
    private Vector3 OriginPosition;
    [SerializeField] private LayerMask raycastIgnoredMasks;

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
        rb.freezeRotation = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        OriginPosition = transform.position;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance)
            GameManager.Instance.Respawned -= Respawn;
    }

    private void Respawn(Vector3 tmp1, Vector3 tmp2)
    {
        rb.position = OriginPosition;
    }

    public void SetInArea(bool value)
    {
        inArea = value;
    }

    void FixedUpdate()
    {
        if (target == null || isFlying) return;

        Quaternion targetRotation = Quaternion.identity;
        Vector3 moveDirection = Vector3.zero;
        if (inArea)
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > 0.01f)
            {
                targetRotation = Quaternion.LookRotation(direction);
                rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
            }
            moveDirection = transform.forward * moveSpeed * Time.fixedDeltaTime;
        }
        else
        {
            Vector3 direction = OriginPosition - transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > 0.01f)
            {
                targetRotation = Quaternion.LookRotation(direction);
                moveDirection = transform.forward * moveSpeed * Time.fixedDeltaTime;
            }
        }

        if (Physics.Raycast(transform.position + moveDirection + Vector3.up, Vector3.down, out RaycastHit hit, 2, ~raycastIgnoredMasks))
        {
            moveDirection -= Vector3.up * (hit.distance - 1);
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x, 0, rb.linearVelocity.z);
        }

        rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        rb.MovePosition(rb.position + moveDirection);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(carTag)) return;
        
        FlyAway(other);
    }

    private void FlyAway(Collider carCollider)
    {
        isFlying = true;

        // Dirección: hacia arriba + hacia adelante en base a la dirección del choque
        Vector3 pushDirection = (transform.position - carCollider.transform.position).normalized;
        pushDirection.y = 0;

        Vector3 flyForce = Vector3.up * flyUpForce + pushDirection * flyForwardForce;

        rb.AddForce(flyForce, ForceMode.Impulse);

        // Un poco de giro random para que se vea más divertido/cómico
        rb.AddTorque(new Vector3(0, Random.value > 0.5f ? 5 : -5, 0), ForceMode.Impulse);

        // Volvemos al comportamiento normal después de un tiempo
        Invoke(nameof(ResetFly), flyDuration);
    }

    private void ResetFly()
    {
        isFlying = false;
    }
}