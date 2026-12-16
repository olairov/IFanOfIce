using UnityEngine;

public class SprintTutorial : CanvasGroupAlphaChanger
{
    [Header("References")]
    [SerializeField] private CanvasGroup SprintInput;
    [SerializeField] private CanvasGroup InputFeedback;

    [Header("Settings")]
    [SerializeField] private float TimeToUseSprintInput = 1.5f;
    [SerializeField] private float InputFeedbackFadeTime = 0.5f;

    public static bool SprintTutorialEnded = false;
    private float timeSprinting = 0;
    private bool enteredSprintZone = false;

    private IPlayer playerInterface;

    void Start()
    {
        if (PlayerPrefs.GetInt("SprintTutorialDone", 0) == 1)
        {
            SprintTutorialEnded = true;
            return;
        }

        if (GameManager.Instance)
            playerInterface = GameManager.Instance.playerInterface;

        if (!SprintInput || !InputFeedback || playerInterface == null)
        {
            Debug.LogWarning("Locomotion Tutorial: Missing References. Destroying Object.");
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (SprintTutorialEnded || !enteredSprintZone)
            return;

        // Movement Input
        if (playerInterface.GetMovementType() == MovementType.Running
            && playerInterface.IsMoving())
        {
            timeSprinting += Time.deltaTime;
            MakeVisible(InputFeedback, timeToAppear: InputFeedbackFadeTime);

            if (timeSprinting > TimeToUseSprintInput)
            {
                MakeInvisible(SprintInput);
                MakeInvisible(InputFeedback, timeToDisappear: InputFeedbackFadeTime);
                if (SprintInput.TryGetComponent<Animator>(out Animator anim))
                    anim.SetBool("enabled", false);

                SprintTutorialEnded = true;
                PlayerPrefs.SetInt("SprintTutorialDone", 1);
            }
        }
        else
            MakeInvisible(InputFeedback, timeToDisappear: InputFeedbackFadeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || enteredSprintZone || SprintTutorialEnded)
            return;

        MakeVisible(SprintInput);
        if (SprintInput.TryGetComponent<Animator>(out Animator anim))
            anim.SetBool("enabled", true);
        enteredSprintZone = true;
    }
}
