using UnityEngine;

public class LocomotionTutorial : CanvasGroupAlphaChanger
{
    [Header("References")]
    [SerializeField] private CanvasGroup MovementInput;
    [SerializeField] private CanvasGroup LookInput;
    [SerializeField] private CanvasGroup InputFeedback;

    [Header("Settings")]
    [SerializeField] private float timeToShowMovementInput = 1f;
    [SerializeField] private float timeToShowLookInput = 1.5f;
    [SerializeField] private float TimeToUseMovementInput = 2f;
    [SerializeField] private float TimeToUseLookInput = 1f;
    [SerializeField] private float InputFeedbackFadeTime = 1f;

    public static bool LocomotionTutorialEnded = false;
    private float timeMoving = 0;
    private bool movingShown = false;
    private float timeLooking = 0;
    private float timeWhenEndedWalking;

    private InputSystem_Actions input;

    void Start()
    {
        if (PlayerPrefs.GetInt("LocomotionTutorialDone", 0) == 1
            || LocomotionTutorialEnded)
        {
            LocomotionTutorialEnded = true;
            return;
        }

        if (!MovementInput || !LookInput || !InputFeedback)
        {
            Debug.LogWarning("Locomotion Tutorial: Missing References. Destroying Object.");
            Destroy(gameObject);
        }

        MakeVisible(MovementInput, delay: timeToShowMovementInput);
        if (MovementInput.TryGetComponent<Animator>(out Animator anim))
            anim.SetBool("enabled", true);

        input = InputManager.inputSystem;
    }

    void Update()
    {
        if (LocomotionTutorialEnded)
            return;

        // Movement Input
        if (input.Player.Move.IsPressed() && !movingShown &&
            Time.timeSinceLevelLoad > timeToShowMovementInput)
        {
            timeMoving += Time.deltaTime;
            MakeVisible(InputFeedback, timeToAppear: InputFeedbackFadeTime);

            if (timeMoving > TimeToUseMovementInput)
            {
                MakeInvisible(MovementInput);
                if (MovementInput.TryGetComponent<Animator>(out Animator anim1))
                    anim1.SetBool("enabled", false);
                MakeVisible(LookInput, delay: timeToShowLookInput);
                if (LookInput.TryGetComponent<Animator>(out Animator anim2))
                    anim2.SetBool("enabled", true);

                movingShown = true;
                timeWhenEndedWalking = Time.timeSinceLevelLoad;
            }
        }
        else if (!movingShown)
            MakeInvisible(InputFeedback, timeToDisappear: InputFeedbackFadeTime);

        // Look Input
        if (input.Player.Look.ReadValue<Vector2>() != Vector2.zero
            && movingShown && Time.timeSinceLevelLoad > timeWhenEndedWalking + timeToShowLookInput)
        {
            timeLooking += Time.deltaTime;
            MakeVisible(InputFeedback, timeToAppear: InputFeedbackFadeTime);

            if (timeLooking > TimeToUseLookInput)
            {
                MakeInvisible(LookInput);
                MakeInvisible(InputFeedback, timeToDisappear: InputFeedbackFadeTime);
                if (LookInput.TryGetComponent<Animator>(out Animator anim))
                    anim.SetBool("enabled", false);

                LocomotionTutorialEnded = true;
                PlayerPrefs.SetInt("LocomotionTutorialDone", 1);
            }
        }
        else if (movingShown)
            MakeInvisible(InputFeedback, timeToDisappear: InputFeedbackFadeTime);
    }

    private void OnDestroy()
    {
        LocomotionTutorialEnded = true;
        PlayerPrefs.SetInt("LocomotionTutorialDone", 1);
    }
}
