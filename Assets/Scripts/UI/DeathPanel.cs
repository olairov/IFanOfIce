using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class DeathPanel : MonoBehaviour
{
    [SerializeField] private float timeBeforePanel = 1f;
    [SerializeField] private Animator deathPanelAnim;
    [SerializeField] private TMP_Text deathReasonText;
    [SerializeField] private MenuSlider menuSlider;
    [SerializeField] private AudioSource loseSound;

    private PlayerManager playerManagerScript;

    private void Start()
    {
        if (!menuSlider) menuSlider = GetComponent<MenuSlider>();

        if (GameManager.Instance == null) return;
        GameManager.Instance.Respawned += Respawned;
        GameManager.Instance.GameLost += GameOver;
        playerManagerScript = GameManager.Instance.playerManagerScript;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.Respawned -= Respawned;
        GameManager.Instance.GameLost -= GameOver;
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
        if (menuSlider)
        {
            menuSlider.SlideIn(true);
            if (GameManager.Instance)
                GameManager.Instance.AddMenu(menuSlider);
        }
        if (loseSound)
            loseSound.Play();
    }

    void Respawned(Vector3 iceRespawnPos, Vector3 playerRespawnPos)
    {
        if (deathPanelAnim) deathPanelAnim.SetBool("enabled", false);
        if (menuSlider) menuSlider.SlideOut(false, true);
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
        if (!GameManager.Instance || !menuSlider) return;
        GameManager.Instance.Options();
        menuSlider.SlideOut();
    }
}
