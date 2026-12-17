using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class IceCoolingTutorial : CanvasGroupAlphaChanger
{
    [Header("References")]
    [SerializeField] private CanvasGroup Background;
    [SerializeField] private CanvasGroup CoolInput;
    [SerializeField] private CanvasGroup NextInput;
    [SerializeField] private CanvasGroup Thermostat;
    [SerializeField] private CanvasGroup HeatingText;
    [SerializeField] private CanvasGroup CoolingText;
    [SerializeField] private RectTransform canvas;
    [SerializeField] private RenderTexture usedRenderTexture;
    
    private Camera playerCam;
    private RectTransform thermostatRect;
    private FanSystem fanScript;
    private IceBlock iceScript;
    private Transform playerTransform;
    private PlayerManager playerManager;

    [Header("Settings")]
    [SerializeField] private float timeToStartTutorial = 2f;
    [SerializeField] private float animationsLerpTime = 1f;
    [SerializeField] private float thermostatAnimationLerpTime = 0.5f;
    [SerializeField] private float timeToShowHeatingText = 3f;
    [SerializeField] private float timeToShowCoolingText = 2f;
    [SerializeField] private float timeToShowNextInput = 1.5f;
    [SerializeField] private float bigThermostatSizeMultiplier = 3f;
    [SerializeField] private Vector2 bigThermostatMargins = Vector3.zero;
    [SerializeField] private float bigThermostatHorizontalOffset = 300f;
    [SerializeField] private float playerDistanceToIceToStartTutorial = 2.5f;

    private bool enteredTutorialZone = false;

    public static bool IceCoolingTutorialStarted = false;
    public static bool IceCoolingTutorialEnded = false;
    private bool coolingShown = false;
    private bool endingTutorial = false;

    private float timeWhenStartedTutorial = float.MaxValue;
    private float timeWhenTutorialStarted = float.MaxValue;
    private float timeWhenCoolingShown = float.MaxValue;
    private float timeWhenStartedEndingTutorial = float.MaxValue;

    private Vector2 thermostatOriginalPos;
    private Vector2 thermostatTargetPos;
    private Vector2 thermostatOriginalSize;
    private Vector2 thermostatTargetSize;
    private Vector2 thermostatOriginalMaxAnchors;
    private Vector2 thermostatOriginalMinAnchors;

    private InputSystem_Actions input;

    void Start()
    {
        if (PlayerPrefs.GetInt("CoolingTutorialDone", 0) == 1)
        {
            IceCoolingTutorialStarted = true;
            IceCoolingTutorialEnded = true;
            return;
        }

        if (GameManager.Instance)
        {
            fanScript = GameManager.Instance.fanScript;
            iceScript = GameManager.Instance.iceScript;
            playerTransform = GameManager.Instance.playerTransform;
            playerManager = GameManager.Instance.playerManagerScript;
            playerCam = GameManager.Instance.playerCamera;
        }

        thermostatRect = Thermostat.GetComponent<RectTransform>();

        if (!fanScript || !iceScript || !Background || !Thermostat || !NextInput || !CoolInput
            || !canvas || !CoolingText || !HeatingText || !thermostatRect || !playerTransform
            || !usedRenderTexture || !playerCam)
        {
            Debug.LogWarning("Ice Cooling Tutorial: Missing References. Destroying Object.");
            Destroy(gameObject);
        }

        input = InputManager.inputSystem;
    }

    void Update()
    {
        if (!LocomotionTutorial.LocomotionTutorialEnded
            || !FanUsageTutorial.FanUsageTutorialEnded
            || !enteredTutorialZone
            || IceCoolingTutorialEnded)
            return;

        // Conditions to start the tutorial are met

        if (timeWhenStartedTutorial >= float.MaxValue)
        {
            timeWhenStartedTutorial = Time.unscaledTime;
        }

        // timeToStartTutorial has passed, starting the tutorial.
        if (fanScript.IsDetectingIce && !IceCoolingTutorialStarted
            && Time.unscaledTime > timeWhenStartedTutorial + timeToStartTutorial
            && Vector3.Distance(playerTransform.position, iceScript.transform.position) > playerDistanceToIceToStartTutorial)
        {
            IceCoolingTutorialStarted = true;
            timeWhenTutorialStarted = Time.unscaledTime;

            Thermostat.alpha = 1f;
            MakeVisible(Background, timeToAppear: animationsLerpTime);
            MakeVisible(HeatingText, delay: timeToShowHeatingText, timeToAppear: animationsLerpTime);
            MakeVisible(CoolInput, delay: timeToShowHeatingText + timeToShowNextInput, timeToAppear: animationsLerpTime);
            if (CoolInput.TryGetComponent<Animator>(out Animator anim))
                anim.SetBool("enabled", true);

            
            iceScript.StoppedCooling();
            fanScript.ToggleFan(FanSystem.FanState.Disabled);

            thermostatOriginalMaxAnchors = thermostatRect.anchorMax;
            thermostatOriginalMinAnchors = thermostatRect.anchorMin;
            thermostatOriginalSize = thermostatRect.localScale;
            thermostatTargetSize = thermostatRect.localScale * bigThermostatSizeMultiplier;
            thermostatOriginalPos = thermostatRect.anchoredPosition;

            thermostatTargetPos = WorldToAnchoredPos(iceScript.transform.position, new Vector2(bigThermostatHorizontalOffset, 0));
            // Don't allow the thermostat to fall to close to the "Next" button
            float thermostatDistanceCorrection =
                CoolInput.GetComponent<RectTransform>().anchoredPosition.x
                - thermostatTargetPos.x - bigThermostatMargins.x * 2;
            if (thermostatDistanceCorrection < 0)
                thermostatTargetPos.x += thermostatDistanceCorrection;

            playerManager.LockPlayer();
            if (GameManager.Instance)
                GameManager.Instance.LockGame();
        }

        // Tutorial starting animation (thermostat entering and first info)
        if (IceCoolingTutorialStarted && !coolingShown)
        {
            TutorialAnimation(true);
        }

        // Checking if the player presses continue to show the cooling tutorial.
        if (Time.unscaledTime > timeWhenTutorialStarted + timeToShowHeatingText + timeToShowNextInput
            && input.Player.Attack.WasPressedThisFrame() && !coolingShown)
        {
            coolingShown = true;
            timeWhenCoolingShown = Time.unscaledTime;

            MakeInvisible(HeatingText, timeToDisappear: animationsLerpTime);
            MakeInvisible(CoolInput, timeToDisappear: animationsLerpTime);
            MakeVisible(CoolingText, delay: timeToShowCoolingText, timeToAppear: animationsLerpTime); ;
            MakeVisible(NextInput, delay: timeToShowCoolingText + timeToShowNextInput, timeToAppear: animationsLerpTime);
            if (CoolInput.TryGetComponent<Animator>(out Animator anim1))
                anim1.SetBool("enabled", false);
            if (NextInput.TryGetComponent<Animator>(out Animator anim2))
                anim2.SetBool("enabled", true);

            if (!iceScript.GettingCooled)
                iceScript.StartedCooling();
            fanScript.ToggleFan(FanSystem.FanState.Enabled);
            input.Player.Disable();
        }

        // Checking if the player presses continue to end the tutorial.
        if (Time.unscaledTime > timeWhenCoolingShown + timeToShowCoolingText + timeToShowNextInput
            && input.UI.Submit.WasPressedThisFrame() && coolingShown && !endingTutorial)
        {
            MakeInvisible(Background, timeToDisappear: animationsLerpTime);
            MakeInvisible(CoolingText, timeToDisappear: animationsLerpTime);
            MakeInvisible(NextInput, timeToDisappear: animationsLerpTime);
            if (NextInput.TryGetComponent<Animator>(out Animator anim))
                anim.SetBool("enabled", false);

            timeWhenStartedEndingTutorial = Time.unscaledTime;
            endingTutorial = true;

            input.Player.Enable();
            playerManager.UnlockPlayer();
            if (GameManager.Instance)
                GameManager.Instance.UnlockGame();
            iceScript.StoppedCooling();
            fanScript.ToggleFan(FanSystem.FanState.Disabled);

            PlayerPrefs.SetInt("CoolingTutorialDone", 1);
        }

        if (endingTutorial)
        {
            TutorialAnimation(false);
        }

        if (endingTutorial && Time.unscaledTime > timeWhenStartedEndingTutorial + animationsLerpTime)
        {
            Thermostat.alpha = 0;
            IceCoolingTutorialEnded = true;
        }
    }

    private void TutorialAnimation(bool starting)
    {
        float timePassed = Time.unscaledTime - (starting ? timeWhenTutorialStarted : timeWhenStartedEndingTutorial);
        float thermostatLerp = Mathf.Clamp01(timePassed / thermostatAnimationLerpTime);
        if (!starting) thermostatLerp = 1 - thermostatLerp;

        thermostatRect.anchorMin = Vector2.Lerp(
            thermostatOriginalMinAnchors, Vector2.one * 0.5f, thermostatLerp);
        thermostatRect.anchorMax = Vector2.Lerp(
            thermostatOriginalMaxAnchors, Vector2.one * 0.5f, thermostatLerp);

        thermostatRect.anchoredPosition = Vector2.Lerp(
            thermostatOriginalPos, thermostatTargetPos, thermostatLerp);
        thermostatRect.localScale = Vector2.Lerp(
            thermostatOriginalSize, thermostatTargetSize, thermostatLerp);
        Time.timeScale = 1 - thermostatLerp;
    }

    private Vector2 WorldToAnchoredPos(Vector3 targetPos, Vector2 offset)
    {
        Vector2 rtPoint = RectTransformUtility.WorldToScreenPoint(playerCam, targetPos);

        // Normalize against the render texture, then expand to the real screen.
        Vector2 screenPoint = new Vector2(
            rtPoint.x / usedRenderTexture.width * Screen.width,
            rtPoint.y / usedRenderTexture.height * Screen.height);

        // We convert the screen position to the local UI object's coordinate system,
        // checking if the conversion worked.
        // https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/recttransformutility/screenpointtoworldpointinrectangle
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas, screenPoint, null, out Vector2 anchoredPoint))
            return Vector2.zero;

        anchoredPoint += offset;

        anchoredPoint.x = Mathf.Clamp(anchoredPoint.x, canvas.rect.xMin + bigThermostatMargins.x, canvas.rect.xMax - bigThermostatMargins.x);
        anchoredPoint.y = Mathf.Clamp(anchoredPoint.y, canvas.rect.yMin + bigThermostatMargins.y, canvas.rect.yMax - bigThermostatMargins.y);

        return anchoredPoint;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("IceBlock"))
            return;

        enteredTutorialZone = true;
    }
}
