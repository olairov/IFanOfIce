using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    static public MenuManager Instance;

    public MenuSlider mainMenuSlider;
    public GameObject levelMenu;

    public OptionsController optionsMenu;
    public MenuSlider optionsSlider;

    [Header("Levels")]
    [SerializeField] private int gasoilStationSceneNum = 1;
    [SerializeField] private int firstLevelSceneNum = 2;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        if (optionsMenu && !optionsSlider)
            optionsSlider = optionsMenu.GetComponent<MenuSlider>();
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

    public void LoadGame(int levelNum)
    {
        int loadedScene = levelNum;
        int selectedLevel = firstLevelSceneNum + levelNum - 1;
        GameManager.currentLevelSceneIndex = selectedLevel;

        if (PlayerPrefs.GetInt("GasStationIntroductionDone", 0) == 0)
        {
            loadedScene = gasoilStationSceneNum;
        }
        else
        {
            loadedScene = selectedLevel;
        }
        SceneManager.LoadScene(loadedScene);
    }

    public void DeleteGame()
    {
        PlayerPrefs.DeleteAll();
    }
}