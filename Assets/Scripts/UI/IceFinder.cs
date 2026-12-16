using UnityEngine;

public class OffScreenArrowIndicator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField]  private Canvas canvas;
    [SerializeField] private Animator attentionGrabber;

    [Header("Settings")]
    [SerializeField] private float edgePadding = 60f;
    [SerializeField] private float spriteRotationOffset = 0f;
    [SerializeField] private bool hideWhenTargetVisible = true;

    private bool arrowVisibleBefore = false;

    private void Awake()
    {
        if (!rectTransform) rectTransform = GetComponent<RectTransform>();
        if (!canvasGroup) canvasGroup = GetComponent<CanvasGroup>();
        if (!canvas) canvas = GetComponentInParent<Canvas>();
        if (!worldCamera) worldCamera = Camera.main;
        
        if (!target || !canvasGroup || !rectTransform || !canvas)
        {
            Debug.LogWarning("Ice Finder Arrow: References not set / found. Destroying object.");
            return;
        }
    }

    private void LateUpdate()
    {
        Vector3 viewPos = worldCamera.WorldToViewportPoint(target.position);
        bool isBehindCamera = viewPos.z < 0f;

        bool isOnScreen = !isBehindCamera
            && viewPos.x >= 0f && viewPos.x <= 1f
            && viewPos.y >= 0f && viewPos.y <= 1f;

        if (isOnScreen && hideWhenTargetVisible)
        {
            if (arrowVisibleBefore)
            {
                canvasGroup.alpha = 0f;
                attentionGrabber.SetBool("enabled", false);
                arrowVisibleBefore = false;
            }
            return;
        }

        if (!arrowVisibleBefore)
        {
            canvasGroup.alpha = 1f;
            attentionGrabber.SetBool("enabled", true);
        }

        // Direction in camera space: x = right, y = up. Works in front of AND behind the camera.
        Vector3 local = worldCamera.transform.InverseTransformPoint(target.position);
        Vector2 dir = new Vector2(local.x, local.y);

        // Target directly ahead/behind: pick a default direction.
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.down;
        dir.Normalize();

        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        float halfW = center.x - edgePadding;
        float halfH = center.y - edgePadding;
        float scaleX = Mathf.Abs(dir.x) > 0.0001f ? halfW / Mathf.Abs(dir.x) : float.MaxValue;
        float scaleY = Mathf.Abs(dir.y) > 0.0001f ? halfH / Mathf.Abs(dir.y) : float.MaxValue;
        Vector2 edgePos = center + dir * Mathf.Min(scaleX, scaleY);

        SetUIPosition(edgePos);

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f + spriteRotationOffset;
        rectTransform.rotation = Quaternion.Euler(0f, 0f, angle);

        arrowVisibleBefore = !isOnScreen;
    }

    private void SetUIPosition(Vector2 screenPoint)
    {
        // Overlay canvases use screen coordinates directly.
        if (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            rectTransform.position = screenPoint;
            return;
        }

        // Screen Space - Camera / World Space canvases need a conversion.
        Camera uiCam = canvas.worldCamera != null ? canvas.worldCamera : worldCamera;
        RectTransform canvasRect = canvas.transform as RectTransform;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
            canvasRect, screenPoint, uiCam, out Vector3 worldPoint))
        {
            rectTransform.position = worldPoint;
        }
    }

    /// <summary>Change the tracked object at runtime.</summary>
    public void SetTarget(Transform newTarget) => target = newTarget;
}