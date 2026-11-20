using UnityEngine;

public class Freezer : MonoBehaviour
{
    [SerializeField] private ushort checkpointIndex;

    private void OnTriggerStay(Collider other)
    {
        IceBlock iceScript = other.GetComponent<IceBlock>();
        if (!other.CompareTag("IceBlock") || iceScript == null) return;

        iceScript.StartedCooling();
        if (GameManager.Instance != null) GameManager.Instance.NewCheckpoint(checkpointIndex);
    }
}
