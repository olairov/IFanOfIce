using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuSlider : MonoBehaviour
{
    [SerializeField] private RectTransform slidedTransform;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float slideSpeed = 2;
    [SerializeField] private float slideDistance = 200;
    [SerializeField] private bool startIn;
    [SerializeField] private float timeToWaitBeforeSelection = 0f;
    [SerializeField] private GameObject startSelectedButton;

    private float originalSlidedTransformPos;
    private float slideLerpValue, smoothedLerpValue;
    private bool slidingIn;

    void Start()
    {
        if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();
        if (!slidedTransform) slidedTransform = GetComponent<RectTransform>();
        if (slidedTransform)
        {
            originalSlidedTransformPos = slidedTransform.anchoredPosition.y;
        }

        if (startIn)
        {
            SlideIn();
        }
        else
        {
            if (!canvasGroup) return;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        InputManager.Changed += InputMethodChanged;
    }

    private void OnDestroy()
    {
        InputManager.Changed -= InputMethodChanged;
    }

    private void InputMethodChanged(InputKind inputKind)
    {
        if (inputKind == InputKind.KeyboardMouse || !startSelectedButton)
            return;

        // If not the active menu, ignore this.
        if (canvasGroup && !canvasGroup.interactable) return;
        if (!startSelectedButton.activeInHierarchy) return;

        var es = EventSystem.current;
        var current = es.currentSelectedGameObject;

        // If this menu has something selected, ignore it.
        if (current && current.activeInHierarchy && current.transform.IsChildOf(transform))
            return;

        es.SetSelectedGameObject(startSelectedButton);
    }

    void Update()
    {
        slideLerpValue += (slidingIn ? slideSpeed : -slideSpeed) * Time.unscaledDeltaTime;
        slideLerpValue = Mathf.Clamp01(slideLerpValue);
        smoothedLerpValue = Mathf.Clamp01(Mathf.Sin(slideLerpValue * (Mathf.PI * 0.5f)));

        if (slidedTransform)
        {
            slidedTransform.anchoredPosition = new Vector2(slidedTransform.anchoredPosition.x,
            originalSlidedTransformPos - slideDistance * (1 - smoothedLerpValue));
        }
        
        if (canvasGroup)
        {
            canvasGroup.alpha = slideLerpValue;
        }
    }

    public void SlideIn(bool snapToStart = false, bool skipAnimation = false)
    {
        if (!skipAnimation)
        {
            slidingIn = true;
            if (snapToStart) slideLerpValue = 0;
        }

        if (startSelectedButton && InputManager.Current == InputKind.Gamepad)
        {
            StartCoroutine(StartSelectedButtonDelayed());
        }

        if (!canvasGroup) return;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    private IEnumerator StartSelectedButtonDelayed()
    {
        yield return new WaitForSecondsRealtime(timeToWaitBeforeSelection);

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(startSelectedButton);
    }

    public void SlideOut(bool snapToStart = false, bool skipAnimation = false)
    {
        if (!skipAnimation)
        {
            slidingIn = false;
            if (snapToStart) slideLerpValue = 1;
        }
        if (!canvasGroup) return;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
