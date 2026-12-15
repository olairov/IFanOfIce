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

        GameManager.currentLevelSceneIndex = firstLevelSceneNum;
        LocomotionTutorial.LocomotionTutorialEnded = false;
        FanUsageTutorial.FanUsageTutorialEnded = false;
        IceCoolingTutorial.IceCoolingTutorialEnded = false;
        IceCoolingTutorial.IceCoolingTutorialStarted = false;
        IceBreakingTutorial.IceBreakingTutorialEnded = false;
        SprintTutorial.SprintTutorialEnded = false;

        //RestartGame();
    }

    /*

    // Esta última sección me la ha hecho claudia porque no veía ninguna manera de hacerlo:
    // Reseteo la app del juego para borrar todas las variables estáticas del juego, porque
    // si no, no se resetea del todo:

    public static void RestartGame()
    {
#if UNITY_EDITOR
        Debug.LogWarning("AppRestarter: real restart is not possible in the editor, using fallback.");
        RestartFallback();
#elif UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX
        RestartDesktop();
#else
        RestartFallback();
#endif
    }

    private static void RestartFallback()
    {
        Debug.LogError("AppRestarter: The app could not be restarted.");
        SceneManager.LoadScene(0);
    }

#if !UNITY_EDITOR && (UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX)
    private static void RestartDesktop()
    {
        try
        {
            string exePath = Process.GetCurrentProcess().MainModule.FileName;
            Process.Start(exePath);
            Application.Quit();
        }
        catch (System.Exception e)
        {
            Debug.LogError("AppRestarter: restart failed: " + e.Message);
            Fallback();
        }
    }
#endif

    */
}