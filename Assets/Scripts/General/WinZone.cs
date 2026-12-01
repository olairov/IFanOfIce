using UnityEngine;

public class WinZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("IceBlock") || !GameManager.Instance) return;

        GameManager.Instance.EnterWinZone();
    }
}
