using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private bool automaticCheckpointIndex = true;
    [SerializeField] private int checkpointIndex;
    [SerializeField] private Transform iceRespawnPos;
    [SerializeField] private Transform playerRespawnPos;
    [SerializeField] private bool freezeIce = true;
    [SerializeField] private bool falseCheckpoint = false;
    [SerializeField] private bool forceStartingCheckpoint = false;

    private Vector3 playerPos, icePos;

    private void Start()
    {
        if (automaticCheckpointIndex)
        {
            checkpointIndex = transform.parent.GetSiblingIndex();
        }

        icePos = iceRespawnPos ? iceRespawnPos.position : Vector3.zero;
        playerPos = playerRespawnPos ? playerRespawnPos.position : Vector3.zero;

        if (!GameManager.Instance) return;

        int savedCheckpoint = Mathf.Max(0,
            PlayerPrefs.GetInt("CheckpointIdx:" + GameManager.currentLevelSceneIndex, 0));

        if (GameManager.Instance.StartFromFirstCheckpoint && checkpointIndex == 0
            || forceStartingCheckpoint)
            GameManager.Instance.NewCheckpoint(checkpointIndex, icePos, playerPos, true, falseCheckpoint);

        else if (!GameManager.Instance.StartFromFirstCheckpoint &&
            savedCheckpoint == checkpointIndex)
        {
            GameManager.Instance.NewCheckpoint(checkpointIndex, icePos, playerPos, true, falseCheckpoint);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("IceBlock")) return;

        if (GameManager.Instance != null)
            GameManager.Instance.NewCheckpoint(checkpointIndex, icePos, playerPos, falseCheckpoint: falseCheckpoint);

        if (freezeIce && other.TryGetComponent<IceBlock>(out IceBlock script))
            script.StartedCooling();
    }

    private void OnTriggerExit(Collider other)
    {
        if (freezeIce && other.CompareTag("IceBlock") &&
            other.TryGetComponent<IceBlock>(out IceBlock script))
            script.StoppedCooling();
    }
}
