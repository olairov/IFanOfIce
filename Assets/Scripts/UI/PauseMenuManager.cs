using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    private InputAction pauseInput;

    [Header("Menus")]
    public CanvasGroup pauseMenu;
    public CanvasGroup skinMenu;
    public CanvasGroup chooseRestartMenu;
    public CanvasGroup optionsMenu;

    [Header("Skin")]
    public GameObject skinContainer;
    public GameObject skinCard;

    [Header("Animation")]
    public float animationTime = 0.2f;
    public float scaleAmount = 0.9f;

    private bool paused;
    private bool animating;

    private void Start()
    {
        pauseInput = InputSystem.actions.FindAction("Pause");

        HideInstant(pauseMenu);
        HideInstant(skinMenu);
        HideInstant(chooseRestartMenu);
        HideInstant(optionsMenu);

        foreach (Transform child in skinContainer.transform)
            Destroy(child.gameObject);
    }

    private void Update()
    {
        if (animating)
            return;

        if (pauseInput.WasPressedThisFrame())
        {
            if (paused)
                Continue();
            else
                Pause();
        }
    }

    public void Pause()
    {
        paused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(SwitchMenu(null, pauseMenu));
    }

    public void Continue()
    {
        paused = false;

        StartCoroutine(ClosePauseRoutine());
    }

    IEnumerator ClosePauseRoutine()
    {
        yield return SwitchMenu(pauseMenu, null);
        yield return SwitchMenu(skinMenu, null);
        yield return SwitchMenu(chooseRestartMenu, null);
        yield return SwitchMenu(optionsMenu, null);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void Close()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void OpenSkinMenu()
    {
        StartCoroutine(SwitchMenu(pauseMenu, skinMenu));
    }

    public void CloseSkinMenu()
    {
        StartCoroutine(SwitchMenu(skinMenu, pauseMenu));
    }

    // Restart

    public void OpenOptionsMenu()
    {
        StartCoroutine(SwitchMenu(pauseMenu, optionsMenu));
    }

    public void CloseOptionsMenu()
    {
        StartCoroutine(SwitchMenu(optionsMenu, pauseMenu));
    }

    public void ChooseRestartOption()
    {
        StartCoroutine(SwitchMenu(pauseMenu, chooseRestartMenu));
    }

    public void CancelRestart()
    {
        StartCoroutine(SwitchMenu(chooseRestartMenu, pauseMenu));
    }

    public void RestartGame(bool fullRestart)
    {
        Continue();
    }

    IEnumerator SwitchMenu(CanvasGroup from, CanvasGroup to)
    {
        animating = true;
        bool animateTimeScale =
            (from == null && to == pauseMenu) ||
            (from == pauseMenu && to == null);

        if (from != null)
            yield return AnimateOut(from, animateTimeScale);

        if (to != null)
            yield return AnimateIn(to, animateTimeScale);

        animating = false;
    }

    IEnumerator AnimateIn(CanvasGroup group, bool animateTimeScale)
    {
        group.gameObject.SetActive(true);

        RectTransform rect = group.GetComponent<RectTransform>();

        float t = 0;

        group.alpha = 0;
        rect.localScale = Vector3.one * scaleAmount;
        group.interactable = false;
        group.blocksRaycasts = false;

        while (t < animationTime)
        {
            t += Time.unscaledDeltaTime;
            float lerpProgress = t / animationTime;
            float p = Mathf.SmoothStep(0, 1, lerpProgress);
            if (animateTimeScale && 1 - lerpProgress >= 0) Time.timeScale = 1 - lerpProgress;

            group.alpha = p;
            rect.localScale = Vector3.Lerp(Vector3.one * scaleAmount, Vector3.one, p);

            yield return null;
        }

        group.alpha = 1;
        rect.localScale = Vector3.one;
        group.interactable = true;
        group.blocksRaycasts = true;
        if (animateTimeScale) Time.timeScale = 0;
    }

    IEnumerator AnimateOut(CanvasGroup group, bool animateTimeScale)
    {
        RectTransform rect = group.GetComponent<RectTransform>();

        float t = 0;

        group.interactable = false;
        group.blocksRaycasts = false;

        while (t < animationTime)
        {
            t += Time.unscaledDeltaTime;
            float lerpProgress = t / animationTime;
            float p = Mathf.SmoothStep(0, 1, lerpProgress);

            group.alpha = 1 - p;
            rect.localScale = Vector3.Lerp(Vector3.one, Vector3.one * scaleAmount, p);
            if (animateTimeScale) Time.timeScale = lerpProgress;

            yield return null;
        }

        group.alpha = 0;
        rect.localScale = Vector3.one * scaleAmount;
        group.gameObject.SetActive(false);
        if (animateTimeScale) Time.timeScale = 1;
    }

    void HideInstant(CanvasGroup group)
    {
        group.alpha = 0;
        group.gameObject.SetActive(false);
        group.interactable = false;
        group.blocksRaycasts = false;
        group.transform.localScale = Vector3.one * scaleAmount;
    }
}

