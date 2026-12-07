using System;
using Unity.VisualScripting;
using UnityEngine;

public class Bouncer : MonoBehaviour
{
    [SerializeField] private float force;
    [SerializeField] private float playerForceMultiplier;
    [SerializeField] private float upwardsForceAmount = 0.5f;

    private void OnTriggerEnter(Collider other)
    {
        Vector3 dir = Vector3.Lerp(transform.forward, transform.up, upwardsForceAmount);

        if (other.TryGetComponent<IPlayer>(out IPlayer player))
        {
            player.SetVelocity(dir * force * playerForceMultiplier);
            // If player was detected, we don't want to detect its rigidbody too.
            return;
        }

        if (other.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.AddForce(dir * force, ForceMode.VelocityChange);
        }
    }
}
