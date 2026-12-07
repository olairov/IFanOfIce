using UnityEngine;
using TMPro;
using System.Collections;

public class WinPanel : MonoBehaviour
{
    [SerializeField] private float timeBeforePanel = 1.5f;
    [SerializeField] private Animator panelAnim;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private MenuSlider menuSlider;

    private PlayerManager playerManagerScript;

    private void Start()
    {
        if (!menuSlider) menuSlider = GetComponent<MenuSlider>();

        if (GameManager.Instance == null) return;
        GameManager.Instance.GameWon += Win;
        playerManagerScript = GameManager.Instance.playerManagerScript;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.GameWon -= Win;
    }

    void Win(int timeSeconds)
    {
        StartCoroutine(ShowPanel());

        if (!timeText) return;
        int hours = timeSeconds / 3600;
        string minutes = (timeSeconds / 60 % 60).ToString("00");
        string seconds = (timeSeconds % 60).ToString("00");
        timeText.text = "Time: " +
            (hours <= 0 ? "" : hours.ToString() + ":") +
            minutes + ":" + seconds;
    }

    IEnumerator ShowPanel()
    {
        yield return new WaitForSecondsRealtime(timeBeforePanel);
        if (panelAnim) panelAnim.SetBool("enabled", true);
        if (playerManagerScript) playerManagerScript.LockPlayer();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (menuSlider)
        {
            menuSlider.SlideIn(true);
            if (GameManager.Instance)
                GameManager.Instance.AddMenu(menuSlider);
        }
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
        if (menuSlider) menuSlider.SlideOut();
    }

    public void Restart()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Restart();
    }
}
