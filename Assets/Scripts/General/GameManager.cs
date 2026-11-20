using UnityEngine;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private float maxLife = 1;
    public float GetMaxLife { get { return maxLife; } }

    private float iceBlockLife;
    public float GetLife { get { return iceBlockLife; } }

    private int money;

    private ushort currentCheckpointIdx;
    public ushort CheckpointIdx
    {
        get
        {
            return currentCheckpointIdx;
        }
    }
    private float iceBlockLifeWhenCheckpoint = 1;

    private bool respawningSequenceActive;
    public bool IsDead => respawningSequenceActive;

    public event Action IceDestroyed;

    // For when the player enters a gas station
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

    private DeathReason lastDeathReason = DeathReason.IceBreak;
    public enum DeathReason
    {
        PlayerFall, IceBreak, IceMelt
    }

    public event Action Checkpoint, Respawned;
    public event Action<DeathReason> GameOver;

    [SerializeField] private float timeToSpawnAfterIceBreak = 3;
    [SerializeField] private float minRespawnIceBlockLife = 0.15f;

    [Header("DANGER ZONE")]
    [SerializeField] private bool eraseAllStats;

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
            currentCheckpointIdx = 0;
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

        money = PlayerPrefs.GetInt("money", 0);
    }

    public void NewCheckpoint(ushort checkpointIdx)
    {
        if (checkpointIdx <= currentCheckpointIdx) return;
        currentCheckpointIdx = checkpointIdx;
        iceBlockLife += 0.1f;
        iceBlockLifeWhenCheckpoint = iceBlockLife;

        PlayerPrefs.SetInt("CheckpointIdx", currentCheckpointIdx);
        PlayerPrefs.SetFloat("IceBlockLife", iceBlockLife);

        Checkpoint?.Invoke();
    }

    public void DamageIceBlock(float damage)
    {
        iceBlockLife -= damage;

        if (iceBlockLife <= 0)
        {
            iceBlockLife = 0;
        }
    }

    public void EnteredKillzone(bool cubeDied)
    {
        if (respawningSequenceActive) return;
        if (cubeDied)
        {
            IceDestroyed?.Invoke();
            lastDeathReason = DeathReason.IceBreak;
        }
        else lastDeathReason = DeathReason.PlayerFall;

        StartCoroutine(Respawn());
    }

    IEnumerator Respawn()
    {
        respawningSequenceActive = true;
        GameOver?.Invoke(lastDeathReason);
        Time.timeScale = 0.5f;
        yield return new WaitForSecondsRealtime(timeToSpawnAfterIceBreak);
        respawningSequenceActive = false;
        Respawned?.Invoke();
        Time.timeScale = 1f;

        iceBlockLife = Mathf.Max(minRespawnIceBlockLife, iceBlockLifeWhenCheckpoint);
        Debug.Log(iceBlockLife);
    }

    public void IceBlockMelted()
    {
        if (respawningSequenceActive) return;
        lastDeathReason = DeathReason.IceMelt;
        StartCoroutine(Respawn());
    }

    public int GetMoney()
    {
        return this.money;
    }

    public void SetMoney(int money)
    {
        this.money = money;
        PlayerPrefs.SetInt("money", this.money);
    }
}
