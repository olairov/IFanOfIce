using UnityEngine;
using System;
using System.Collections.Generic;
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
    [SerializeField] private PlayerManager PlayerManagerScript;
    public PlayerManager playerManagerScript { get { return PlayerManagerScript; } }
    [SerializeField] private PlayerRunning PlayerRunningScript;
    public PlayerRunning playerRunningScript { get { return PlayerRunningScript; } }
    [SerializeField] private FanSystem FanScript;
    public FanSystem fanScript { get { return FanScript; } }
    [SerializeField] private IceBlock IceScript;
    public IceBlock iceScript { get { return IceScript; } }

    [Header("LIFE")]
    private float maxLife = 1;
    public float GetMaxLife { get { return maxLife; } }
    private float iceBlockLife;
    public float GetLife { get { return iceBlockLife; } }

    [Header("ECONOMY")]
    private int coins;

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

    [Header("UI")]
    [SerializeField] private OptionsController optionsScript;
    [SerializeField] private MenuSlider pauseMenu;
    private MenuSlider lastMenu;
    private bool paused, optionsEnabled;

    [Header("DANGER ZONE")]
    [SerializeField] private bool eraseAllStats;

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
        if (eraseAllStats) PlayerPrefs.DeleteAll();

        if (PlayerPrefs.HasKey("CheckpointIdx"))
        {
            currentCheckpointIdx = (ushort)PlayerPrefs.GetInt("CheckpointIdx");
        }
        else
        {
            currentCheckpointIdx = -1;
            PlayerPrefs.SetInt("CheckpointIdx", currentCheckpointIdx);
        }

        if (PlayerPrefs.HasKey("IceBlockLife"))
        {
            iceBlockLife = PlayerPrefs.GetFloat("IceBlockLife");
        }
        else
        {
            iceBlockLife = maxLife;
            PlayerPrefs.SetFloat("IceBlockLife", iceBlockLife);
        }
        iceBlockLifeWhenCheckpoint = iceBlockLife;

        coins = PlayerPrefs.GetInt("money", 0);
        secondsWhenStarted = (int)Time.time;
    }

    private void Start()
    {
        if (optionsScript)
        {
            optionsScript.gameObject.SetActive(true);
            optionsScript.OptionsClosed += CloseOptions;
        }
        input = new();
        input.Player.Pause.Enable();
    }

    private void OnDestroy()
    {
        if (optionsScript) optionsScript.OptionsClosed -= CloseOptions;
        input.Player.Pause.Disable();
    }

    #endregion

    private void Update()
    {
        HandleExitButton();
    
        if (firstFrame)
        {
            // Set everything in its initial position
            Respawned?.Invoke(currentIceRespawnPos, currentPlayerRespawnPos);
            firstFrame = false;
        }
    }

    #region Game Progress

    public void DamageIceBlock(float damage)
    {
        iceBlockLife -= damage;
        iceBlockLife = Mathf.Clamp01(iceBlockLife);

        if (iceBlockLife <= 0) Lose(DeathReason.IceMelt);
    }

    public void NewCheckpoint(int checkpointIdx, Vector3 iceRespawnPos, Vector3 playerRespawnPos, bool justSpawned = false)
    {
        if (checkpointIdx <= currentCheckpointIdx && !AllowPreviousCheckpoints)
            return;

        if (!visitedCheckpoints.Contains(checkpointIdx))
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

        currentCheckpointIdx = checkpointIdx;
        currentIceRespawnPos = iceRespawnPos;
        currentPlayerRespawnPos = playerRespawnPos;

        Checkpoint?.Invoke();

        if (justSpawned) return;
        PlayerPrefs.SetInt("CheckpointIdx", currentCheckpointIdx);
        PlayerPrefs.SetFloat("IceBlockLife", iceBlockLife);
    }

    #endregion

    #region Economy

    public int GetCoins()
    {
        return coins;
    }

    public void AddCoins(int addedCoins)
    {
        coins += addedCoins;
        PlayerPrefs.SetInt("money", this.coins);
    }

    #endregion

    #region Game End

    // LOSE FUNCTIONS
    public void Lose(DeathReason endReason)
    {
        if (gameOver) return;
        gameOver = dead = true;
        Unpause();
        Time.timeScale = 0.5f;

        GameLost?.Invoke(endReason);
    }

    public void EnterWinZone()
    {
        if (gameOver) return;
        gameOver = true;
        Unpause();
        Time.timeScale = 0.5f;

        int elapsedSeconds = (int)Time.time - secondsWhenStarted;
        GameWon?.Invoke(elapsedSeconds);
    }

    #endregion

    #region UI

    private void HandleExitButton()
    {
        if (!input.Player.Pause.WasPressedThisFrame()) return;

        if (optionsEnabled)
        {
            optionsScript.CloseOptionsMenu();
            return;
        }
        if (paused) Unpause();
        else Pause();
    }

    private void Pause()
    {
        if (gameOver || paused) return;
        if (pauseMenu) pauseMenu.SlideIn();
        paused = true;
        if (playerManagerScript) playerManagerScript.LockPlayer();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0;
    }

    public void Unpause()
    {
        if (!paused) return;
        if (pauseMenu) pauseMenu.SlideOut();
        paused = false;
        if (playerManagerScript) playerManagerScript.UnockPlayer();
        Time.timeScale = 1;
    }

    public void Respawn()
    {
        if (!gameOver) return;

        if (playerManagerScript) playerManagerScript.UnockPlayer();
        iceBlockLife = Mathf.Max(minRespawnIceBlockLife, iceBlockLifeWhenCheckpoint);
        Respawned?.Invoke(currentIceRespawnPos, currentPlayerRespawnPos);

        Time.timeScale = 1f;
        secondsWhenStarted = (int)Time.time;
        gameOver = dead = false;
    }

    public void Exit()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void Options(MenuSlider callerMenu)
    {
        optionsEnabled = true;
        if (optionsScript) optionsScript.OpenOptions();
        if (callerMenu) lastMenu = callerMenu;
    }

    private void CloseOptions()
    {
        optionsEnabled = false;
        if (lastMenu) lastMenu.SlideIn();
    }

    #endregion
}
