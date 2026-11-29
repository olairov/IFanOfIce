using UnityEngine;
using System;
using System.Collections.Generic;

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
    private int currentCheckpointIdx = -1;
    public int CheckpointIdx { get { return currentCheckpointIdx; } }
    private Vector3 currentIceRespawnPos;
    private Vector3 currentPlayerRespawnPos;
    private float iceBlockLifeWhenCheckpoint = 1;

    [Header("RESPAWN & DEATH")]
    public bool IsDead => dead;
    private bool dead;
    [SerializeField] private float minRespawnIceBlockLife = 0.15f;
    private DeathReason lastDeathReason = DeathReason.IceBreak;
    public enum DeathReason
    {
        PlayerFall, IceBreak, IceMelt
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

    [Header("DANGER ZONE")]
    [SerializeField] private bool eraseAllStats;

    // EVENTS
    public event Action Checkpoint;
    public event Action<DeathReason> GameOver;
    public event Action<Vector3, Vector3> Respawned;

    private List<int> visitedCheckpoints = new();

    #endregion

    #region Init

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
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
    }

    #endregion

    #region Game Progress

    public void DamageIceBlock(float damage)
    {
        iceBlockLife -= damage;
        iceBlockLife = Mathf.Clamp01(iceBlockLife);

        if (iceBlockLife <= 0) IceMelted();
    }

    public void NewCheckpoint(int checkpointIdx, Vector3 iceRespawnPos, Vector3 playerRespawnPos)
    {
        if (checkpointIdx <= currentCheckpointIdx && !AllowPreviousCheckpoints)
            return;

        if (!visitedCheckpoints.Contains(checkpointIdx))
        {
            iceBlockLife += 0.1f;
            iceBlockLife = Mathf.Clamp01(iceBlockLife);
            visitedCheckpoints.Add(checkpointIdx);
        }
        iceBlockLifeWhenCheckpoint = iceBlockLife;

        currentCheckpointIdx = checkpointIdx;
        currentIceRespawnPos = iceRespawnPos;
        currentPlayerRespawnPos = playerRespawnPos;

        PlayerPrefs.SetInt("CheckpointIdx", currentCheckpointIdx);
        PlayerPrefs.SetFloat("IceBlockLife", iceBlockLife);

        Checkpoint?.Invoke();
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

    #region Lose

    // LOSE FUNCTIONS
    private void IceMelted()
    {
        if (dead) return;
        lastDeathReason = DeathReason.IceMelt;
        Lose();
    }

    public void IceDied()
    {
        if (dead) return;
        lastDeathReason = DeathReason.IceBreak;
        Lose();
    }

    public void PlayerDied()
    {
        if (dead) return;
        lastDeathReason = DeathReason.PlayerFall;
        Lose();
    }

    private void Lose()
    {
        if (dead) return;
        dead = true;
        Time.timeScale = 0.5f;

        GameOver?.Invoke(lastDeathReason);
    }

    #endregion

    #region UI

    public void Respawn()
    {
        if (!dead) return;

        if (playerManagerScript) playerManagerScript.UnockPlayer();
        iceBlockLife = Mathf.Max(minRespawnIceBlockLife, iceBlockLifeWhenCheckpoint);
        Respawned?.Invoke(currentIceRespawnPos, currentPlayerRespawnPos);

        Time.timeScale = 1f;
        dead = false;
    }

    public void Exit()
    {

    }

    public void Options()
    {

    }

    #endregion
}
