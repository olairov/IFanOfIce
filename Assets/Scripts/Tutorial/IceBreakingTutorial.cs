using System;
using UnityEngine;

public class IceBreakingTutorial : CanvasGroupAlphaChanger
{
    [Header("References")]
    [SerializeField] private Animator textBoxAnim;
    [SerializeField] private CanvasGroup textBoxGroup;
    private IceBlock iceScript;

    [Header("Settings")]
    [SerializeField] private float messageAppearTime = 0.2f;
    [SerializeField] private float timeBeforeDisappearing = 2f;
    [SerializeField] private float HeatingThreshold = 0.75f;

    public static bool IceBreakingTutorialEnded { get; private set; } = false;
    private bool messageShown = false;

    void Start()
    {
        if (PlayerPrefs.GetInt("IceBreakingTutorialDone", 0) == 1)
        {
            IceBreakingTutorialEnded = true;
            return;
        }

        if (GameManager.Instance)
            iceScript = GameManager.Instance.iceScript;

        if (!textBoxAnim || !textBoxGroup || !iceScript)
        {
            Debug.LogWarning("Ice Breaking Tutorial: Missing References. Destroying Object.");
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (IceBreakingTutorialEnded || !IceCoolingTutorial.IceCoolingTutorialEnded)
            return;

        if (!messageShown && iceScript.HeatingProcessLerp >= 1)
        {
            messageShown = true;
            MakeVisible(textBoxGroup, timeToAppear: messageAppearTime);
            textBoxAnim.SetBool("Show", true);
            return;
        }

        if (messageShown && iceScript.HeatingProcessLerp < HeatingThreshold)
        {
            MakeInvisible(textBoxGroup, delay: timeBeforeDisappearing);
            textBoxAnim.SetBool("Show", false);
            PlayerPrefs.SetInt("IceBreakingTutorialDone", 1);
            IceBreakingTutorialEnded = true;
        }
    }
}
