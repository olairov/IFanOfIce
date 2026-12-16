using UnityEngine;

public class FanUsageTutorial : CanvasGroupAlphaChanger
{
    [Header("References")]
    [SerializeField] private CanvasGroup repelBtn;
    [SerializeField] private CanvasGroup attractBtn;
    [SerializeField] private FanSystem fanScript;
    [SerializeField] private CanvasGroup inputFeedback;

    [Header("Settings")]
    [SerializeField] private float repelButtonAppearDelay = 1.2f;
    [SerializeField] private float attractButtonAppearDelay = 1.7f;
    [SerializeField] private float requiredTimeRepelling = 2f;
    [SerializeField] private float requiredTimeAttracting = 1.5f;
    [SerializeField] private float inputFeedbackFadeTime = 0.5f;

    private bool repelShowed = false;
    private bool attractShowed = false;
    public static bool FanUsageTutorialEnded = false;
    private float timeRepelling = 0;
    private float timeAttracting = 0;

    private float timeWhenRepellingEnded = 0;

    private void Start()
    {
        if (!fanScript || PlayerPrefs.GetInt("FanTutorialDone", 0) == 1)
        {
            FanUsageTutorialEnded = true;
            return;
        }
    }

    private void Update()
    {
        if (!LocomotionTutorial.LocomotionTutorialEnded
            || FanUsageTutorialEnded)
            return;

        if (repelBtn && !repelShowed)
        {
            MakeVisible(repelBtn, repelButtonAppearDelay);
            if (repelBtn.TryGetComponent<Animator>(out Animator anim))
                anim.SetBool("enabled", true);
            repelShowed = true;
        }

        if (fanScript.GetFanState == FanSystem.FanState.Enabled
            && Time.timeSinceLevelLoad > repelButtonAppearDelay)
        {
            if (inputFeedback && !attractShowed)
                MakeVisible(inputFeedback, timeToAppear: inputFeedbackFadeTime);

            if (fanScript.IsDetectingIce)
                timeRepelling += Time.deltaTime;
        }
        if (timeRepelling > requiredTimeRepelling && !attractShowed)
        {
            if (attractBtn) MakeVisible(attractBtn, attractButtonAppearDelay);
            if (attractBtn.TryGetComponent<Animator>(out Animator anim))
                anim.SetBool("enabled", true);
            if (repelBtn) MakeInvisible(repelBtn);
            if (repelBtn.TryGetComponent<Animator>(out Animator anim1))
                anim1.SetBool("enabled", false);
            if (inputFeedback)
                MakeInvisible(inputFeedback, timeToDisappear: inputFeedbackFadeTime);

            timeWhenRepellingEnded = Time.timeSinceLevelLoad;
            attractShowed = true;
        }

        if (fanScript.GetFanState == FanSystem.FanState.Reverse && attractShowed
            && Time.timeSinceLevelLoad > timeWhenRepellingEnded + attractButtonAppearDelay)
        {
            if (inputFeedback && attractShowed && !FanUsageTutorialEnded)
                MakeVisible(inputFeedback, timeToAppear: inputFeedbackFadeTime);

            if (fanScript.IsDetectingIce)
                timeAttracting += Time.deltaTime;
        }
        if (timeAttracting > requiredTimeAttracting && !FanUsageTutorialEnded)
        {
            if (attractBtn) MakeInvisible(attractBtn);
            if (inputFeedback)
                MakeInvisible(inputFeedback, timeToDisappear: inputFeedbackFadeTime);

            if (attractBtn.TryGetComponent<Animator>(out Animator anim))
                anim.SetBool("enabled", false);

            PlayerPrefs.SetInt("FanTutorialDone", 1);
            FanUsageTutorialEnded = true;
        }

        if (fanScript.GetFanState == FanSystem.FanState.Disabled && !FanUsageTutorialEnded)
        {
            if (inputFeedback)
                MakeInvisible(inputFeedback, timeToDisappear: inputFeedbackFadeTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("IceBlock"))
            return;

        if (repelBtn) MakeInvisible(repelBtn);
        if (repelBtn.TryGetComponent<Animator>(out Animator anim1))
            anim1.SetBool("enabled", false);

        if (attractBtn) MakeInvisible(attractBtn);
        if (attractBtn.TryGetComponent<Animator>(out Animator anim))
            anim.SetBool("enabled", false);

        if (inputFeedback)
            MakeInvisible(inputFeedback, timeToDisappear: inputFeedbackFadeTime);

        PlayerPrefs.SetInt("FanTutorialDone", 1);
        FanUsageTutorialEnded = true;
    }
}
