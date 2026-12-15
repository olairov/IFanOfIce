using System;
using UnityEngine;
using UnityEngine.UI;

public class InteractionRaycast : MonoBehaviour
{
    [SerializeField] private float length;
    [SerializeField] private float radius;
    [SerializeField] private LayerMask ignoredMasks;
    [SerializeField] private RenderTexture usedRenderTexture;

    [Header("UI")]
    [SerializeField] private RectTransform canvas;
    [SerializeField] private Camera playerCam;
    [SerializeField] private RectTransform interactableIndicator;
    [SerializeField] private CanvasGroup interactableCanvasGroup;
    [SerializeField] private float interactableMargin = 200;

    private InputSystem_Actions input;

    private Interactable detectedInteractable;

    void Start()
    {
        input = InputManager.inputSystem;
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
            if (!interactableIndicator || !canvas || !interactableCanvasGroup || !playerCam)
                return;

            if (DialogueManager.Instance && DialogueManager.Instance.IsOnDialogue())
            {
                interactableCanvasGroup.alpha = 0;
                return;
            }

            interactableCanvasGroup.alpha = 1;

            Vector2 rtPoint = RectTransformUtility.WorldToScreenPoint(playerCam, hit.transform.position);

            // Normalize against the render texture, then expand to the real screen.
            Vector2 screenPoint = new Vector2(
                rtPoint.x / usedRenderTexture.width * Screen.width,
                rtPoint.y / usedRenderTexture.height * Screen.height);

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
