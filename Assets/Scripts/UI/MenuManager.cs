using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public MenuSlider mainMenuSlider;
    public GameObject levelMenu;

    public OptionsController optionsMenu;

    private void Start()
    {
        optionsMenu.OptionsClosed += OptionsClosed;
    }
    private void OnDestroy()
    {
        optionsMenu.OptionsClosed -= OptionsClosed;
    }

    public void StartGame()
    {
        if (mainMenuSlider) mainMenuSlider.SlideOut();
        if (levelMenu) levelMenu.SetActive(true);
        else LoadGame(1);
    }

    public void CloseLevelSelector()
    {
        if (levelMenu) levelMenu.SetActive(false);
        if (mainMenuSlider) mainMenuSlider.SlideIn();
    }

    public void OpenOptionsMenu()
    {
        if (mainMenuSlider) mainMenuSlider.SlideOut();
        if (optionsMenu) optionsMenu.OpenOptions();
    }

    private void OptionsClosed()
    {
        if (mainMenuSlider) mainMenuSlider.SlideIn();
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