using UnityEngine;

public class FollowAreaTrigger : MonoBehaviour
{
    public FollowDog dogDetected; 

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("IceBlock"))
        {
            if (other.gameObject != dogDetected.gameObject)
            {
                dogDetected.SetInArea(true);
            }
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("IceBlock"))
        {
            if (other.gameObject != dogDetected.gameObject)
            {
                dogDetected.SetInArea(false);
            }
        }
    }
}
