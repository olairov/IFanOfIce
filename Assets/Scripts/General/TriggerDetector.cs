using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TriggerDetector : MonoBehaviour
{
    [SerializeField] private List<string> allowedTags = new();
    public UnityEvent triggerEnterEvents;
    public UnityEvent triggerExitEvents;

    private void OnTriggerEnter(Collider other)
    {
        if (!allowedTags.Contains(other.tag)) return;

        triggerEnterEvents?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!allowedTags.Contains(other.tag)) return;

        triggerExitEvents?.Invoke();
    }
}
