using System;
using UnityEngine;

public class KillZone : MonoBehaviour
{
    [SerializeField] private bool killIce = true;
    [SerializeField] private bool killPlayer = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!GameManager.Instance) return;

        if (killIce && other.CompareTag("IceBlock"))
            GameManager.Instance.Lose(GameManager.DeathReason.IceBreak);

        if (killPlayer && other.CompareTag("Player"))
            GameManager.Instance.Lose(GameManager.DeathReason.PlayerDie);
    }
}
