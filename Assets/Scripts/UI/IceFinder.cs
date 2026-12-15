using UnityEngine;

public class OffScreenArrowIndicator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField]  private Canvas canvas;

    [Header("Settings")]
    [SerializeField] private float edgePadding = 60f;
    [SerializeField] private float spriteRotationOffset = 0f;
    [SerializeField] private bool hideWhenTargetVisible = true;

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
        Vector3 screenPos = worldCamera.WorldToScreenPoint(target.position);
        bool isBehindCamera = screenPos.z < 0f;

        // Targets behind the camera get mirrored, so the arrow points the right way.
        if (isBehindCamera)
        {
            screenPos.x = Screen.width - screenPos.x;
            screenPos.y = Screen.height - screenPos.y;
        }

        bool isOnScreen = !isBehindCamera
            && screenPos.x >= 0f && screenPos.x <= Screen.width
            && screenPos.y >= 0f && screenPos.y <= Screen.height;

        if (isOnScreen && hideWhenTargetVisible)
        {
            canvasGroup.alpha = 0f;
            return;
        }

        canvasGroup.alpha = 1f;

        // Direction from screen center towards the target.
        Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        Vector2 dir = (Vector2)screenPos - center;

        // Target exactly behind the camera: pick a default direction.
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.down;

        // Scale the direction so it ends on the padded screen rectangle.
        float halfW = center.x - edgePadding;
        float halfH = center.y - edgePadding;
        float scaleX = Mathf.Abs(dir.x) > 0.0001f ? halfW / Mathf.Abs(dir.x) : float.MaxValue;
        float scaleY = Mathf.Abs(dir.y) > 0.0001f ? halfH / Mathf.Abs(dir.y) : float.MaxValue;
        Vector2 edgePos = center + dir * Mathf.Min(scaleX, scaleY);

        SetUIPosition(edgePos);

        // Rotate to point along the direction (sprite assumed to point up).
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f + spriteRotationOffset;
        rectTransform.rotation = Quaternion.Euler(0f, 0f, angle);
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