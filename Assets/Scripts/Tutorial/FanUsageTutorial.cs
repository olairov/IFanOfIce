using UnityEngine;

public class FanUsageTutorial : CanvasGroupAlphaChanger
{
    [SerializeField] private CanvasGroup repelBtn;
    [SerializeField] private CanvasGroup attractBtn;
    [SerializeField] private FanSystem fanScript;

    [SerializeField] private float repelButtonAppearDelay = 1.2f;
    [SerializeField] private float attractButtonAppearDelay = 1.7f;
    [SerializeField] private float requiredTimeRepelling = 2f;
    [SerializeField] private float requiredTimeAttracting = 1.5f;

    private bool attractShowed = false;
    private bool tutorialEnded = false;
    private float timeRepelling = 0;
    private float timeAttracting = 0;

    private void Start()
    {
        if (!fanScript || PlayerPrefs.GetInt("FanTutorialDone", 0) == 1)
        {
            Destroy(gameObject);
        }

        if (repelBtn) MakeVisible(repelBtn, repelButtonAppearDelay);
    }

    private void Update()
    {
        if (tutorialEnded)
            return;

        if (fanScript.GetFanState == FanSystem.FanState.Enabled
            && fanScript.IsDetectingIce)
        {
            timeRepelling += Time.deltaTime;
        }
        if (timeRepelling > requiredTimeRepelling && !attractShowed)
        {
            if (repelBtn) MakeInvisible(repelBtn);
            if (attractBtn) MakeVisible(attractBtn, attractButtonAppearDelay);
            attractShowed = true;
        }

        if (fanScript.GetFanState == FanSystem.FanState.Reverse
            && fanScript.IsDetectingIce && attractShowed)
        {
            timeAttracting += Time.deltaTime;
        }
        if (timeAttracting > requiredTimeAttracting && !tutorialEnded)
        {
            if (attractBtn) MakeInvisible(attractBtn);
            PlayerPrefs.SetInt("FanTutorialDone", 1);
            tutorialEnded = true;
        }
    }
}
