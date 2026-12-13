using UnityEngine;

public class TravelToLevelInteractable : MonoBehaviour, Interactable
{
    [Tooltip("If left to <0, it will travel to the currently selected level.")]
    [SerializeField] private int levelToTravel = -1;

    public void Interact()
    {
        if (!GameManager.Instance)
            return;

        GameManager.Instance.TravelToLevel(levelToTravel);
    }
}
