using System.Collections.Generic;
using UnityEngine;

public class GuideanceManager : MonoBehaviour
{
    [SerializeField] private RectTransform arrow;
    [SerializeField] private float arrowRotateLerpSpeed = 3;
    private List<GuideancePoint> points = new();
    private int nextPointIndex = 0;
    private float currentArrowRotation;
    private float currentArrowAngle;

    private Transform playerTransform;

    private void Start()
    {
        if (GameManager.Instance)
            playerTransform = GameManager.Instance.playerTransform;

        for (int childIdx = 0; childIdx < transform.childCount; childIdx++)
        {
            if (transform.GetChild(childIdx).TryGetComponent<GuideancePoint>
                (out GuideancePoint point))
                points.Add(point);
        }
    }

    // Update is called once per frame
    void Update()
    {
        CheckPlayerProgress();
        UpdateArrowDirection();
    }

    void CheckPlayerProgress()
    {
        // Moved forward
        while (nextPointIndex < points.Count && points[nextPointIndex].IsPastThisPoint(
            playerTransform ? playerTransform.position : Vector3.zero))
            nextPointIndex++;

        // Moved backward
        while (nextPointIndex > 0 && !points[nextPointIndex - 1].IsPastThisPoint(
            playerTransform ? playerTransform.position : Vector3.zero))
            nextPointIndex--;
    }

    void UpdateArrowDirection()
    {
        if (!arrow || points.Count <= 0)
            return;

        Vector3 dirToPoint = MakeFlat(
            points[nextPointIndex].transform.position
            - playerTransform.position).normalized;

        float targetAngle = Vector3.SignedAngle(dirToPoint,
            MakeFlat(playerTransform.forward).normalized,
            Vector3.up);

        currentArrowAngle = Mathf.LerpAngle(
            currentArrowAngle,
            targetAngle,
            arrowRotateLerpSpeed * Time.unscaledDeltaTime);

        arrow.localRotation = Quaternion.Euler(0f, 0f, currentArrowAngle);
    }

    private Vector3 MakeFlat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }
}
