using UnityEngine;
using TMPro;
using System.Collections;

public class PausePanel : MonoBehaviour
{
    [SerializeField] private MenuSlider menuSlider;
    [SerializeField] private MenuSlider restartMenu;

    private void Start()
    {
        if (!menuSlider) menuSlider = GetComponent<MenuSlider>();
    }

    public void Continue()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Unpause();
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

    public void Restart()
    {
        if (!GameManager.Instance || !restartMenu) return;
        GameManager.Instance.AddMenu(restartMenu);
    }
}
