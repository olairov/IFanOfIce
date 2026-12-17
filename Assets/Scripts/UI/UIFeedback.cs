using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class UIFeedback : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler,
    ISubmitHandler
{
    public bool Selected => hovered || navSelected;
    public bool Pressed => (pointerDown && hovered) || submitPulse;

    [SerializeField] private float selectedSizeMultiplier = 1.1f;
    [SerializeField] private float selectedSizeChangeSpeed = 10f;

    [SerializeField] private float pressedSizeMultiplier = 0.8f;
    [SerializeField] private float pressedSizeChangeSpeed = 30f;

    [Tooltip("How long the pressed look lasts after a keyboard/controller submit.")]
    [SerializeField] private float submitPressDuration = 0.2f;

    private float selectedLerpValue;
    private float pressedLerpValue;

    private bool hovered;
    private bool navSelected;
    private bool pointerDown;
    private bool submitPulse;
    private bool selectedByPointer;

    private RectTransform rectTransform;
    private Coroutine submitRoutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        InputManager.Changed += InputMethodChanged;
    }

    private void OnDestroy()
    {
        InputManager.Changed -= InputMethodChanged;
    }

    private void InputMethodChanged(InputKind inputKind)
    {
        if (inputKind == InputKind.Gamepad)
        {
            hovered = false;
            navSelected = EventSystem.current != null &&
                          EventSystem.current.currentSelectedGameObject == gameObject;
        }
        else
        {
            navSelected = false;
        }
    }

    private void LateUpdate()
    {
        rectTransform.localScale = Vector3.one *
            CalculateSelectedSizeMultiplier() *
            CalculatePressedSizeMultiplier();
    }

    private float CalculateSelectedSizeMultiplier()
    {
        selectedLerpValue += (Selected ? 1 : -1)
            * Time.unscaledDeltaTime * selectedSizeChangeSpeed;
        selectedLerpValue = Mathf.Clamp01(selectedLerpValue);
        return Mathf.Lerp(1, selectedSizeMultiplier, selectedLerpValue);
    }

    private float CalculatePressedSizeMultiplier()
    {
        pressedLerpValue += (Pressed ? 1 : -1)
            * Time.unscaledDeltaTime * pressedSizeChangeSpeed;
        pressedLerpValue = Mathf.Clamp01(pressedLerpValue);
        return Mathf.Lerp(1, pressedSizeMultiplier, pressedLerpValue);
    }

    #region Mouse Detection

    public void OnPointerEnter(PointerEventData e) => hovered = true;

    public void OnPointerExit(PointerEventData e)
    {
        hovered = false;

        // If the selection came from clicking, drop it when the cursor leaves
        if (selectedByPointer && EventSystem.current != null &&
            EventSystem.current.currentSelectedGameObject == gameObject)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void OnPointerDown(PointerEventData e)
    {
        pointerDown = true;
        selectedByPointer = true;
    }

    public void OnPointerUp(PointerEventData e)
    {
        pointerDown = false;
    }

    #endregion

    #region Selection Detection

    public void OnSelect(BaseEventData e)
    {
        navSelected = true;
    }

    public void OnDeselect(BaseEventData e)
    {
        navSelected = false;
        selectedByPointer = false;
    }

    public void OnSubmit(BaseEventData e)
    {
        if (submitRoutine != null) StopCoroutine(submitRoutine);
        submitRoutine = StartCoroutine(SubmitPulse());
    }

    #endregion

    private IEnumerator SubmitPulse()
    {
        submitPulse = true;
        yield return new WaitForSecondsRealtime(submitPressDuration);
        submitPulse = false;
        submitRoutine = null;
    }

    private void OnDisable()
    {
        hovered = navSelected = pointerDown = submitPulse = selectedByPointer = false;
        selectedLerpValue = pressedLerpValue = 0;
        submitRoutine = null;
        if (rectTransform != null) rectTransform.localScale = Vector3.one;
    }
}