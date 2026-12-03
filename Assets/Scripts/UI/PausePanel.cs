using UnityEngine;
using TMPro;
using System.Collections;

public class PausePanel : MonoBehaviour
{
    [SerializeField] private MenuSlider menuSlider;

    private void Start()
    {
        if (!menuSlider) menuSlider = GetComponent<MenuSlider>();
    }

    public void Continue()
    {
        if (!GameManager.Instance) return;
        GameManager.Instance.Unpause();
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
        GameManager.Instance.Options(menuSlider);
        menuSlider.SlideOut();
    }
}
