using UnityEngine;

public class CarSoundsRandomizer : MonoBehaviour
{
    [SerializeField] private AudioSource engineSound;
    [SerializeField] private float engineVolumeDeviation = 0.15f;
    [SerializeField] private float enginePitchDeviation = 0.15f;
    [SerializeField] private AudioSource hornSound;
    [SerializeField] private float hornVolumeDeviation = 0.15f;
    [SerializeField] private float hornPitchDeviation = 0.15f;

    void Start()
    {
        if (engineSound)
        {
            engineSound.pitch = engineSound.pitch + Random.Range(-hornPitchDeviation, hornPitchDeviation);
            engineSound.volume = engineSound.volume + Random.Range(-hornVolumeDeviation, hornVolumeDeviation);
        }

        if (hornSound)
        {
            hornSound.pitch = hornSound.pitch + Random.Range(-enginePitchDeviation, enginePitchDeviation);
            hornSound.volume = hornSound.volume + Random.Range(-engineVolumeDeviation, engineVolumeDeviation);
        }
    }
}
