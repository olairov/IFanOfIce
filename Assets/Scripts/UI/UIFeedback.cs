using UnityEngine;
using TMPro;

public class UIFeedback : MonoBehaviour
{
    [SerializeField] private Animator deathPanelAnim, horsesAnim, checkpointAnim;
    [SerializeField] private TMP_Text deathReasonText, checkpointText;

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.Checkpoint += CheckpointFound;
        GameManager.Instance.Respawned += Respawned;
        GameManager.Instance.GameOver += GameOver;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.Checkpoint -= CheckpointFound;
        GameManager.Instance.Respawned -= Respawned;
        GameManager.Instance.GameOver -= GameOver;
    }

    void GameOver(GameManager.DeathReason deathReason)
    {
        deathPanelAnim.SetBool("panelOut", true);
        horsesAnim.SetTrigger("out");
        switch (deathReason)
        {
            case GameManager.DeathReason.IceBreak:
                deathReasonText.text = "The Ice Broke!";
                break;
            case GameManager.DeathReason.IceMelt:
                deathReasonText.text = "The Ice Melted!";
                break;
            case GameManager.DeathReason.PlayerFall:
                deathReasonText.text = "You Died!";
                break;
            default:
                deathReasonText.text = "The Death Reason Is Beyond My Comprehension (This Is A Bug)";
                break;
        }
    }

    void CheckpointFound()
    {
        checkpointAnim.SetTrigger("Checkpoint");
        horsesAnim.SetTrigger("out");
        if (GameManager.Instance != null)
            checkpointText.text = (GameManager.Instance.CheckpointIdx + 1).ToString() + " / 5";
    }

    void Respawned(Vector3 iceRespawnPos, Vector3 playerRespawnPos)
    {
        deathPanelAnim.SetBool("panelOut", false);
    }
}
