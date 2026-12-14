using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class IceCoolingTutorial : CanvasGroupAlphaChanger
{
    [Header("References")]
    [SerializeField] private CanvasGroup Background;
    [SerializeField] private CanvasGroup NextInput;
    [SerializeField] private CanvasGroup Thermostat;
    [SerializeField] private CanvasGroup HeatingText;
    [SerializeField] private CanvasGroup CoolingText;
    [SerializeField] private RectTransform canvas;
    private RectTransform thermostatRect;
    private FanSystem fanScript;
    private IceBlock iceScript;
    private Transform playerTransform;
    private PlayerManager playerManager;

    [Header("Settings")]
    [SerializeField] private float timeToStartTutorial = 2f;
    [SerializeField] private float animationsLerpTime = 1f;
    [SerializeField] private float thermostatAnimationLerpTime = 0.5f;
    [SerializeField] private float timeToShowHeatingText = 1.5f;
    [SerializeField] private float timeToShowNextInput = 1.5f;
    [SerializeField] private float bigThermostatSizeMultiplier = 3f;
    [SerializeField] private Vector2 bigThermostatMargins = Vector3.zero;
    [SerializeField] private float bigThermostatHorizontalOffset = 300f;
    [SerializeField] private float playerDistanceToIceToStartTutorial = 2.5f;

    private bool enteredTutorialZone = false;
    private bool fanTutorialEnded = false;

    public static bool IceCoolingTutorialStarted { get; private set; } = false;
    public static bool IceCoolingTutorialEnded { get; private set; } = false;
    private bool heatingShown = false;

    private float timeWhenEnteredTutorialZone = float.MaxValue;
    private float timeWhenTutorialStarted = float.MaxValue;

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
            Destroy(gameObject);
        }

        if (GameManager.Instance)
        {
            fanScript = GameManager.Instance.fanScript;
            iceScript = GameManager.Instance.iceScript;
            playerTransform = GameManager.Instance.playerTransform;
            playerManager = GameManager.Instance.playerManagerScript;
        }

        thermostatRect = Thermostat.GetComponent<RectTransform>();

        if (!fanScript || !iceScript || !Background || !Thermostat || !NextInput
            || !canvas || !CoolingText || !HeatingText || !thermostatRect || !playerTransform)
        {
            Debug.LogWarning("Ice Cooling Tutorial: Missing References. Destroying Object.");
            Destroy(gameObject);
        }

        input = InputManager.inputSystem;
    }

    void Update()
    {
        if (IceCoolingTutorialEnded)
            return;

        if (!fanTutorialEnded && PlayerPrefs.GetInt("FanTutorialDone", 0) == 1)
        {
            fanTutorialEnded = true;
        }

        if (!enteredTutorialZone || !fanTutorialEnded)
            return;

        // Conditions to start the tutorial are met

        if (timeWhenEnteredTutorialZone >= float.MaxValue)
        {
            timeWhenEnteredTutorialZone = Time.unscaledTime;

            //thermostatRect.anchorMin = new Vector2(0.5f, 0.5f);
            //thermostatRect.anchorMax = new Vector2(0.5f, 0.5f);
        }

        // timeToStartTutorial has passed, starting the tutorial.
        if (fanScript.IsDetectingIce && !IceCoolingTutorialStarted
            && Time.unscaledTime > timeWhenEnteredTutorialZone + timeToStartTutorial
            && Vector3.Distance(playerTransform.position, iceScript.transform.position) > playerDistanceToIceToStartTutorial)
        {
            IceCoolingTutorialStarted = true;
            timeWhenTutorialStarted = Time.unscaledTime;

            Thermostat.alpha = 1f;
            MakeVisible(Background, timeToAppear: animationsLerpTime);
            MakeVisible(HeatingText, delay: timeToShowHeatingText, timeToAppear: animationsLerpTime);
            MakeVisible(NextInput, delay: timeToShowHeatingText + timeToShowNextInput, timeToAppear: animationsLerpTime);

            iceScript.StoppedCooling();
            fanScript.ToggleFan(FanSystem.FanState.Disabled);

            thermostatOriginalMaxAnchors = thermostatRect.anchorMax;
            thermostatOriginalMinAnchors = thermostatRect.anchorMin;
            thermostatOriginalSize = thermostatRect.localScale;
            thermostatTargetSize = thermostatRect.localScale * bigThermostatSizeMultiplier;
            thermostatOriginalPos = thermostatRect.anchoredPosition;
            thermostatTargetPos = WorldToAnchoredPos(iceScript.transform.position, new Vector2(bigThermostatHorizontalOffset, 0));

            input.Player.Disable();
            playerManager.LockPlayer();
            if (GameManager.Instance)
                GameManager.Instance.LockGame();
        }

        // Tutorial starting animation (thermostat entering and first info)
        if (IceCoolingTutorialStarted && !heatingShown)
        {
            float timePassed = Time.unscaledTime - timeWhenTutorialStarted;
            float thermostatLerp = Mathf.Clamp01(timePassed / thermostatAnimationLerpTime);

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
    }

    private Vector2 WorldToAnchoredPos(Vector3 targetPos, Vector2 offset)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(Camera.main, targetPos);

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
