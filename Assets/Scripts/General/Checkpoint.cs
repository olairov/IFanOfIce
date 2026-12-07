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
        if (GameManager.Instance.StartFromFirstCheckpoint && checkpointIndex == 0)
        {
            GameManager.Instance.NewCheckpoint(checkpointIndex, iceRespawnPos.position, playerRespawnPos.position, true);
        }
        else if (!GameManager.Instance.StartFromFirstCheckpoint &&
            PlayerPrefs.GetInt("CheckpointIdx", 0) == checkpointIndex)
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
