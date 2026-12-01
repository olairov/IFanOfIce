using System;
using UnityEngine;

public class Bouncer : MonoBehaviour
{
    [SerializeField] private float force;
    [SerializeField] private float playerForceMultiplier;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<PlayerMovementController>(out PlayerMovementController player))
        {
            PlayerInterfaceConverter.ConvertToInterface(player).SetVelocity(transform.up * force * playerForceMultiplier);
        }

        if (!other.TryGetComponent<Rigidbody>(out Rigidbody rb)) return;

        rb.AddForce(transform.up * force, ForceMode.VelocityChange);
    }
}
