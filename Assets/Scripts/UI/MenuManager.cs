using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject levelMenu;
    public GameObject optionsMenu;

    public AudioMixer audioMixer;

    public Slider mainSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    public Slider sensitivitySlider;
    public Toggle toggleHold;
    public bool holdValue;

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

    public void CloseGame()
    {
        Application.Quit();
    }

    public void LoadGame(int num)
    {
        SceneManager.LoadScene(num);
    }
}