using UnityEngine;
using TMPro;
using System.Collections;

public class DeathPanel : MonoBehaviour
{
    [SerializeField] private float timeBeforePanel = 1.5f;
    [SerializeField] private Animator deathPanelAnim;
    [SerializeField] private TMP_Text deathReasonText;
    [SerializeField] private CanvasGroup canvasGroup;

    private PlayerManager playerManagerScript;

    private void Start()
    {
        if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();

        if (GameManager.Instance == null) return;
        GameManager.Instance.Respawned += Respawned;
        GameManager.Instance.GameOver += GameOver;
        playerManagerScript = GameManager.Instance.playerManagerScript;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.Respawned -= Respawned;
        GameManager.Instance.GameOver -= GameOver;
    }

    void GameOver(GameManager.DeathReason deathReason)
    {
        StartCoroutine(ShowPanel());

        if (!deathReasonText) return;
        switch (deathReason)
        {
            case GameManager.DeathReason.IceBreak:
                deathReasonText.text = "The Ice Broke!";
                break;
            case GameManager.DeathReason.IceMelt:
                deathReasonText.text = "The Ice Melted!";
                break;
            case GameManager.DeathReason.PlayerDie:
                deathReasonText.text = "You Died!";
                break;
            default:
                deathReasonText.text = "The Death Reason Is Beyond My Comprehension (This Is A Bug)";
                break;
        }
    }

    IEnumerator ShowPanel()
    {
        yield return new WaitForSecondsRealtime(timeBeforePanel);
        if (deathPanelAnim) deathPanelAnim.SetBool("enabled", true);
        if (playerManagerScript) playerManagerScript.LockPlayer();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (canvasGroup)
        {
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }
    }

    void Respawned(Vector3 iceRespawnPos, Vector3 playerRespawnPos)
    {
        if (deathPanelAnim) deathPanelAnim.SetBool("enabled", false);
        if (canvasGroup)
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }
    }

    public void Respawn()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Respawn();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Exit()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Exit();
    }

    public void Options()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Options();
    }
}
