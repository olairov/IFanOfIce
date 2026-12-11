using UnityEngine;

public class FanSounds : MonoBehaviour
{
    [SerializeField] private FanSystem fanScript;
    [SerializeField] private AudioClip toggleOn, toggleOff, toggleSwitch;
    [SerializeField] private AudioSource myAudioSource, fanSound, reverseFanSound;
    [SerializeField] private float soundFadeTime;

    private float defaultFanVolume, defaultReverseFanVolume;

    private float soundFadeProgress = 0;
    private bool fanEnabled = false;

    private void Start()
    {
        defaultFanVolume = fanSound.volume;
        defaultReverseFanVolume = reverseFanSound.volume;
        if (fanScript != null) fanScript.FanToggled += ToggleFan;
        else Debug.LogWarning("FAN SCRIPT NOT ATTACHED!!!");
    }

    void ToggleFan(FanSystem.FanState state, FanSystem.FanState previousState)
    {
        if (state == FanSystem.FanState.Disabled)
        {
            if (!GameManager.Instance || !GameManager.Instance.IsPaused)
                myAudioSource.PlayOneShot(toggleOff);
        }
        else
        {
            if (previousState == FanSystem.FanState.Disabled)
            {
                myAudioSource.PlayOneShot(toggleOn);
            }
            else
            {
                myAudioSource.PlayOneShot(toggleSwitch);
            }

            if (state == FanSystem.FanState.Enabled)
            {
                fanSound.Play();
                reverseFanSound.Stop();
            }
            else if (state == FanSystem.FanState.Reverse)
            {
                reverseFanSound.Play();
                fanSound.Stop();
            }
        }

        fanEnabled = state != FanSystem.FanState.Disabled;
    }

    void Update()
    {
        FadeSounds();
    }

    void FadeSounds()
    {
        soundFadeProgress += (fanEnabled ? Time.unscaledDeltaTime : -Time.unscaledDeltaTime) / soundFadeTime;
        soundFadeProgress = Mathf.Clamp01(soundFadeProgress);

        fanSound.volume = soundFadeProgress * defaultFanVolume;
        reverseFanSound.volume = soundFadeProgress * defaultReverseFanVolume;
    }

    private void OnDestroy()
    {
        if (fanScript != null) fanScript.FanToggled -= ToggleFan;
    }
}
