using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class StaminaDisplayer : MonoBehaviour
{
    [SerializeField] private PlayerRunning runningScript;
    [SerializeField] private RectTransform fillerTransform;
    [SerializeField] private float timeToFadeAway, tiredFlickerSpeed;

    private float originalFillerSize;

    [SerializeField] private List<Image> images;
    private List<TransparentUIObj> uiObjectsList = new();

    private float UIFadeProgress, timeWhenStoppedRunning = float.MinValue;
    private bool fadingIn;

    void Start()
    {
        originalFillerSize = fillerTransform.sizeDelta.x;

        foreach (Image image in images)
        {
            TransparentUIObj newImage = new();
            newImage.image = image;
            newImage.originalAlpha = image.color.a;
            uiObjectsList.Add(newImage);
        }

        runningScript.StartedRunning += StartRunning;
        runningScript.StoppedRunning += StopRunning;
    }

    void Update()
    {
        float fillerSize = originalFillerSize * runningScript.Stamina;
        fillerTransform.sizeDelta = new Vector2(fillerSize, fillerTransform.sizeDelta.y);

        if (Time.time - timeToFadeAway > timeWhenStoppedRunning
            && !runningScript.Running && !runningScript.Tired) fadingIn = false;

        if (!runningScript.Tired) FadeUI();
        else
        {
            float flickerAmount = Mathf.Clamp01((Mathf.Cos(Time.time * tiredFlickerSpeed) + 1f) / 2f);
            ChangeUITransparency(flickerAmount);
        }
    }

    void StartRunning()
    {
        fadingIn = true;
    }

    void StopRunning()
    {
        timeWhenStoppedRunning = Time.time;
    }

    void FadeUI()
    {
        UIFadeProgress += Time.deltaTime * (fadingIn ? 2 : -1);
        UIFadeProgress = Mathf.Clamp01(UIFadeProgress);
        ChangeUITransparency(UIFadeProgress);
    }

    void ChangeUITransparency(float transparency)
    {
        foreach (TransparentUIObj uiObj in uiObjectsList)
        {
            uiObj.image.color = new Color(
                uiObj.image.color.r,
                uiObj.image.color.g,
                uiObj.image.color.b,
                uiObj.originalAlpha * transparency
            );
        }
    }

    private void OnDestroy()
    {
        runningScript.StartedRunning -= StartRunning;
        runningScript.StoppedRunning -= StopRunning;
    }
}

struct TransparentUIObj
{
    public Image image;
    public float originalAlpha;
}
