using UnityEngine;

public class Bouncer : MonoBehaviour
{
    [SerializeField] private float force;
    [SerializeField] private float playerForceMultiplier;
    [SerializeField] private float upwardsForceAmount = 0.5f;

    [Header("Bounce Sound")]
    [SerializeField] private AudioSource bounceAudioSource;
    [SerializeField] private float volumeDeviation = 0.15f;
    [SerializeField] private float pitchDeviation = 0.15f;

    private void OnTriggerEnter(Collider other)
    {
        Vector3 dir = Vector3.Lerp(transform.forward, transform.up, upwardsForceAmount);

        bool objectBounced = false;

        if (other.TryGetComponent<IPlayer>(out IPlayer player) && !objectBounced)
        {
            player.SetVelocity(dir * force * playerForceMultiplier);
            // If player was detected, we don't want to detect its rigidbody too.
            objectBounced = true;
        }

        if (other.TryGetComponent<Rigidbody>(out Rigidbody rb) && !objectBounced)
        {
            rb.AddForce(dir * force, ForceMode.VelocityChange);
            objectBounced = true;
        }

        if (objectBounced && bounceAudioSource)
        {
            bounceAudioSource.pitch = bounceAudioSource.pitch + Random.Range(-pitchDeviation, pitchDeviation);
            bounceAudioSource.PlayOneShot(bounceAudioSource.clip,
                bounceAudioSource.volume + Random.Range(-volumeDeviation, volumeDeviation));
        }
    }
}
