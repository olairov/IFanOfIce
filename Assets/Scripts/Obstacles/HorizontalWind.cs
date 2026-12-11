using Unity.VisualScripting;
using UnityEngine;

public class VentilationWind : MonoBehaviour
{
    [SerializeField] private float pushForce = 200f;
    [SerializeField] private float playerPushForce = 100f;
    [SerializeField] private float rayDistance = 10f;
    [SerializeField] private float castRadius = 0.5f;
    [SerializeField] private Vector3 pushOrigin = Vector3.zero;
    [SerializeField] private LayerMask ignoredLayers;
    [SerializeField] private ParticlesContainer particles;
    [SerializeField] private AudioSource rumbleSound;
    [SerializeField] private AudioSource windSound;

    [Header("Intermittent Mode")]
    [SerializeField] private bool intermittent = false;
    [SerializeField] private float enabledTime = 1f;
    [SerializeField] private float disabledTime = 1f;

    private float intermittentTimer = 0f;
    private bool active = true;
    private Transform playerTransform;

    private void Start()
    {
        if (!GameManager.Instance)
            return;

        playerTransform = GameManager.Instance.playerTransform;
    }

    void FixedUpdate()
    {
        if (intermittent)
            HandleIntermitent();

        if (!active)
            return;

        Vector3 direction = transform.forward;
        Vector3 origin = transform.position + transform.TransformDirection(pushOrigin);

        HandleAirSound(origin, direction * rayDistance);

        Debug.DrawRay(origin, direction * rayDistance, Color.red);

        if (!Physics.SphereCast(origin, castRadius, direction, out RaycastHit hit, rayDistance, ~ignoredLayers))
            return;

        if (hit.transform.TryGetComponent<IPlayer>(out IPlayer player))
        {
            player.AddVelocity(direction * playerPushForce * Time.fixedDeltaTime);
            return; // If it's the player we don't want to use its RB
        }

        if (hit.transform.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.AddForce(direction * pushForce * Time.fixedDeltaTime, ForceMode.Acceleration);
        }
    }

    private void HandleIntermitent()
    {
        intermittentTimer += Time.fixedDeltaTime;
        if (active && intermittentTimer >= enabledTime)
        {
            active = false;
            intermittentTimer = 0f;

            particles.DisableParticles();
            rumbleSound.Stop();
            windSound.Stop();
        }
        else if (!active && intermittentTimer >= disabledTime)
        {
            active = true;
            intermittentTimer = 0f;

            particles.EnableParticles();
            rumbleSound.Play();
            windSound.Play();
        }
    }

    // Move the air sound close to the player.
    private void HandleAirSound(Vector3 startPos, Vector3 direction)
    {
        if (!windSound || !playerTransform) return;

        float playerDistanceMultiplier = 0f;
        if (direction.sqrMagnitude > 0.0001f)
        {
            playerDistanceMultiplier = Mathf.Clamp01(
                Vector3.Dot(playerTransform.position - startPos, direction) / direction.sqrMagnitude
            );
        }

        windSound.transform.position = startPos + direction * playerDistanceMultiplier;
    }
}
