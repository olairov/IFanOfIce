using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;
using System;

public class OptionsController : MonoBehaviour
{
    [SerializeField] private Scrollbar scrollbar;
    [SerializeField] private MenuSlider optionsSliderScript;

    [Header("Audio")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider mainAudioSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Gameplay")]
    [SerializeField] private TMP_Dropdown fanModeDropdown;
    [SerializeField] private Slider sensitivitySlider;

    void Start()
    {
        if (!optionsSliderScript) optionsSliderScript = GetComponent<MenuSlider>();
    }

    void RefreshSettings()
    {
        float mainVol = PlayerPrefs.GetFloat("mainVolume", 0.5f);
        float musicVol = PlayerPrefs.GetFloat("musicVolume", 0.5f);
        float sfxVol = PlayerPrefs.GetFloat("sfxVolume", 0.5f);
        int fanMode = PlayerPrefs.GetInt("fanMode", 0);
        float sensitivity = PlayerPrefs.GetFloat("sensitivity", 1f);

        if (mainAudioSlider) mainAudioSlider.value = mainVol;
        if (musicSlider) musicSlider.value = musicVol;
        if (sfxSlider) sfxSlider.value = sfxVol;
        if (sensitivitySlider) sensitivitySlider.value = sensitivity;
        if (fanModeDropdown) fanModeDropdown.value = fanMode;

        SetMainVolume(mainVol);
        SetMusicVolume(musicVol);
        SetSFXVolume(sfxVol);
        SetSensitivity(sensitivity);
        ChangeFanMode(fanMode);
    }

    public void OpenOptions()
    {
        if (optionsSliderScript)
        {
            optionsSliderScript.SlideIn();
            if (GameManager.Instance)
                GameManager.Instance.AddMenu(optionsSliderScript);
        }
        RefreshSettings();
        if (scrollbar) scrollbar.value = 1;
    }

    #region Buttons

    public void CloseOptionsMenu()
    {
        if (GameManager.Instance)
            GameManager.Instance.Back();
        if (MenuManager.Instance)
            MenuManager.Instance.CloseOptions();
    }

    public void DeleteGame()
    {
        PlayerPrefs.DeleteAll();
        ResetDefaults();
    }

    public void ResetDefaults()
    {
        if (mainAudioSlider)
        {
            mainAudioSlider.value = 0.5f;
            SetMainVolume(mainAudioSlider.value);
        }
        if (musicSlider)
        {
            musicSlider.value = 0.5f;
            SetMusicVolume(musicSlider.value);
        }
        if (sfxSlider)
        {
            sfxSlider.value = 0.5f;
            SetSFXVolume(sfxSlider.value);
        }
        if (fanModeDropdown)
        {
            fanModeDropdown.value = 0;
            ChangeFanMode(fanModeDropdown.value);
        }
        if (sensitivitySlider)
        {
            sensitivitySlider.value = 1;
            SetSensitivity(sensitivitySlider.value);
        }
    }

    #endregion

    #region Volume

    public void SetMainVolume(float value)
    {
        float dB = ConvertToDecibel(value);
        if (audioMixer) audioMixer.SetFloat("MainVolume", dB);
        PlayerPrefs.SetFloat("mainVolume", value);
    }

    public void SetMusicVolume(float value)
    {
        float dB = ConvertToDecibel(value);
        if (audioMixer) audioMixer.SetFloat("MusicVolume", dB);
        PlayerPrefs.SetFloat("musicVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        float dB = ConvertToDecibel(value);
        if (audioMixer) audioMixer.SetFloat("SFXVolume", dB);
        PlayerPrefs.SetFloat("sfxVolume", value);
    }

    // Convierte un valor lineal (0 a 1) a decibelios (-80 a 0)
    private float ConvertToDecibel(float value)
    {
        // Evita log(0), que da -infinito
        value = Mathf.Clamp(value, 0.0001f, 1f);
        return Mathf.Log10(value) * 20f;
    }

    #endregion

    #region Gameplay

    public void ChangeFanMode(int value)
    {
        FanSystem.fanMode = (FanSystem.FanMode)value;
        PlayerPrefs.SetInt("fanMode", value);
    }

    public void SetSensitivity(float value)
    {
        PlayerLook.sensitivityMultiplyer = value;
        PlayerPrefs.SetFloat("sensitivity", value);
    }

    #endregion
}
