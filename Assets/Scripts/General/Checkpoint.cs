using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private bool automaticCheckpointIndex = true;
    [SerializeField] private int checkpointIndex;
    [SerializeField] private Transform iceRespawnPos;
    [SerializeField] private Transform playerRespawnPos;
    [SerializeField] private bool freezeIce = true;

    private void Start()
    {
        if (!iceRespawnPos || !playerRespawnPos)
        {
            Debug.LogWarning("RespawnPos not set. Checkpoint Destroyed.");
            Destroy(gameObject);
        }
        if (automaticCheckpointIndex)
        {
            checkpointIndex = transform.parent.GetSiblingIndex();
        }

        if (!GameManager.Instance) return;

        int savedCheckpoint = Mathf.Max(0,
            PlayerPrefs.GetInt("CheckpointIdx:" + GameManager.Instance.CurrentLevel, 0));

        if (GameManager.Instance.StartFromFirstCheckpoint && checkpointIndex == 0)
            GameManager.Instance.NewCheckpoint(checkpointIndex, iceRespawnPos.position, playerRespawnPos.position, true);

        else if (!GameManager.Instance.StartFromFirstCheckpoint &&
            savedCheckpoint == checkpointIndex)
        {
            GameManager.Instance.NewCheckpoint(checkpointIndex, iceRespawnPos.position, playerRespawnPos.position, true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("IceBlock")) return;
        if (GameManager.Instance != null)
            GameManager.Instance.NewCheckpoint(checkpointIndex, iceRespawnPos.position, playerRespawnPos.position);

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
