using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    static public MenuManager Instance;

    public MenuSlider mainMenuSlider;
    public MenuSlider levelMenu;

    public OptionsController optionsMenu;
    public CreditsManager creditsMenu;
    public MenuSlider optionsSlider;
    public MenuSlider creditsSlider;

    [Header("Levels")]
    [SerializeField] private int gasoilStationSceneNum = 1;
    [SerializeField] private int firstLevelSceneBuildNum = 2;

    public event Action GameDeleted;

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
        
        if (levelMenu) levelMenu.SlideIn();
        else
        {
            LoadGame(1);
        }
    }

    public void CloseLevelSelector()
    {
        if (levelMenu) levelMenu.SlideOut();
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

    public void OpenCredits()
    {
        if (mainMenuSlider) mainMenuSlider.SlideOut();
        if (creditsSlider) creditsSlider.SlideIn();
        if (creditsMenu) creditsMenu.ResetText();
    }

    public void CloseCredits()
    {
        if (mainMenuSlider) mainMenuSlider.SlideIn();
        if (creditsSlider) creditsSlider.SlideOut();
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void LoadGame(int levelNum)
    {
        int loadedScene = levelNum;
        int selectedSceneIndex = firstLevelSceneBuildNum + levelNum - 1;

        // The scene doesn't exist
        if (selectedSceneIndex >= SceneManager.sceneCountInBuildSettings)
            return;

        GameManager.currentLevelSceneIndex = selectedSceneIndex;
        GameManager.currentLevelNum = levelNum;

        if (PlayerPrefs.GetInt("GasStationIntroductionDone", 0) == 0)
        {
            loadedScene = gasoilStationSceneNum;
        }
        else
        {
            loadedScene = selectedSceneIndex;
        }
        SceneManager.LoadScene(loadedScene);
    }

    public void DeleteGame()
    {
        PlayerPrefs.DeleteAll();

        GameManager.currentLevelSceneIndex = firstLevelSceneBuildNum;
        GameManager.currentLevelNum = 1;
        LocomotionTutorial.LocomotionTutorialEnded = false;
        FanUsageTutorial.FanUsageTutorialEnded = false;
        IceCoolingTutorial.IceCoolingTutorialEnded = false;
        IceCoolingTutorial.IceCoolingTutorialStarted = false;
        IceBreakingTutorial.IceBreakingTutorialEnded = false;
        SprintTutorial.SprintTutorialEnded = false;

        GameDeleted?.Invoke();
    }
}