using System;
using UnityEngine;

public class InteractionRaycast : MonoBehaviour
{
    [SerializeField] private float length;
    [SerializeField] private float radius;
    [SerializeField] private LayerMask ignoredMasks;

    [Header("UI")]
    [SerializeField] private RectTransform canvas;
    [SerializeField] private RectTransform interactableIndicator;
    [SerializeField] private CanvasGroup interactableCanvasGroup;
    [SerializeField] private float interactableMargin = 200;

    private InputSystem_Actions input;

    private Interactable detectedInteractable;

    void Start()
    {
        input = new();
        input.Player.Interact.Enable();
    }

    private void OnDestroy()
    {
        input.Player.Interact.Disable();
    }

    void Update()
    {
        CheckInteractable();
        Interact();
    }

    private void CheckInteractable()
    {
        Physics.SphereCast(transform.position, radius, transform.forward, out RaycastHit hit, length, ~ignoredMasks);

        if (hit.collider && hit.transform.TryGetComponent<Interactable>(out detectedInteractable))
        {
            if (!interactableIndicator || !canvas || !interactableCanvasGroup)
                return;

            if (DialogueManager.Instance && DialogueManager.Instance.IsOnDialogue())
            {
                interactableCanvasGroup.alpha = 0;
                return;
            }

            interactableCanvasGroup.alpha = 1;

            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, hit.transform.position);

            // We convert the screen position to the local UI object's coordinate system,
            // checking if the conversion worked.
            // https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/recttransformutility/screenpointtoworldpointinrectangle
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas, screenPoint, null, out Vector2 anchoredPoint))
                return;

            anchoredPoint.x = Mathf.Clamp(anchoredPoint.x, canvas.rect.xMin + interactableMargin, canvas.rect.xMax - interactableMargin);
            anchoredPoint.y = Mathf.Clamp(anchoredPoint.y, canvas.rect.yMin + interactableMargin, canvas.rect.yMax - interactableMargin);

            // Once we have the local UI's coordinate system position, we assign it:
            interactableIndicator.anchoredPosition = anchoredPoint;

            return;
        }

        detectedInteractable = null;
        if (interactableCanvasGroup) interactableCanvasGroup.alpha = 0;
    }

    private void Interact()
    {
        if (!input.Player.Interact.WasPressedThisFrame()
            || detectedInteractable == null)
            return;

        detectedInteractable.Interact();
    }
}
