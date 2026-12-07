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

    [Header("Intermittent Mode")]
    [SerializeField] private bool intermittent = false;
    [SerializeField] private float enabledTime = 1f;
    [SerializeField] private float disabledTime = 1f;

    private float intermittentTimer = 0f;
    private bool active = true;

    void FixedUpdate()
    {
        bool nuevoEstado = active;

        if (intermittent)
        {
            intermittentTimer += Time.fixedDeltaTime;
            if (active && intermittentTimer >= enabledTime)
            {
                nuevoEstado = false;
                intermittentTimer = 0f;
            }
            else if (!active && intermittentTimer >= disabledTime)
            {
                nuevoEstado = true;
                intermittentTimer = 0f;
            }
        }
        else
        {
            nuevoEstado = true;
        }

        if (nuevoEstado != active)
        {
            active = nuevoEstado;
            if (particles)
            {
                if (active) particles.EnableParticles();
                else particles.DisableParticles();
            }
        }

        if (!active)
            return;
        Vector3 direction = transform.forward;
        Vector3 origin = transform.position + pushOrigin;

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
}
