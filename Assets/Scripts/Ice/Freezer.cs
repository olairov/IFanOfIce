using UnityEngine;

public class Freezer : MonoBehaviour
{
    [SerializeField] private ushort checkpointIndex;

    private void OnTriggerEnter(Collider other)
    {
        IceBlock iceScript = other.GetComponent<IceBlock>();
        if (!other.CompareTag("IceBlock") || iceScript == null) return;

        iceScript.StartedCooling();
        if (GameManager.Instance != null) GameManager.Instance.NewCheckpoint(checkpointIndex);
    }

    private void OnTriggerExit(Collider other)
    {
        IceBlock iceScript = other.GetComponent<IceBlock>();
        if (!other.CompareTag("IceBlock") || iceScript == null) return;

        iceScript.StoppedCooling();
    }
}
