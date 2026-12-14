using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class ScrollRectAutoScroll : MonoBehaviour,
    IBeginDragHandler, IScrollHandler
{
    [Tooltip("Margin kept between the selected item and the viewport edge.")]
    [SerializeField] private float padding = 20f;

    [Tooltip("How quickly the content moves towards the target. 0 = instant.")]
    [SerializeField] private float scrollSpeed = 12f;

    private ScrollRect scrollRect;
    private RectTransform viewport;
    private RectTransform content;

    private GameObject lastSelected;
    private Vector2 targetPosition;
    private bool scrolling;

    private void Awake()
    {
        scrollRect = GetComponent<ScrollRect>();
        content = scrollRect.content;
        viewport = scrollRect.viewport != null
            ? scrollRect.viewport
            : scrollRect.GetComponent<RectTransform>();
    }

    private void Update()
    {
        var eventSystem = EventSystem.current;
        if (eventSystem == null) return;

        GameObject selected = eventSystem.currentSelectedGameObject;

        if (selected != lastSelected)
        {
            lastSelected = selected;
            OnSelectionChanged(selected);
        }

        if (scrolling) MoveTowardsTarget();
    }

    private void OnSelectionChanged(GameObject selected)
    {
        if (selected == null || !selected.transform.parent.IsChildOf(content)) return;

        var item = selected.transform as RectTransform;
        if (item == null) return;

        // Item bounds expressed in the viewport's local space
        Bounds bounds =
            RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, item);
        Rect view = viewport.rect;

        Vector2 delta = Vector2.zero;

        if (scrollRect.vertical)
        {
            if (bounds.max.y > view.yMax - padding)
                delta.y = -(bounds.max.y - (view.yMax - padding));
            else if (bounds.min.y < view.yMin + padding)
                delta.y = (view.yMin + padding) - bounds.min.y;
        }

        if (scrollRect.horizontal)
        {
            if (bounds.max.x > view.xMax - padding)
                delta.x = -(bounds.max.x - (view.xMax - padding));
            else if (bounds.min.x < view.xMin + padding)
                delta.x = (view.xMin + padding) - bounds.min.x;
        }

        if (delta == Vector2.zero) return;

        targetPosition = content.anchoredPosition + delta;
        scrolling = true;
        scrollRect.velocity = Vector2.zero; // stop any leftover inertia
    }

    private void MoveTowardsTarget()
    {
        if (scrollSpeed <= 0f)
        {
            content.anchoredPosition = targetPosition;
            scrolling = false;
            return;
        }

        float t = 1f - Mathf.Exp(-scrollSpeed * Time.unscaledDeltaTime);
        content.anchoredPosition =
            Vector2.Lerp(content.anchoredPosition, targetPosition, t);

        if ((content.anchoredPosition - targetPosition).sqrMagnitude < 0.01f)
        {
            content.anchoredPosition = targetPosition;
            scrolling = false;
        }
    }

    // Let the player take over with the mouse/touch
    public void OnBeginDrag(PointerEventData e) => scrolling = false;
    public void OnScroll(PointerEventData e) => scrolling = false;
}