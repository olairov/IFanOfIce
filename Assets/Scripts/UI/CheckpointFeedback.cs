using UnityEngine;
using TMPro;

public class CheckpointFeedback : MonoBehaviour
{
    [SerializeField] private Animator checkpointAnim;
    [SerializeField] private TMP_Text checkpointText;

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.Checkpoint += CheckpointFound;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.Checkpoint -= CheckpointFound;
    }

    void CheckpointFound()
    {
        if (checkpointAnim) checkpointAnim.SetTrigger("Checkpoint");
        if (GameManager.Instance && checkpointText)
            checkpointText.text = (GameManager.Instance.CheckpointIdx + 1).ToString() + " / 5";
    }
}
