using UnityEngine;

public class FollowDog : MonoBehaviour
{
    public GameObject target;
    public float moveSpeed = 5;
    public float rotationSpeed = 10;
    private Rigidbody rb;
    private bool inArea = false;
    public Transform OriginPosition;

    [Header("Fly Away Settings")]
    public string carTag = "Car";
    public float flyUpForce = 8f;
    public float flyForwardForce = 6f;
    public float flyDuration = 1.5f;
    private bool isFlying = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    public void SetInArea(bool value)
    {
        inArea = value;
    }

    void FixedUpdate()
    {
        if (target == null) return;

        // Si está volando, no ejecutamos el movimiento normal
        if (isFlying) return;

        if (inArea)
        {
            Vector3 direction = target.transform.position - transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
            }
            Vector3 moveDirection = transform.forward * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + moveDirection);
        }
        else
        {
            Vector3 direction = OriginPosition.position - transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
                Vector3 moveDirection = transform.forward * moveSpeed * Time.fixedDeltaTime;
                rb.MovePosition(rb.position + moveDirection);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(carTag) && !isFlying)
        {
            FlyAway(other);
        }
    }

    private void FlyAway(Collider carCollider)
    {
        isFlying = true;

        // Quitamos las restricciones de rotación para que gire libremente en el aire
        rb.constraints = RigidbodyConstraints.None;

        // Dirección: hacia arriba + hacia adelante en base a la dirección del choque
        Vector3 pushDirection = (transform.position - carCollider.transform.position).normalized;
        pushDirection.y = 0;

        Vector3 flyForce = Vector3.up * flyUpForce + pushDirection * flyForwardForce;

        rb.AddForce(flyForce, ForceMode.Impulse);

        // Un poco de giro random para que se vea más divertido/cómico
        rb.AddTorque(new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f)), ForceMode.Impulse);

        // Volvemos al comportamiento normal después de un tiempo
        Invoke(nameof(ResetFly), flyDuration);
    }

    private void ResetFly()
    {
        isFlying = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }
}