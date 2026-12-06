using UnityEngine;
using System.Collections.Generic;

public class PlayerSounds : MonoBehaviour
{
    [SerializeField] private AudioSource myAudioSource;
    [SerializeField] private List<AudioClip> stepSounds;
    [SerializeField] private AudioClip fallOnGroundSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private float timeBetweenSteps,
        stepSpeedMultiplierRunning, stepSpeedMultiplierTired,
        dynamicSpeedVelocityThresholdForFallSound,
        maxRandomVolumeDifference,
        maxRandomPitchDifference, fallSoundCooldown;

    [SerializeField] private MonoBehaviour playerScript;
    private IPlayer playerInterface;

    private float timeToNextStep, lastFallSoundTime;

    private void Start()
    {
        playerInterface = PlayerInterfaceConverter.ConvertToInterface(playerScript);

        playerInterface.Jumped += JumpSound;
        playerInterface.JustGrounded += FallOnGroundSound;
    }

    void Update()
    {
        StepSounds();
    }

    private void StepSounds()
    {
        if (!playerInterface.IsMoving() || !playerInterface.IsGrounded())
        {
            timeToNextStep = timeBetweenSteps;
            return;
        }

        float timeSubstracted = Time.deltaTime * playerInterface.GetMovementSpeedFactor();
        /*
        if (playerInterface.GetMovementType() == MovementType.Running)
            timeSubstracted *= stepSpeedMultiplierRunning;
        else if (playerInterface.GetMovementType() == MovementType.Tired)
            timeSubstracted *= stepSpeedMultiplierTired;
        */
        timeToNextStep -= timeSubstracted;
        if (timeToNextStep <= 0)
        {
            timeToNextStep = timeBetweenSteps;
            PlayRandomStep();
        }
    }

    private void FallOnGroundSound()
    {
        // Fall sound cooldown
        if (Time.time - lastFallSoundTime < fallSoundCooldown ||
            // Dynamic velocity threshold
            Mathf.Abs(playerInterface.GetDynamicVelocity().magnitude) <
            dynamicSpeedVelocityThresholdForFallSound)
            return;

        PlayRandomizedSound(fallOnGroundSound);
        lastFallSoundTime = Time.time;
    }

    private void JumpSound()
    {
        PlayRandomizedSound(jumpSound);
    }

    private void PlayRandomStep()
    {
        int randomListIndex = Random.Range(0, stepSounds.Count);
        PlayRandomizedSound(stepSounds[randomListIndex]);
    }

    private void PlayRandomizedSound(AudioClip clip)
    {
        myAudioSource.pitch = 1 + Random.Range(
            -maxRandomPitchDifference, maxRandomPitchDifference);
        myAudioSource.volume = 1 + Random.Range(
            -maxRandomVolumeDifference, maxRandomVolumeDifference);

        myAudioSource.PlayOneShot(clip);
    }

    private void OnDestroy()
    {
        playerInterface.Jumped -= JumpSound;
        playerInterface.JustGrounded -= FallOnGroundSound;
    }
}
