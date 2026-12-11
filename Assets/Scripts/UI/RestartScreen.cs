using UnityEngine;

public class RestartScreen : MonoBehaviour
{
    public void Checkpoint()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Respawn();
    }
    public void Beginning()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Restart();
    }

    public void Back()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Back();
    }
}
