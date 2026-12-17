using JetBrains.Annotations;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region Declarations

    public static GameManager Instance { get; private set; }

    [Header("REFERENCES")]
    [SerializeField] private Transform IceTransform;
    public Transform iceTransform { get { return IceTransform; } }
    [SerializeField] private Transform PlayerTransform;
    public Transform playerTransform { get { return PlayerTransform; } }
    [SerializeField] private Camera PlayerCamera;
    public Camera playerCamera { get { return PlayerCamera; } }
    [SerializeField] private PlayerManager PlayerManagerScript;
    public PlayerManager playerManagerScript { get { return PlayerManagerScript; } }
    [SerializeField] private PlayerMovementController PlayerInterface;
    public IPlayer playerInterface { get { return PlayerInterface; } }
    [SerializeField] private PlayerRunning PlayerRunningScript;
    public PlayerRunning playerRunningScript { get { return PlayerRunningScript; } }
    [SerializeField] private FanSystem FanScript;
    public FanSystem fanScript { get { return FanScript; } }
    [SerializeField] private IceBlock IceScript;
    public IceBlock iceScript { get { return IceScript; } }
    [SerializeField] private AudioSource MusicAudioSource;
    public AudioSource musicAudioSource { get { return MusicAudioSource; } }

    [Header("LIFE")]
    private float maxLife = 1;
    public float GetMaxLife { get { return maxLife; } }
    private float iceBlockLife;
    public float GetLife { get { return iceBlockLife; } }

    [Header("ECONOMY")]
    private int coins;
    public event Action<int> CoinsChanged;

    [Header("CHECKPOINT")]
    [SerializeField] private bool AllowPreviousCheckpoints;
    [SerializeField] private bool startFromFirstCheckpoint;
    [SerializeField] private float iceLifeIncreasedInCheckpoint = 0.1f;
    public bool StartFromFirstCheckpoint { get { return startFromFirstCheckpoint; } }
    private int currentCheckpointIdx = -1;
    public int CheckpointIdx { get { return currentCheckpointIdx; } }
    private Vector3 currentIceRespawnPos;
    private Vector3 currentPlayerRespawnPos;
    private float iceBlockLifeWhenCheckpoint = 1;

    [Header("RESPAWN & DEATH")]
    public bool IsDead => gameOver && dead;
    public bool GameOver => gameOver;
    private bool gameOver;
    private bool dead;
    [SerializeField] private float minRespawnIceBlockLife = 0.15f;
    public enum DeathReason
    {
        PlayerDie, IceBreak, IceMelt
    }

    [Header("GAME STATE")]
    private Vector3 savedCubePos;
    public Vector3 SavedCubePos {
        set { savedCubePos = value; }
        get { return savedCubePos; }
    }
    private ushort enteredStationIdx;
    public ushort EnteredStationIdx {
        set { enteredStationIdx = value; }
        get { return enteredStationIdx; }
    }
    private int secondsWhenStarted;
    public static int currentLevelSceneIndex = 2;
    public static int currentLevelNum = 1;

    [Header("UI")]
    [SerializeField] private OptionsController optionsScript;
    [SerializeField] private MenuSlider pauseMenu;
    private Stack<MenuSlider> activeMenus = new();
    private bool paused;
    public bool IsPaused { get { return paused; } }

    // EVENTS
    public event Action Checkpoint;
    public event Action<DeathReason> GameLost;
    public event Action<Vector3, Vector3> Respawned;
    public event Action<int> GameWon;

    private List<int> visitedCheckpoints = new();

    private InputSystem_Actions input;

    private bool firstFrame = true;

    #endregion

    #region Init

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitStats();
    }

    public void InitStats()
    {
        if (PlayerPrefs.HasKey("CheckpointIdx:" + currentLevelNum))
        {
            currentCheckpointIdx = PlayerPrefs.GetInt("CheckpointIdx:" + currentLevelNum);
        }
        else
        {
            currentCheckpointIdx = -1;
            PlayerPrefs.SetInt("CheckpointIdx:" + currentLevelNum, 0);
        }

        if (PlayerPrefs.HasKey("IceBlockLife:" + currentLevelNum))
        {
            iceBlockLife = PlayerPrefs.GetFloat("IceBlockLife:" + currentLevelNum);
        }
        else
        {
            iceBlockLife = maxLife;
            PlayerPrefs.SetFloat("IceBlockLife:" + currentLevelNum, iceBlockLife);
        }
        iceBlockLifeWhenCheckpoint = iceBlockLife;

        coins = PlayerPrefs.GetInt("Money", 0);
        secondsWhenStarted = (int)Time.time;
        gameOver = dead = false;
    }

    private void Start()
    {
        if (optionsScript)
        {
            optionsScript.gameObject.SetActive(true);
        }
        input = InputManager.inputSystem;
        
        if (input != null) input.Player.Enable();
    }

    #endregion

    private void Update()
    {
        HandleBackButton();
    
        if (firstFrame)
        {
            // Set everything in its initial position
            Respawned?.Invoke(currentIceRespawnPos, currentPlayerRespawnPos);
            firstFrame = false;
        }
    }

    #region Game Progress

    public void TravelToLevel(int level = -1)
    {
        if (level < 0) level = currentLevelSceneIndex;
        SceneManager.LoadScene(level);
    }

    public void DamageIceBlock(float damage)
    {
        if (gameOver) return;

        iceBlockLife -= damage;
        iceBlockLife = Mathf.Clamp01(iceBlockLife);

        if (iceBlockLife <= 0) Lose(DeathReason.IceMelt);
    }

    public void NewCheckpoint(int checkpointIdx, Vector3 iceRespawnPos, Vector3 playerRespawnPos, bool justSpawned = false, bool falseCheckpoint = false)
    {
        if (checkpointIdx <= currentCheckpointIdx && !AllowPreviousCheckpoints && !falseCheckpoint)
            return;

        currentCheckpointIdx = checkpointIdx;
        currentIceRespawnPos = iceRespawnPos;
        currentPlayerRespawnPos = playerRespawnPos;

        if (!visitedCheckpoints.Contains(checkpointIdx) && !falseCheckpoint)
        {
            visitedCheckpoints.Add(checkpointIdx);
            // The checkpoint the ice starts in should not increase its life;
            if (!justSpawned)
            {
                iceBlockLife += iceLifeIncreasedInCheckpoint;
                iceBlockLife = Mathf.Clamp01(iceBlockLife);
            }
        }
        iceBlockLifeWhenCheckpoint = iceBlockLife;

        if (!falseCheckpoint)
        {
            PlayerPrefs.SetInt("CheckpointIdx:" + currentLevelNum, currentCheckpointIdx);
            PlayerPrefs.SetFloat("IceBlockLife:" + currentLevelNum, iceBlockLife);
        }

        Checkpoint?.Invoke();
    }

    #endregion

    #region Economy

    public int GetCoins()
    {
        return coins;
    }

    public void AddCoins(int addedCoins = 1, float lifeAdded = 0)
    {
        if (gameOver)
            return;

        coins += addedCoins;
        if (coins < 0) coins = 0;
        PlayerPrefs.SetInt("Money", coins);

        DamageIceBlock(-lifeAdded);

        int coinsInThisLevel = addedCoins +
            PlayerPrefs.GetInt("MoneyInLevel:" + currentLevelNum, 0);
        PlayerPrefs.SetInt("MoneyInLevel:" + currentLevelNum, coinsInThisLevel);

        CoinsChanged?.Invoke(coins);
    }

    #endregion

    #region Game End

    public void Lose(DeathReason endReason)
    {
        if (gameOver) return;
        gameOver = dead = true;
        Unpause();
        Time.timeScale = 0.5f;

        GameLost?.Invoke(endReason);
        input.Player.Disable();
    }

    public void EnterWinZone()
    {
        if (gameOver) return;
        gameOver = true;
        Unpause();
        Time.timeScale = 0.5f;

        int elapsedSeconds = (int)Time.time - secondsWhenStarted;
        PlayerPrefs.SetInt("LevelCompleted:" + currentLevelNum, 1);
        GameWon?.Invoke(elapsedSeconds);
        input.Player.Disable();
    }

    #endregion

    #region UI

    private int gameLocksActive = 0;
    private bool gameLocked;
    public bool GameLocked => gameLocked;

    public void LockGame()
    {
        gameLocksActive++;
        if (gameLocksActive <= 0)
            return;

        gameLocked = true;
    }

    public void UnlockGame()
    {
        gameLocksActive--;
        if (gameLocksActive > 0)
            return;

        gameLocked = false;
    }

    private void HandleBackButton()
    {
        if (!input.UI.Back.WasPressedThisFrame() || gameLocked
            || (DialogueManager.Instance && DialogueManager.Instance.IsOnDialogue()))
            return;

        // Handling the pause possibility
        bool pausedModified = false;
        if (!paused && !gameOver && activeMenus.Count <= 0)
        {
            Pause();
            pausedModified = true;
        }
        else if (paused && activeMenus.Peek() == pauseMenu)
        {
            Unpause();
            pausedModified = true;
        }

        if (!pausedModified) Back();
    }

    private void Pause()
    {
        if (gameOver || paused)
            return;
        paused = true;

        if (pauseMenu)
            AddMenu(pauseMenu);
        if (playerManagerScript)
            playerManagerScript.LockPlayer();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0;

        input.Player.Disable();
    }

    public void Unpause()
    {
        if (!paused)
            return;
        paused = false;

        if (activeMenus.Count > 0 && activeMenus.Count > 0 && activeMenus.Peek() == pauseMenu)
            Back();
        if (playerManagerScript)
            playerManagerScript.UnlockPlayer();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1;

        input.Player.Enable();
    }

    public void Respawn()
    {
        if (playerManagerScript) playerManagerScript.UnlockPlayer();
        input.Player.Enable();

        iceBlockLife = Mathf.Max(minRespawnIceBlockLife, iceBlockLifeWhenCheckpoint);
        Respawned?.Invoke(currentIceRespawnPos, currentPlayerRespawnPos);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;

        secondsWhenStarted = (int)Time.time;
        gameOver = dead = paused = false;

        while (activeMenus.Count > 0)
            Back();

        Back();
    }

    public void Restart()
    {
        input.Player.Enable();
        PlayerPrefs.SetInt("CheckpointIdx:" + currentLevelNum, 0);
        PlayerPrefs.SetFloat("IceBlockLife:" + currentLevelNum, maxLife);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void Options()
    {
        optionsScript.OpenOptions();
    }

    public void AddMenu(MenuSlider menu)
    {
        if (activeMenus.Contains(menu)) return;

        if (activeMenus.Count > 0)
            activeMenus.Peek().SlideOut();

        activeMenus.Push(menu);
        menu.SlideIn();
    }

    public void Back()
    {
        // If there's one menu, but the game is over, that menu is
        // the win or lose menu, and cannot be discarded.
        if (activeMenus.Count <= 1 && gameOver) return;

        if (activeMenus.Count <= 0) return;
        activeMenus.Pop().SlideOut();

        // Check again because the amount may have changed.
        if (activeMenus.Count <= 0) return;
        activeMenus.Peek().SlideIn();
    }

    #endregion
}
