using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    static public MenuManager Instance;

    public MenuSlider mainMenuSlider;
    public GameObject levelMenu;

    public OptionsController optionsMenu;
    public MenuSlider optionsSlider;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (optionsMenu)
            optionsSlider = optionsMenu.GetComponent<MenuSlider>()  ;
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

    public void CloseOptions()
    {
        if (mainMenuSlider) mainMenuSlider.SlideIn();
        if (optionsSlider) optionsSlider.SlideOut();
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void LoadGame(int num)
    {
        SceneManager.LoadScene(num);
    }

    public void DeleteGame()
    {
        PlayerPrefs.DeleteAll();
    }
}