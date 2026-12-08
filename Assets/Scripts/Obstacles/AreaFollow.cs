using UnityEngine;

public class FollowAreaTrigger : MonoBehaviour
{
    public FollowDog dogDetected; 

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("IceBlock") || other.gameObject == dogDetected.gameObject)
            return;
        
        dogDetected.SetInArea(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("IceBlock") || other.gameObject == dogDetected.gameObject)
            return;

        dogDetected.SetInArea(false);
    }
}
