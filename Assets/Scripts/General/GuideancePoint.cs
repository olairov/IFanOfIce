using UnityEngine;

public class GuideancePoint : MonoBehaviour
{
    [SerializeField] private bool isLastPoint = false;
    [SerializeField, Range(1f, 360f)] private float angle = 180f;
    [SerializeField] private Color gizmoColor = Color.cyan;

    [Tooltip("At which closeness the player is considered past this point")]
    [SerializeField, Min(0.1f)] private float radius = 3f;

    public bool IsPastThisPoint(Vector3 checkedPos)
    {
        if (isLastPoint)
        {
            return false;
        }

        if (Vector3.Distance(MakeFlat(checkedPos),
            MakeFlat(transform.position)) < radius)
        {
            return true;
        }

        Vector3 forward = MakeFlat(transform.forward).normalized;
        Vector3 toTarget = MakeFlat(checkedPos - transform.position).normalized;

        // Just in case
        if (toTarget.sqrMagnitude < 0.0001f) return false;

        return Vector3.Angle(forward, toTarget) <= angle * 0.5f;
    }

    // Used to make sure the object's height difference is not taken into account.
    private Vector3 MakeFlat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }

    private void OnDrawGizmos()
    {
        Vector3 center = transform.position;
        Vector3 forward = MakeFlat(transform.forward).normalized;
        float half = angle * 0.5f;

        Gizmos.color = gizmoColor;

        // Forward direction
        Gizmos.DrawRay(center, forward * radius * 1.2f);

        // Drawing the arc gizmos
        Vector3 prev = Quaternion.AngleAxis(-half, Vector3.up) * forward * radius;
        Gizmos.DrawLine(center, center + prev);
        // This just draws the curved part of the arc with many small vertices
        for (int i = 1; i <= 24; i++)
        {
            float angle = Mathf.Lerp(-half, half, i / (float)24);
            Vector3 next = Quaternion.AngleAxis(angle, Vector3.up) * forward * radius;
            Gizmos.DrawLine(center + prev, center + next);
            prev = next;
        }
        Gizmos.DrawLine(center, center + prev);
    }
}
