using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject levelMenu;
    public GameObject optionsMenu;

    [Header("Audio")]
    public AudioMixer audioMixer;

    public Slider mainSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    public Slider sensitivitySlider;

    public Toggle toggleHold;
    public bool holdValue;

    void Start()
    {
        float mainVol = PlayerPrefs.GetFloat("mainVolume", 0.5f);
        float musicVol = PlayerPrefs.GetFloat("musicVolume", 0.5f);
        float sfxVol = PlayerPrefs.GetFloat("sfxVolume", 0.5f);
        float sensitivity = PlayerPrefs.GetFloat("sensitivity", 1f);

        if (mainSlider) mainSlider.value = mainVol;
        if (musicSlider) musicSlider.value = musicVol;
        if (sfxSlider) sfxSlider.value = sfxVol;
        if (sensitivitySlider) sensitivitySlider.value = sensitivity;

        SetMainVolume(mainVol);
        SetMusicVolume(musicVol);
        SetSFXVolume(sfxVol);
        SetSensitivity(sensitivity);

        if (!toggleHold) return;
        toggleHold.isOn = PlayerPrefs.GetInt("holdValue", 1) == 1;
        holdValue = toggleHold.isOn;
        FanSystem.toggleMode = !holdValue;
    }

    public void StartGame()
    {
        if (mainMenu) mainMenu.SetActive(false);
        if (levelMenu) levelMenu.SetActive(true);
        else LoadGame(1);
    }

    public void CloseLevelSelector()
    {
        if (levelMenu) levelMenu.SetActive(false);
        if (mainMenu) mainMenu.SetActive(true);
    }

    public void OpenOptionsMenu()
    {
        if (mainMenu) mainMenu.SetActive(false);
        if (optionsMenu) optionsMenu.SetActive(true);
    }

    public void CloseOptionsMenu()
    {
        if (optionsMenu) optionsMenu.SetActive(false);
        if (mainMenu) mainMenu.SetActive(true);
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void LoadGame(int num)
    {
        SceneManager.LoadScene(num);
    }

    // ---------- VOLUMEN ----------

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

    public void SetSensitivity(float value)
    {
        PlayerLook.sensitivityMultiplyer = value;
        PlayerPrefs.SetFloat("sensitivity", value);
    }

    // Convierte un valor lineal (0 a 1) a decibelios (-80 a 0)
    private float ConvertToDecibel(float value)
    {
        // Evita log(0), que da -infinito
        value = Mathf.Clamp(value, 0.0001f, 1f);
        return Mathf.Log10(value) * 20f;
    }

    // ---------- TOGGLE HOLD ----------

    public void ToggleHold()
    {
        if (!toggleHold) return;
        holdValue = toggleHold.isOn;
        PlayerPrefs.SetInt("holdValue", toggleHold.isOn ? 1 : 0);
        FanSystem.toggleMode = !holdValue;
    }

    public void DeleteGame()
    {
        PlayerPrefs.DeleteAll();
    }

    // ---------- RESET ----------

    public void ResetDefaults()
    {
        if (mainSlider) mainSlider.value = 0.5f;
        if (musicSlider) musicSlider.value = 0.5f;
        if (sfxSlider) sfxSlider.value = 0.5f;

        SetMainVolume(0.5f);
        SetMusicVolume(0.5f);
        SetSFXVolume(0.5f);

        holdValue = true;

        if (!toggleHold) return;
        toggleHold.isOn = true;
        PlayerPrefs.SetInt("holdValue", toggleHold.isOn ? 1 : 0);
        FanSystem.toggleMode = !holdValue;
    }
}